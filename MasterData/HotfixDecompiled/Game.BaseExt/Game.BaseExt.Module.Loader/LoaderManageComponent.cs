namespace Game.BaseExt.Module.Loader
{
	public class LoaderManageComponent : Singleton<LoaderManageComponent>, ISingletonAwake, ISingletonUpdate
	{
		[CompilerGenerated]
		private Action m_OnCacheTick;

		public int WEIGHT_LIMIT = 150;

		public float CleanupInterval = -2146324607;

		public float CacheTickInterval = -2146324607;

		public float LowWaterRatio = 1852678144;

		private const int MaxEvictHistory = 100;

		private float m_lastCleanupTime;

		private float m_lastCacheTickTime;

		private List<ALoader> m_toRelease = new List<ALoader>();

		public List<EvictRecord> EvictHistory = new List<EvictRecord>();

		private static readonly Stopwatch s_stopwatch = Stopwatch.StartNew();

		public event Action OnCacheTick
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnCacheTick;
						break;
					case 0:
					{
						Action action = action2;
						Action value2 = (Action)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnCacheTick, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnCacheTick;
						break;
					case 1:
					{
						Action action = action2;
						Action value2 = (Action)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnCacheTick, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
		}

		public void Awake()
		{
			Singleton<LoaderComponent>.Instance.OnBeforeGet = ManageLoaders;
		}

		public void Update()
		{
			int num = 1;
			float num2 = default;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					m_lastCacheTickTime = num2;
					AssetCache.TickCachedPool();
					Action action2 = this.m_OnCacheTick;
					if (action2 == null)
					{
						action = action2;
						num = 3;
					}
					else
					{
						action = action2;
						num = 0;
					}
					break;
				}
				case 3:
					return;
				default:
					num2 = Time.realtimeSinceStartup;
					if (!(ExprUtility.Subtract((num2), (m_lastCacheTickTime)) < CacheTickInterval))
					{
						num = 2;
						break;
					}
					return;
				case 0:
					action();
					return;
				}
			}
		}

		public void ManageLoaders()
		{
			int num = 1;
			int num5 = default;
			float num2 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num5 = ((LoaderManageComponent)(this)).GetTotalWeight();
					if (num5 <= WEIGHT_LIMIT)
					{
						return;
					}
					num = 2;
					break;
				default:
					num2 = LoaderManageComponent.NowSeconds();
					if (num2 - m_lastCleanupTime < CleanupInterval)
					{
						return;
					}
					num = 0;
					break;
				case 2:
				{
					m_lastCleanupTime = num2;
					int num3 = (int)((float)WEIGHT_LIMIT * LowWaterRatio);
					int num4 = num5;
					m_toRelease.Clear();
					using (IEnumerator<ALoader> enumerator = ((LRUCache<string, ALoader>)(Singleton<LoaderComponent>.Instance.DynamicLoaders)).EnumerateFromTail().GetEnumerator())
					{
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								ALoader current = enumerator.Current;
								try
								{
									num = 5;
									while (true)
									{
										switch (num)
										{
										case 2:
											Log.Info((string)("[LRU] 回收空Loader(资源已减少到0): " + current.Name));
											m_toRelease.Add(current);
											break;
										case 7:
											num4 -= ExprUtility.Xor((-2097817526), (-2097817525));
											Log.Info((string)("[LRU] 回收Loader(): " + current.Name));
											EvictHistory.Add(new EvictRecord
											{
												time = num2,
												loaderName = current.Name,
												resourceCount = (1)
											});
											if (EvictHistory.Count > 100)
											{
												num = 1;
												continue;
											}
											goto IL_011a;
										case 6:
											if (num4 > num3)
											{
												num = 4;
												continue;
											}
											goto IL_025a;
										case 4:
											if (!((ALoader)(current)).EvictOneAsset())
											{
												goto IL_025a;
											}
											num = 7;
											continue;
										case 3:
											if (((HashSet<string>)(((ALoader)(current)).ResCache)).Count == 0)
											{
												num = 0;
												continue;
											}
											break;
										default:
											if (num4 > num3)
											{
												goto IL_011a;
											}
											goto IL_025a;
										case 0:
											if (!((ALoader)(current)).IsLoading)
											{
												num = 2;
												continue;
											}
											break;
										case 1:
											{
												EvictHistory.RemoveAt(0);
												goto IL_011a;
											}
											IL_025a:
											num = 3;
											continue;
											IL_011a:
											num = 6;
											continue;
										}
										break;
									}
								}
								catch (Exception ex)
								{
									switch (0)
									{
									}
									Exception arg = ex;
									Log.Error((string)($"[LoaderManage] Evict failed, discard loader: {current.Name}, error={arg}"));
									m_toRelease.Add(current);
								}
								continue;
							}
							}
							break;
						}
					}
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 3:
							Log.Info((string)("[LRU] 回收Loader(release): " + m_toRelease[num6].Name));
							((LoaderComponent)(Singleton<LoaderComponent>.Instance)).Release((ALoader)(m_toRelease[num6]));
							num6 += 1;
							goto IL_03c6;
						default:
							num6 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_03c6;
						case 2:
							num = ((num6 >= m_toRelease.Count) ? 0 : 3);
							break;
						case 0:
							{
								m_toRelease.Clear();
								return;
							}
							IL_03c6:
							num = 2;
							break;
						}
					}
				}
				}
			}
		}

		public void UnloadAll()
		{
			int num = 1;
			LoaderComponent loaderComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((LoaderComponent)(loaderComponent)).ReleaseAll();
					return;
				}
				LoaderComponent loaderComponent2 = Singleton<LoaderComponent>.Instance;
				if (loaderComponent2 == null)
				{
					loaderComponent = loaderComponent2;
					num = 2;
				}
				else
				{
					loaderComponent = loaderComponent2;
					num = 0;
				}
			}
		}

		public int GetTotalWeight()
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				using IEnumerator<ALoader> enumerator = ((LRUCache<string, ALoader>)(Singleton<LoaderComponent>.Instance.DynamicLoaders)).EnumerateFromTail().GetEnumerator();
				while (true)
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num2 = 0;
								continue;
							}
							return num;
						}
						break;
					}
					ALoader current = enumerator.Current;
					num += ((HashSet<string>)(((ALoader)(current)).ResCache)).Count;
				}
			}
			}
		}

		private static float NowSeconds()
		{
			return (float)((Stopwatch)(s_stopwatch)).Elapsed.TotalSeconds;
		}
	}
}
