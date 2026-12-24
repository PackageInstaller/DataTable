public static class AkBankManager
{
	public class BankHandle
	{
		public readonly string bankName;

		protected uint m_BankID;

		public bool UnloadImmediately;

		public string BankName => bankName;

		public int RefCount { get; private set; }

		public float RefZeroTime { get; private set; }

		public bool InUnloadQueue { get; internal set; }

		public BankHandle(string name)
		{
			bankName = name;
		}

		public virtual AKRESULT DoLoadBank()
		{
			AKRESULT result = AkSoundEngine.LoadBank(bankName, out m_BankID);
			Action<string> onLoadBank = OnLoadBank;
			if (onLoadBank != null)
			{
				onLoadBank(bankName);
				return result;
			}
			return result;
		}

		public void LoadBank()
		{
			if (RefCount == 0)
			{
				if (InUnloadQueue)
				{
					BanksToUnload.Remove(this);
					InUnloadQueue = false;
				}
				else
				{
					AKRESULT result = DoLoadBank();
					LogLoadResult(result);
				}
			}
			IncRef();
		}

		public virtual void UnloadBank(bool remove = true)
		{
			OnUnloadBank?.Invoke(bankName);
			AkSoundEngine.UnloadBank(m_BankID, IntPtr.Zero, null, null);
			if (remove)
			{
				lock (m_BankHandles)
				{
					m_BankHandles.Remove(bankName);
				}
			}
		}

		public void IncRef()
		{
			if (RefCount == 0 && InUnloadQueue)
			{
				BanksToUnload.Remove(this);
				InUnloadQueue = false;
				UnloadImmediately = false;
			}
			RefCount++;
		}

		public void DecRef()
		{
			if (RefCount > 0)
			{
				RefCount--;
			}
			if (RefCount == 0 && !InUnloadQueue)
			{
				BanksToUnload.Add(this);
				InUnloadQueue = true;
				RefZeroTime = Time.realtimeSinceStartup;
			}
		}

		public void ResetRef()
		{
			if (RefCount != 0)
			{
				RefCount = 0;
				RefZeroTime = Time.realtimeSinceStartup;
			}
		}

		protected void LogLoadResult(AKRESULT result)
		{
			if (result != AKRESULT.AK_Success && AkSoundEngine.IsInitialized())
			{
				UnityEngine.Debug.LogWarning("WwiseUnity: Bank " + bankName + " failed to load (" + result.ToString() + ")");
			}
		}
	}

	private class AsyncBankHandle : BankHandle
	{
		private readonly AkCallbackManager.BankCallback bankCallback;

		public AsyncBankHandle(string name, AkCallbackManager.BankCallback callback)
			: base(name)
		{
			bankCallback = callback;
		}

		private static void GlobalBankCallback(uint in_bankID, IntPtr in_pInMemoryBankPtr, AKRESULT in_eLoadResult, object in_Cookie)
		{
			AsyncBankHandle asyncBankHandle = (AsyncBankHandle)in_Cookie;
			AkCallbackManager.BankCallback bankCallback = asyncBankHandle.bankCallback;
			if (in_eLoadResult != AKRESULT.AK_Success)
			{
				asyncBankHandle.LogLoadResult(in_eLoadResult);
				if (in_eLoadResult != AKRESULT.AK_BankAlreadyLoaded)
				{
					lock (m_BankHandles)
					{
						m_BankHandles.Remove(asyncBankHandle.bankName);
					}
				}
			}
			bankCallback?.Invoke(in_bankID, in_pInMemoryBankPtr, in_eLoadResult, null);
		}

		public override AKRESULT DoLoadBank()
		{
			return AkSoundEngine.LoadBank(bankName, GlobalBankCallback, this, out m_BankID);
		}
	}

	private class DecodableBankHandle : BankHandle
	{
		private readonly bool decodeBank = true;

		private readonly string decodedBankPath;

		private readonly bool saveDecodedBank;

		public DecodableBankHandle(string name, bool save)
			: base(name)
		{
			saveDecodedBank = save;
			string path = bankName + ".bnk";
			string currentLanguage = AkSoundEngine.GetCurrentLanguage();
			AkBasePathGetter akBasePathGetter = AkBasePathGetter.Get();
			string decodedBankFullPath = akBasePathGetter.DecodedBankFullPath;
			decodedBankPath = Path.Combine(decodedBankFullPath, currentLanguage);
			string path2 = Path.Combine(decodedBankPath, path);
			bool flag = File.Exists(path2);
			if (!flag)
			{
				decodedBankPath = decodedBankFullPath;
				path2 = Path.Combine(decodedBankPath, path);
				flag = File.Exists(path2);
			}
			if (flag)
			{
				try
				{
					DateTime lastWriteTime = File.GetLastWriteTime(path2);
					DateTime lastWriteTime2 = File.GetLastWriteTime(Path.Combine(akBasePathGetter.SoundBankBasePath, path));
					decodeBank = lastWriteTime <= lastWriteTime2;
				}
				catch
				{
				}
			}
		}

		public override AKRESULT DoLoadBank()
		{
			if (decodeBank)
			{
				return AkSoundEngine.LoadAndDecodeBank(bankName, saveDecodedBank, out m_BankID);
			}
			if (string.IsNullOrEmpty(decodedBankPath))
			{
				return AkSoundEngine.LoadBank(bankName, out m_BankID);
			}
			AKRESULT aKRESULT = AkSoundEngine.SetBasePath(decodedBankPath);
			if (aKRESULT == AKRESULT.AK_Success)
			{
				aKRESULT = AkSoundEngine.LoadBank(bankName, out m_BankID);
				AkSoundEngine.SetBasePath(AkBasePathGetter.Get().SoundBankBasePath);
			}
			return aKRESULT;
		}

		public override void UnloadBank(bool remove = true)
		{
			if (decodeBank && !saveDecodedBank)
			{
				AkSoundEngine.PrepareBank(AkPreparationType.Preparation_Unload, m_BankID);
			}
			else
			{
				base.UnloadBank(remove);
			}
		}
	}

	private static readonly Dictionary<string, BankHandle> m_BankHandles = new Dictionary<string, BankHandle>();

	private static readonly List<BankHandle> BanksToUnload = new List<BankHandle>();

	private const float UNLOAD_DELAY_SECONDS = 60f;

	private const int UNLOAD_QUEUE_CAPACITY = 5;

	private const int UNLOAD_QUEUE_LIMIT = 10;

	private const float LRU_ELIGIBLE_SECONDS = 30f;

	public static Action<string> OnUnloadBank;

	public static Action<string> OnLoadBank;

	public static Func<string, string> BankLoadNameResolver;

	public static string NormalizeBankKey(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(name);
		if (BankLoadNameResolver == null)
		{
			return fileNameWithoutExtension;
		}
		string text = BankLoadNameResolver(fileNameWithoutExtension);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return fileNameWithoutExtension;
	}

	public static void DoUnloadBanks()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		for (int num = BanksToUnload.Count - 1; num >= 0; num--)
		{
			BankHandle bankHandle = BanksToUnload[num];
			if (!Application.isPlaying || bankHandle.UnloadImmediately || realtimeSinceStartup - bankHandle.RefZeroTime >= 60f)
			{
				bankHandle.UnloadBank();
				bankHandle.InUnloadQueue = false;
				BanksToUnload.RemoveAt(num);
			}
		}
		while (Application.isPlaying && BanksToUnload.Count > 5)
		{
			int num2 = -1;
			float num3 = 0f;
			bool flag = BanksToUnload.Count <= 10;
			for (int i = 0; i < BanksToUnload.Count; i++)
			{
				BankHandle bankHandle2 = BanksToUnload[i];
				if ((!flag || !(realtimeSinceStartup - bankHandle2.RefZeroTime < 30f)) && (num2 < 0 || bankHandle2.RefZeroTime < num3))
				{
					num3 = bankHandle2.RefZeroTime;
					num2 = i;
				}
			}
			if (num2 >= 0)
			{
				BankHandle bankHandle3 = BanksToUnload[num2];
				BanksToUnload.RemoveAt(num2);
				bankHandle3.InUnloadQueue = false;
				bankHandle3.UnloadBank();
				continue;
			}
			break;
		}
	}

	public static void Print()
	{
		UnityEngine.Debug.LogFormat("bank.Count: <Color=red>{0}</Color>", m_BankHandles.Count);
		foreach (KeyValuePair<string, BankHandle> bankHandle in m_BankHandles)
		{
			UnityEngine.Debug.LogFormat("bank: <Color=red>{0}</Color>  RefCount: <Color=red>{1}</Color>", bankHandle.Key.ToString(), bankHandle.Value.RefCount);
		}
	}

	internal static void Reset()
	{
		lock (m_BankHandles)
		{
			m_BankHandles.Clear();
		}
		for (int i = 0; i < BanksToUnload.Count; i++)
		{
			if (BanksToUnload[i] != null)
			{
				BanksToUnload[i].InUnloadQueue = false;
			}
		}
		BanksToUnload.Clear();
	}

	public static void ReloadAllBanks()
	{
		if (!AkSoundEngine.IsInitialized())
		{
			return;
		}
		lock (m_BankHandles)
		{
			foreach (BankHandle value in m_BankHandles.Values)
			{
				value?.UnloadBank(remove: false);
			}
			UnloadInitBank();
			LoadInitBank(doReset: false);
			foreach (BankHandle value2 in m_BankHandles.Values)
			{
				value2?.DoLoadBank();
			}
		}
	}

	public static void LoadInitBank(bool doReset = true)
	{
		if (doReset)
		{
			Reset();
		}
		AKRESULT aKRESULT = AkSoundEngine.LoadBank("Init.bnk", out var _);
		if (aKRESULT != AKRESULT.AK_Success)
		{
			UnityEngine.Debug.LogError("WwiseUnity: Failed load Init.bnk with result: " + aKRESULT);
		}
	}

	public static void UnloadInitBank()
	{
		AkSoundEngine.UnloadBank("Init.bnk", IntPtr.Zero);
	}

	public static void LoadBank(string name, bool decodeBank, bool saveDecodedBank)
	{
		BankHandle value = null;
		name = NormalizeBankKey(name);
		lock (m_BankHandles)
		{
			if (m_BankHandles.TryGetValue(name, out value))
			{
				value.IncRef();
				return;
			}
			value = (decodeBank ? new DecodableBankHandle(name, saveDecodedBank) : new BankHandle(name));
			m_BankHandles.Add(name, value);
		}
		value.LoadBank();
	}

	public static void LoadBankAsync(string name, AkCallbackManager.BankCallback callback = null)
	{
		BankHandle value = null;
		name = NormalizeBankKey(name);
		lock (m_BankHandles)
		{
			if (m_BankHandles.TryGetValue(name, out value))
			{
				value.IncRef();
				return;
			}
			value = new AsyncBankHandle(name, callback);
			m_BankHandles.Add(name, value);
		}
		value.LoadBank();
	}

	public static void UnloadBank(string name, bool force = false, bool immediately = false)
	{
		name = NormalizeBankKey(name);
		lock (m_BankHandles)
		{
			BankHandle value = null;
			if (m_BankHandles.TryGetValue(name, out value))
			{
				if (force)
				{
					value.ResetRef();
					value.UnloadImmediately = immediately;
				}
				value.DecRef();
			}
		}
	}

	public static void UnloadAllBanks(HashSet<string> whitelist = null)
	{
		HashSet<string> hashSet = null;
		if (whitelist != null && whitelist.Count > 0)
		{
			hashSet = new HashSet<string>();
			foreach (string item in whitelist)
			{
				if (!string.IsNullOrEmpty(item))
				{
					hashSet.Add(NormalizeBankKey(item));
				}
			}
		}
		lock (m_BankHandles)
		{
			foreach (KeyValuePair<string, BankHandle> bankHandle in m_BankHandles)
			{
				if (hashSet == null || !hashSet.Contains(bankHandle.Key))
				{
					bankHandle.Value.ResetRef();
					bankHandle.Value.UnloadImmediately = true;
					bankHandle.Value.DecRef();
				}
			}
		}
	}

	public static List<string> GetBankList()
	{
		List<string> list = new List<string>();
		lock (m_BankHandles)
		{
			foreach (KeyValuePair<string, BankHandle> bankHandle in m_BankHandles)
			{
				list.Add(bankHandle.Key);
			}
			return list;
		}
	}

	public static int GetBankRefCount(string bankName)
	{
		bankName = NormalizeBankKey(bankName);
		lock (m_BankHandles)
		{
			if (m_BankHandles.TryGetValue(bankName, out var value))
			{
				return value.RefCount;
			}
		}
		return 0;
	}

	public static List<BankHandle> SnapshotBankHandles()
	{
		lock (m_BankHandles)
		{
			List<BankHandle> list = new List<BankHandle>(m_BankHandles.Count);
			foreach (KeyValuePair<string, BankHandle> bankHandle in m_BankHandles)
			{
				if (bankHandle.Value != null)
				{
					list.Add(bankHandle.Value);
				}
			}
			return list;
		}
	}

	public static bool IsPendingUnload(BankHandle handle)
	{
		return handle?.InUnloadQueue ?? false;
	}
}
