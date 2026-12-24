namespace COSXML
{
	public interface CosXml
	{
		CosXmlConfig GetConfig();

		string GenerateSign(string method, string key, Dictionary<string, string> queryParameters, Dictionary<string, string> headers, long signDurationSecond, long keyDurationSecond);

		string GenerateSignURL(PreSignatureStruct preSignatureStruct);

		GetServiceResult GetService(GetServiceRequest request);

		void GetService(GetServiceRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutBucketResult PutBucket(PutBucketRequest request);

		void PutBucket(PutBucketRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		HeadBucketResult HeadBucket(HeadBucketRequest request);

		void HeadBucket(HeadBucketRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		bool DoesBucketExist(DoesBucketExistRequest request);

		GetBucketResult GetBucket(GetBucketRequest request);

		void GetBucket(GetBucketRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		DeleteBucketResult DeleteBucket(DeleteBucketRequest request);

		void DeleteBucket(DeleteBucketRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketPolicyResult GetBucketPolicy(GetBucketPolicyRequest request);

		PutBucketPolicyResult PutBucketPolicy(PutBucketPolicyRequest request);

		DeleteBucketPolicyResult DeleteBucketPolicy(DeleteBucketPolicyRequest request);

		PutBucketACLResult PutBucketACL(PutBucketACLRequest request);

		void PutBucketACL(PutBucketACLRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketACLResult GetBucketACL(GetBucketACLRequest request);

		void GetBucketACL(GetBucketACLRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutBucketCORSResult PutBucketCORS(PutBucketCORSRequest request);

		void PutBucketCORS(PutBucketCORSRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketCORSResult GetBucketCORS(GetBucketCORSRequest request);

		void GetBucketCORS(GetBucketCORSRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		DeleteBucketCORSResult DeleteBucketCORS(DeleteBucketCORSRequest request);

		void DeleteBucketCORS(DeleteBucketCORSRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutBucketLifecycleResult PutBucketLifecycle(PutBucketLifecycleRequest request);

		void PutBucketLifecycle(PutBucketLifecycleRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketLifecycleResult GetBucketLifecycle(GetBucketLifecycleRequest request);

		void GetBucketLifecycle(GetBucketLifecycleRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		DeleteBucketLifecycleResult DeleteBucketLifecycle(DeleteBucketLifecycleRequest request);

		void DeleteBucketLifecycle(DeleteBucketLifecycleRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutBucketReplicationResult PutBucketReplication(PutBucketReplicationRequest request);

		void PutBucketReplication(PutBucketReplicationRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketReplicationResult GetBucketReplication(GetBucketReplicationRequest request);

		void GetBucketReplication(GetBucketReplicationRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		DeleteBucketReplicationResult DeleteBucketReplication(DeleteBucketReplicationRequest request);

		void DeleteBucketReplication(DeleteBucketReplicationRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutBucketVersioningResult PutBucketVersioning(PutBucketVersioningRequest request);

		void PutBucketVersioning(PutBucketVersioningRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketVersioningResult GetBucketVersioning(GetBucketVersioningRequest request);

		void GetBucketVersioning(GetBucketVersioningRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutBucketRefererResult PutBucketReferer(PutBucketRefererRequest request);

		void PutBucketReferer(PutBucketRefererRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketRefererResult GetBucketReferer(GetBucketRefererRequest request);

		void GetBucketReferer(GetBucketRefererRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		ListBucketVersionsResult ListBucketVersions(ListBucketVersionsRequest request);

		void ListBucketVersions(ListBucketVersionsRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		ListMultiUploadsResult ListMultiUploads(ListMultiUploadsRequest request);

		void ListMultiUploads(ListMultiUploadsRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutObjectResult PutObject(PutObjectRequest request);

		void PutObject(PutObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		HeadObjectResult HeadObject(HeadObjectRequest request);

		void HeadObject(HeadObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		bool DoesObjectExist(DoesObjectExistRequest request);

		GetObjectResult GetObject(GetObjectRequest request);

		void GetObject(GetObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetObjectBytesResult GetObject(GetObjectBytesRequest request);

		void GetObject(GetObjectBytesRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		string GetObjectUrl(string bucket, string key);

		PutObjectACLResult PutObjectACL(PutObjectACLRequest request);

		void PutObjectACL(PutObjectACLRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		AppendObjectResult AppendObject(AppendObjectRequest request);

		GetObjectACLResult GetObjectACL(GetObjectACLRequest request);

		void GetObjectACL(GetObjectACLRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutObjectTaggingResult PutObjectTagging(PutObjectTaggingRequest request);

		void PutObjectTagging(PutObjectTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetObjectTaggingResult GetObjectTagging(GetObjectTaggingRequest request);

		void GetObjectTagging(GetObjectTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		DeleteObjectTaggingResult DeleteObjectTagging(DeleteObjectTaggingRequest request);

		void DeleteObjectTagging(DeleteObjectTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		DeleteObjectResult DeleteObject(DeleteObjectRequest request);

		void DeleteObject(DeleteObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		DeleteMultiObjectResult DeleteMultiObjects(DeleteMultiObjectRequest request);

		void DeleteMultiObjects(DeleteMultiObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		InitMultipartUploadResult InitMultipartUpload(InitMultipartUploadRequest request);

		void InitMultipartUpload(InitMultipartUploadRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		ListPartsResult ListParts(ListPartsRequest request);

		void ListParts(ListPartsRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		UploadPartResult UploadPart(UploadPartRequest request);

		void UploadPart(UploadPartRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		CompleteMultipartUploadResult CompleteMultiUpload(CompleteMultipartUploadRequest request);

		void CompleteMultiUpload(CompleteMultipartUploadRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		AbortMultipartUploadResult AbortMultiUpload(AbortMultipartUploadRequest request);

		void AbortMultiUpload(AbortMultipartUploadRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		CopyObjectResult CopyObject(CopyObjectRequest request);

		void CopyObject(CopyObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		UploadPartCopyResult PartCopy(UploadPartCopyRequest request);

		void PartCopy(UploadPartCopyRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		OptionObjectResult OptionObject(OptionObjectRequest request);

		void OptionObject(OptionObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PostObjectResult PostObject(PostObjectRequest request);

		void PostObject(PostObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		RestoreObjectResult RestoreObject(RestoreObjectRequest request);

		void RestoreObject(RestoreObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutBucketWebsiteResult PutBucketWebsite(PutBucketWebsiteRequest request);

		void PutBucketWebsiteAsync(PutBucketWebsiteRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketWebsiteResult GetBucketWebsite(GetBucketWebsiteRequest request);

		void GetBucketWebsiteAsync(GetBucketWebsiteRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		DeleteBucketWebsiteResult DeleteBucketWebsite(DeleteBucketWebsiteRequest request);

		void DeleteBucketWebsiteAsync(DeleteBucketWebsiteRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutBucketDomainResult PutBucketDomain(PutBucketDomainRequest request);

		void PutBucketDomainAsync(PutBucketDomainRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketDomainResult GetBucketDomain(GetBucketDomainRequest request);

		void GetBucketDomainAsync(GetBucketDomainRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutBucketLoggingResult PutBucketLogging(PutBucketLoggingRequest request);

		void PutBucketLoggingAsync(PutBucketLoggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketLoggingResult GetBucketLogging(GetBucketLoggingRequest request);

		void GetBucketLoggingAsync(GetBucketLoggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutBucketInventoryResult PutBucketInventory(PutBucketInventoryRequest request);

		void PutBucketInventoryAsync(PutBucketInventoryRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketInventoryResult GetBucketInventory(GetBucketInventoryRequest request);

		void GetBucketInventoryAsync(GetBucketInventoryRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		DeleteBucketInventoryResult DeleteBucketInventory(DeleteBucketInventoryRequest request);

		void DeleteInventoryAsync(DeleteBucketInventoryRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		ListBucketInventoryResult ListBucketInventory(ListBucketInventoryRequest request);

		void ListBucketInventoryAsync(ListBucketInventoryRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		PutBucketTaggingResult PutBucketTagging(PutBucketTaggingRequest request);

		void PutBucketTaggingAsync(PutBucketTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketTaggingResult GetBucketTagging(GetBucketTaggingRequest request);

		void GetBucketTaggingAsync(GetBucketTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		DeleteBucketTaggingResult DeleteBucketTagging(DeleteBucketTaggingRequest request);

		void DeleteBucketTaggingAsync(DeleteBucketTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		SelectObjectResult SelectObject(SelectObjectRequest request);

		void SelectObjectAsync(SelectObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback);

		GetBucketIntelligentTieringResult GetBucketIntelligentTieringConfiguration(GetBucketIntelligentTieringRequest request);

		CosResult PutBucketIntelligentTiering(PutBucketIntelligentTieringRequest request);

		SensitiveContentRecognitionResult SensitiveContentRecognition(SensitiveContentRecognitionRequest request);

		ImageProcessResult ImageProcess(ImageProcessRequest request);

		QRCodeRecognitionResult QRCodeRecognition(QRCodeRecognitionRequest request);

		GetSnapshotResult GetSnapshot(GetSnapshotRequest request);

		GetMediaInfoResult GetMediaInfo(GetMediaInfoRequest request);

		SubmitCensorJobResult SubmitVideoCensorJob(SubmitVideoCensorJobRequest request);

		GetVideoCensorJobResult GetVideoCensorJob(GetVideoCensorJobRequest request);

		SubmitCensorJobResult SubmitAudioCensorJob(SubmitAudioCensorJobRequest request);

		GetAudioCensorJobResult GetAudioCensorJob(GetAudioCensorJobRequest request);

		SubmitCensorJobResult SubmitTextCensorJob(SubmitTextCensorJobRequest request);

		SubmitTextCensorJobsResult SubmitTextCensorJobSync(SubmitTextCensorJobRequest request);

		GetTextCensorJobResult GetTextCensorJob(GetTextCensorJobRequest request);

		SubmitCensorJobResult SubmitDocumentCensorJob(SubmitDocumentCensorJobRequest request);

		SubmitDocumentProcessJobResult SubmitDocumentProcessJob(SubmitDocumentProcessJobRequest request);

		DescribeDocProcessJobResult DescribeDocProcessJob(DescribeDocProcessJobRequest request);

		DescribeDocProcessJobsResult DescribeDocProcessJobs(DescribeDocProcessJobsRequest request);

		GetDocumentCensorJobResult GetDocumentCensorJob(GetDocumentCensorJobRequest request);

		DescribeMediaBucketsResult DescribeMediaBuckets(DescribeMediaBucketsRequest request);

		CreateFileZipProcessJobsResult createFileZipProcessJobs(CreateFileZipProcessJobsRequest request);

		DescribeFileZipProcessJobsResult describeFileZipProcessJobs(DescribeFileZipProcessJobsRequest request);

		string createDocPreview(CreateDocPreviewRequest request);

		void Cancel(CosRequest cosRequest);

		T Execute<T>(CosRequest request) where T : CosResult;

		Task<T> ExecuteAsync<T>(CosRequest request) where T : CosResult;
	}
}
