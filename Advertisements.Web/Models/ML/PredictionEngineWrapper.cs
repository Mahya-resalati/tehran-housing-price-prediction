using Microsoft.ML;

namespace Advertisements.Web.Models.ML
{
    public class PredictionEngineWrapper
    {
        private readonly PredictionEngine<MLInputData, MLOutpuData> _predictionEngine;

        public PredictionEngineWrapper(ITransformer trainedModel, MLContext mlContext)
        {
            try
            {
                _predictionEngine = mlContext.Model.CreatePredictionEngine<MLInputData, MLOutpuData>(trainedModel);

            }
            catch (Exception ex )
            {

                throw;
            }
        }

        public MLOutpuData Predict(MLInputData  InputData)
        {
            return _predictionEngine.Predict(InputData);
        }
    }
}
