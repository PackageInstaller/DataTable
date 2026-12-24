namespace COSXML.Transfer
{
	internal interface IOnMultipartUploadStateListener
	{
		void OnInit();

		void OnPart();

		void OnCompleted(CompleteMultipartUploadResult result);

		void OnFailed(CosClientException clientEx, CosServerException serverEx);
	}
}
