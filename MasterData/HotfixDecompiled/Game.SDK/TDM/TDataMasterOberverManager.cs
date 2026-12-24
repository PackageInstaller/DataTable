namespace TDM
{
	public class TDataMasterOberverManager
	{
		private class COSFileData
		{
			public int mSrcID = -1;

			public string mEventName;

			public string mFileName;

			public ITDataMasterObserver mCallback;

			public COSFileData(int srcID, string eventName, string fileName, ITDataMasterObserver callback)
			{
				if (srcID > 0 && !string.IsNullOrEmpty(eventName) && !string.IsNullOrEmpty(fileName))
				{
					mSrcID = srcID;
					mEventName = eventName;
					mFileName = fileName;
					mCallback = callback;
				}
			}

			public bool Equals(int srcID, string eventName, string fileName)
			{
				if (srcID <= 0 || string.IsNullOrEmpty(eventName) || string.IsNullOrEmpty(fileName))
				{
					return false;
				}
				if (mSrcID == srcID && string.Equals(mEventName, eventName))
				{
					return string.Equals(mFileName, fileName);
				}
				return false;
			}
		}

		private class TDMObserverData
		{
			public int tdm_result = -1;

			public int tdm_srcID = -1;

			public string tdm_eventName;

			public string tdm_fileName;
		}

		private HashSet<COSFileData> mObserverSet = new HashSet<COSFileData>();

		private static readonly object mLockObj = new object();

		private Thread mThread;

		private bool mIsRunning;

		private static volatile TDataMasterOberverManager mInstance = null;

		public static TDataMasterOberverManager GetInstance()
		{
			if (mInstance == null)
			{
				lock (mLockObj)
				{
					if (mInstance == null)
					{
						mInstance = new TDataMasterOberverManager();
					}
				}
			}
			return mInstance;
		}

		private TDataMasterOberverManager()
		{
		}

		public void Add(int srcID, string eventName, string fileName, ITDataMasterObserver callback)
		{
			if (mObserverSet.Count > 1000)
			{
				return;
			}
			COSFileData cOSFileData = new COSFileData(srcID, eventName, fileName, callback);
			if (cOSFileData == null)
			{
				return;
			}
			lock (mLockObj)
			{
				mObserverSet.Add(cOSFileData);
			}
			if (mIsRunning)
			{
				return;
			}
			lock (mLockObj)
			{
				if (!mIsRunning)
				{
					mIsRunning = true;
					mThread = new Thread(DoRun);
					mThread.Name = "TDM_File_Observer";
					mThread.Start();
				}
			}
		}

		private void DoRun()
		{
			int num = 0;
			int num2 = 60;
			while (mObserverSet.Count > 0 || num2 > 0)
			{
				string uploadFileResult = TDataMaster.GetUploadFileResult();
				if (!string.IsNullOrEmpty(uploadFileResult))
				{
					PostNotifyUploadResult(uploadFileResult);
					num++;
					num2 = 60;
					if (num % 1000 == 0)
					{
						Thread.Sleep(1000);
					}
				}
				else
				{
					num = 0;
					num2--;
					Thread.Sleep(1000);
				}
			}
			lock (mLockObj)
			{
				mIsRunning = false;
			}
		}

		public void PostNotifyUploadResult(string jsonData)
		{
			if (string.IsNullOrEmpty(jsonData))
			{
				return;
			}
			try
			{
				TDMObserverData tDMObserverData = JsonUtility.FromJson<TDMObserverData>(jsonData);
				if (tDMObserverData.tdm_srcID > 0 && !string.IsNullOrEmpty(tDMObserverData.tdm_eventName) && !string.IsNullOrEmpty(tDMObserverData.tdm_fileName))
				{
					COSFileData cOSFileData = PopCOSFileData(tDMObserverData.tdm_srcID, tDMObserverData.tdm_eventName, tDMObserverData.tdm_fileName);
					if (cOSFileData != null && cOSFileData.mCallback != null)
					{
						cOSFileData.mCallback.OnFileNotify(tDMObserverData.tdm_srcID, tDMObserverData.tdm_eventName, tDMObserverData.tdm_fileName, tDMObserverData.tdm_result);
					}
				}
			}
			catch (Exception ex)
			{
				if (!string.IsNullOrEmpty(ex.Message))
				{
					UnityEngine.Debug.LogError("json serila error, " + ex.Message);
				}
			}
		}

		public int NotifyUploadResult(int srcID, string eventName, string fileName, int result)
		{
			if (srcID <= 0 || string.IsNullOrEmpty(eventName) || string.IsNullOrEmpty(fileName))
			{
				return -1;
			}
			COSFileData cOSFileData = PopCOSFileData(srcID, eventName, fileName);
			if (cOSFileData != null)
			{
				if (cOSFileData.mCallback != null)
				{
					cOSFileData.mCallback.OnFileNotify(srcID, eventName, fileName, result);
				}
				return 0;
			}
			return -1;
		}

		private COSFileData PopCOSFileData(int srcID, string eventName, string fileName)
		{
			lock (mLockObj)
			{
				foreach (COSFileData item in mObserverSet)
				{
					if (item.Equals(srcID, eventName, fileName))
					{
						mObserverSet.Remove(item);
						return item;
					}
				}
			}
			return null;
		}
	}
}
