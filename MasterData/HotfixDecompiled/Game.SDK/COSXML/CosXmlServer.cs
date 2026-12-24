namespace COSXML
{
	public class CosXmlServer : CosXml
	{
		private CosXmlConfig config;

		private QCloudCredentialProvider credentialProvider;

		private HttpClient httpClient;

		public CosXmlServer(CosXmlConfig config, QCloudCredentialProvider qcloudCredentailProvider)
		{
			if (config == null)
			{
				throw new CosClientException(10000, "Config is null.");
			}
			this.config = config;
			if (this.config.IsDebugLog)
			{
				QLog.AddLogAdapter(new LogImpl());
			}
			credentialProvider = qcloudCredentailProvider;
			httpClient = HttpClient.GetInstance();
			httpClient.Init(this.config.HttpConfig);
		}

		public CosXmlConfig GetConfig()
		{
			return config;
		}

		private void CheckAppidAndRegion(CosRequest request)
		{
			request.serviceConfig = config;
			if (!request.IsHttps.HasValue)
			{
				request.IsHttps = config.IsHttps;
			}
			if (request is GetServiceRequest)
			{
				return;
			}
			if (request.APPID == null)
			{
				request.APPID = config.Appid;
			}
			if (request is ObjectRequest)
			{
				if (((ObjectRequest)request).Region == null)
				{
					((ObjectRequest)request).Region = config.Region;
				}
			}
			else if (request is BucketRequest && ((BucketRequest)request).Region == null)
			{
				((BucketRequest)request).Region = config.Region;
			}
		}

		public Task<T> ExecuteAsync<T>(CosRequest request) where T : CosResult
		{
			T result = Activator.CreateInstance<T>();
			CheckAppidAndRegion(request);
			TaskCompletionSource<T> t = new TaskCompletionSource<T>();
			Schedue(request, result, (CosResult cosResult) =>
			{
				t.TrySetResult(result);
			}, (CosClientException clientException, CosServerException serverException) =>
			{
				if (clientException != null)
				{
					t.TrySetException(clientException);
				}
				else
				{
					t.TrySetException(serverException);
				}
			});
			return t.Task;
		}

		public T Execute<T>(CosRequest request) where T : CosResult
		{
			T result = Activator.CreateInstance<T>();
			return (T)Excute(request, result);
		}

		private T Execute<T>(CosRequest request, T result) where T : CosResult
		{
			return (T)Excute(request, result);
		}

		private CosResult Excute(CosRequest request, CosResult result)
		{
			CheckAppidAndRegion(request);
			httpClient.Excute(request, result, credentialProvider);
			return result;
		}

		private void Schedue(CosRequest request, CosResult result, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			CheckAppidAndRegion(request);
			httpClient.Schedue(request, result, successCallback, failCallback, credentialProvider);
		}

		public GetServiceResult GetService(GetServiceRequest request)
		{
			return (GetServiceResult)Excute(request, new GetServiceResult());
		}

		public void GetService(GetServiceRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetServiceResult(), successCallback, failCallback);
		}

		public PutBucketResult PutBucket(PutBucketRequest request)
		{
			return (PutBucketResult)Excute(request, new PutBucketResult());
		}

		public void PutBucket(PutBucketRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketResult(), successCallback, failCallback);
		}

		public DeleteBucketResult DeleteBucket(DeleteBucketRequest request)
		{
			return (DeleteBucketResult)Excute(request, new DeleteBucketResult());
		}

		public void DeleteBucket(DeleteBucketRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new DeleteBucketResult(), successCallback, failCallback);
		}

		public HeadBucketResult HeadBucket(HeadBucketRequest request)
		{
			return (HeadBucketResult)Excute(request, new HeadBucketResult());
		}

		public bool DoesBucketExist(DoesBucketExistRequest request)
		{
			try
			{
				if (Excute(request, new HeadBucketResult()).httpCode == 200)
				{
					return true;
				}
				return false;
			}
			catch (CosServerException ex)
			{
				if (ex.statusCode == 404)
				{
					return false;
				}
				throw ex;
			}
			catch (Exception ex2)
			{
				throw ex2;
			}
		}

		public void HeadBucket(HeadBucketRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new HeadBucketResult(), successCallback, failCallback);
		}

		public GetBucketResult GetBucket(GetBucketRequest request)
		{
			return (GetBucketResult)Excute(request, new GetBucketResult());
		}

		public void GetBucket(GetBucketRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketResult(), successCallback, failCallback);
		}

		public GetBucketPolicyResult GetBucketPolicy(GetBucketPolicyRequest request)
		{
			return (GetBucketPolicyResult)Excute(request, new GetBucketPolicyResult());
		}

		public PutBucketPolicyResult PutBucketPolicy(PutBucketPolicyRequest request)
		{
			return (PutBucketPolicyResult)Excute(request, new PutBucketPolicyResult());
		}

		public PutBucketACLResult PutBucketACL(PutBucketACLRequest request)
		{
			return (PutBucketACLResult)Excute(request, new PutBucketACLResult());
		}

		public void PutBucketACL(PutBucketACLRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketACLResult(), successCallback, failCallback);
		}

		public GetBucketACLResult GetBucketACL(GetBucketACLRequest request)
		{
			return (GetBucketACLResult)Excute(request, new GetBucketACLResult());
		}

		public void GetBucketACL(GetBucketACLRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketACLResult(), successCallback, failCallback);
		}

		public PutBucketCORSResult PutBucketCORS(PutBucketCORSRequest request)
		{
			return (PutBucketCORSResult)Excute(request, new PutBucketCORSResult());
		}

		public void PutBucketCORS(PutBucketCORSRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketCORSResult(), successCallback, failCallback);
		}

		public GetBucketCORSResult GetBucketCORS(GetBucketCORSRequest request)
		{
			return (GetBucketCORSResult)Excute(request, new GetBucketCORSResult());
		}

		public void GetBucketCORS(GetBucketCORSRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketCORSResult(), successCallback, failCallback);
		}

		public DeleteBucketCORSResult DeleteBucketCORS(DeleteBucketCORSRequest request)
		{
			return (DeleteBucketCORSResult)Excute(request, new DeleteBucketCORSResult());
		}

		public void DeleteBucketCORS(DeleteBucketCORSRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new DeleteBucketCORSResult(), successCallback, failCallback);
		}

		public PutBucketLifecycleResult PutBucketLifecycle(PutBucketLifecycleRequest request)
		{
			return (PutBucketLifecycleResult)Excute(request, new PutBucketLifecycleResult());
		}

		public void PutBucketLifecycle(PutBucketLifecycleRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketLifecycleResult(), successCallback, failCallback);
		}

		public GetBucketLifecycleResult GetBucketLifecycle(GetBucketLifecycleRequest request)
		{
			return (GetBucketLifecycleResult)Excute(request, new GetBucketLifecycleResult());
		}

		public void GetBucketLifecycle(GetBucketLifecycleRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketLifecycleResult(), successCallback, failCallback);
		}

		public DeleteBucketLifecycleResult DeleteBucketLifecycle(DeleteBucketLifecycleRequest request)
		{
			return (DeleteBucketLifecycleResult)Excute(request, new DeleteBucketLifecycleResult());
		}

		public void DeleteBucketLifecycle(DeleteBucketLifecycleRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new DeleteBucketLifecycleResult(), successCallback, failCallback);
		}

		public PutBucketReplicationResult PutBucketReplication(PutBucketReplicationRequest request)
		{
			return (PutBucketReplicationResult)Excute(request, new PutBucketReplicationResult());
		}

		public void PutBucketReplication(PutBucketReplicationRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketReplicationResult(), successCallback, failCallback);
		}

		public GetBucketReplicationResult GetBucketReplication(GetBucketReplicationRequest request)
		{
			return (GetBucketReplicationResult)Excute(request, new GetBucketReplicationResult());
		}

		public void GetBucketReplication(GetBucketReplicationRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketReplicationResult(), successCallback, failCallback);
		}

		public DeleteBucketReplicationResult DeleteBucketReplication(DeleteBucketReplicationRequest request)
		{
			return (DeleteBucketReplicationResult)Excute(request, new DeleteBucketReplicationResult());
		}

		public void DeleteBucketReplication(DeleteBucketReplicationRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new DeleteBucketReplicationResult(), successCallback, failCallback);
		}

		public PutBucketVersioningResult PutBucketVersioning(PutBucketVersioningRequest request)
		{
			return (PutBucketVersioningResult)Excute(request, new PutBucketVersioningResult());
		}

		public void PutBucketVersioning(PutBucketVersioningRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketVersioningResult(), successCallback, failCallback);
		}

		public GetBucketVersioningResult GetBucketVersioning(GetBucketVersioningRequest request)
		{
			return (GetBucketVersioningResult)Excute(request, new GetBucketVersioningResult());
		}

		public void GetBucketVersioning(GetBucketVersioningRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketVersioningResult(), successCallback, failCallback);
		}

		public ListBucketVersionsResult ListBucketVersions(ListBucketVersionsRequest request)
		{
			return (ListBucketVersionsResult)Excute(request, new ListBucketVersionsResult());
		}

		public void ListBucketVersions(ListBucketVersionsRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new ListBucketVersionsResult(), successCallback, failCallback);
		}

		public ListMultiUploadsResult ListMultiUploads(ListMultiUploadsRequest request)
		{
			return (ListMultiUploadsResult)Excute(request, new ListMultiUploadsResult());
		}

		public PutBucketRefererResult PutBucketReferer(PutBucketRefererRequest request)
		{
			return (PutBucketRefererResult)Excute(request, new PutBucketRefererResult());
		}

		public void PutBucketReferer(PutBucketRefererRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketRefererResult(), successCallback, failCallback);
		}

		public GetBucketRefererResult GetBucketReferer(GetBucketRefererRequest request)
		{
			return (GetBucketRefererResult)Excute(request, new GetBucketRefererResult());
		}

		public void GetBucketReferer(GetBucketRefererRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketRefererResult(), successCallback, failCallback);
		}

		public void ListMultiUploads(ListMultiUploadsRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new ListMultiUploadsResult(), successCallback, failCallback);
		}

		public DeleteBucketPolicyResult DeleteBucketPolicy(DeleteBucketPolicyRequest request)
		{
			return (DeleteBucketPolicyResult)Excute(request, new DeleteBucketPolicyResult());
		}

		public void DeleteBucketPolicy(DeleteBucketPolicyRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new DeleteBucketPolicyResult(), successCallback, failCallback);
		}

		public PutObjectResult PutObject(PutObjectRequest request)
		{
			return (PutObjectResult)Excute(request, new PutObjectResult());
		}

		public void PutObject(PutObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutObjectResult(), successCallback, failCallback);
		}

		public void AppendObject(AppendObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new AppendObjectResult(), successCallback, failCallback);
		}

		public AppendObjectResult AppendObject(AppendObjectRequest request)
		{
			return (AppendObjectResult)Excute(request, new AppendObjectResult());
		}

		public HeadObjectResult HeadObject(HeadObjectRequest request)
		{
			return (HeadObjectResult)Excute(request, new HeadObjectResult());
		}

		public void HeadObject(HeadObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new HeadObjectResult(), successCallback, failCallback);
		}

		public bool DoesObjectExist(DoesObjectExistRequest request)
		{
			try
			{
				if (Excute(request, new HeadObjectResult()).httpCode == 200)
				{
					return true;
				}
				return false;
			}
			catch (CosServerException ex)
			{
				if (ex.statusCode == 404)
				{
					return false;
				}
				throw ex;
			}
			catch (Exception ex2)
			{
				throw ex2;
			}
		}

		public GetObjectResult GetObject(GetObjectRequest request)
		{
			return (GetObjectResult)Excute(request, new GetObjectResult());
		}

		public void GetObject(GetObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetObjectResult(), successCallback, failCallback);
		}

		public PutObjectACLResult PutObjectACL(PutObjectACLRequest request)
		{
			return (PutObjectACLResult)Excute(request, new PutObjectACLResult());
		}

		public void PutObjectACL(PutObjectACLRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutObjectACLResult(), successCallback, failCallback);
		}

		public GetObjectACLResult GetObjectACL(GetObjectACLRequest request)
		{
			return (GetObjectACLResult)Excute(request, new GetObjectACLResult());
		}

		public void GetObjectACL(GetObjectACLRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetObjectACLResult(), successCallback, failCallback);
		}

		public PutObjectTaggingResult PutObjectTagging(PutObjectTaggingRequest request)
		{
			return (PutObjectTaggingResult)Excute(request, new PutObjectTaggingResult());
		}

		public void PutObjectTagging(PutObjectTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutObjectTaggingResult(), successCallback, failCallback);
		}

		public GetObjectTaggingResult GetObjectTagging(GetObjectTaggingRequest request)
		{
			return (GetObjectTaggingResult)Excute(request, new GetObjectTaggingResult());
		}

		public void GetObjectTagging(GetObjectTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetObjectTaggingResult(), successCallback, failCallback);
		}

		public DeleteObjectTaggingResult DeleteObjectTagging(DeleteObjectTaggingRequest request)
		{
			return (DeleteObjectTaggingResult)Excute(request, new DeleteObjectTaggingResult());
		}

		public void DeleteObjectTagging(DeleteObjectTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new DeleteObjectTaggingResult(), successCallback, failCallback);
		}

		public DeleteObjectResult DeleteObject(DeleteObjectRequest request)
		{
			return (DeleteObjectResult)Excute(request, new DeleteObjectResult());
		}

		public void DeleteObject(DeleteObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new DeleteObjectResult(), successCallback, failCallback);
		}

		public DeleteMultiObjectResult DeleteMultiObjects(DeleteMultiObjectRequest request)
		{
			return (DeleteMultiObjectResult)Excute(request, new DeleteMultiObjectResult());
		}

		public void DeleteMultiObjects(DeleteMultiObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new DeleteMultiObjectResult(), successCallback, failCallback);
		}

		public InitMultipartUploadResult InitMultipartUpload(InitMultipartUploadRequest request)
		{
			return (InitMultipartUploadResult)Excute(request, new InitMultipartUploadResult());
		}

		public void InitMultipartUpload(InitMultipartUploadRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new InitMultipartUploadResult(), successCallback, failCallback);
		}

		public ListPartsResult ListParts(ListPartsRequest request)
		{
			return (ListPartsResult)Excute(request, new ListPartsResult());
		}

		public void ListParts(ListPartsRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new ListPartsResult(), successCallback, failCallback);
		}

		public UploadPartResult UploadPart(UploadPartRequest request)
		{
			return (UploadPartResult)Excute(request, new UploadPartResult());
		}

		public void UploadPart(UploadPartRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new UploadPartResult(), successCallback, failCallback);
		}

		public CompleteMultipartUploadResult CompleteMultiUpload(CompleteMultipartUploadRequest request)
		{
			return (CompleteMultipartUploadResult)Excute(request, new CompleteMultipartUploadResult());
		}

		public void CompleteMultiUpload(CompleteMultipartUploadRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new CompleteMultipartUploadResult(), successCallback, failCallback);
		}

		public AbortMultipartUploadResult AbortMultiUpload(AbortMultipartUploadRequest request)
		{
			return (AbortMultipartUploadResult)Excute(request, new AbortMultipartUploadResult());
		}

		public void AbortMultiUpload(AbortMultipartUploadRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new AbortMultipartUploadResult(), successCallback, failCallback);
		}

		public CopyObjectResult CopyObject(CopyObjectRequest request)
		{
			return (CopyObjectResult)Excute(request, new CopyObjectResult());
		}

		public void CopyObject(CopyObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new CopyObjectResult(), successCallback, failCallback);
		}

		public UploadPartCopyResult PartCopy(UploadPartCopyRequest request)
		{
			return (UploadPartCopyResult)Excute(request, new UploadPartCopyResult());
		}

		public void PartCopy(UploadPartCopyRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new UploadPartCopyResult(), successCallback, failCallback);
		}

		public OptionObjectResult OptionObject(OptionObjectRequest request)
		{
			return (OptionObjectResult)Excute(request, new OptionObjectResult());
		}

		public void OptionObject(OptionObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new OptionObjectResult(), successCallback, failCallback);
		}

		public PostObjectResult PostObject(PostObjectRequest request)
		{
			return (PostObjectResult)Excute(request, new PostObjectResult());
		}

		public void PostObject(PostObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PostObjectResult(), successCallback, failCallback);
		}

		public RestoreObjectResult RestoreObject(RestoreObjectRequest request)
		{
			return (RestoreObjectResult)Excute(request, new RestoreObjectResult());
		}

		public void RestoreObject(RestoreObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new RestoreObjectResult(), successCallback, failCallback);
		}

		public string GenerateSign(string method, string key, Dictionary<string, string> queryParameters, Dictionary<string, string> headers, long signDurationSecond, long keyDurationSecond)
		{
			try
			{
				string signTime = null;
				long currentTime = TimeUtils.GetCurrentTime(TimeUnit.Seconds);
				if (signDurationSecond > 0)
				{
					signTime = $"{currentTime};{currentTime + signDurationSecond}";
				}
				string keyTime = null;
				if (keyDurationSecond > 0)
				{
					keyTime = $"{currentTime};{currentTime + keyDurationSecond}";
				}
				Dictionary<string, string> dictionary = null;
				if (queryParameters != null)
				{
					dictionary = new Dictionary<string, string>(queryParameters.Count);
					foreach (KeyValuePair<string, string> queryParameter in queryParameters)
					{
						if (queryParameter.Key != null && !(queryParameter.Key == ""))
						{
							if (queryParameter.Value == null)
							{
								dictionary[URLEncodeUtils.Encode(queryParameter.Key).ToLower()] = URLEncodeUtils.Encode("");
							}
							else
							{
								dictionary[URLEncodeUtils.Encode(queryParameter.Key).ToLower()] = URLEncodeUtils.Encode(queryParameter.Value);
							}
						}
					}
				}
				return CosXmlSigner.GenerateSign(method, key, dictionary, headers, signTime, keyTime, credentialProvider.GetQCloudCredentialsCompat(null));
			}
			catch (CosClientException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				throw new CosClientException(10000, ex2.Message, ex2);
			}
		}

		public string GenerateSignURL(PreSignatureStruct preSignatureStruct)
		{
			try
			{
				if (preSignatureStruct.httpMethod == null)
				{
					throw new CosClientException(10000, "httpMethod = null");
				}
				if (preSignatureStruct.key == null)
				{
					throw new CosClientException(10000, "key = null");
				}
				StringBuilder stringBuilder = new StringBuilder();
				if (preSignatureStruct.isHttps)
				{
					stringBuilder.Append("https://");
				}
				else
				{
					stringBuilder.Append("http://");
				}
				if (preSignatureStruct.host == null)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					if (preSignatureStruct.bucket == null)
					{
						throw new CosClientException(10000, "bucket = null");
					}
					if (preSignatureStruct.bucket.EndsWith("-" + preSignatureStruct.appid))
					{
						stringBuilder2.Append(preSignatureStruct.bucket);
					}
					else
					{
						stringBuilder2.Append(preSignatureStruct.bucket).Append("-").Append(preSignatureStruct.appid);
					}
					stringBuilder2.Append(".cos.").Append(preSignatureStruct.region).Append(".myqcloud.com");
					stringBuilder.Append(stringBuilder2.ToString());
					if (preSignatureStruct.signHost)
					{
						if (preSignatureStruct.headers == null)
						{
							preSignatureStruct.headers = new Dictionary<string, string>();
						}
						if (!preSignatureStruct.headers.ContainsKey("host"))
						{
							preSignatureStruct.headers.Add("host", stringBuilder2.ToString());
						}
					}
				}
				else
				{
					stringBuilder.Append(preSignatureStruct.host);
					if (preSignatureStruct.signHost)
					{
						if (preSignatureStruct.headers == null)
						{
							preSignatureStruct.headers = new Dictionary<string, string>();
						}
						preSignatureStruct.headers.Add("host", preSignatureStruct.host);
					}
				}
				if (!preSignatureStruct.key.StartsWith("/"))
				{
					preSignatureStruct.key = "/" + preSignatureStruct.key;
				}
				stringBuilder.Append(preSignatureStruct.key.Replace("+", "%2B"));
				string input = GenerateSign(preSignatureStruct.httpMethod, preSignatureStruct.key, preSignatureStruct.queryParameters, preSignatureStruct.headers, preSignatureStruct.signDurationSecond, preSignatureStruct.keyDurationSecond);
				StringBuilder stringBuilder3 = new StringBuilder();
				if (preSignatureStruct.queryParameters != null && preSignatureStruct.queryParameters.Count > 0)
				{
					foreach (KeyValuePair<string, string> queryParameter in preSignatureStruct.queryParameters)
					{
						if (queryParameter.Key != null && !(queryParameter.Key == ""))
						{
							stringBuilder3.Append(URLEncodeUtils.Encode(queryParameter.Key)).Append('=').Append(URLEncodeUtils.Encode(queryParameter.Value));
							stringBuilder3.Append('&');
						}
					}
				}
				Regex regex = new Regex("q-url-param-list=.*&q-signature");
				string text = regex.Match(input).ToString().Split('=')[1].ToString().Split('&')[0].ToString();
				text = text.Trim('&');
				text = URLEncodeUtils.Encode(text).ToLower();
				string replacement = "q-url-param-list=" + text + "&q-signature";
				input = regex.Replace(input, replacement);
				stringBuilder3.Append(input);
				stringBuilder.Append("?").Append(stringBuilder3.ToString());
				return stringBuilder.ToString();
			}
			catch (CosClientException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				throw new CosClientException(10000, ex2.Message, ex2);
			}
		}

		public void Cancel(CosRequest cosRequest)
		{
			cosRequest?.Cancel();
		}

		public GetObjectBytesResult GetObject(GetObjectBytesRequest request)
		{
			return (GetObjectBytesResult)Excute(request, new GetObjectBytesResult());
		}

		public void GetObject(GetObjectBytesRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetObjectBytesResult(), successCallback, failCallback);
		}

		public string GetObjectUrl(string bucket, string key)
		{
			string text = (config.IsHttps ? "https://" : "http://");
			StringBuilder stringBuilder = new StringBuilder();
			if (config.host != null)
			{
				stringBuilder.Append(config.host).Append("/").Append(key);
				return text + stringBuilder.ToString();
			}
			if (config.endpointSuffix != null)
			{
				stringBuilder.Append(".").Append(config.endpointSuffix).Append("/")
					.Append(key);
			}
			else
			{
				stringBuilder.Append(".cos.");
				stringBuilder.Append(config.Region).Append(".myqcloud.com/").Append(key);
			}
			return text + bucket + stringBuilder.ToString();
		}

		public PutBucketWebsiteResult PutBucketWebsite(PutBucketWebsiteRequest request)
		{
			return (PutBucketWebsiteResult)Excute(request, new PutBucketWebsiteResult());
		}

		public void PutBucketWebsiteAsync(PutBucketWebsiteRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketWebsiteResult(), successCallback, failCallback);
		}

		public GetBucketWebsiteResult GetBucketWebsite(GetBucketWebsiteRequest request)
		{
			return (GetBucketWebsiteResult)Excute(request, new GetBucketWebsiteResult());
		}

		public void GetBucketWebsiteAsync(GetBucketWebsiteRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketWebsiteResult(), successCallback, failCallback);
		}

		public DeleteBucketWebsiteResult DeleteBucketWebsite(DeleteBucketWebsiteRequest request)
		{
			return (DeleteBucketWebsiteResult)Excute(request, new DeleteBucketWebsiteResult());
		}

		public void DeleteBucketWebsiteAsync(DeleteBucketWebsiteRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new DeleteBucketWebsiteResult(), successCallback, failCallback);
		}

		public PutBucketLoggingResult PutBucketLogging(PutBucketLoggingRequest request)
		{
			return (PutBucketLoggingResult)Excute(request, new PutBucketLoggingResult());
		}

		public void PutBucketLoggingAsync(PutBucketLoggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketLoggingResult(), successCallback, failCallback);
		}

		public GetBucketLoggingResult GetBucketLogging(GetBucketLoggingRequest request)
		{
			return (GetBucketLoggingResult)Excute(request, new GetBucketLoggingResult());
		}

		public void GetBucketLoggingAsync(GetBucketLoggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketLoggingResult(), successCallback, failCallback);
		}

		public PutBucketInventoryResult PutBucketInventory(PutBucketInventoryRequest request)
		{
			return (PutBucketInventoryResult)Excute(request, new PutBucketInventoryResult());
		}

		public void PutBucketInventoryAsync(PutBucketInventoryRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketInventoryResult(), successCallback, failCallback);
		}

		public GetBucketInventoryResult GetBucketInventory(GetBucketInventoryRequest request)
		{
			return (GetBucketInventoryResult)Excute(request, new GetBucketInventoryResult());
		}

		public void GetBucketInventoryAsync(GetBucketInventoryRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketInventoryResult(), successCallback, failCallback);
		}

		public DeleteBucketInventoryResult DeleteBucketInventory(DeleteBucketInventoryRequest request)
		{
			return (DeleteBucketInventoryResult)Excute(request, new DeleteBucketInventoryResult());
		}

		public void DeleteInventoryAsync(DeleteBucketInventoryRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new DeleteBucketInventoryResult(), successCallback, failCallback);
		}

		public ListBucketInventoryResult ListBucketInventory(ListBucketInventoryRequest request)
		{
			return (ListBucketInventoryResult)Excute(request, new ListBucketInventoryResult());
		}

		public void ListBucketInventoryAsync(ListBucketInventoryRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new ListBucketInventoryResult(), successCallback, failCallback);
		}

		public PutBucketTaggingResult PutBucketTagging(PutBucketTaggingRequest request)
		{
			return (PutBucketTaggingResult)Excute(request, new PutBucketTaggingResult());
		}

		public void PutBucketTaggingAsync(PutBucketTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketTaggingResult(), successCallback, failCallback);
		}

		public GetBucketTaggingResult GetBucketTagging(GetBucketTaggingRequest request)
		{
			return (GetBucketTaggingResult)Excute(request, new GetBucketTaggingResult());
		}

		public void GetBucketTaggingAsync(GetBucketTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketTaggingResult(), successCallback, failCallback);
		}

		public DeleteBucketTaggingResult DeleteBucketTagging(DeleteBucketTaggingRequest request)
		{
			return (DeleteBucketTaggingResult)Excute(request, new DeleteBucketTaggingResult());
		}

		public void DeleteBucketTaggingAsync(DeleteBucketTaggingRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new DeleteBucketTaggingResult(), successCallback, failCallback);
		}

		public PutBucketDomainResult PutBucketDomain(PutBucketDomainRequest request)
		{
			return (PutBucketDomainResult)Excute(request, new PutBucketDomainResult());
		}

		public void PutBucketDomainAsync(PutBucketDomainRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new PutBucketDomainResult(), successCallback, failCallback);
		}

		public GetBucketDomainResult GetBucketDomain(GetBucketDomainRequest request)
		{
			return (GetBucketDomainResult)Excute(request, new GetBucketDomainResult());
		}

		public void GetBucketDomainAsync(GetBucketDomainRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new GetBucketDomainResult(), successCallback, failCallback);
		}

		SelectObjectResult CosXml.SelectObject(SelectObjectRequest request)
		{
			return (SelectObjectResult)Excute(request, new SelectObjectResult());
		}

		void CosXml.SelectObjectAsync(SelectObjectRequest request, OnSuccessCallback<CosResult> successCallback, OnFailedCallback failCallback)
		{
			Schedue(request, new SelectObjectResult(), successCallback, failCallback);
		}

		public GetBucketIntelligentTieringResult GetBucketIntelligentTieringConfiguration(GetBucketIntelligentTieringRequest request)
		{
			try
			{
				return Execute(request, new GetBucketIntelligentTieringResult());
			}
			catch (CosServerException ex)
			{
				if (ex.statusCode == 404)
				{
					return new GetBucketIntelligentTieringResult();
				}
				throw ex;
			}
		}

		public CosResult PutBucketIntelligentTiering(PutBucketIntelligentTieringRequest request)
		{
			return Execute(request, new CosResult());
		}

		public SensitiveContentRecognitionResult SensitiveContentRecognition(SensitiveContentRecognitionRequest request)
		{
			return Execute(request, new SensitiveContentRecognitionResult());
		}

		public ImageProcessResult ImageProcess(ImageProcessRequest request)
		{
			return Execute(request, new ImageProcessResult());
		}

		public QRCodeRecognitionResult QRCodeRecognition(QRCodeRecognitionRequest request)
		{
			return Execute(request, new QRCodeRecognitionResult());
		}

		public GetSnapshotResult GetSnapshot(GetSnapshotRequest request)
		{
			return Execute(request, new GetSnapshotResult());
		}

		public GetMediaInfoResult GetMediaInfo(GetMediaInfoRequest request)
		{
			return Execute(request, new GetMediaInfoResult());
		}

		public SubmitCensorJobResult SubmitVideoCensorJob(SubmitVideoCensorJobRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new SubmitCensorJobResult());
		}

		public GetVideoCensorJobResult GetVideoCensorJob(GetVideoCensorJobRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new GetVideoCensorJobResult());
		}

		public SubmitCensorJobResult SubmitAudioCensorJob(SubmitAudioCensorJobRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new SubmitCensorJobResult());
		}

		public GetAudioCensorJobResult GetAudioCensorJob(GetAudioCensorJobRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new GetAudioCensorJobResult());
		}

		public SubmitCensorJobResult SubmitTextCensorJob(SubmitTextCensorJobRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new SubmitCensorJobResult());
		}

		public SubmitTextCensorJobsResult SubmitTextCensorJobSync(SubmitTextCensorJobRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new SubmitTextCensorJobsResult());
		}

		public GetTextCensorJobResult GetTextCensorJob(GetTextCensorJobRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new GetTextCensorJobResult());
		}

		public SubmitCensorJobResult SubmitDocumentCensorJob(SubmitDocumentCensorJobRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new SubmitCensorJobResult());
		}

		public SubmitDocumentProcessJobResult SubmitDocumentProcessJob(SubmitDocumentProcessJobRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new SubmitDocumentProcessJobResult());
		}

		public DescribeDocProcessJobResult DescribeDocProcessJob(DescribeDocProcessJobRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new DescribeDocProcessJobResult());
		}

		public DescribeDocProcessJobsResult DescribeDocProcessJobs(DescribeDocProcessJobsRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new DescribeDocProcessJobsResult());
		}

		public GetDocumentCensorJobResult GetDocumentCensorJob(GetDocumentCensorJobRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new GetDocumentCensorJobResult());
		}

		public DescribeMediaBucketsResult DescribeMediaBuckets(DescribeMediaBucketsRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new DescribeMediaBucketsResult());
		}

		public CreateFileZipProcessJobsResult createFileZipProcessJobs(CreateFileZipProcessJobsRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new CreateFileZipProcessJobsResult());
		}

		public DescribeFileZipProcessJobsResult describeFileZipProcessJobs(DescribeFileZipProcessJobsRequest request)
		{
			request.Region = GetConfig().Region;
			return Execute(request, new DescribeFileZipProcessJobsResult());
		}

		public string createDocPreview(CreateDocPreviewRequest request)
		{
			PreSignatureStruct preSignatureStruct = new PreSignatureStruct();
			preSignatureStruct.bucket = request.Bucket;
			preSignatureStruct.appid = GetConfig().Appid;
			preSignatureStruct.region = GetConfig().Region;
			preSignatureStruct.key = request.Key;
			preSignatureStruct.httpMethod = "GET";
			preSignatureStruct.isHttps = true;
			preSignatureStruct.signDurationSecond = request.GetSignExpired();
			string text = GenerateSignURL(preSignatureStruct);
			foreach (KeyValuePair<string, string> requestParamter in request.GetRequestParamters())
			{
				text = text + "&" + requestParamter.Key + "=" + requestParamter.Value;
			}
			return text;
		}
	}
}
