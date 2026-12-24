namespace VGame.Mono
{
	[DisallowMultipleComponent]
	public sealed class AssetScopeBinder : MonoBehaviour
	{
		public readonly struct LoaderLease
		{
			public readonly ALoader Loader;

			public readonly long LeaseId;

			public bool IsValid
			{
				get
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							return (ulong)LeaseId > (ulong)(0);
						case 2:
							return (byte)(0) != 0;
						}
						num = ((Loader != null) ? 1 : 2);
					}
				}
			}

			internal LoaderLease(ALoader loader)
			{
				int num = 3;
				ref LoaderLease reference3 = default;
				ref LoaderLease reference = default;
				long leaseId = default;
				while (true)
				{
					ref LoaderLease reference2;
					long num2;
					switch (num)
					{
					case 0:
						reference2 = ref reference3;
						num2 = loader.LeaseId;
						goto IL_005d;
					case 1:
						reference2 = ref reference3;
						num2 = 0;
						goto IL_005d;
					case 2:
						{
							reference.LeaseId = leaseId;
							return;
						}
						IL_005d:
						leaseId = num2;
						reference = ref reference2;
						num = 2;
						continue;
					}
					Loader = loader;
					if (loader == null)
					{
						reference3 = ref this;
						num = 1;
					}
					else
					{
						reference3 = ref this;
						num = 0;
					}
				}
			}
		}

		private static readonly HashSet<AssetScopeBinder> s_activeBinders = new HashSet<AssetScopeBinder>();

		private static long s_loaderSequence;

		private ALoader m_loader;

		private long m_loaderLeaseId;

		private Dictionary<string, int> m_holds;

		public static LoaderLease AcquireLoader(string scopeName)
		{
			int num = 0;
			string text2 = default;
			LoaderComponent loaderComponent = default;
			object obj = default;
			ALoader aLoader = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return default;
				case 3:
					Log.Error((string)(ZString.Format((string)("[AssetScopeBinder] Failed to acquire loader: {0}"), (string)(text2))));
					return default;
				default:
					loaderComponent = ET.Singleton<LoaderComponent>.Instance;
					num = ((loaderComponent != null) ? 5 : 1);
					break;
				case 5:
					obj = (string.IsNullOrEmpty(scopeName) ? "owned_scope" : scopeName);
					num = 4;
					break;
				case 4:
				{
					string text = (string)obj;
					text2 = ZString.Format((string)("{0}_{1}"), (string)(text), (s_loaderSequence += 1));
					aLoader = ((LoaderComponent)(loaderComponent)).Get((string)(text2), (((byte)(1))) != 0, (((byte)(1))) != 0);
					num = ((aLoader != null) ? 2 : 3);
					break;
				}
				case 2:
					aLoader.IsScopeOwned = (byte)(1) != 0;
					return new LoaderLease(aLoader);
				}
			}
		}

		public static bool Bind(UnityEngine.Component owner, LoaderLease lease)
		{
			return AssetScopeBinder.Bind((UnityEngine.Component)(owner), (ALoader)(lease.Loader), (lease.LeaseId));
		}

		public static bool Bind(UnityEngine.Component owner, ALoader loader, long leaseId)
		{
			int num = 13;
			AssetScopeBinder assetScopeBinder = default;
			LoaderComponent loaderComponent = default;
			object obj2 = default;
			object obj4 = default;
			object obj5 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 16:
					if ((UnityEngine.Object)(((UnityEngine.Component)(owner)).gameObject) == (UnityEngine.Object)(null) || loader == null || leaseId == 0L)
					{
						goto IL_02df;
					}
					num = 2;
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					assetScopeBinder = ((GameObject)(((UnityEngine.Component)(owner)).gameObject)).GetComponent<AssetScopeBinder>();
					if ((UnityEngine.Object)(assetScopeBinder) == (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_0092;
				case 0:
					if (assetScopeBinder.m_loaderLeaseId != 0L)
					{
						goto IL_020e;
					}
					goto IL_025b;
				case 4:
					assetScopeBinder.m_loader = null;
					assetScopeBinder.m_loaderLeaseId = 0;
					((HashSet<AssetScopeBinder>)(s_activeBinders)).Remove((AssetScopeBinder)(assetScopeBinder));
					goto IL_025b;
				case 2:
					loaderComponent = ET.Singleton<LoaderComponent>.Instance;
					if (loaderComponent != null)
					{
						num = 12;
						break;
					}
					goto IL_0174;
				case 11:
					obj = obj2;
					obj3 = loader.Name;
					goto IL_032c;
				case 3:
					if (((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(assetScopeBinder.m_loader), (assetScopeBinder.m_loaderLeaseId)))
					{
						num = 10;
						break;
					}
					goto IL_0309;
				case 10:
					Log.Error((string)(ZString.Format((string)("[AssetScopeBinder] Bind rejected, owner already has an active loader: {0}"), (string)(((UnityEngine.Object)(((UnityEngine.Component)(owner)).gameObject)).name))));
					return (byte)(0) != 0;
				case 15:
					if (assetScopeBinder.m_loader == loader)
					{
						num = 19;
						break;
					}
					goto IL_014e;
				case 5:
					return (byte)(1) != 0;
				case 19:
					if (assetScopeBinder.m_loaderLeaseId == leaseId)
					{
						num = 5;
						break;
					}
					goto IL_014e;
				case 6:
					if (assetScopeBinder.m_loader != null)
					{
						num = 3;
						break;
					}
					goto IL_0309;
				case 17:
					assetScopeBinder = ((GameObject)(((UnityEngine.Component)(owner)).gameObject)).AddComponent<AssetScopeBinder>();
					goto IL_0092;
				case 8:
					if (loader == null)
					{
						obj2 = "[AssetScopeBinder] Bind rejected for inactive loader: {0}";
						num = 9;
					}
					else
					{
						obj2 = "[AssetScopeBinder] Bind rejected for inactive loader: {0}";
						num = 11;
					}
					break;
				case 12:
					if (((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(loader), (leaseId)))
					{
						num = 7;
						break;
					}
					goto IL_0174;
				case 18:
					Log.Warning((string)(ZString.Format((string)(obj4), (string)(obj5))));
					return (byte)(0) != 0;
				default:
					if (!(UnityEngine.Object)(owner) == (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_02df;
				case 9:
					obj = obj2;
					obj3 = null;
					goto IL_032c;
				case 20:
					if (assetScopeBinder.m_loader == null)
					{
						num = 0;
						break;
					}
					goto IL_020e;
				case 1:
					{
						loader.IsScopeOwned = (byte)(1) != 0;
						assetScopeBinder.m_loader = loader;
						assetScopeBinder.m_loaderLeaseId = leaseId;
						((HashSet<AssetScopeBinder>)(s_activeBinders)).Add((AssetScopeBinder)(assetScopeBinder));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0174:
					num = 8;
					break;
					IL_020e:
					num = 15;
					break;
					IL_025b:
					num = 1;
					break;
					IL_02df:
					num = 14;
					break;
					IL_0092:
					num = 20;
					break;
					IL_014e:
					num = 6;
					break;
					IL_0309:
					num = 4;
					break;
					IL_032c:
					obj5 = obj3;
					obj4 = obj;
					num = 18;
					break;
				}
			}
		}

		public unsafe static void Release(LoaderLease lease)
		{
			int num = 1;
			LoaderComponent loaderComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((AssetScopeBinder.LoaderLease*)((nint)(&lease)))->IsValid)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((LoaderComponent)(loaderComponent)).Release((ALoader)(lease.Loader), (lease.LeaseId));
					return;
				}
				loaderComponent = ET.Singleton<LoaderComponent>.Instance;
				if (loaderComponent != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void Release(GameObject owner)
		{
			int num = 0;
			AssetScopeBinder assetScopeBinder = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					AssetScopeBinder assetScopeBinder2 = ((GameObject)(owner)).GetComponent<AssetScopeBinder>();
					if ((object)assetScopeBinder2 == null)
					{
						assetScopeBinder = assetScopeBinder2;
						num = 2;
					}
					else
					{
						assetScopeBinder = assetScopeBinder2;
						num = 1;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(owner) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 2:
					return;
				case 1:
					((AssetScopeBinder)(assetScopeBinder)).ReleaseLoader();
					return;
				}
			}
		}

		public unsafe static LoaderLease GetOrBindLoader(UnityEngine.Component owner, string scopeName)
		{
			LoaderLease loaderLease = default;
						goto __obf_state_134_default;
			__obf_state_134_2:
				if ((UnityEngine.Object)(((UnityEngine.Component)(owner)).gameObject) == (UnityEngine.Object)(null))
				{
					goto IL_00f1;
				}
				goto __obf_state_134_4;
			__obf_state_134_default:
				if (!(UnityEngine.Object)(owner) == (UnityEngine.Object)(null))
				{
					goto __obf_state_134_2;
				}
				goto IL_00f1;
			__obf_state_134_5:
				if (!AssetScopeBinder.Bind((UnityEngine.Component)(owner), (loaderLease)))
				{
					goto IL_006a;
				}
				return loaderLease;
			__obf_state_134_1:
				loaderLease = AssetScopeBinder.AcquireLoader((string)(scopeName));
				if (((AssetScopeBinder.LoaderLease*)((nint)(&loaderLease)))->IsValid)
				{
					goto __obf_state_134_5;
				}
				goto IL_006a;
			__obf_state_134_3:
				return default;
			__obf_state_134_4:
				if (!AssetScopeBinder.TryGetBoundLease((UnityEngine.Component)(owner), out *(AssetScopeBinder.LoaderLease*)((UIntPtr)(&loaderLease))))
				{
					goto __obf_state_134_1;
				}
				return loaderLease;
			__obf_state_134_6:
				{
					AssetScopeBinder.Release((loaderLease));
					return default;
				}
			IL_00f1:
				goto __obf_state_134_3;
			IL_006a:
				goto __obf_state_134_6;


		}

		public static void RetainForOwner(UnityEngine.Component owner, string path)
		{
			LoaderComponent loaderComponent = default;
			AssetScopeBinder assetScopeBinder = default;
			ALoader loader = default;
						goto __obf_state_135_default;
			__obf_state_135_6:
				if (!((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(assetScopeBinder.m_loader), (assetScopeBinder.m_loaderLeaseId)))
				{
					return;
				}
				goto __obf_state_135_5;
			__obf_state_135_0:
				if ((UnityEngine.Object)(owner) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_135_7;
			__obf_state_135_2:
				assetScopeBinder = ((UnityEngine.Component)(owner)).GetComponentInParent<AssetScopeBinder>((((byte)(1))) != 0);
				loaderComponent = ET.Singleton<LoaderComponent>.Instance;
				if ((UnityEngine.Object)(assetScopeBinder) == (UnityEngine.Object)(null) || loaderComponent == null)
				{
					return;
				}
				goto __obf_state_135_6;
			__obf_state_135_4:
				if (!AssetCache.HasCachedAsset((string)(path)))
				{
					return;
				}
				goto __obf_state_135_2;
			__obf_state_135_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_135_0;
			__obf_state_135_7:
				if (string.IsNullOrEmpty(path))
				{
					return;
				}
				goto __obf_state_135_4;
			__obf_state_135_5:
				loader = assetScopeBinder.m_loader;
				if (!((HashSet<string>)(((ALoader)(loader)).ResCache)).Contains((string)(path)))
				{
					goto __obf_state_135_1;
				}
				return;
			__obf_state_135_1:
				((ALoader)(loader)).AddLoadTask((string)(path));
				((ETTask)(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(null)))).Coroutine();
				return;


		}

		private static bool TryGetBoundLease(UnityEngine.Component owner, out LoaderLease lease)
		{
			int num = 6;
			LoaderComponent loaderComponent = default;
			AssetScopeBinder assetScopeBinder = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(assetScopeBinder.m_loader), (assetScopeBinder.m_loaderLeaseId))) ? 3 : 4);
					break;
				case 0:
					if (!(UnityEngine.Object)(((UnityEngine.Component)(owner)).gameObject) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_014b;
				case 5:
					assetScopeBinder = ((GameObject)(((UnityEngine.Component)(owner)).gameObject)).GetComponent<AssetScopeBinder>();
					loaderComponent = ET.Singleton<LoaderComponent>.Instance;
					num = ((!(UnityEngine.Object)(assetScopeBinder) == (UnityEngine.Object)(null) && loaderComponent != null) ? 2 : 7);
					break;
				case 3:
					assetScopeBinder.m_loader = null;
					assetScopeBinder.m_loaderLeaseId = 0;
					((HashSet<AssetScopeBinder>)(s_activeBinders)).Remove((AssetScopeBinder)(assetScopeBinder));
					return (byte)(0) != 0;
				default:
					lease = default;
					if (!(UnityEngine.Object)(owner) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_014b;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					{
						lease = new LoaderLease(assetScopeBinder.m_loader);
						return (byte)(1) != 0;
					}
					IL_014b:
					num = 1;
					break;
				}
			}
		}

		public static void ReleaseAllLoaders(GameObject keepRoot = null)
		{
			int num = 7;
			List<AssetScopeBinder> list = default;
			int num2 = default;
			AssetScopeBinder assetScopeBinder = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<AssetScopeBinder>(s_activeBinders);
					num2 = 0;
					break;
				case 5:
					assetScopeBinder = list[num2];
					num = ((!(UnityEngine.Object)(assetScopeBinder) == (UnityEngine.Object)(null)) ? 1 : 2);
					continue;
				case 3:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 5;
					continue;
				case 1:
					if ((UnityEngine.Object)(keepRoot) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_0080;
				case 4:
					((AssetScopeBinder)(assetScopeBinder)).ReleaseLoader();
					goto IL_0062;
				case 0:
					num2 += 1;
					break;
				case 2:
					((HashSet<AssetScopeBinder>)(s_activeBinders)).Remove((AssetScopeBinder)(assetScopeBinder));
					goto IL_0062;
				case 6:
					{
						if (((Transform)(((UnityEngine.Component)(assetScopeBinder)).transform)).IsChildOf((Transform)(((GameObject)(keepRoot)).transform)))
						{
							goto IL_0062;
						}
						goto IL_0080;
					}
					IL_0062:
					num = 0;
					continue;
					IL_0080:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		public static AssetScopeBinder Of(GameObject go)
		{
			int num = 0;
			AssetScopeBinder assetScopeBinder;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 2;
					continue;
				case 2:
					assetScopeBinder = ((GameObject)(go)).GetComponent<AssetScopeBinder>();
					if ((UnityEngine.Object)(assetScopeBinder) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					assetScopeBinder = ((GameObject)(go)).AddComponent<AssetScopeBinder>();
					break;
				}
				break;
			}
			return assetScopeBinder;
		}

		public bool Hold(string path)
		{
						goto __obf_state_136_default;
			__obf_state_136_3:
				AssetCache.Borrow((string)(path));
				if (m_holds == null)
				{
					goto __obf_state_136_1;
				}
				goto IL_002e;
			__obf_state_136_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_136_4;
				}
				goto IL_008c;
			__obf_state_136_2:
				return (byte)(0) != 0;
			__obf_state_136_4:
				if (!AssetCache.HasCachedAsset((string)(path)))
				{
					goto IL_008c;
				}
				goto __obf_state_136_3;
			__obf_state_136_1:
				m_holds = new Dictionary<string, int>();
				goto IL_002e;
			__obf_state_136_5:
				{
					m_holds.TryGetValue(path, out var value);
					m_holds[path] = value + ExprUtility.Xor((-2097817526), (-2097817525));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_002e:
				goto __obf_state_136_5;
			IL_008c:
				goto __obf_state_136_2;


		}

		public void Drop(string path)
		{
			int num = 6;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					AssetCache.Return((string)(path));
					value = ExprUtility.Subtract((value), (1));
					num = ((value > 0) ? 0 : 1);
					break;
				case 1:
					m_holds.Remove(path);
					return;
				default:
					if (m_holds != null)
					{
						num = 5;
						break;
					}
					return;
				case 5:
					if (string.IsNullOrEmpty(path))
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (!m_holds.TryGetValue(path, out value))
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (value <= 0)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					m_holds[path] = value;
					return;
				}
			}
		}

		public ALoader ReleaseLoader()
		{
			int num = 1;
			LoaderComponent loaderComponent = default;
			ALoader loader = default;
			long loaderLeaseId = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((LoaderComponent)(loaderComponent)).Release((ALoader)(loader), (loaderLeaseId));
					break;
				default:
					loader = m_loader;
					loaderLeaseId = m_loaderLeaseId;
					m_loader = null;
					m_loaderLeaseId = 0;
					((HashSet<AssetScopeBinder>)(s_activeBinders)).Remove((AssetScopeBinder)(this));
					loaderComponent = ET.Singleton<LoaderComponent>.Instance;
					if (loader != null && loaderComponent != null)
					{
						goto IL_007a;
					}
					break;
				}
				break;
				IL_007a:
				num = 0;
			}
			return loader;
		}

		private void OnDestroy()
		{
			((AssetScopeBinder)(this)).ReleaseLoader();
			((AssetScopeBinder)(this)).ReleaseHolds();
		}

		private void ReleaseHolds()
		{
			int num = 1;
			string key = default;
			int value = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_holds == null)
					{
						return;
					}
					break;
				case 0:
				{
					Dictionary<string, int>.Enumerator enumerator = m_holds.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b9:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									goto IL_0063;
								default:
								{
									KeyValuePair<string, int> current = enumerator.Current;
									key = current.Key;
									value = current.Value;
									num2 = 0;
									break;
								}
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_004a;
									}
									num = 0;
									continue;
								case 3:
									AssetCache.Return((string)(key));
									num2 += 1;
									break;
								}
								num = 2;
								continue;
								IL_0063:
								if (num2 >= value)
								{
									goto IL_00b9;
								}
								num = 3;
								continue;
								end_IL_004a:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					}
					m_holds.Clear();
					return;
				}
				}
				num = 0;
			}
		}
	}
}
