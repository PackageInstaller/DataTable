namespace uLipSync
{
	[CreateAssetMenu(menuName = "uLipSync/Profile")]
	public class Profile : ScriptableObject
	{
		[HideInInspector]
		public string jsonPath = "";

		[Tooltip("The number of MFCC")]
		public int mfccNum = 12;

		[Tooltip("The number of MFCC data to calculate the average MFCC values")]
		public int mfccDataCount = 16;

		[Tooltip("The number of Mel Filter Bank channels")]
		public int melFilterBankChannels = 30;

		[Tooltip("Target sampling rate to apply downsampling")]
		public int targetSampleRate = 16000;

		[Tooltip("Number of audio samples after downsampling is applied")]
		public int sampleCount = 1024;

		[Tooltip("Whether to perform standardization of each coefficient of MFCC")]
		public bool useStandardization;

		[Tooltip("The comparison method for MFCC")]
		public CompareMethod compareMethod = CompareMethod.L2Norm;

		public List<MfccData> mfccs = new List<MfccData>();

		private float[] _means = new float[12];

		private float[] _stdDevs = new float[12];

		public float[] means => _means;

		public float[] standardDeviation => _stdDevs;

		private void OnEnable()
		{
			UpdateMeansAndStandardization();
			foreach (MfccData mfcc in mfccs)
			{
				mfcc.Allocate();
				mfcc.RemoveOldCalibrationData(mfccDataCount);
				mfcc.UpdateNativeArray();
			}
		}

		private void OnDisable()
		{
			foreach (MfccData mfcc in mfccs)
			{
				mfcc.Deallocate();
			}
		}

		public string GetPhoneme(int index)
		{
			if (index < 0 || index >= mfccs.Count)
			{
				return "";
			}
			return mfccs[index].name;
		}

		public void AddMfcc(string name)
		{
			MfccData mfccData = new MfccData(name);
			mfccData.Allocate();
			for (int i = 0; i < mfccDataCount; i++)
			{
				mfccData.AddCalibrationData(new float[12]);
			}
			mfccs.Add(mfccData);
		}

		public void RemoveMfcc(int index)
		{
			if (index >= 0 && index < mfccs.Count)
			{
				mfccs[index].Deallocate();
				mfccs.RemoveAt(index);
				UpdateMeansAndStandardization();
			}
		}

		public void UpdateMfcc(int index, NativeArray<float> mfcc, bool calib)
		{
			if (index >= 0 && index < mfccs.Count)
			{
				float[] array = new float[mfcc.Length];
				mfcc.CopyTo(array);
				MfccData mfccData = mfccs[index];
				mfccData.AddCalibrationData(array);
				mfccData.RemoveOldCalibrationData(mfccDataCount);
				if (calib)
				{
					mfccData.UpdateNativeArray();
					UpdateMeansAndStandardization();
				}
			}
		}

		public NativeArray<float> GetAverages(int index)
		{
			return mfccs[index].mfccNativeArray;
		}

		public bool Export(string path)
		{
			string contents = JsonUtility.ToJson(this);
			try
			{
				File.WriteAllText(path, contents);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError(ex.Message);
				return false;
			}
			return true;
		}

		public bool Import(string path)
		{
			string text = "";
			try
			{
				text = File.ReadAllText(path);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError(ex.Message);
				return false;
			}
			JsonUtility.FromJsonOverwrite(text, this);
			OnEnable();
			return true;
		}

		public string[] GetPhonemeNames()
		{
			return mfccs.Select((MfccData x) => x.name).Distinct().ToArray();
		}

		public void UpdateMeansAndStandardization()
		{
			UpdateMeans();
			UpdateStandardizations();
		}

		private void UpdateMeans()
		{
			for (int i = 0; i < _means.Length; i++)
			{
				_means[i] = 0f;
			}
			if (!useStandardization)
			{
				return;
			}
			int num = 0;
			foreach (MfccData mfcc in mfccs)
			{
				foreach (MfccCalibrationData mfccCalibrationData in mfcc.mfccCalibrationDataList)
				{
					for (int j = 0; j < mfccCalibrationData.length; j++)
					{
						_means[j] += mfccCalibrationData[j];
					}
					num++;
				}
			}
			for (int k = 0; k < _means.Length; k++)
			{
				_means[k] /= num;
			}
		}

		private void UpdateStandardizations()
		{
			if (!useStandardization)
			{
				for (int i = 0; i < _stdDevs.Length; i++)
				{
					_stdDevs[i] = 1f;
				}
				return;
			}
			for (int j = 0; j < _stdDevs.Length; j++)
			{
				_stdDevs[j] = 0f;
			}
			int num = 0;
			foreach (MfccData mfcc in mfccs)
			{
				foreach (MfccCalibrationData mfccCalibrationData in mfcc.mfccCalibrationDataList)
				{
					for (int k = 0; k < mfccCalibrationData.length; k++)
					{
						_stdDevs[k] += math.pow(mfccCalibrationData[k] - _means[k], 2f);
					}
					num++;
				}
			}
			for (int l = 0; l < _stdDevs.Length; l++)
			{
				_stdDevs[l] = math.sqrt(_stdDevs[l] / (float)num);
			}
		}

		public void CalcMinMax(out float min, out float max)
		{
			max = float.MinValue;
			min = float.MaxValue;
			foreach (MfccData mfcc in mfccs)
			{
				for (int i = 0; i < mfcc.mfccCalibrationDataList.Count; i++)
				{
					float[] array = mfcc.mfccCalibrationDataList[i].array;
					foreach (float b in array)
					{
						max = Mathf.Max(max, b);
						min = Mathf.Min(min, b);
					}
				}
			}
		}

		public void Save()
		{
		}

		public static Profile Create()
		{
			return ScriptableObject.CreateInstance<Profile>();
		}
	}
}
