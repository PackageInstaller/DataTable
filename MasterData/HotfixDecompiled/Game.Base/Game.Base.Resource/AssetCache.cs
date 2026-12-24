namespace Game.Base.Resource
{
	public class AssetCache
	{
		private static Dictionary<string, ObjectInfo> s_objectDict = new Dictionary<string, ObjectInfo>();

		private static readonly LRUCache<string, ObjectInfo> s_cachedPool = new LRUCache<string, ObjectInfo>();

		private static bool s_enableCachedPool = (byte)(1) != 0;

		private static int s_cachedCapacity = ExprUtility.Multiply((-1222258517), (-646131112));

		private static readonly int[] s_mobileCachedCapacityByGrade;

		private static long s_cachedTtlMs;

		public static int ObjectCount
		{
			get
			{
				switch (0)
				{
				default:
				{
					Dictionary<string, ObjectInfo> obj = s_objectDict;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							return s_objectDict.Count;
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(obj);
						}
					}
				}
				}
			}
		}

		public static int CachedCount
		{
			get
			{
				switch (0)
				{
				default:
				{
					Dictionary<string, ObjectInfo> obj = s_objectDict;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							return ((LRUCache<string, ObjectInfo>)(s_cachedPool)).Count;
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(obj);
						}
					}
				}
				}
			}
		}

		public static int CachedCapacity
		{
			get
			{
				switch (0)
				{
				default:
				{
					Dictionary<string, ObjectInfo> obj = s_objectDict;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							return s_cachedCapacity;
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(obj);
						}
					}
				}
				}
			}
		}

		public static long CachedTtlMs
		{
			get
			{
				switch (0)
				{
				default:
				{
					Dictionary<string, ObjectInfo> obj = s_objectDict;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							return s_cachedTtlMs;
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(obj);
						}
					}
				}
				}
			}
		}

		public static ObjectInfo GetCacheObject(string path)
		{
			return s_objectDict.GetValueOrDefault(path);
		}

		public static ObjectInfo Borrow(string path)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, ObjectInfo> obj = s_objectDict;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 3;
					ObjectInfo value = default;
					while (true)
					{
						switch (num)
						{
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							num = ((!s_objectDict.TryGetValue(path, out value)) ? 1 : 4);
							break;
						case 1:
							value = new ObjectInfo();
							goto IL_0090;
						case 0:
							((LRUCache<string, ObjectInfo>)(s_cachedPool)).Remove((string)(path));
							goto IL_0090;
						case 4:
							if (value.refCnt <= 0)
							{
								num = 0;
								break;
							}
							goto IL_0090;
						case 2:
							{
								ObjectInfo objectInfo = value;
								objectInfo.refCnt = ExprUtility.Add((objectInfo.refCnt), (1));
								s_objectDict[path] = value;
								return value;
							}
							IL_0090:
							num = 2;
							break;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public static void Return(string path)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, ObjectInfo> obj = s_objectDict;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 4;
					ObjectInfo value = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							value.refCnt -= 1;
							if (value.refCnt > 0)
							{
								return;
							}
							num = 0;
							break;
						case 0:
							value.refCnt = ExprUtility.Multiply((-1691519837), (0));
							num = ((!s_enableCachedPool) ? 1 : 3);
							break;
						case 3:
							value.cachedTime = DateTime.UtcNow;
							((LRUCache<string, ObjectInfo>)(s_cachedPool)).Add((string)(path), (ObjectInfo)(value));
							Log.Info((string)("[LRU] 释放资源 [AssetCache] addCacheObject: " + path));
							AssetCache.EvictCachedIfNeeded();
							return;
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							if (!s_objectDict.TryGetValue(path, out value))
							{
								return;
							}
							num = 2;
							break;
						case 1:
							AssetCache.ReleaseObjectInfo((string)(path), (ObjectInfo)(value));
							return;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public static void ReleaseIfUnreferenced(string path)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, ObjectInfo> obj = s_objectDict;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 1;
					ObjectInfo value = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (value.refCnt <= ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 2;
								continue;
							}
							return;
						case 2:
							((LRUCache<string, ObjectInfo>)(s_cachedPool)).Remove((string)(path));
							AssetCache.ReleaseObjectInfo((string)(path), (ObjectInfo)(value));
							return;
						}
						System.Threading.Monitor.Enter(obj, ref lockTaken);
						if (s_objectDict.TryGetValue(path, out value))
						{
							num = 0;
							continue;
						}
						return;
					}
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public static T GetCachedAssetAutoLoad<T>(string path) where T : class
		{
			Dictionary<string, ObjectInfo> obj = s_objectDict;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				System.Threading.Monitor.Enter(obj, ref lockTaken);
				ObjectInfo value;
				return s_objectDict.TryGetValue(path, out value) ? (value.obj as T) : null;
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public static bool HasCachedAsset(string path)
		{
			return s_objectDict.ContainsKey(path);
		}

		public static T GetCachedAsset<T>(string path) where T : class
		{
			Dictionary<string, ObjectInfo> obj = s_objectDict;
			bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			try
			{
				System.Threading.Monitor.Enter(obj, ref lockTaken);
				ObjectInfo value;
				return s_objectDict.TryGetValue(path, out value) ? (value.obj as T) : null;
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public static void SetCachedAsset<T>(string path, T newData) where T : class
		{
			Dictionary<string, ObjectInfo> obj = s_objectDict;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				System.Threading.Monitor.Enter(obj, ref lockTaken);
				if (s_objectDict.TryGetValue(path, out var value))
				{
					AssetCache.StoreContent((ObjectInfo)(value), (string)(path), (newData));
				}
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public static void StoreContent(ObjectInfo info, string path, object obj)
		{
			if (info != null)
			{
				switch (0)
				{
				}
				info.obj = obj;
			}
		}

		public static void GetUncached(IList resLst, List<string> uncached)
		{
			if (resLst == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = resLst.GetEnumerator();
				try
				{
					string text = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							case 0:
								if (!uncached.Contains(text))
								{
									num = 3;
									continue;
								}
								break;
							default:
								text = enumerator.Current as string;
								if (AssetCache.GetCacheObject((string)(text)) == null)
								{
									num = 0;
									continue;
								}
								break;
							case 3:
								uncached.Add(text);
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
		}

		private unsafe static void EvictCachedIfNeeded()
		{
			string text = default;
			ObjectInfo objectInfo = default;
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						break;
					case 0:
						if (((LRUCache<string, ObjectInfo>)(s_cachedPool)).Count > s_cachedCapacity)
						{
							num = 2;
							continue;
						}
						return;
					default:
						if (((LRUCache<string, ObjectInfo>)(s_cachedPool)).PopLast(out *(string*)((UIntPtr)(&text)), out *(ObjectInfo*)((UIntPtr)(&objectInfo))))
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
				}
				AssetCache.ReleaseObjectInfo((string)(text), (ObjectInfo)(objectInfo));
			}
		}

		public unsafe static void TickCachedPool()
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, ObjectInfo> obj = s_objectDict;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					string text2 = default;
					ObjectInfo objectInfo2 = default;
					string text = default;
					ObjectInfo objectInfo = default;
					DateTime utcNow = default;
										goto __obf_state_273_default;
					__obf_state_273_3:
						((LRUCache<string, ObjectInfo>)(s_cachedPool)).PopLast(out *(string*)((UIntPtr)(&text2)), out *(ObjectInfo*)((UIntPtr)(&objectInfo2)));
						AssetCache.ReleaseObjectInfo((string)(text), (ObjectInfo)(objectInfo));
						goto IL_00aa;
					__obf_state_273_default:
						System.Threading.Monitor.Enter(obj, ref lockTaken);
						if (s_cachedTtlMs <= ExprUtility.Multiply((-1691519837), (0)))
						{
							return;
						}
						utcNow = DateTime.UtcNow;
						goto IL_00aa;
					__obf_state_273_0:
						if (((LRUCache<string, ObjectInfo>)(s_cachedPool)).PeekLast(out *(string*)((UIntPtr)(&text)), out *(ObjectInfo*)((UIntPtr)(&objectInfo))))
						{
							goto __obf_state_273_1;
						}
						return;
					__obf_state_273_1:
						{
							if ((utcNow - objectInfo.cachedTime).Ticks / 10000 >= s_cachedTtlMs)
							{
								goto __obf_state_273_3;
							}
							return;
						}
					IL_00aa:
						goto __obf_state_273_0;


				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}
			}
		}

		private static void ReleaseObjectInfo(string path, ObjectInfo info)
		{
			int num = ((info != null) ? 3 : 4);
			Action<object> action = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 7:
					num = 2;
					break;
				case 6:
					action(info.obj);
					goto case 7;
				default:
					num3 = ((info.obj != null) ? 1 : 0);
					goto IL_00bd;
				case 0:
				{
					Action<object> onReleaseAsset = AssetDelegates.OnReleaseAsset;
					if (onReleaseAsset == null)
					{
						action = onReleaseAsset;
						num = 7;
					}
					else
					{
						action = onReleaseAsset;
						num = 6;
					}
					break;
				}
				case 2:
					info.obj = null;
					Log.Info((string)("[LRU] 释放资源: asset=" + path));
					goto IL_008c;
				case 4:
					num3 = 0;
					goto IL_00bd;
				case 1:
					if (num2 != 0)
					{
						num = 0;
						break;
					}
					goto IL_008c;
				case 5:
					{
						s_objectDict.Remove(path);
						return;
					}
					IL_00bd:
					num2 = num3;
					num = 1;
					break;
					IL_008c:
					num = 5;
					break;
				}
			}
		}

		public unsafe static void ClearCachedPool()
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, ObjectInfo> obj = s_objectDict;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 0;
					string text = default;
					ObjectInfo objectInfo = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (((LRUCache<string, ObjectInfo>)(s_cachedPool)).PopLast(out *(string*)((UIntPtr)(&text)), out *(ObjectInfo*)((UIntPtr)(&objectInfo))))
							{
								num = 2;
								continue;
							}
							return;
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							break;
						case 2:
							AssetCache.ReleaseObjectInfo((string)(text), (ObjectInfo)(objectInfo));
							break;
						}
						num = 1;
					}
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public static void SetCachedPoolEnabled(bool enabled)
		{
			switch (0)
			{
			}
			Dictionary<string, ObjectInfo> obj = s_objectDict;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				System.Threading.Monitor.Enter(obj, ref lockTaken);
				s_enableCachedPool = enabled;
				if (!enabled)
				{
					AssetCache.ClearCachedPool();
				}
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public static void SetCachedCapacity(int capacity)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, ObjectInfo> obj = s_objectDict;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					int num = 0;
					int num2 = default;
					while (true)
					{
						int num3;
						switch (num)
						{
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							if (capacity < 0)
							{
								num = 1;
								break;
							}
							num3 = capacity;
							goto IL_0090;
						case 1:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0090;
						case 2:
							{
								s_cachedCapacity = num2;
								AssetCache.EvictCachedIfNeeded();
								return;
							}
							IL_0090:
							num2 = num3;
							num = 2;
							break;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public static void ApplyCachedCapacityByGrade(int grade)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (Application.platform != (RuntimePlatform)8)
					{
						num = 3;
						break;
					}
					goto IL_0032;
				case 5:
					grade = 1;
					goto IL_004d;
				case 3:
					if (Application.platform != (RuntimePlatform)(11))
					{
						return;
					}
					goto IL_0032;
				case 2:
					grade = ExprUtility.Subtract((s_mobileCachedCapacityByGrade.Length), (1));
					goto IL_004d;
				case 0:
					num = ((grade < (1)) ? 5 : 6);
					break;
				case 6:
					if (grade >= s_mobileCachedCapacityByGrade.Length)
					{
						num = 2;
						break;
					}
					goto IL_004d;
				case 4:
					{
						AssetCache.SetCachedCapacity((s_mobileCachedCapacityByGrade[grade]));
						return;
					}
					IL_004d:
					num = 4;
					break;
					IL_0032:
					num = 0;
					break;
				}
			}
		}

		public static void SetCachedTtl(long milliseconds)
		{
			switch (0)
			{
			}
			Dictionary<string, ObjectInfo> obj = s_objectDict;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				System.Threading.Monitor.Enter(obj, ref lockTaken);
				s_cachedTtlMs = milliseconds;
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public static List<CachedAssetInfo> SnapshotCached()
		{
			switch (0)
			{
			default:
			{
				List<CachedAssetInfo> list = new List<CachedAssetInfo>();
				Dictionary<string, ObjectInfo> obj = s_objectDict;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					switch (0)
					{
					default:
					{
						System.Threading.Monitor.Enter(obj, ref lockTaken);
						DateTime utcNow = DateTime.UtcNow;
						using IEnumerator<KeyValuePair<string, ObjectInfo>> enumerator = ((LRUCache<string, ObjectInfo>)(s_cachedPool)).EnumerateKVFromTail().GetEnumerator();
						KeyValuePair<string, ObjectInfo> current = default;
						long remainingMs = default;
						while (true)
						{
							int num = 3;
							while (true)
							{
								switch (num)
								{
								case 0:
								{
									long num2 = (utcNow - current.Value.cachedTime).Ticks / 10000;
									remainingMs = s_cachedTtlMs - num2;
									goto IL_012e;
								}
								case 2:
									break;
								default:
									current = enumerator.Current;
									remainingMs = -1;
									if (s_cachedTtlMs > 0)
									{
										num = 0;
										continue;
									}
									goto IL_012e;
								case 3:
									{
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return list;
									}
									IL_012e:
									num = 2;
									continue;
								}
								break;
							}
							list.Add(new CachedAssetInfo
							{
								path = current.Key,
								remainingMs = remainingMs
							});
						}
					}
					}
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}
			}
		}

		static AssetCache()
		{
			int[] arr = new int[6];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(arr, __ldtoken(<PrivateImplementationDetails>.63A9D497AEBF1EB648EAD90349C3597A7A11B315FC275E3CF80B82F5911A7541), 24, 245, 1099366420);
			s_mobileCachedCapacityByGrade = arr;
			s_cachedTtlMs = 30000;
		}
	}
}
