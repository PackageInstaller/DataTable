namespace VGame.Battle.Function
{
	public static class BattleCharacterLoadsSystem
	{
		public const string LoaderNamePrefix = "BattleChar_";

		public static void Reset(bool split, long ownerSceneId)
		{
			BattleCharacterLoadsSystem.ReleaseAll();
			BattleCharacterLoads.Generation += 1;
			BattleCharacterLoads.OwnerSceneId = ownerSceneId;
			BattleCharacterLoads.Split = split;
			BattleCharacterLoads.DeferCombatRes = (byte)(0) != 0;
			BattleCharacterLoads.BackgroundCombatRes = (byte)(0) != 0;
			((HashSet<int>)(BattleCharacterLoads.CombatDataWaiting)).Clear();
			BattleCharacterLoads.LogicCopies.Clear();
			((BattleResContext)(BattleCharacterLoads.Context)).Clear();
		}

		public static void ReleaseAll()
		{
			int num = 2;
			List<BattleCharacterLoad> loads = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					loads = BattleCharacterLoads.Loads;
					num2 = 0;
					goto IL_004a;
				case 3:
					num = ((num2 >= loads.Count) ? 0 : 1);
					break;
				case 1:
					BattleCharacterLoadsSystem.ReleaseLoader((BattleCharacterLoad)(loads[num2]));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004a;
				case 0:
					{
						loads.Clear();
						BattleCharacterLoads.Entries.Clear();
						return;
					}
					IL_004a:
					num = 3;
					break;
				}
			}
		}

		public static EBattleResStage BackupCollectStage(bool inPreBattle)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (EBattleResStage)ExprUtility.Xor((-2097817526), (-2097817525));
				case 1:
					return (EBattleResStage)(0);
				}
				num = ((ExprUtility.Or((BattleCharacterLoads.DeferCombatRes ? 1 : 0), (inPreBattle ? 1 : 0)) != 0) ? 2 : 1);
			}
		}

		public static BattleCharacterLoad Find(int configId)
		{
			BattleCharacterLoads.Entries.TryGetValue(configId, out var value);
			return value;
		}

		public static void AddLogicCopies(int characterId, int copies)
		{
			BattleCharacterLoads.LogicCopies.TryGetValue(characterId, out var value);
			BattleCharacterLoads.LogicCopies[characterId] = ExprUtility.Add((value), (copies));
		}

		public static BattleCharacterLoad Ensure(int characterId, bool fromStart)
		{
			int num = 4;
			Dictionary<int, BattleCharacterLoad> entries = default;
			LoaderComponent loaderComponent = default;
			ALoader aLoader = default;
			object obj = default;
			BattleCharacterLoad battleCharacterLoad = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 8:
					obj2 = null;
					goto IL_014e;
				case 7:
					if (battleCharacterLoad.CharacterId == characterId)
					{
						return battleCharacterLoad;
					}
					goto IL_0086;
				case 1:
					entries = BattleCharacterLoads.Entries;
					if (entries.TryGetValue(characterId, out battleCharacterLoad))
					{
						num = 7;
						break;
					}
					goto IL_0086;
				case 6:
				{
					LoaderComponent loaderComponent2 = Singleton<LoaderComponent>.Instance;
					if (loaderComponent2 == null)
					{
						loaderComponent = loaderComponent2;
						num = 8;
					}
					else
					{
						loaderComponent = loaderComponent2;
						num = 5;
					}
					break;
				}
				case 5:
					obj2 = ((LoaderComponent)(loaderComponent)).Get((string)(ZString.Concat((string)("BattleChar_"), (characterId))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_014e;
				case 0:
					Log.Error((string)(ZString.Concat((string)("[CharRes] 拿不到角色 loader "), (characterId))));
					return null;
				case 2:
					aLoader = (ALoader)obj;
					num = ((aLoader != null) ? 3 : 0);
					break;
				default:
					if (characterId > 0)
					{
						num = 1;
						break;
					}
					return null;
				case 3:
					{
						battleCharacterLoad = new BattleCharacterLoad();
						battleCharacterLoad.CharacterId = characterId;
						battleCharacterLoad.FromStart = fromStart;
						battleCharacterLoad.Loader = aLoader;
						battleCharacterLoad.LeaseId = aLoader.LeaseId;
						entries[characterId] = battleCharacterLoad;
						BattleCharacterLoads.Loads.Add(battleCharacterLoad);
						return battleCharacterLoad;
					}
					IL_0086:
					num = 6;
					break;
					IL_014e:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		public static void Link(int configId, BattleCharacterLoad load)
		{
			while (true)
			{
				switch (num)
				{
				default:
					if (configId <= 0 || load == null)
					{
						return;
					}
					break;
				case 1:
					BattleCharacterLoads.Entries.TryAdd(configId, load);
					return;
				}
				num = 1;
			}
		}

		public unsafe static void Release(BattleCharacterLoad load)
		{
			if (load == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				BattleCharacterLoadsSystem.ReleaseLoader((BattleCharacterLoad)(load));
				BattleCharacterLoads.Loads.Remove(load);
				Dictionary<int, BattleCharacterLoad> entries = BattleCharacterLoads.Entries;
				List<int> list = default;
				PooledObject<List<int>> pooledObject = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						Dictionary<int, BattleCharacterLoad>.Enumerator enumerator = entries.GetEnumerator();
						int num;
						try
						{
							KeyValuePair<int, BattleCharacterLoad> current = default;
							while (true)
							{
								IL_00bc:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current.Value == load)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_007c;
									case 1:
										list.Add(current.Key);
										break;
									}
									goto IL_00bc;
									continue;
									end_IL_007c:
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
						num = 2;
						int num2 = default;
												goto __obf_state_5_0;
						__obf_state_5_1:
							entries.Remove(list[num2]);
							num2 += 1;
							goto IL_0129;
						__obf_state_5_default:
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0129;
						__obf_state_5_0:
							{
								if (num2 < list.Count)
								{
									goto __obf_state_5_1;
								}
								return;
							}
						IL_0129:
							goto __obf_state_5_0;


					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static bool IsLoaderActive(BattleCharacterLoad load)
		{
			int num;
			if (load != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((LoaderComponent)(Singleton<LoaderComponent>.Instance)).IsLeaseActive((ALoader)(load.Loader), (load.LeaseId));
				case 2:
					return (byte)(0) != 0;
				}
				if (Singleton<LoaderComponent>.Instance == null)
				{
					break;
				}
				num = 1;
			}
			goto IL_0021;
		}

		private static void ReleaseLoader(BattleCharacterLoad load)
		{
			int num = 1;
			LoaderComponent loaderComponent = default;
			ALoader loader = default;
			long leaseId = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(loader), (leaseId)))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((LoaderComponent)(loaderComponent)).Release((ALoader)(loader), (leaseId));
					return;
				}
				loaderComponent = Singleton<LoaderComponent>.Instance;
				loader = load.Loader;
				leaseId = load.LeaseId;
				load.Loader = null;
				load.LeaseId = ExprUtility.Multiply((-1691519837), (0));
				load.Ready = (byte)(0) != 0;
				if (loaderComponent != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}
	}
}
