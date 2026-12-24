namespace COSXML.Model.CI
{
	public sealed class QRCodeRecognitionResult : CosDataResult<QRRecognitionResult>
	{
		public QRRecognitionResult recognitionResult => _data;
	}
}
