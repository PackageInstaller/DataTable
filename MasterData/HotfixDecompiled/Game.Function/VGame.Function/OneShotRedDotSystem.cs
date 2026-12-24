namespace VGame.Function
{
	[FriendOf(typeof(OneShotRedDotComponent))]
	public static class OneShotRedDotSystem
	{
		[EntitySystem]
		public class VGame_Model_OneShotRedDotComponent_AwakeSystem : AwakeSystem<OneShotRedDotComponent>
		{
			protected override void Awake(OneShotRedDotComponent self)
			{
				OneShotRedDotSystem.Awake((OneShotRedDotComponent)(self));
			}
		}

		private const string StorageKey = "OneShotRedDot";

		private static HashSet<int> s_oneShotKeys;

		private static readonly HashSet<int> s_clientOneShotKeys;

		[EntitySystem]
		private static void Awake(this OneShotRedDotComponent self)
		{
			self.Store = new OneShotRedDotStore();
		}

		public static bool IsOneShot(int key)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (CfgManager.tables == null)
					{
						num = 4;
						break;
					}
					if (s_oneShotKeys == null)
					{
						num = 5;
						break;
					}
					goto IL_00a6;
				default:
					num = (((HashSet<int>)(s_clientOneShotKeys)).Contains((key)) ? 3 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					s_oneShotKeys = OneShotRedDotSystem.BuildOneShotKeys();
					goto IL_00a6;
				case 4:
					return (byte)(0) != 0;
				case 1:
					{
						return ((HashSet<int>)(s_oneShotKeys)).Contains((key));
					}
					IL_00a6:
					num = 1;
					break;
				}
			}
		}

		private static HashSet<int> BuildOneShotKeys()
		{
			switch (0)
			{
			default:
			{
				HashSet<int> hashSet = new HashSet<int>();
				List<CSystemUnlockConf>.Enumerator enumerator = ((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).DataList.GetEnumerator();
				try
				{
					CSystemUnlockConf current = default;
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
									num = 0;
									continue;
								}
								return hashSet;
							case 2:
								((HashSet<int>)(hashSet)).Add(((int)((CSystemUnlockConf)(current)).RedDot));
								break;
							default:
								current = enumerator.Current;
								if (((CSystemUnlockConf)(current)).RedDot != ERedDot.None)
								{
									num = 2;
									continue;
								}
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static int ResolveDisplayCount(this OneShotRedDotComponent self, int key, int count)
		{
			int num = 1;
			EOneShotRedDotState eOneShotRedDotState = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					OneShotRedDotSystem.EnsureLoaded((OneShotRedDotComponent)(self));
					eOneShotRedDotState = OneShotRedDotSystem.GetState((OneShotRedDotComponent)(self), (key));
					num = ((eOneShotRedDotState == (EOneShotRedDotState)2) ? 4 : 2);
					continue;
				case 2:
					if (count > 0)
					{
						if (eOneShotRedDotState == EOneShotRedDotState.None)
						{
							num = 3;
							continue;
						}
						break;
					}
					return count;
				case 3:
					OneShotRedDotSystem.Mark((OneShotRedDotComponent)(self), (key), (EOneShotRedDotState)(1));
					break;
				default:
					if (!OneShotRedDotSystem.IsOneShot((key)))
					{
						return count;
					}
					num = 0;
					continue;
				}
				break;
			}
			return count;
		}

		public static bool MarkDismissed(this OneShotRedDotComponent self, int key)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					OneShotRedDotSystem.Mark((OneShotRedDotComponent)(self), (key), (EOneShotRedDotState)(2));
					goto IL_003d;
				default:
					num = (OneShotRedDotSystem.IsOneShot((key)) ? 3 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					OneShotRedDotSystem.EnsureLoaded((OneShotRedDotComponent)(self));
					if (OneShotRedDotSystem.GetState((OneShotRedDotComponent)(self), (key)) != (EOneShotRedDotState)2)
					{
						num = 4;
						break;
					}
					goto IL_003d;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_003d:
					num = 0;
					break;
				}
			}
		}

		public static List<int> GetShowingKeys(this OneShotRedDotComponent self)
		{
			switch (0)
			{
			default:
			{
				OneShotRedDotSystem.EnsureLoaded((OneShotRedDotComponent)(self));
				List<int> list = null;
				List<int> list2 = null;
				Dictionary<int, OneShotRedDotRecord>.ValueCollection.Enumerator enumerator = self.Store.Records.Values.GetEnumerator();
				try
				{
					List<int> list4 = default;
					OneShotRedDotRecord current = default;
					List<int> list3 = default;
					while (true)
					{
						IL_007b:
						int num = 5;
						while (true)
						{
							List<int> list5;
							List<int> list6;
							switch (num)
							{
							case 7:
								list5 = list;
								if (list5 == null)
								{
									list4 = list5;
									num = 4;
									continue;
								}
								goto IL_0184;
							default:
								current = enumerator.Current;
								if (current.State == ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num = 6;
									continue;
								}
								break;
							case 8:
								list3.Add(current.Key);
								break;
							case 3:
								list4.Add(current.Key);
								break;
							case 1:
								list6 = (list2 = new List<int>());
								goto IL_0168;
							case 4:
								list5 = (list = new List<int>());
								goto IL_0184;
							case 2:
								list6 = list2;
								if (list6 == null)
								{
									list3 = list6;
									num = 1;
									continue;
								}
								goto IL_0168;
							case 6:
								num = ((((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).GetOrDefault((ERedDot)(current.Key)) != null) ? 7 : 2);
								continue;
							case 5:
								{
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_004e;
								}
								IL_0184:
								list4 = list5;
								num = 3;
								continue;
								IL_0168:
								list3 = list6;
								num = 8;
								continue;
							}
							goto IL_007b;
							continue;
							end_IL_004e:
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
				if (list2 != null)
				{
					switch (0)
					{
					default:
					{
						List<int>.Enumerator enumerator2 = list2.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0207:
								int num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_01f6;
									}
									int current2 = enumerator2.Current;
									self.Store.Records.Remove(current2);
									goto IL_0207;
									continue;
									end_IL_01f6:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
							OneShotRedDotSystem.Save((OneShotRedDotComponent)(self));
							return list;
						}
					}
					}
				}
				return list;
			}
			}
		}

		private static EOneShotRedDotState GetState(this OneShotRedDotComponent self, int key)
		{
			OneShotRedDotRecord value = default;
						goto __obf_state_136_default;
			__obf_state_136_2:
				return (EOneShotRedDotState)(0);
			__obf_state_136_default:
				if (self.Store != null)
				{
					goto __obf_state_136_3;
				}
				goto IL_0026;
			__obf_state_136_3:
				if (self.Store.Records.TryGetValue(key, out value))
				{
					goto __obf_state_136_0;
				}
				goto IL_0026;
			__obf_state_136_0:
				{
					return (EOneShotRedDotState)value.State;
				}
			IL_0026:
				goto __obf_state_136_2;


		}

		private static void Mark(this OneShotRedDotComponent self, int key, EOneShotRedDotState state)
		{
			OneShotRedDotRecord value = default;
						goto __obf_state_137_default;
			__obf_state_137_default:
				if (!self.Store.Records.TryGetValue(key, out value))
				{
					goto __obf_state_137_1;
				}
				goto IL_001a;
			__obf_state_137_1:
				value = new OneShotRedDotRecord
				{
					Key = key,
					FirstSeenTs = TimeHelper.ClientNowSeconds()
				};
				self.Store.Records[key] = value;
				goto IL_001a;
			__obf_state_137_2:
				{
					value.State = (int)state;
					OneShotRedDotSystem.Save((OneShotRedDotComponent)(self));
					return;
				}
			IL_001a:
				goto __obf_state_137_2;


		}

		private static void EnsureLoaded(this OneShotRedDotComponent self)
		{
			int num = 1;
			ulong num2 = default;
			LocalStorageComponent localStorageComponent = default;
			OneShotRedDotStore store = default;
			OneShotRedDotComponent oneShotRedDotComponent3 = default;
			OneShotRedDotComponent oneShotRedDotComponent = default;
			while (true)
			{
				OneShotRedDotComponent oneShotRedDotComponent2;
				OneShotRedDotStore oneShotRedDotStore;
				switch (num)
				{
				case 0:
					if (self.LoadedUid == num2)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					oneShotRedDotComponent2 = self;
					oneShotRedDotStore = ((LocalStorageComponent)(localStorageComponent)).LoadSystemData<OneShotRedDotStore>((string)("OneShotRedDot"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (oneShotRedDotStore == null)
					{
						store = oneShotRedDotStore;
						oneShotRedDotComponent3 = oneShotRedDotComponent2;
						num = 4;
						break;
					}
					goto IL_0126;
				case 7:
					oneShotRedDotComponent.Store = new OneShotRedDotStore();
					return;
				case 5:
					oneShotRedDotComponent3.Store = store;
					self.LoadedUid = num2;
					if (!self.PendingSave)
					{
						return;
					}
					num = 3;
					break;
				default:
					localStorageComponent = ((Entity)(((Entity)(self)).ClientScene())).LocalStorageComp();
					num2 = ((LocalStorageComponent)(localStorageComponent)).GetAccountUid();
					num = ((num2 != 0L) ? 0 : 6);
					break;
				case 4:
					oneShotRedDotComponent2 = oneShotRedDotComponent3;
					oneShotRedDotStore = new OneShotRedDotStore();
					goto IL_0126;
				case 6:
					oneShotRedDotComponent = self;
					if (oneShotRedDotComponent.Store == null)
					{
						num = 7;
						break;
					}
					return;
				case 3:
					{
						self.PendingSave = (byte)(0) != 0;
						((LocalStorageComponent)(localStorageComponent)).SaveSystemData((string)("OneShotRedDot"), (OneShotRedDotStore)(self.Store));
						return;
					}
					IL_0126:
					store = oneShotRedDotStore;
					oneShotRedDotComponent3 = oneShotRedDotComponent2;
					num = 5;
					break;
				}
			}
		}

		private static void Save(this OneShotRedDotComponent self)
		{
			int num = 2;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					self.PendingSave = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				default:
					localStorageComponent = ((Entity)(((Entity)(self)).ClientScene())).LocalStorageComp();
					num = ((((LocalStorageComponent)(localStorageComponent)).GetAccountUid() != 0L) ? 1 : 0);
					break;
				case 1:
					((LocalStorageComponent)(localStorageComponent)).SaveSystemData((string)("OneShotRedDot"), (OneShotRedDotStore)(self.Store));
					return;
				}
			}
		}

		static OneShotRedDotSystem()
		{
			HashSet<int> hashSet = new HashSet<int>();
			((HashSet<int>)(hashSet)).Add((0x7D30D9B4 ^ 2100353423));
			((HashSet<int>)(hashSet)).Add((63));
			((HashSet<int>)(hashSet)).Add((65));
			s_clientOneShotKeys = hashSet;
		}
	}
}
