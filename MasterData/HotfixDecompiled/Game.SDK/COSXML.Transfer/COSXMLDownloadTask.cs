namespace COSXML.Transfer
{
	public sealed class COSXMLDownloadTask : COSXMLTask
	{
		public class DownloadTaskResult : CosResult
		{
			public string eTag;

			public void SetResult(GetObjectResult result)
			{
				eTag = result.eTag;
				httpCode = result.httpCode;
				httpMessage = result.httpMessage;
				responseHeaders = result.responseHeaders;
			}

			public override string GetResultInfo()
			{
				return base.GetResultInfo() + "\n : ETag: " + eTag;
			}
		}

		public sealed class DownloadResumableInfo
		{
			public string lastModified;

			public long contentLength;

			public string eTag;

			public string crc64ecma;

			public List<DownloadSliceStruct> slicesDownloaded = new List<DownloadSliceStruct>();

			public static DownloadResumableInfo LoadFromResumableFile(string taskFile)
			{
				try
				{
					using FileStream inStream = File.OpenRead(taskFile);
					return XmlParse.Deserialize<DownloadResumableInfo>(inStream);
				}
				catch (Exception)
				{
					return null;
				}
			}

			public void Persist(string taskFile)
			{
				try
				{
					resumableFileWriteLock.EnterWriteLock();
					string s = XmlBuilder.Serialize(this);
					using FileStream fileStream = File.Create(taskFile);
					byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true).GetBytes(s);
					fileStream.Write(bytes, 0, bytes.Length);
				}
				catch (Exception)
				{
				}
				finally
				{
					resumableFileWriteLock.ExitWriteLock();
				}
			}
		}

		private string localDir;

		private string localFileName;

		private long localFileOffset;

		private long rangeStart;

		private long rangeEnd = -1L;

		private int maxTasks = 5;

		private long sliceSize = 10485760L;

		private long divisionSize = 20971520L;

		private bool enableCrc64Check;

		private long singleTaskTimeoutMs = 30000L;

		private volatile int activeTasks;

		private int maxRetries = 3;

		private object syncExit = new object();

		private bool isExit;

		private static ReaderWriterLockSlim resumableFileWriteLock = new ReaderWriterLockSlim();

		private Dictionary<int, DownloadSliceStruct> sliceList = new Dictionary<int, DownloadSliceStruct>();

		private HeadObjectRequest headObjectRequest;

		private GetObjectRequest getObjectRequest;

		private string localFileCrc64;

		private List<GetObjectRequest> getObjectRequestsList;

		private string resumableTaskFile;

		private DownloadResumableInfo resumableInfo;

		private bool resumable;

		private HashSet<string> tmpFilePaths = new HashSet<string>();

		private HashSet<int> sliceToRemove;

		private bool ObjectKeySimplifyCheck = true;

		private CosClientException gClientExp;

		public bool TestEnvTag;

		public GetObjectResult getObjectResultToShow;

		public COSXMLDownloadTask(string bucket, string key, string localDir, string localFileName)
			: base(bucket, key)
		{
			char directorySeparatorChar = Path.DirectorySeparatorChar;
			if (localDir.EndsWith(directorySeparatorChar.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				this.localDir = localDir;
			}
			else
			{
				directorySeparatorChar = Path.DirectorySeparatorChar;
				this.localDir = localDir + directorySeparatorChar;
			}
			this.localFileName = localFileName;
		}

		public COSXMLDownloadTask(GetObjectRequest request)
			: base(request.Bucket, request.Key)
		{
			getObjectRequest = request;
			string text = request.localDir;
			char directorySeparatorChar = Path.DirectorySeparatorChar;
			if (text.EndsWith(directorySeparatorChar.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				localDir = request.localDir;
			}
			else
			{
				string text2 = request.localDir;
				directorySeparatorChar = Path.DirectorySeparatorChar;
				localDir = text2 + directorySeparatorChar;
			}
			localFileName = request.localFileName;
		}

		public void SetObjectKeySimplifyCheck(bool objVar)
		{
			ObjectKeySimplifyCheck = objVar;
		}

		public void SetRange(long rangeStart, long rangeEnd)
		{
			this.rangeStart = rangeStart;
			this.rangeEnd = rangeEnd;
		}

		public void SetLocalFileOffset(long localFileOffset)
		{
			this.localFileOffset = localFileOffset;
		}

		public void SetResumableDownload(bool resumable)
		{
			this.resumable = resumable;
		}

		public void SetResumableTaskFile(string file)
		{
			resumableTaskFile = file;
		}

		public string GetLocalFileCrc64()
		{
			return localFileCrc64;
		}

		public void SetMaxTasks(int maxTasks)
		{
			if (maxTasks <= 0)
			{
				throw new CosClientException(10000, "max tasks cannot be negative or zero");
			}
			this.maxTasks = maxTasks;
		}

		public void SetSliceSize(long sliceSize)
		{
			if (sliceSize <= 0)
			{
				throw new CosClientException(10000, "slice size cannot be negative or zero");
			}
			this.sliceSize = sliceSize;
		}

		public void SetDivisionSize(long divisionSize)
		{
			if (divisionSize <= 0)
			{
				throw new CosClientException(10000, "division size cannot be negative or zero");
			}
			this.divisionSize = divisionSize;
		}

		public void SetEnableCRC64Check(bool enableCrc64Check)
		{
			this.enableCrc64Check = enableCrc64Check;
		}

		public void SetSingleTaskTimeoutMs(long singleTaskTimeoutMs)
		{
			if (singleTaskTimeoutMs > 0)
			{
				this.singleTaskTimeoutMs = singleTaskTimeoutMs;
			}
		}

		public void SetMaxRetries(int maxRetries)
		{
			if (maxRetries > 0)
			{
				this.maxRetries = maxRetries;
			}
		}

		private void ComputeSliceList(HeadObjectResult result)
		{
			if (sliceList.Count != 0)
			{
				return;
			}
			long size = result.size;
			rangeEnd = ((rangeEnd == -1 || rangeEnd > size) ? (size - 1) : rangeEnd);
			if (rangeEnd - rangeStart + 1 < divisionSize)
			{
				DownloadSliceStruct downloadSliceStruct = new DownloadSliceStruct();
				downloadSliceStruct.partNumber = 1;
				downloadSliceStruct.sliceStart = rangeStart;
				downloadSliceStruct.sliceEnd = rangeEnd;
				sliceList.Add(downloadSliceStruct.partNumber, downloadSliceStruct);
				return;
			}
			long num = (rangeEnd - rangeStart) / sliceSize + 1;
			for (int i = 0; i < num; i++)
			{
				DownloadSliceStruct downloadSliceStruct2 = new DownloadSliceStruct();
				downloadSliceStruct2.partNumber = i + 1;
				downloadSliceStruct2.sliceStart = rangeStart + i * sliceSize;
				downloadSliceStruct2.sliceEnd = ((downloadSliceStruct2.sliceStart + sliceSize > rangeEnd) ? rangeEnd : (downloadSliceStruct2.sliceStart + sliceSize - 1));
				sliceList.Add(downloadSliceStruct2.partNumber, downloadSliceStruct2);
			}
		}

		internal void DownloadNew()
		{
			headObjectRequest = new HeadObjectRequest(bucket, key);
			HeadObjectResult headObjectResult = cosXmlServer.HeadObject(headObjectRequest) as HeadObjectResult;
			ComputeSliceList(headObjectResult);
			DownloadFileBySyncGetObjectFunc(headObjectResult.crc64ecma, headObjectResult.size);
		}

		internal void Download()
		{
			UpdateTaskState(TaskState.Waiting);
			headObjectRequest = new HeadObjectRequest(bucket, key);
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
					ComputeSliceList(headObjectResult);
					if (resumable)
					{
						if (resumableTaskFile == null)
						{
							resumableTaskFile = localDir + localFileName + ".cosresumabletask";
						}
						ResumeDownloadInPossible(headObjectResult, localDir + localFileName);
					}
					ConcurrentGetObject(headObjectResult.crc64ecma);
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

		private void ResumeDownloadInPossible(HeadObjectResult result, string localFile)
		{
			resumableInfo = DownloadResumableInfo.LoadFromResumableFile(resumableTaskFile);
			if (resumableInfo != null)
			{
				if ((result.crc64ecma != null && !(result.crc64ecma == resumableInfo.crc64ecma)) || !(resumableInfo.eTag == result.eTag) || !(resumableInfo.lastModified == result.lastModified) || resumableInfo.contentLength != result.size)
				{
					return;
				}
				if (resumableInfo.slicesDownloaded != null)
				{
					foreach (DownloadSliceStruct item in resumableInfo.slicesDownloaded)
					{
						if (!sliceList.TryGetValue(item.partNumber, out var value))
						{
							break;
						}
						if (value.sliceStart == item.sliceStart && value.sliceEnd == item.sliceEnd)
						{
							if (sliceToRemove == null)
							{
								sliceToRemove = new HashSet<int>();
							}
							sliceToRemove.Add(item.partNumber);
						}
						tmpFilePaths.Add(localDir + "." + localFileName + ".cosresumable." + item.partNumber);
					}
					return;
				}
				resumableInfo.slicesDownloaded = new List<DownloadSliceStruct>();
			}
			else
			{
				resumableInfo = new DownloadResumableInfo();
				resumableInfo.contentLength = result.size;
				resumableInfo.crc64ecma = result.crc64ecma;
				resumableInfo.eTag = result.eTag;
				resumableInfo.lastModified = result.lastModified;
				resumableInfo.slicesDownloaded = new List<DownloadSliceStruct>();
				resumableInfo.Persist(resumableTaskFile);
			}
		}

		private bool CompareCrc64(string localFile, string crc64ecma)
		{
			Crc64.InitECMA();
			_ = string.Empty;
			using FileStream fileStream = File.Open(localFile, FileMode.Open);
			byte[] array = new byte[2048];
			ulong num = 0uL;
			int num2;
			while ((num2 = fileStream.Read(array, 0, array.Length)) > 0)
			{
				ulong num3 = Crc64.Compute(array, 0, num2, 0uL);
				num = ((num != 0L) ? Crc64.Combine(num, num3, num2) : num3);
			}
			localFileCrc64 = num.ToString();
			return localFileCrc64 == crc64ecma;
		}

		private void MutisThreadsGetObject(long contentLength)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(localDir);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			ParallelOptions parallelOptions = new ParallelOptions
			{
				MaxDegreeOfParallelism = maxTasks
			};
			long completeLength = 0L;
			Parallel.ForEach(sliceList.Values, parallelOptions, (DownloadSliceStruct downloadedSlice) =>
			{
				string text = "." + localFileName + ".cosresumable." + downloadedSlice.partNumber;
				lock (tmpFilePaths)
				{
					tmpFilePaths.Add(localDir + text);
				}
				GetObjectRequest getObjectRequest = new GetObjectRequest(bucket, key, localDir, text);
				getObjectRequest.SetObjectKeySimplifyCheck(ObjectKeySimplifyCheck);
				getObjectRequest.SetRange(downloadedSlice.sliceStart, downloadedSlice.sliceEnd);
				getObjectResultToShow = cosXmlServer.GetObject(getObjectRequest);
				completeLength += downloadedSlice.sliceEnd - downloadedSlice.sliceStart;
				if (progressCallback != null && completeLength >= 0)
				{
					progressCallback(completeLength, contentLength);
				}
			});
		}

		private void DownloadFileBySyncGetObjectFunc(string crc64ecma, long contentLength)
		{
			try
			{
				MutisThreadsGetObject(contentLength);
				MergeAllSliceAndCheckFile(crc64ecma);
				DeleteTmpFile(hasException: false);
			}
			catch (Exception)
			{
				DeleteTmpFile(hasException: true);
				throw;
			}
			if (getObjectResultToShow == null)
			{
				getObjectResultToShow = new GetObjectResult();
			}
			DownloadTaskResult downloadTaskResult = new DownloadTaskResult();
			downloadTaskResult.SetResult(getObjectResultToShow);
			if (successCallback != null)
			{
				successCallback(downloadTaskResult);
			}
		}

		public void DeleteTmpFile(bool hasException)
		{
			foreach (string item in new List<string>(tmpFilePaths))
			{
				File.Delete(item);
			}
			if (hasException && File.Exists(localDir + localFileName))
			{
				File.Delete(localDir + localFileName);
			}
		}

		public void MergeAllSliceAndCheckFile(string crc64ecma)
		{
			FileMode mode = FileMode.OpenOrCreate;
			FileInfo fileInfo = new FileInfo(localDir + localFileName);
			if (fileInfo.Exists && localFileOffset == 0L && fileInfo.Length != rangeEnd - rangeStart + 1)
			{
				mode = FileMode.Truncate;
			}
			using FileStream fileStream = File.Open(localDir + localFileName, mode);
			fileStream.Seek(localFileOffset, SeekOrigin.Begin);
			List<string> list = new List<string>(tmpFilePaths);
			list.Sort((string x, string y) =>
			{
				int num = int.Parse(x.Split(new string[1] { "cosresumable." }, StringSplitOptions.None)[1]);
				int num2 = int.Parse(y.Split(new string[1] { "cosresumable." }, StringSplitOptions.None)[1]);
				return num - num2;
			});
			foreach (string item in list)
			{
				if (!File.Exists(item))
				{
					string message = "local tmp file not exist, could be concurrent writing same file" + item + " download again";
					throw new CosClientException(20000, message);
				}
			}
			foreach (string item2 in list)
			{
				using FileStream fileStream2 = File.OpenRead(item2);
				new FileInfo(item2);
				fileStream2.CopyTo(fileStream);
			}
			fileStream.Close();
			FileInfo fileInfo2 = new FileInfo(localDir + localFileName);
			if (fileInfo2.Length != rangeEnd - rangeStart + 1)
			{
				string message2 = "local File Length " + fileInfo2.Length + " does not equals to applied download length " + (rangeEnd - rangeStart + 1) + ", try again";
				throw new CosClientException(20000, message2);
			}
			if (enableCrc64Check && !CompareCrc64(localDir + localFileName, crc64ecma))
			{
				throw new CosClientException(10004, "local File Crc64 does not equals to crc64ecma on cos, try download again");
			}
		}

		private void ConcurrentGetObject(string crc64ecma)
		{
			lock (syncExit)
			{
				if (isExit)
				{
					return;
				}
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(localDir);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			AutoResetEvent resetEvent = new AutoResetEvent(initialState: false);
			if (sliceToRemove == null)
			{
				sliceToRemove = new HashSet<int>();
			}
			if (getObjectRequestsList == null)
			{
				getObjectRequestsList = new List<GetObjectRequest>();
			}
			int num = 0;
			GetObjectResult downloadResult = null;
			while (sliceList.Count != 0 && num < maxRetries)
			{
				num++;
				foreach (int partNumber in sliceList.Keys)
				{
					if (sliceToRemove.Contains(partNumber))
					{
						continue;
					}
					sliceList.TryGetValue(partNumber, out var slice);
					if (activeTasks >= maxTasks)
					{
						resetEvent.WaitOne();
					}
					lock (syncExit)
					{
						if (isExit)
						{
							return;
						}
					}
					string text = "." + localFileName + ".cosresumable." + slice.partNumber;
					FileInfo fileInfo = new FileInfo(localDir + text);
					if (fileInfo.Exists && fileInfo.Length != slice.sliceEnd - slice.sliceStart + 1 && localFileOffset != 0L)
					{
						File.Delete(localDir + text);
					}
					GetObjectRequest getObjectRequest = new GetObjectRequest(bucket, key, localDir, text);
					tmpFilePaths.Add(localDir + text);
					getObjectRequest.SetRange(slice.sliceStart, slice.sliceEnd);
					getObjectRequestsList.Add(getObjectRequest);
					getObjectRequest.SetObjectKeySimplifyCheck(ObjectKeySimplifyCheck);
					if (progressCallback != null && sliceList.Count == 1 && sliceToRemove.Count == 0)
					{
						getObjectRequest.SetCosProgressCallback((long completed, long total) =>
						{
							progressCallback(completed, total);
						});
					}
					Interlocked.Increment(ref activeTasks);
					cosXmlServer.GetObject(getObjectRequest, (CosResult result) =>
					{
						Interlocked.Decrement(ref activeTasks);
						lock (syncExit)
						{
							if (isExit)
							{
								return;
							}
						}
						sliceToRemove.Add(partNumber);
						if (progressCallback != null && sliceList.Count > 1)
						{
							long num4 = sliceToRemove.Count * sliceSize;
							long num5 = rangeEnd - rangeStart;
							if (num4 > num5)
							{
								num4 = num5;
							}
							progressCallback(num4, num5);
						}
						downloadResult = result as GetObjectResult;
						resetEvent.Set();
						if (resumable)
						{
							resumableInfo.slicesDownloaded.Add(slice);
							resumableInfo.Persist(resumableTaskFile);
						}
					}, (CosClientException clientEx, CosServerException serverEx) =>
					{
						Interlocked.Decrement(ref activeTasks);
						lock (syncExit)
						{
							if (isExit)
							{
								return;
							}
						}
						if (serverEx != null && serverEx.statusCode < 500)
						{
							throw serverEx;
						}
						if (clientEx != null)
						{
							gClientExp = clientEx;
						}
						resetEvent.Set();
					});
				}
				long num2 = 0L;
				int num3 = activeTasks;
				while (activeTasks != 0)
				{
					lock (syncExit)
					{
						if (isExit)
						{
							return;
						}
					}
					Thread.Sleep(100);
					if (num3 == activeTasks)
					{
						num2 += 100;
					}
					else
					{
						num2 = 0L;
						num3 = activeTasks;
					}
					if (!TestEnvTag && num2 <= singleTaskTimeoutMs)
					{
						continue;
					}
					foreach (GetObjectRequest getObjectRequests in getObjectRequestsList)
					{
						try
						{
							cosXmlServer.Cancel(getObjectRequests);
						}
						catch (Exception)
						{
						}
					}
					getObjectRequestsList.Clear();
					activeTasks = 0;
					break;
				}
				foreach (int item in sliceToRemove)
				{
					sliceList.Remove(item);
				}
			}
			if (sliceList.Count != 0)
			{
				if (gClientExp != null)
				{
					throw gClientExp;
				}
				throw new CosClientException(20000, "max retries " + num + " excceed, download fail");
			}
			FileMode mode = FileMode.OpenOrCreate;
			FileInfo fileInfo2 = new FileInfo(localDir + localFileName);
			if (fileInfo2.Exists && localFileOffset == 0L && fileInfo2.Length != rangeEnd - rangeStart + 1)
			{
				mode = FileMode.Truncate;
			}
			using FileStream fileStream = File.Open(localDir + localFileName, mode);
			fileStream.Seek(localFileOffset, SeekOrigin.Begin);
			List<string> list = new List<string>(tmpFilePaths);
			list.Sort((string x, string y) =>
			{
				int num4 = int.Parse(x.Split(new string[1] { "cosresumable." }, StringSplitOptions.None)[1]);
				int num5 = int.Parse(y.Split(new string[1] { "cosresumable." }, StringSplitOptions.None)[1]);
				return num4 - num5;
			});
			foreach (string item2 in list)
			{
				if (!File.Exists(item2))
				{
					DeleteTmpFile(hasException: true);
					throw new CosClientException(20000, "local tmp file not exist, could be concurrent writing same file" + item2 + " download again");
				}
				using FileStream fileStream2 = File.OpenRead(item2);
				new FileInfo(item2);
				fileStream2.CopyTo(fileStream);
			}
			list.Clear();
			tmpFilePaths.Clear();
			fileStream.Close();
			FileInfo fileInfo3 = new FileInfo(localDir + localFileName);
			if (fileInfo3.Length != rangeEnd - rangeStart + 1)
			{
				string message = "local File Length " + fileInfo3.Length + " does not equals to applied download length " + (rangeEnd - rangeStart + 1) + ", try again";
				throw new CosClientException(20000, message);
			}
			if (enableCrc64Check && !CompareCrc64(localDir + localFileName, crc64ecma))
			{
				string message2 = "local File Crc64 does not equals to crc64ecma on cos, try download again";
				throw new CosClientException(10004, message2);
			}
			if (UpdateTaskState(TaskState.Completed))
			{
				foreach (FileInfo item3 in new DirectoryInfo(localDir).EnumerateFiles("." + localFileName + ".cosresumable.*"))
				{
					item3.Delete();
				}
				if (resumableTaskFile != null)
				{
					FileInfo fileInfo4 = new FileInfo(resumableTaskFile);
					if (fileInfo4.Exists)
					{
						fileInfo4.Delete();
					}
				}
				DownloadTaskResultSet(downloadResult);
			}
			else
			{
				DownloadTaskResultSet(downloadResult);
			}
		}

		public void DownloadTaskResultSet(GetObjectResult downloadResult)
		{
			DownloadTaskResult downloadTaskResult = new DownloadTaskResult();
			downloadTaskResult.SetResult(downloadResult);
			if (successCallback != null)
			{
				successCallback(downloadTaskResult);
			}
		}

		private void RealCancle()
		{
			cosXmlServer.Cancel(headObjectRequest);
			foreach (GetObjectRequest getObjectRequests in getObjectRequestsList)
			{
				cosXmlServer.Cancel(getObjectRequests);
			}
			getObjectRequestsList.Clear();
		}

		private void Clear()
		{
			foreach (FileInfo item in new DirectoryInfo(localDir).EnumerateFiles("." + localFileName + ".cosresumable.*"))
			{
				item.Delete();
			}
			if (resumableTaskFile != null)
			{
				FileInfo fileInfo = new FileInfo(resumableTaskFile);
				if (fileInfo.Exists)
				{
					fileInfo.Delete();
				}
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
				Clear();
				if (throwExceptionIfCancelled)
				{
					throw new CosClientException(30000, "Download Task Cancelled by user");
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
				Download();
			}
		}
	}
}
