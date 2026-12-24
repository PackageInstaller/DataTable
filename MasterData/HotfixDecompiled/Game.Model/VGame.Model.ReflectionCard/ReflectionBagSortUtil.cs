namespace VGame.Model.ReflectionCard
{
	public static class ReflectionBagSortUtil
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public Dictionary<int, int> configOrder;

			internal int <Sort>b__0(ReflectionBagData left, ReflectionBagData right)
			{
				return ReflectionBagSortUtil.Compare((left.BagID), (((left.State == 0) ? ((byte)1) : ((byte)0))) != 0, ((left.IsPrivilegeBag ? ((byte)1) : ((byte)0))) != 0, (right.BagID), (((right.State == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, ((right.IsPrivilegeBag ? ((byte)1) : ((byte)0))) != 0, (Dictionary<int, int>)(configOrder));
			}
		}

		public static int GetGroup(bool unlocked, bool isPrivilege)
		{
			if (unlocked)
			{
				return ((!isPrivilege) ? 0 : 1) switch
				{
					0 => 0, 
					_ => ExprUtility.Xor((-2097817526), (-2097817525)), 
				};
			}
			if (isPrivilege)
			{
				return 2;
			}
			return 3;
		}

		public static Dictionary<int, int> BuildConfigOrder()
		{
			Dictionary<int, int> dictionary = default;
			List<CChessBagConf> list = default;
			int num2 = default;
						goto __obf_state_1235_default;
			__obf_state_1235_1:
				dictionary[((CChessBagConf)(list[num2])).ChessBagId] = num2;
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00a5;
			__obf_state_1235_default:
				dictionary = new Dictionary<int, int>();
				list = ((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).DataList;
				num2 = 0;
				goto IL_00a5;
			__obf_state_1235_0:
				{
					if (num2 < list.Count)
					{
						goto __obf_state_1235_1;
					}
					return dictionary;
				}
			IL_00a5:
				goto __obf_state_1235_0;


		}

		public static int Compare(int leftBagID, bool leftUnlocked, bool leftPrivilege, int rightBagID, bool rightUnlocked, bool rightPrivilege, Dictionary<int, int> configOrder)
		{
			int num2 = default;
			int value = default;
						goto __obf_state_1236_default;
			__obf_state_1236_3:
				num2 = 2147483647;
				if (configOrder != null)
				{
					goto __obf_state_1236_1;
				}
				goto IL_002a;
			__obf_state_1236_5:
				value = 2147483647;
				if (configOrder != null)
				{
					goto __obf_state_1236_4;
				}
				goto IL_004e;
			__obf_state_1236_default:
				{
					int num3 = ReflectionBagSortUtil.GetGroup(((leftUnlocked ? ((byte)1) : ((byte)0))) != 0, ((leftPrivilege ? ((byte)1) : ((byte)0))) != 0).CompareTo(ReflectionBagSortUtil.GetGroup(((rightUnlocked ? ((byte)1) : ((byte)0))) != 0, ((rightPrivilege ? ((byte)1) : ((byte)0))) != 0));
					if (num3 != 0)
					{
						return num3;
					}
					goto __obf_state_1236_3;
				}
			__obf_state_1236_4:
				{
					if (configOrder.TryGetValue(rightBagID, out var value3))
					{
						value = value3;
					}
					goto IL_004e;
				}
			__obf_state_1236_1:
				{
					if (configOrder.TryGetValue(leftBagID, out var value2))
					{
						num2 = value2;
					}
					goto IL_002a;
				}
			__obf_state_1236_0:
				{
					return num2.CompareTo(value);
				}
			IL_002a:
				goto __obf_state_1236_5;
			IL_004e:
				goto __obf_state_1236_0;


		}

		public static void Sort(List<ReflectionBagData> bags)
		{
			int num = 1;
			<>c__DisplayClass3_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (bags.Count <= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					obj.configOrder = ReflectionBagSortUtil.BuildConfigOrder();
					bags.Sort(obj.<Sort>b__0);
					return;
				}
				obj = new <>c__DisplayClass3_0();
				if (bags != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}
	}
}
