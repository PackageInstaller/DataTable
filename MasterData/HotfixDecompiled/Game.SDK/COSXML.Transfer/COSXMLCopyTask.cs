namespace COSXML.Transfer
{
	public sealed class COSXMLCopyTask : COSXMLTask, IOnMultipartUploadStateListener
	{
		public class CopyTaskResult : CosResult
		{
			public string eTag;

			public void SetResult(CopyObjectResult result)
			{
				eTag = result.copyObject.eTag;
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

		private CopySourceStruct copySource;

		private HeadObjectRequest headObjectRequest;

		private DeleteObjectRequest deleteObjectRequest;

		private long sourceSize;

		private CopyObjectRequest copyObjectRequest;

		private object syncExit = new object();

		private bool isExit;

		private InitMultipartUploadRequest initMultiUploadRequest;

		private string uploadId;

		private ListPartsRequest listPartsRequest;

		private List<UploadPartCopyRequest> uploadCopyCopyRequestList;

		private List<SliceStruct> sliceList;

		private object syncPartCopyCount = new object();

		private int sliceCount;

		private CompleteMultipartUploadRequest completeMultiUploadRequest;

		private AbortMultipartUploadRequest abortMultiUploadRequest;

		public bool CompleteOnAllPartsCopyed { get; set; } = true;

		public COSXMLCopyTask(string bucket, string key, CopySourceStruct copySource)
			: base(bucket, key)
		{
			this.copySource = copySource;
		}

		internal void SetDivision(long divisionSize, long sliceSize)
		{
			this.divisionSize = divisionSize;
			this.sliceSize = sliceSize;
		}

		internal void Copy()
		{
			UpdateTaskState(TaskState.Waiting);
			if (copySource == null)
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
					failCallback(new CosClientException(10000, "copySource = null"), null);
				}
				return;
			}
			headObjectRequest = new HeadObjectRequest(copySource.bucket, copySource.key);
			headObjectRequest.Region = copySource.region;
			cosXmlServer.HeadObject(headObjectRequest, (CosResult cosResult) =>
			{
				lock (syncExit)
				{
					if (isExit)
					{
						return;
					}
				}
				if (UpdateTaskState(TaskState.Running))
				{
					HeadObjectResult headObjectResult = cosResult as HeadObjectResult;
					sourceSize = headObjectResult.size;
					if (sourceSize > divisionSize)
					{
						MultiPartCopy();
					}
					else
					{
						SimpleCopy();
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

		private void SimpleCopy()
		{
			copyObjectRequest = new CopyObjectRequest(bucket, key);
			copyObjectRequest.SetCopyMetaDataDirective(CosMetaDataDirective.Copy);
			copyObjectRequest.SetCopySource(copySource);
			cosXmlServer.CopyObject(copyObjectRequest, (CosResult cosResult) =>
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
					CopyObjectResult result = cosResult as CopyObjectResult;
					CopyTaskResult copyTaskResult = new CopyTaskResult();
					copyTaskResult.SetResult(result);
					if (successCallback != null)
					{
						successCallback(copyTaskResult);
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

		private void MultiPartCopy()
		{
			if (uploadId != null)
			{
				ListParts();
			}
			else
			{
				InitMultiUploadPart();
			}
		}

		private void InitMultiUploadPart()
		{
			initMultiUploadRequest = new InitMultipartUploadRequest(bucket, key);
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
				ComputeSliceNums();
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

		public void TestListParts()
		{
			ListParts();
		}

		private void ListParts()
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

		private void PartCopy()
		{
			int num = (sliceCount = sliceList.Count);
			uploadCopyCopyRequestList = new List<UploadPartCopyRequest>(num);
			for (int i = 0; i < num; i++)
			{
				if (isExit)
				{
					break;
				}
				SliceStruct sliceStruct = sliceList[i];
				if (!sliceStruct.isAlreadyUpload)
				{
					UploadPartCopyRequest uploadPartCopyRequest = new UploadPartCopyRequest(bucket, key, sliceStruct.partNumber, uploadId);
					uploadPartCopyRequest.SetCopySource(copySource);
					uploadPartCopyRequest.SetCopyRange(sliceStruct.sliceStart, sliceStruct.sliceEnd);
					uploadCopyCopyRequestList.Add(uploadPartCopyRequest);
					cosXmlServer.PartCopy(uploadPartCopyRequest, (CosResult result) =>
					{
						lock (syncExit)
						{
							if (isExit)
							{
								return;
							}
						}
						UploadPartCopyResult uploadPartCopyResult = result as UploadPartCopyResult;
						sliceStruct.eTag = uploadPartCopyResult.copyPart.eTag;
						lock (syncPartCopyCount)
						{
							sliceCount--;
							if (sliceCount == 0)
							{
								OnPart();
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
						if (UpdateTaskState(TaskState.Failed))
						{
							OnFailed(clientEx, serverEx);
						}
					});
					continue;
				}
				lock (syncPartCopyCount)
				{
					sliceCount--;
					if (sliceCount == 0)
					{
						OnPart();
					}
				}
			}
		}

		private void ComputeSliceNums()
		{
			int num = (int)(sourceSize / sliceSize);
			sliceList = new List<SliceStruct>((num <= 0) ? 1 : num);
			int i;
			for (i = 1; i < num; i++)
			{
				SliceStruct sliceStruct = new SliceStruct();
				sliceStruct.partNumber = i;
				sliceStruct.isAlreadyUpload = false;
				sliceStruct.sliceStart = (i - 1) * sliceSize;
				sliceStruct.sliceEnd = i * sliceSize - 1;
				sliceList.Add(sliceStruct);
			}
			SliceStruct sliceStruct2 = new SliceStruct();
			sliceStruct2.partNumber = i;
			sliceStruct2.isAlreadyUpload = false;
			sliceStruct2.sliceStart = (i - 1) * sliceSize;
			sliceStruct2.sliceEnd = sourceSize - 1;
			sliceList.Add(sliceStruct2);
		}

		public void TestUpdateSliceNums(ListPartsResult listPartsResult)
		{
			UpdateSliceNums(listPartsResult);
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

		public void OnInit()
		{
			PartCopy();
		}

		public void OnPart()
		{
			if (CompleteOnAllPartsCopyed)
			{
				CompleteMultipartUpload();
			}
		}

		public void OnCompleted(CompleteMultipartUploadResult result)
		{
			uploadId = null;
			if (successCallback != null)
			{
				CopyTaskResult copyTaskResult = new CopyTaskResult();
				copyTaskResult.SetResult(result);
				successCallback(copyTaskResult);
			}
		}

		public void OnFailed(CosClientException clientEx, CosServerException serverEx)
		{
			if (!isExit)
			{
				lock (syncExit)
				{
					isExit = true;
				}
			}
			if (failCallback != null)
			{
				failCallback(clientEx, serverEx);
			}
		}

		public void SetUploadId(string upId)
		{
			uploadId = upId;
		}

		public string GetUploadId()
		{
			return uploadId;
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
			cosXmlServer.Cancel(headObjectRequest);
			cosXmlServer.Cancel(copyObjectRequest);
			cosXmlServer.Cancel(initMultiUploadRequest);
			cosXmlServer.Cancel(completeMultiUploadRequest);
			if (uploadCopyCopyRequestList == null)
			{
				return;
			}
			foreach (UploadPartCopyRequest uploadCopyCopyRequest in uploadCopyCopyRequestList)
			{
				cosXmlServer.Cancel(uploadCopyCopyRequest);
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
					throw new CosClientException(30000, "Copy Task Cancelled by user");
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
				Copy();
			}
		}
	}
}
