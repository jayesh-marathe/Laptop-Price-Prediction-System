using Microsoft.ML.Data;

namespace Laptop_Price_Prediction_System.Models
{
    public class LaptopData
    {
        [LoadColumn(0)]
        public string Brand { get; set; }

        [LoadColumn(1)]
        public float RAM { get; set; }

        [LoadColumn(2)]
        public float Storage { get; set; }

        [LoadColumn(3)]
        public string Processor { get; set; }

        [LoadColumn(4)]
        public float ScreenSize { get; set; }

        [LoadColumn(5)]
        [ColumnName("Label")]
        public float Price { get; set; }
    }
}
