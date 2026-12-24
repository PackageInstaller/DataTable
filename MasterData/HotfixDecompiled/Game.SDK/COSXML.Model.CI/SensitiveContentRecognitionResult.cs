namespace COSXML.Model.CI
{
	public sealed class SensitiveContentRecognitionResult : CosDataResult<SensitiveRecognitionResult>
	{
		public SensitiveRecognitionResult recognitionResult => _data;
	}
}
