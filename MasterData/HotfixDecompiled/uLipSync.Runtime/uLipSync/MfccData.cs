namespace uLipSync
{
	[Serializable]
	public class MfccData
	{
		public string name;

		public List<MfccCalibrationData> mfccCalibrationDataList = new List<MfccCalibrationData>();

		public NativeArray<float> mfccNativeArray;

		public MfccData(string name)
		{
			this.name = name;
		}

		~MfccData()
		{
			Deallocate();
		}

		public void Allocate()
		{
			if (!IsAllocated())
			{
				mfccNativeArray = new NativeArray<float>(12, Allocator.Persistent);
			}
		}

		public void Deallocate()
		{
			if (IsAllocated())
			{
				mfccNativeArray.Dispose();
			}
		}

		private bool IsAllocated()
		{
			return mfccNativeArray.IsCreated;
		}

		public void AddCalibrationData(float[] mfcc)
		{
			if (mfcc.Length != 12)
			{
				UnityEngine.Debug.LogError("The length of MFCC array should be 12.");
				return;
			}
			mfccCalibrationDataList.Add(new MfccCalibrationData
			{
				array = mfcc
			});
		}

		public void RemoveOldCalibrationData(int dataCount)
		{
			while (mfccCalibrationDataList.Count > dataCount)
			{
				mfccCalibrationDataList.RemoveAt(0);
			}
		}

		public void UpdateNativeArray()
		{
			if (mfccCalibrationDataList.Count == 0)
			{
				return;
			}
			for (int i = 0; i < 12; i++)
			{
				mfccNativeArray[i] = 0f;
				foreach (MfccCalibrationData mfccCalibrationData in mfccCalibrationDataList)
				{
					mfccNativeArray[i] += mfccCalibrationData[i];
				}
				mfccNativeArray[i] /= mfccCalibrationDataList.Count;
			}
		}

		public float GetAverage(int i)
		{
			return mfccNativeArray[i];
		}
	}
}
