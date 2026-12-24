namespace VGame.YIUI.AssistCard
{
	public static class AssistCardHelper
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public int star;

			internal bool <GetCardCost>b__0(CAssistStarCfg cfg)
			{
				return ((CAssistStarCfg)(cfg)).Star == star;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public ZoneAssistCardCardInfo card;

			internal bool <CalcEquippedExpend>b__0(CAssistStarCfg x)
			{
				return ((CAssistStarCfg)(x)).Star == ((ZoneAssistCardCardInfo)(card)).Star;
			}
		}

		public static int GetEmptyState(CAssistConf cfg)
		{
			int num = ((cfg != null) ? 2 : 1);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ((CAssistConf)(cfg)).CardArtworkState;
					if (num2 >= (1))
					{
						num = 0;
						break;
					}
					goto IL_006a;
				case 0:
					if (num2 <= 4)
					{
						return num2;
					}
					goto IL_006a;
				default:
					return 0;
				case 3:
					{
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_006a:
					num = 3;
					break;
				}
			}
		}

		public static int GetCardCost(List<CAssistStarCfg> starList, int star)
		{
			int num = 0;
			<>c__DisplayClass1_0 obj = default;
			CAssistStarCfg cAssistStarCfg = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 5:
					if (starList.Count == 0)
					{
						goto IL_006f;
					}
					num = 4;
					break;
				default:
					obj = new <>c__DisplayClass1_0();
					obj.star = star;
					if (starList != null)
					{
						num = 5;
						break;
					}
					goto IL_006f;
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					cAssistStarCfg = starList.Find(obj.<GetCardCost>b__0);
					num = ((cAssistStarCfg != null) ? 3 : 2);
					break;
				case 3:
					{
						return ((CAssistStarCfg)(cAssistStarCfg)).EquipCostEnergy;
					}
					IL_006f:
					num = 1;
					break;
				}
			}
		}

		public static int CalcSkillEnergyUsed(ZoneAssistCardInfo info)
		{
			int num = ((info == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					num = ((((ZoneAssistCardInfo)(info)).EneryLeft > 0) ? 3 : 0);
					break;
				case 3:
					return Math.Max(0, ((ZoneAssistCardInfo)(info)).EneryTotal - ((ZoneAssistCardInfo)(info)).EneryLeft);
				case 0:
					return AssistCardHelper.CalcEquippedExpend((ZoneAssistCardInfo)(info));
				}
			}
		}

		public static string FormatSkillCapacityText(int used, int baseTotal, int privilege)
		{
			int num = ExprUtility.Add((baseTotal), (privilege));
			return ZString.Format((string)("{0}/{1}"), (used), (num));
		}

		private static int CalcEquippedExpend(ZoneAssistCardInfo info)
		{
			int num;
			if (info != null)
			{
				num = 24;
				goto IL_000c;
			}
			object obj = null;
			goto IL_038a;
			IL_000c:
			object obj4 = default;
			CAssistStarCfg cAssistStarCfg = default;
			object obj5 = default;
			int num5 = default;
			int num3 = default;
			int num6 = default;
			List<CAssistStarCfg> list2 = default;
			<>c__DisplayClass4_0 obj3 = default;
			HashSet<int> hashSet = default;
			CAssistConf cAssistConf = default;
			Tables tables2 = default;
			TbAssistConf tbAssistConf = default;
			int num7 = default;
			int num8 = default;
			while (true)
			{
				object obj2;
				int num2;
				int num4;
				switch (num)
				{
				case 15:
					obj2 = null;
					goto IL_0408;
				case 16:
					if (obj4 != null)
					{
						num = 14;
						continue;
					}
					goto IL_0152;
				case 21:
				{
					cAssistStarCfg = (CAssistStarCfg)obj5;
					int num9 = num5;
					if (cAssistStarCfg == null)
					{
						num3 = num9;
						num = 11;
					}
					else
					{
						num3 = num9;
						num = 5;
					}
					continue;
				}
				case 18:
					if (num6 < ((RepeatedField<ZoneAssistCardCardInfo>)(((ZoneAssistCardInfo)(info)).CardList)).Count)
					{
						num = 6;
						continue;
					}
					return num5;
				case 22:
					obj2 = list2.Find(obj3.<CalcEquippedExpend>b__0);
					goto IL_0408;
				case 3:
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01b2;
				case 9:
					hashSet = new HashSet<int>(((ZoneAssistCardInfo)(info)).EquipAssistId);
					num5 = 0;
					num6 = 0;
					goto IL_01b2;
				case 19:
				{
					List<CAssistStarCfg> list = ((CAssistConf)(cAssistConf)).AssistStarList;
					if (list == null)
					{
						list2 = list;
						num = 15;
					}
					else
					{
						list2 = list;
						num = 22;
					}
					continue;
				}
				case 17:
					obj2 = null;
					goto IL_0408;
				case 10:
					num5 += ((ZoneAssistCardCardInfo)(obj3.card)).EnergyCount;
					goto IL_00a1;
				case 14:
					if (((ZoneAssistCardInfo)(info)).EquipAssistId != null)
					{
						num = 23;
						continue;
					}
					goto IL_0152;
				case 20:
				{
					TbAssistConf tbAssistConf2 = ((Tables)(tables2)).TbAssistConf;
					if (tbAssistConf2 == null)
					{
						tbAssistConf = tbAssistConf2;
						num = 7;
					}
					else
					{
						tbAssistConf = tbAssistConf2;
						num = 25;
					}
					continue;
				}
				case 5:
					num2 = num3;
					num4 = ((CAssistStarCfg)(cAssistStarCfg)).EquipCostEnergy;
					goto IL_0432;
				case 4:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 17;
					}
					else
					{
						tables2 = tables;
						num = 20;
					}
					continue;
				}
				case 6:
					obj3 = new <>c__DisplayClass4_0();
					obj3.card = ((RepeatedField<ZoneAssistCardCardInfo>)(((ZoneAssistCardInfo)(info)).CardList))[(num6)];
					if (obj3.card != null)
					{
						num = 12;
						continue;
					}
					goto IL_00a1;
				case 1:
					num5 = num7 + num8;
					goto IL_00a1;
				case 25:
				{
					CAssistConf cAssistConf2 = ((TbAssistConf)(tbAssistConf)).GetOrDefault((((ZoneAssistCardCardInfo)(obj3.card)).Id));
					if (cAssistConf2 == null)
					{
						cAssistConf = cAssistConf2;
						num = 13;
					}
					else
					{
						cAssistConf = cAssistConf2;
						num = 19;
					}
					continue;
				}
				case 2:
					num = ((((ZoneAssistCardCardInfo)(obj3.card)).EnergyCount > 0) ? 10 : 4);
					continue;
				case 0:
					if (((HashSet<int>)(hashSet)).Contains((((ZoneAssistCardCardInfo)(obj3.card)).Id)))
					{
						num = 2;
						continue;
					}
					goto IL_00a1;
				case 13:
					obj2 = null;
					goto IL_0408;
				case 23:
					if (((RepeatedField<int>)(((ZoneAssistCardInfo)(info)).EquipAssistId)).Count == 0)
					{
						goto IL_0152;
					}
					num = 9;
					continue;
				case 11:
					num2 = num3;
					num4 = 0;
					goto IL_0432;
				case 12:
					if (((ZoneAssistCardCardInfo)(obj3.card)).Id > 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a1;
				case 8:
					return 0;
				case 7:
					{
						obj2 = null;
						goto IL_0408;
					}
					IL_00a1:
					num = 3;
					continue;
					IL_0152:
					num = 8;
					continue;
					IL_01b2:
					num = 18;
					continue;
					IL_0432:
					num8 = num4;
					num7 = num2;
					num = 1;
					continue;
					IL_0408:
					obj5 = obj2;
					num = 21;
					continue;
				}
				break;
			}
			obj = ((ZoneAssistCardInfo)(info)).CardList;
			goto IL_038a;
			IL_038a:
			obj4 = obj;
			num = 16;
			goto IL_000c;
		}
	}
}
