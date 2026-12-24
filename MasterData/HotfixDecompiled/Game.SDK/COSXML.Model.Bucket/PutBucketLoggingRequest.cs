namespace COSXML.Model.Bucket
{
	public sealed class PutBucketLoggingRequest : BucketRequest
	{
		private BucketLoggingStatus bucketLoggingStatus;

		public PutBucketLoggingRequest(string bucket)
			: base(bucket)
		{
			method = "PUT";
			queryParameters.Add("logging", null);
			bucketLoggingStatus = new BucketLoggingStatus();
		}

		public void SetTarget(string targetBucket, string targetPrefix = "")
		{
			if (targetBucket == null || targetBucket == "")
			{
				throw new CosClientException(10000, "targetBucket is null or empty");
			}
			if (targetPrefix == null)
			{
				targetPrefix = "";
			}
			if (bucketLoggingStatus.loggingEnabled == null)
			{
				bucketLoggingStatus.loggingEnabled = new BucketLoggingStatus.LoggingEnabled();
			}
			bucketLoggingStatus.loggingEnabled.targetBucket = targetBucket;
			bucketLoggingStatus.loggingEnabled.targetPrefix = targetPrefix;
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(bucketLoggingStatus);
		}
	}
}
