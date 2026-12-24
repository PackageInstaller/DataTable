namespace COSXML.Transfer
{
	public sealed class COSXMLUploadTask : COSXMLTask, IOnMultipartUploadStateListener
	{
		public class UploadTaskResult : CosResult
		{
			public string eTag;

			public void SetResult(PutObjectResult result)
			{
				eTag = result.eTag;
				httpCode = result.httpCode;
				httpMessage = result.httpMessage;
				responseHeaders = result.responseHeaders;
			}

			public void SetResult(CompleteMultipartUploadResult result)
			{
				eTag = result.completeResult.eTag;
				httpCode = result.httpCode;
				httpMessage = result.httpMessage;
				responseHeaders = result.responseHeaders;
			}

			public override string GetResultInfo()
			{
				return base.GetResultInfo() + "\n : ETag: " + eTag;
			}
		}

		private long divisionSize;

		private long sliceSize;

		private const int MAX_ACTIVIE_TASKS = 2;

		private volatile int activieTasks;

		private long sendOffset;

		private long sendContentLength = -1L;

		private string srcPath;

		private PutObjectRequest putObjectRequest;

		private DeleteObjectRequest deleteObjectRequest;

		private object syncExit = new object();

		private bool isExit;

		private ListPartsRequest listPartsRequest;

		private InitMultipartUploadRequest initMultiUploadRequest;

		private string uploadId;

		private Dictionary<UploadPartRequest, long> uploadPartRequestMap;

		private List<UploadPartRequest> uploadPartRequestList;

		private List<SliceStruct> sliceList;

		private object syncPartCopyCount = new object();

		private int sliceCount;

		private long hasReceiveDataLength;

		private object syncProgress = new object();

		private CompleteMultipartUploadRequest completeMultiUploadRequest;

		private AbortMultipartUploadRequest abortMultiUploadRequest;

		private ListMultiUploadsRequest listMultiUploadsRequest;

		public int MaxConcurrent { private get; set; } = 2;

		public bool UseResumableUpload { private get; set; } = true;

		public string StorageClass { private get; set; }

		public COSXMLUploadTask(string bucket, string key)
			: base(bucket, key)
		{
		}

		public COSXMLUploadTask(PutObjectRequest request)
			: base(request.Bucket, request.Region, request.Key)
		{
			SetHeaders(request.GetRequestHeaders());
		}

		internal void SetDivision(long divisionSize, long sliceSize)
		{
			this.divisionSize = divisionSize;
			this.sliceSize = sliceSize;
		}

		public void SetSrcPath(string srcPath)
		{
			SetSrcPath(srcPath, -1L, -1L);
		}

		public void SetSrcPath(string srcPath, long fileOffset, long contentLength)
		{
			this.srcPath = srcPath;
			sendOffset = ((fileOffset >= 0) ? fileOffset : 0);
			sendContentLength = ((contentLength >= 0) ? contentLength : (-1));
		}

		public void SetUploadId(string uploadId)
		{
			this.uploadId = uploadId;
		}

		public string GetUploadId()
		{
			return uploadId;
		}

		internal void Upload()
		{
			taskState = TaskState.Waiting;
			hasReceiveDataLength = 0L;
			long num = 0L;
			try
			{
				num = new FileInfo(srcPath).Length;
			}
			catch (Exception ex)
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				if (UpdateTaskState(TaskState.Failed) && failCallback != null)
				{
					failCallback(new CosClientException(10000, ex.Message, ex), null);
				}
				return;
			}
			if (sendContentLength == -1 || sendContentLength + sendOffset > num)
			{
				sendContentLength = num - sendOffset;
			}
			taskState = TaskState.Running;
			if (sendContentLength > divisionSize)
			{
				MultiUpload();
			}
			else
			{
				SimpleUpload();
			}
		}

		private void SimpleUpload()
		{
			putObjectRequest = new PutObjectRequest(bucket, key, srcPath, sendOffset, sendContentLength);
			if (customHeaders != null)
			{
				putObjectRequest.SetRequestHeaders(customHeaders);
			}
			if (progressCallback != null)
			{
				putObjectRequest.SetCosProgressCallback(progressCallback);
			}
			if (StorageClass != null)
			{
				putObjectRequest.SetCosStorageClass(StorageClass);
			}
			cosXmlServer.PutObject(putObjectRequest, (CosResult cosResult) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						if (taskState == TaskState.Cancel)
						{
							DeleteObject();
						}
						return;
					}
				}
				if (UpdateTaskState(TaskState.Completed))
				{
					PutObjectResult result = cosResult as PutObjectResult;
					UploadTaskResult uploadTaskResult = new UploadTaskResult();
					uploadTaskResult.SetResult(result);
					if (successCallback != null)
					{
						successCallback(uploadTaskResult);
					}
				}
			}, (CosClientException clientEx, CosServerException serverEx) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				if (UpdateTaskState(TaskState.Failed) && failCallback != null)
				{
					failCallback(clientEx, serverEx);
				}
			});
		}

		private void MultiUpload()
		{
			ComputeSliceNums();
			if (uploadId != null)
			{
				ListMultiParts();
			}
			else if (UseResumableUpload)
			{
				CheckResumeblaUpload();
			}
			else
			{
				InitMultiUploadPart();
			}
		}

		private void InitMultiUploadPart()
		{
			initMultiUploadRequest = new InitMultipartUploadRequest(bucket, key);
			if (customHeaders != null)
			{
				initMultiUploadRequest.SetRequestHeaders(customHeaders);
			}
			if (StorageClass != null)
			{
				initMultiUploadRequest.SetCosStorageClass(StorageClass);
			}
			cosXmlServer.InitMultipartUpload(initMultiUploadRequest, (CosResult cosResult) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				InitMultipartUploadResult initMultipartUploadResult = cosResult as InitMultipartUploadResult;
				uploadId = initMultipartUploadResult.initMultipartUpload.uploadId;
				OnInit();
			}, (CosClientException clientEx, CosServerException serverEx) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				if (UpdateTaskState(TaskState.Failed))
				{
					OnFailed(clientEx, serverEx);
				}
			});
		}

		private void CheckResumeblaUpload()
		{
			listMultiUploadsRequest = new ListMultiUploadsRequest(bucket);
			listMultiUploadsRequest.SetPrefix(key);
			cosXmlServer.ListMultiUploads(listMultiUploadsRequest, (CosResult cosResult) =>
			{
				ListMultipartUploads listMultipartUploads = (cosResult as ListMultiUploadsResult).listMultipartUploads;
				if (listMultipartUploads.uploads != null && listMultipartUploads.uploads.Count > 0)
				{
					for (int num = listMultipartUploads.uploads.Count - 1; num >= 0; num--)
					{
						ListMultipartUploads.Upload upload = listMultipartUploads.uploads[num];
						if (!(upload.key != key))
						{
							CheckAllUploadParts(upload.uploadID);
							break;
						}
					}
				}
				else
				{
					InitMultiUploadPart();
				}
			}, (CosClientException clientEx, CosServerException serverEx) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				if (UpdateTaskState(TaskState.Failed))
				{
					OnFailed(clientEx, serverEx);
				}
			});
		}

		public void TestCheckAllUploadParts(string upId)
		{
			isExit = false;
			CheckAllUploadParts(upId);
		}

		public void TestDeleteObject()
		{
			DeleteObject();
		}

		private void CheckAllUploadParts(string uploadId)
		{
			bool checkSucc = true;
			listPartsRequest = new ListPartsRequest(bucket, key, uploadId);
			cosXmlServer.ListParts(listPartsRequest, (CosResult cosResult) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				ListPartsResult listPartsResult = cosResult as ListPartsResult;
				Dictionary<int, SliceStruct> dictionary = new Dictionary<int, SliceStruct>(sliceList.Count);
				foreach (SliceStruct slice in sliceList)
				{
					dictionary.Add(slice.partNumber, slice);
				}
				foreach (ListParts.Part part in listPartsResult.listParts.parts)
				{
					int result = -1;
					if (!int.TryParse(part.partNumber, out result))
					{
						throw new ArgumentException("ListParts.Part parse error");
					}
					SliceStruct sliceStruct = dictionary[result];
					if (!CompareSliceMD5(srcPath, sliceStruct.sliceStart, sliceStruct.sliceLength, part.eTag))
					{
						checkSucc = false;
					}
				}
				if (checkSucc)
				{
					this.uploadId = uploadId;
					UpdateSliceNums(listPartsResult);
					OnInit();
				}
				else
				{
					InitMultiUploadPart();
				}
			}, (CosClientException clientEx, CosServerException serverEx) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				if (UpdateTaskState(TaskState.Failed))
				{
					OnFailed(clientEx, serverEx);
				}
			});
		}

		private void ListMultiParts()
		{
			listPartsRequest = new ListPartsRequest(bucket, key, uploadId);
			cosXmlServer.ListParts(listPartsRequest, (CosResult cosResult) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				ListPartsResult listPartsResult = cosResult as ListPartsResult;
				UpdateSliceNums(listPartsResult);
				OnInit();
			}, (CosClientException clientEx, CosServerException serverEx) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				if (UpdateTaskState(TaskState.Failed))
				{
					OnFailed(clientEx, serverEx);
				}
			});
		}

		private void UploadPart()
		{
			activieTasks = 0;
			int num = (sliceCount = sliceList.Count);
			uploadPartRequestMap = new Dictionary<UploadPartRequest, long>(num);
			uploadPartRequestList = new List<UploadPartRequest>(num);
			AutoResetEvent resetEvent = new AutoResetEvent(initialState: false);
			for (int i = 0; i < num; i++)
			{
				if (activieTasks > MaxConcurrent)
				{
					resetEvent.WaitOne();
				}
				lock (syncExit)
				{
					if (isExit)
					{
						break;
					}
				}
				SliceStruct sliceStruct = sliceList[i];
				if (!sliceStruct.isAlreadyUpload)
				{
					UploadPartRequest uploadPartRequest = new UploadPartRequest(bucket, key, sliceStruct.partNumber, uploadId, srcPath, sliceStruct.sliceStart, sliceStruct.sliceLength);
					if (customHeaders != null && customHeaders.ContainsKey("x-cos-traffic-limit"))
					{
						string value = customHeaders["x-cos-traffic-limit"];
						uploadPartRequest.LimitTraffic(Convert.ToInt64(value));
					}
					uploadPartRequest.SetCosProgressCallback((long completed, long total) =>
					{
						lock (syncProgress)
						{
							long complete = hasReceiveDataLength + completed - uploadPartRequestMap[uploadPartRequest];
							UpdateProgress(complete, sendContentLength, isCompleted: false);
							hasReceiveDataLength = complete;
							uploadPartRequestMap[uploadPartRequest] = completed;
						}
					});
					uploadPartRequestMap.Add(uploadPartRequest, 0L);
					uploadPartRequestList.Add(uploadPartRequest);
					Interlocked.Increment(ref activieTasks);
					cosXmlServer.UploadPart(uploadPartRequest, (CosResult result) =>
					{
						Interlocked.Decrement(ref activieTasks);
						UploadPartResult uploadPartResult = result as UploadPartResult;
						sliceStruct.eTag = uploadPartResult.eTag;
						lock (syncPartCopyCount)
						{
							sliceCount--;
							if (sliceCount == 0)
							{
								OnPart();
							}
						}
						resetEvent.Set();
					}, (CosClientException clientEx, CosServerException serverEx) =>
					{
						Interlocked.Decrement(ref activieTasks);
						if (UpdateTaskState(TaskState.Failed))
						{
							OnFailed(clientEx, serverEx);
						}
						resetEvent.Set();
					});
					continue;
				}
				lock (syncPartCopyCount)
				{
					sliceCount--;
					if (sliceCount == 0)
					{
						OnPart();
						break;
					}
				}
			}
		}

		private void UpdateProgress(long complete, long total, bool isCompleted)
		{
			lock (syncExit)
			{
				if (isExit)
				{
					return;
				}
			}
			if (complete < total)
			{
				if (progressCallback != null)
				{
					progressCallback(complete, total);
				}
			}
			else if (isCompleted)
			{
				if (progressCallback != null)
				{
					progressCallback(complete, total);
				}
			}
			else if (progressCallback != null)
			{
				progressCallback(total - 1, total);
			}
		}

		private void CompleteMultipartUpload()
		{
			completeMultiUploadRequest = new CompleteMultipartUploadRequest(bucket, key, uploadId);
			foreach (SliceStruct slice in sliceList)
			{
				completeMultiUploadRequest.SetPartNumberAndETag(slice.partNumber, slice.eTag);
			}
			cosXmlServer.CompleteMultiUpload(completeMultiUploadRequest, (CosResult result) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				if (UpdateTaskState(TaskState.Completed))
				{
					CompleteMultipartUploadResult result2 = result as CompleteMultipartUploadResult;
					OnCompleted(result2);
				}
			}, (CosClientException clientEx, CosServerException serverEx) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				if (UpdateTaskState(TaskState.Failed))
				{
					OnFailed(clientEx, serverEx);
				}
			});
		}

		private void ComputeSliceNums()
		{
			int num = (int)(sendContentLength / sliceSize);
			if (num >= 10000)
			{
				throw new CosClientException(30000, "分块传输设置的分片太小导致分片超过10000，请调大分片大小");
			}
			sliceList = new List<SliceStruct>((num <= 0) ? 1 : num);
			int i;
			for (i = 1; i < num; i++)
			{
				SliceStruct sliceStruct = new SliceStruct();
				sliceStruct.partNumber = i;
				sliceStruct.isAlreadyUpload = false;
				sliceStruct.sliceStart = sendOffset + (i - 1) * sliceSize;
				sliceStruct.sliceLength = sliceSize;
				sliceStruct.sliceEnd = sendOffset + i * sliceSize - 1;
				sliceList.Add(sliceStruct);
			}
			SliceStruct sliceStruct2 = new SliceStruct();
			sliceStruct2.partNumber = i;
			sliceStruct2.isAlreadyUpload = false;
			sliceStruct2.sliceStart = sendOffset + (i - 1) * sliceSize;
			sliceStruct2.sliceLength = sendContentLength - (i - 1) * sliceSize;
			sliceStruct2.sliceEnd = sendOffset + sendContentLength - 1;
			sliceList.Add(sliceStruct2);
		}

		private void UpdateSliceNums(ListPartsResult listPartsResult)
		{
			try
			{
				if (listPartsResult.listParts.parts == null)
				{
					return;
				}
				Dictionary<int, SliceStruct> dictionary = new Dictionary<int, SliceStruct>(sliceList.Count);
				foreach (SliceStruct slice in sliceList)
				{
					dictionary.Add(slice.partNumber, slice);
				}
				foreach (ListParts.Part part in listPartsResult.listParts.parts)
				{
					int result = -1;
					if (!int.TryParse(part.partNumber, out result))
					{
						throw new ArgumentException("ListParts.Part parse error");
					}
					SliceStruct sliceStruct = dictionary[result];
					sliceStruct.isAlreadyUpload = true;
					sliceStruct.eTag = part.eTag;
					lock (syncProgress)
					{
						long result2 = 0L;
						long.TryParse(part.size, out result2);
						hasReceiveDataLength += result2;
					}
				}
			}
			catch (Exception ex)
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				if (UpdateTaskState(TaskState.Failed))
				{
					OnFailed(new CosClientException(20000, ex.Message, ex), null);
				}
			}
		}

		public bool TestCompareSliceMD5(string localFile, long offset, long length, string crc64ecma)
		{
			return CompareSliceMD5(localFile, offset, length, crc64ecma);
		}

		private bool CompareSliceMD5(string localFile, long offset, long length, string crc64ecma)
		{
			Crc64.InitECMA();
			_ = string.Empty;
			try
			{
				using FileStream fileStream = File.OpenRead(localFile);
				fileStream.Seek(offset, SeekOrigin.Begin);
				string mD5HexString = DigestUtils.GetMD5HexString(fileStream, length);
				fileStream.Close();
				crc64ecma = crc64ecma.Trim('"');
				return mD5HexString == crc64ecma;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public void OnInit()
		{
			UploadPart();
		}

		public void OnPart()
		{
			CompleteMultipartUpload();
		}

		public void OnCompleted(CompleteMultipartUploadResult result)
		{
			UpdateProgress(sendContentLength, sendContentLength, isCompleted: true);
			if (successCallback != null)
			{
				UploadTaskResult uploadTaskResult = new UploadTaskResult();
				uploadTaskResult.SetResult(result);
				successCallback(uploadTaskResult);
			}
		}

		public void OnFailed(CosClientException clientEx, CosServerException serverEx)
		{
			lock (syncExit)
			{
				isExit = true;
			}
			if (failCallback != null)
			{
				failCallback(clientEx, serverEx);
			}
		}

		private void Abort()
		{
			abortMultiUploadRequest = new AbortMultipartUploadRequest(bucket, key, uploadId);
			cosXmlServer.AbortMultiUpload(abortMultiUploadRequest, (CosResult cosResult) =>
			{
			}, (CosClientException cosClientException, CosServerException cosServerException) =>
			{
				DeleteObject();
			});
		}

		private void DeleteObject()
		{
			deleteObjectRequest = new DeleteObjectRequest(bucket, key);
			cosXmlServer.DeleteObject(deleteObjectRequest, (CosResult cosResult) =>
			{
			}, (CosClientException cosClientException, CosServerException cosServerException) =>
			{
			});
		}

		private void RealCancle()
		{
			cosXmlServer.Cancel(putObjectRequest);
			cosXmlServer.Cancel(initMultiUploadRequest);
			cosXmlServer.Cancel(completeMultiUploadRequest);
			cosXmlServer.Cancel(listPartsRequest);
			if (uploadPartRequestList == null)
			{
				return;
			}
			foreach (UploadPartRequest uploadPartRequest in uploadPartRequestList)
			{
				cosXmlServer.Cancel(uploadPartRequest);
			}
		}

		public override void Pause()
		{
			if (UpdateTaskState(TaskState.Pause))
			{
				lock (syncExit)
				{
					isExit = true;
				}
				RealCancle();
			}
		}

		public override void Cancel()
		{
			if (UpdateTaskState(TaskState.Cancel))
			{
				lock (syncExit)
				{
					isExit = true;
				}
				RealCancle();
				Abort();
				uploadId = null;
				if (throwExceptionIfCancelled)
				{
					throw new CosClientException(30000, "Upload Task Cancelled by user");
				}
			}
		}

		public override void Resume()
		{
			if (UpdateTaskState(TaskState.Resume))
			{
				lock (syncExit)
				{
					isExit = false;
				}
				Upload();
			}
		}
	}
}
