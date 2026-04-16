using Laptop_Price_Prediction_System.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace Laptop_Price_Prediction_System.MLModel
{
    public class MLModelHelper
    {
        private static MLContext mlContext = new MLContext(seed: 0);
        private static ITransformer model;
        private static RegressionMetrics metrics;

        public static void TrainModel(string dataPath)
        {
            if (!File.Exists(dataPath)) return;

            var data = mlContext.Data.LoadFromTextFile<LaptopData>(dataPath, separatorChar: ',', hasHeader: true);

            var pipeline = mlContext.Transforms.Categorical.OneHotEncoding(new[] 
                { 
                    new InputOutputColumnPair("BrandEncoded", "Brand"), 
                    new InputOutputColumnPair("ProcessorEncoded", "Processor") 
                })
                .Append(mlContext.Transforms.Concatenate("Features", "BrandEncoded", "ProcessorEncoded", "RAM", "Storage", "ScreenSize"))
                .Append(mlContext.Regression.Trainers.FastTree());

            var split = mlContext.Data.TrainTestSplit(data, testFraction: 0.2);

            model = pipeline.Fit(split.TrainSet);

            var predictions = model.Transform(split.TestSet);
            metrics = mlContext.Regression.Evaluate(predictions);

            Console.WriteLine($"Model Trained. MAE: {metrics.MeanAbsoluteError}, R2: {metrics.RSquared}");
        }

        public static RegressionMetrics GetMetrics() => metrics;

        public static float Predict(LaptopData input)
        {
            if (model == null) return 0;
            var predEngine = mlContext.Model.CreatePredictionEngine<LaptopData, LaptopPrediction>(model);
            var result = predEngine.Predict(input);
            return result.Score;
        }
    }
}
