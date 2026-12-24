namespace VGame.BlendShapeOpt
{
	public static class BlendShapeRegistry
	{
		private class Entry
		{
			public string Key;

			public BlendShapeData Data;

			public int RefCount;

			public float LastUsedTime;

			public int ApproxBytes;

			public AsyncOperationHandle<TextAsset>? AddressablesHandle;
		}

		public static long MemoryBudgetBytes = 16777216L;

		private static readonly Dictionary<string, Entry> s_cache = new Dictionary<string, Entry>(64);

		private static readonly Dictionary<string, List<Action<BlendShapeData>>> s_pending = new Dictionary<string, List<Action<BlendShapeData>>>(8);

		public static Func<string, string> EditorAddressToPathResolver;

		public static long CurrentMemoryBytes
		{
			get
			{
				long num = 0L;
				foreach (Entry value in s_cache.Values)
				{
					num += value.ApproxBytes;
				}
				return num;
			}
		}

		public static int CachedCount => s_cache.Count;

		public static IEnumerable<(string key, int refCount, int bytes, float lastUsed)> Snapshot()
		{
			foreach (Entry value in s_cache.Values)
			{
				yield return (key: value.Key, refCount: value.RefCount, bytes: value.ApproxBytes, lastUsed: value.LastUsedTime);
			}
		}

		public static IEnumerator AcquireAsync(string key, Action<BlendShapeData> onComplete = null)
		{
			if (string.IsNullOrEmpty(key))
			{
				onComplete?.Invoke(null);
				yield break;
			}
			if (s_cache.TryGetValue(key, out var value) && value.Data != null)
			{
				value.RefCount++;
				value.LastUsedTime = Time.realtimeSinceStartup;
				onComplete?.Invoke(value.Data);
				yield break;
			}
			if (s_pending.TryGetValue(key, out var value2))
			{
				if (onComplete != null)
				{
					value2.Add(onComplete);
				}
				yield break;
			}
			List<Action<BlendShapeData>> list = new List<Action<BlendShapeData>>(2);
			if (onComplete != null)
			{
				list.Add(onComplete);
			}
			s_pending[key] = list;
			BlendShapeData data = null;
			AsyncOperationHandle<TextAsset>? handle = null;
			if (!LooksLikeFilePath(key))
			{
				bool flag = false;
				AsyncOperationHandle<TextAsset> h;
				try
				{
					h = Addressables.LoadAssetAsync<TextAsset>(key);
					flag = true;
				}
				catch (Exception)
				{
					h = default;
				}
				if (flag)
				{
					yield return h;
					if (h.Status == AsyncOperationStatus.Succeeded && h.Result != null)
					{
						try
						{
							using MemoryStream stream = new MemoryStream(h.Result.bytes);
							data = BlendShapeBinaryIO.Read(stream);
							handle = h;
						}
						catch (Exception ex2)
						{
							UnityEngine.Debug.LogError("[BlendShapeOpt] Failed to decode '" + key + "': " + ex2.Message);
							Addressables.Release(h);
						}
					}
					else if (h.IsValid())
					{
						Addressables.Release(h);
					}
				}
			}
			if (data == null)
			{
				data = TryLoadFromFile(key);
			}
			if (data == null)
			{
				UnityEngine.Debug.LogError("[BlendShapeOpt] Failed to load shape: " + key);
				FlushPending(key, null);
				yield break;
			}
			Entry value3 = new Entry
			{
				Key = key,
				Data = data,
				RefCount = list.Count,
				LastUsedTime = Time.realtimeSinceStartup,
				ApproxBytes = EstimateBytes(data),
				AddressablesHandle = handle
			};
			s_cache[key] = value3;
			FlushPending(key, data);
			MaybeEvict();
		}

		public static void Release(string key)
		{
			if (!string.IsNullOrEmpty(key) && s_cache.TryGetValue(key, out var value))
			{
				value.RefCount--;
				if (value.RefCount < 0)
				{
					UnityEngine.Debug.LogWarning("[BlendShapeOpt] Release count went negative for '" + key + "' - mismatched Acquire/Release");
					value.RefCount = 0;
				}
				value.LastUsedTime = Time.realtimeSinceStartup;
				MaybeEvict();
			}
		}

		public static void ForceEvictUnused()
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, Entry> item in s_cache)
			{
				if (item.Value.RefCount == 0)
				{
					list.Add(item.Key);
				}
			}
			foreach (string item2 in list)
			{
				RemoveEntry(item2);
			}
		}

		public static BlendShapeData TryPeek(string key)
		{
			if (!s_cache.TryGetValue(key, out var value))
			{
				return null;
			}
			return value.Data;
		}

		public static BlendShapeData AcquireSync(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return null;
			}
			if (s_cache.TryGetValue(key, out var value) && value.Data != null)
			{
				value.RefCount++;
				value.LastUsedTime = Time.realtimeSinceStartup;
				return value.Data;
			}
			BlendShapeData blendShapeData = null;
			string text = null;
			if (EditorAddressToPathResolver != null)
			{
				try
				{
					text = EditorAddressToPathResolver(key);
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError("[BlendShapeOpt] address resolver threw for '" + key + "': " + ex.Message);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				blendShapeData = TryLoadFromFile(text);
			}
			if (blendShapeData == null)
			{
				blendShapeData = TryLoadFromFile(key);
			}
			if (blendShapeData == null)
			{
				return null;
			}
			Entry value2 = new Entry
			{
				Key = key,
				Data = blendShapeData,
				RefCount = 1,
				LastUsedTime = Time.realtimeSinceStartup,
				ApproxBytes = EstimateBytes(blendShapeData),
				AddressablesHandle = null
			};
			s_cache[key] = value2;
			MaybeEvict();
			return blendShapeData;
		}

		private static void FlushPending(string key, BlendShapeData data)
		{
			if (!s_pending.TryGetValue(key, out var value))
			{
				return;
			}
			s_pending.Remove(key);
			foreach (Action<BlendShapeData> item in value)
			{
				try
				{
					item?.Invoke(data);
				}
				catch (Exception arg)
				{
					UnityEngine.Debug.LogError($"[BlendShapeOpt] Acquire callback threw: {arg}");
				}
			}
		}

		private static void MaybeEvict()
		{
			if (MemoryBudgetBytes <= 0 || CurrentMemoryBytes <= MemoryBudgetBytes)
			{
				return;
			}
			List<Entry> list = new List<Entry>();
			foreach (Entry value in s_cache.Values)
			{
				if (value.RefCount == 0)
				{
					list.Add(value);
				}
			}
			list.Sort((Entry a, Entry b) => a.LastUsedTime.CompareTo(b.LastUsedTime));
			foreach (Entry item in list)
			{
				RemoveEntry(item.Key);
				if (CurrentMemoryBytes <= MemoryBudgetBytes)
				{
					break;
				}
			}
		}

		private static void RemoveEntry(string key)
		{
			if (s_cache.TryGetValue(key, out var value))
			{
				s_cache.Remove(key);
				if (value.AddressablesHandle.HasValue && value.AddressablesHandle.Value.IsValid())
				{
					Addressables.Release(value.AddressablesHandle.Value);
				}
			}
		}

		private static int EstimateBytes(BlendShapeData d)
		{
			if (d == null)
			{
				return 0;
			}
			int num = (d.IsSparse ? d.SparseIndices.Length : d.VertexCount);
			int num2 = 12;
			int num3 = num * num2;
			if (d.DeltaNormals != null)
			{
				num3 += num * num2;
			}
			if (d.DeltaTangents != null)
			{
				num3 += num * num2;
			}
			if (d.IsSparse)
			{
				num3 += d.SparseIndices.Length * 4;
			}
			return num3;
		}

		private static bool LooksLikeFilePath(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return false;
			}
			if (s.Length >= 3 && s[1] == ':' && (s[2] == '/' || s[2] == '\\'))
			{
				return true;
			}
			if (s[0] == '/' || s.StartsWith("Assets/") || s.StartsWith("Assets\\"))
			{
				return true;
			}
			if (s.EndsWith(".bytes") || s.EndsWith(".bsdata"))
			{
				return true;
			}
			return false;
		}

		private static BlendShapeData TryLoadFromFile(string path)
		{
			try
			{
				if (!File.Exists(path))
				{
					return null;
				}
				using FileStream stream = File.OpenRead(path);
				return BlendShapeBinaryIO.Read(stream);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[BlendShapeOpt] File load failed for '" + path + "': " + ex.Message);
				return null;
			}
		}
	}
}
