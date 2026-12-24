namespace VGame.YIUI.BattleTopHud
{
	public class UnitBuffItemGroup
	{
		public ItemGroup<Item_BuffData, Item_Buff_Strategy> ItemGroup = new ItemGroup<Item_BuffData, Item_Buff_Strategy>();

		public List<Item_BuffData> item_Datas = new List<Item_BuffData>();

		private readonly List<int> _featureIds = new List<int>();

		private RectTransform _parent;

		private TeamColor _teamColor;

		public void Init(RectTransform parent, TeamColor color)
		{
			_parent = parent;
			_teamColor = color;
		}

		public unsafe void UpdateUnit(BattleWorldSnapshot snapshot, int teamId, int settledRounds)
		{
			int num = 9;
			int num4 = default;
			int num6 = default;
			int num3 = default;
			int num2 = default;
			CFeature cFeature = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 2:
					num4 = num6;
					if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						break;
					}
					goto IL_00eb;
				case 8:
					num3 += 1;
					goto IL_01bc;
				default:
					item_Datas.Clear();
					if (snapshot != null)
					{
						num = 0;
						break;
					}
					num5 = -1;
					goto IL_01f3;
				case 0:
					num5 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					goto IL_01f3;
				case 5:
				{
					BattleWorldTeam battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num4));
					_featureIds.Clear();
					BattleTopHudHelper.CollectAgainstWinFeatures((BattleWorldSnapshot)(snapshot), in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (settledRounds), (List<int>)(_featureIds));
					num3 = 0;
					goto IL_01bc;
				}
				case 6:
					num2 = _featureIds[num3];
					cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((num2));
					if (cFeature != null)
					{
						num = 4;
						break;
					}
					goto IL_01e7;
				case 1:
					if (num3 >= _featureIds.Count)
					{
						goto IL_00eb;
					}
					num = 6;
					break;
				case 4:
					item_Datas.Add(new Item_BuffData
					{
						Icon = ((CFeature)(cFeature)).Icon,
						teamColor = _teamColor,
						FeatureId = num2
					});
					goto IL_01e7;
				case 7:
					if (((BattleWorldSnapshot)(snapshot)).CurRound > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_00eb;
				case 3:
					{
						((ItemGroup<VGame.YIUI.BattleTopHud.Item_BuffData, Item_Buff_Strategy>)(ItemGroup)).Refresh((List<VGame.YIUI.BattleTopHud.Item_BuffData>)(item_Datas), (RectTransform)(_parent));
						return;
					}
					IL_00eb:
					num = 3;
					break;
					IL_01bc:
					num = 1;
					break;
					IL_01e7:
					num = 8;
					break;
					IL_01f3:
					num6 = num5;
					num = 2;
					break;
				}
			}
		}

		public void Clear()
		{
			item_Datas.Clear();
			ItemGroup.Datas.Clear();
			ItemGroup.items.Clear();
		}
	}
}
