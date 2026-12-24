namespace COSXML.Transfer
{
	public abstract class COSXMLTask
	{
		public OnProgressCallback progressCallback;

		public OnSuccessCallback<CosResult> successCallback;

		public OnFailedCallback failCallback;

		public OnInternalHandleBeforExcute onInternalHandle;

		public OnState onState;

		public bool throwExceptionIfCancelled;

		protected CosXml cosXmlServer;

		protected string bucket;

		protected string region;

		protected string key;

		protected Dictionary<string, string> customHeaders;

		protected TaskState taskState;

		protected object syncTaskState = new object();

		public void InitCosXmlServer(CosXml cosXml)
		{
			cosXmlServer = cosXml;
			if (region == null)
			{
				region = cosXml.GetConfig().Region;
			}
		}

		public COSXMLTask(string bucket, string region, string key)
		{
			this.bucket = bucket;
			this.region = region;
			this.key = key;
		}

		public COSXMLTask(string bucket, string key)
		{
			this.bucket = bucket;
			this.key = key;
		}

		public abstract void Pause();

		public abstract void Cancel();

		public abstract void Resume();

		public TaskState State()
		{
			return taskState;
		}

		protected void SetHeaders(Dictionary<string, string> headers)
		{
			customHeaders = headers;
		}

		protected bool UpdateTaskState(TaskState newTaskState)
		{
			bool flag = false;
			lock (syncTaskState)
			{
				switch (newTaskState)
				{
				case TaskState.Waiting:
					taskState = newTaskState;
					flag = true;
					break;
				case TaskState.Running:
					if (taskState == TaskState.Waiting)
					{
						taskState = newTaskState;
						flag = true;
					}
					break;
				case TaskState.Completed:
					if (taskState == TaskState.Running)
					{
						taskState = newTaskState;
						flag = true;
					}
					break;
				case TaskState.Failed:
					if (taskState == TaskState.Waiting || taskState == TaskState.Running)
					{
						taskState = newTaskState;
						flag = true;
					}
					break;
				case TaskState.Pause:
					if (taskState == TaskState.Waiting || taskState == TaskState.Running)
					{
						taskState = newTaskState;
						flag = true;
					}
					break;
				case TaskState.Cancel:
					if (taskState != TaskState.Completed || taskState != TaskState.Cancel)
					{
						taskState = newTaskState;
						flag = true;
					}
					break;
				case TaskState.Resume:
					if (taskState == TaskState.Pause || taskState == TaskState.Failed)
					{
						taskState = newTaskState;
						flag = true;
					}
					break;
				}
			}
			if (flag && onState != null)
			{
				onState(taskState);
			}
			return flag;
		}

		public Task<T> AsyncTask<T>() where T : CosResult
		{
			return NewTaskCompletion<T>().Task;
		}

		private TaskCompletionSource<T> NewTaskCompletion<T>() where T : CosResult
		{
			TaskCompletionSource<T> t = new TaskCompletionSource<T>();
			successCallback = (CosResult cosResult) =>
			{
				t.TrySetResult(cosResult as T);
			};
			failCallback = (CosClientException clientException, CosServerException serverException) =>
			{
				if (clientException != null)
				{
					t.TrySetException(clientException);
				}
				else
				{
					t.TrySetException(serverException);
				}
			};
			return t;
		}
	}
}
