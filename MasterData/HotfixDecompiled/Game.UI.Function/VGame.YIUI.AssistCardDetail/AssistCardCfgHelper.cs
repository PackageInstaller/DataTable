namespace VGame.YIUI.AssistCardDetail
{
	public static class AssistCardCfgHelper
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public int level;

			internal bool <GetAssistUpgradeConf>b__0(CAssistUpgrad x)
			{
				return ((CAssistUpgrad)(x)).Level == level;
			}
		}

		public static CAssistStarCfg GetStarCfgByAssistCardId(int currentStar, int cardId)
		{
			CAssistConf cAssistConf = AssistCardCfgHelper.GetAssistConf((cardId));
			return AssistCardCfgHelper.GetStarCfgByStar((currentStar), (CAssistConf)(cAssistConf));
		}

		public static CAssistStarCfg GetStarCfgByStar(int currentStar, CAssistConf cardConfig)
		{
			switch (0)
			{
			default:
			{
				CAssistStarCfg result = null;
				List<CAssistStarCfg>.Enumerator enumerator = ((CAssistConf)(cardConfig)).AssistStarList.GetEnumerator();
				try
				{
					CAssistStarCfg current = default;
					while (true)
					{
						IL_0051:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								result = current;
								goto end_IL_0035;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0035;
							}
							current = enumerator.Current;
							if (currentStar == ((CAssistStarCfg)(current)).Star)
							{
								num = 1;
								continue;
							}
							goto IL_0051;
							continue;
							end_IL_0035:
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
				return result;
			}
			}
		}

		public static int GetItemExpValue(int itemId)
		{
			int num = 2;
			TbAssistItemExp tbAssistItemExp2 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 0:
					obj3 = null;
					goto IL_0080;
				case 5:
					obj3 = ((TbAssistItemExp)(tbAssistItemExp2)).GetOrDefault((itemId));
					goto IL_0080;
				case 1:
				{
					object obj4 = obj2;
					if (obj4 == null)
					{
						obj = obj4;
						num = 4;
					}
					else
					{
						obj = obj4;
						num = 3;
					}
					break;
				}
				default:
				{
					TbAssistItemExp tbAssistItemExp = ((Tables)(CfgManager.tables)).TbAssistItemExp;
					if (tbAssistItemExp == null)
					{
						tbAssistItemExp2 = tbAssistItemExp;
						num = 0;
					}
					else
					{
						tbAssistItemExp2 = tbAssistItemExp;
						num = 5;
					}
					break;
				}
				case 4:
					return 0;
				case 3:
					{
						return ((CAssistItemExp)(obj)).Exp;
					}
					IL_0080:
					obj2 = obj3;
					num = 1;
					break;
				}
			}
		}

		public static CAssistUpgrad GetAssistUpgradeConf(int assistId, int level)
		{
			int num = 1;
			CAssistUpgrade cAssistUpgrade = default;
			List<CAssistUpgrad> list = default;
			<>c__DisplayClass3_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 4:
				{
					List<CAssistUpgrad> list2 = ((CAssistUpgrade)(cAssistUpgrade)).CardUpgrade;
					if (list2 == null)
					{
						list = list2;
						num = 2;
					}
					else
					{
						list = list2;
						num = 3;
					}
					continue;
				}
				case 2:
					return null;
				case 3:
					return list.Find(obj.<GetAssistUpgradeConf>b__0);
				}
				obj = new <>c__DisplayClass3_0();
				obj.level = level;
				CAssistUpgrade cAssistUpgrade2 = ((TbAssistUpgrade)(((Tables)(CfgManager.tables)).TbAssistUpgrade)).GetOrDefault((assistId));
				if (cAssistUpgrade2 == null)
				{
					cAssistUpgrade = cAssistUpgrade2;
					num = 0;
				}
				else
				{
					cAssistUpgrade = cAssistUpgrade2;
					num = 4;
				}
			}
		}

		public static CAssistConf GetAssistConf(int assistId)
		{
			return ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((assistId));
		}

		public static bool HasEffectAtLevel(int effectId, int level)
		{
			int num = 6;
			CAssistEffectConf cAssistEffectConf = default;
			List<cfg.CommonEffect.CultivationEffectBase> list2 = default;
			int? num2 = default;
			while (true)
			{
				int? num3;
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 1:
				{
					List<cfg.CommonEffect.CultivationEffectBase> list = ((CAssistEffectConf)(cAssistEffectConf)).AssistStarEffectList;
					if (list == null)
					{
						list2 = list;
						num = 4;
					}
					else
					{
						list2 = list;
						num = 5;
					}
					break;
				}
				case 0:
				{
					CAssistEffectConf cAssistEffectConf2 = ((TbAssistEffectConf)(((Tables)(CfgManager.tables)).TbAssistEffectConf)).Get((effectId), (level));
					if (cAssistEffectConf2 == null)
					{
						cAssistEffectConf = cAssistEffectConf2;
						num = 7;
					}
					else
					{
						cAssistEffectConf = cAssistEffectConf2;
						num = 1;
					}
					break;
				}
				case 4:
					num3 = null;
					goto IL_011f;
				case 5:
					num3 = list2.Count;
					goto IL_011f;
				case 2:
					return num2 > 0;
				default:
					num = ((effectId > 0) ? 0 : 3);
					break;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_011f:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		public static string GetMainEffectDescription(CAssistConf card, int level)
		{
			if (card != null)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return AssistCardCfgHelper.GetEffectDescription((((CAssistConf)(card)).AssistEffectId), (level));
					}
					if (!AssistCardCfgHelper.HasEffectAtLevel((((CAssistConf)(card)).AssistEffectId), (level)))
					{
						break;
					}
					num = 0;
				}
			}
			return string.Empty;
		}

		private unsafe static string GetEffectDescription(int effectId, int level)
		{
			switch (0)
			{
			default:
			{
				List<string> list = default;
				VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
				try
				{
					int num = 2;
					object result = default;
					while (true)
					{
						string text;
						switch (num)
						{
						case 0:
							text = list[0];
							goto IL_008e;
						default:
							CommonEffectHelper.GetDescriptions((effectId), (level), in *(List<string>*)((UIntPtr)(&list)));
							if (list.Count <= 0)
							{
								text = string.Empty;
								goto IL_008e;
							}
							num = 0;
							break;
						case 1:
							{
								return (string)result;
							}
							IL_008e:
							result = text;
							num = 1;
							break;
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

		public unsafe static string GetEffectDifference(int effectId, int fromLevel, int toLevel)
		{
			int num = 0;
			List<string> list = default;
			object result = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (fromLevel >= toLevel)
					{
						return string.Empty;
					}
					break;
				case 1:
				{
					VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
					try
					{
						num = 1;
						while (true)
						{
							string text;
							switch (num)
							{
							default:
								CommonEffectHelper.GetDifferenceStrings((effectId), (fromLevel), (toLevel), (List<string>)(list));
								if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 2;
									break;
								}
								text = string.Empty;
								goto IL_00b8;
							case 2:
								text = list[ExprUtility.Multiply((-1691519837), (0))];
								goto IL_00b8;
							case 0:
								{
									return (string)result;
								}
								IL_00b8:
								result = text;
								num = 0;
								break;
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
				num = 1;
			}
		}

		public static Item_CardEffectData CreateEffectItem(int cardId, int effectId, int unlockStar, bool isMain, int level)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!AssistCardCfgHelper.HasEffectAtLevel((effectId), (level)))
					{
						return null;
					}
					break;
				case 0:
					return new Item_CardEffectData
					{
						cardId = cardId,
						EffectID = effectId,
						StarLv = unlockStar,
						isMain = isMain,
						Level = level,
						Desc = AssistCardCfgHelper.GetEffectDescription((effectId), (level))
					};
				}
				num = 0;
			}
		}

		public unsafe static Item_CardEffectData BuildEffectPreview(CAssistConf card, int currentStar, int level, List<Item_CardEffectData> additional, int? targetLevel = null)
		{
			int num = 1;
			List<CommonEffectHelper.CardEffectEntry> list = default;
			int num2 = default;
			CommonEffectHelper.CardEffectEntry cardEffectEntry = default;
			Item_CardEffectData item_CardEffectData = default;
			int valueOrDefault = default;
			bool hasValue = default;
			Item_CardEffectData result = default;
			while (true)
			{
				switch (num)
				{
				default:
					additional.Clear();
					if (card == null)
					{
						return null;
					}
					break;
				case 0:
				{
					VGame.Core.Pool.PooledObject<List<CommonEffectHelper.CardEffectEntry>> pooledObject = VGame.Core.Pool.ListPool<CommonEffectHelper.CardEffectEntry>.Get(out list);
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 9:
								num = ((num2 < list.Count) ? 2 : 6);
								break;
							case 7:
								num = (cardEffectEntry.IsMain ? 1 : 0);
								break;
							case 3:
								item_CardEffectData.UpValue = AssistCardCfgHelper.GetEffectDifference((cardEffectEntry.EffectId), (level), (valueOrDefault));
								goto IL_008b;
							case 5:
								item_CardEffectData.IsLock = currentStar < cardEffectEntry.UnlockStar;
								if (hasValue)
								{
									num = 3;
									break;
								}
								goto IL_008b;
							case 2:
								cardEffectEntry = list[num2];
								item_CardEffectData = AssistCardCfgHelper.CreateEffectItem((((CAssistConf)(card)).CardId), (cardEffectEntry.EffectId), (cardEffectEntry.UnlockStar), ((cardEffectEntry.IsMain ? ((byte)1) : ((byte)0))) != 0, (level));
								if (item_CardEffectData != null)
								{
									num = 5;
									break;
								}
								goto IL_013c;
							case 0:
								additional.Add(item_CardEffectData);
								goto IL_013c;
							default:
								CommonEffectHelper.CollectCardEffects((CAssistConf)(card), (List<CommonEffectHelper.CardEffectEntry>)(list));
								result = null;
								hasValue = targetLevel.HasValue;
								valueOrDefault = targetLevel.GetValueOrDefault();
								num2 = 0;
								goto IL_0148;
							case 1:
								result = item_CardEffectData;
								goto IL_013c;
							case 8:
								num2 += 1;
								goto IL_0148;
							case 6:
								{
									return result;
								}
								IL_0148:
								num = 9;
								break;
								IL_013c:
								num = 8;
								break;
								IL_008b:
								num = 7;
								break;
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
				num = 0;
			}
		}

		public static HashSet<int> GetExpItemIdsFromConfig()
		{
			int num = 1;
			HashSet<int> hashSet = default;
			TbAssistItemExp tbAssistItemExp = default;
			object obj2 = default;
			CAssistItemExp current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					hashSet = new HashSet<int>();
					tbAssistItemExp = ((Tables)(CfgManager.tables)).TbAssistItemExp;
					if (tbAssistItemExp != null)
					{
						num = 2;
						continue;
					}
					obj = null;
					goto IL_0074;
				case 0:
					if (obj2 != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					obj = ((TbAssistItemExp)(tbAssistItemExp)).DataList;
					goto IL_0074;
				case 3:
					{
						List<CAssistItemExp>.Enumerator enumerator = ((TbAssistItemExp)(tbAssistItemExp)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00bf:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										((HashSet<int>)(hashSet)).Add((((CAssistItemExp)(current)).ItemId));
										break;
									case 2:
										if (((CAssistItemExp)(current)).ItemId > 0)
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0099;
									}
									goto IL_00bf;
									continue;
									end_IL_0099:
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
						break;
					}
					IL_0074:
					obj2 = obj;
					num = 0;
					continue;
				}
				break;
			}
			return hashSet;
		}
	}
}
