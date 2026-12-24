namespace VGame.Battle.Model
{
	public class CultivationNightDungeonData : ICultivationDungeonData, ISystemAdditionalDungeonData
	{
		public int BattleInstanceID;

		public int MatchRegionTextID => ExprUtility.Multiply((-1036599743), (-219505081));

		public int MatchNameTextID => 320008;

		public bool IsAllMatchConditionAchieved
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				CultivationNightDungeonData cultivationNightDungeonData = default;
				while (true)
				{
					CultivationNightDungeonData cultivationNightDungeonData2;
					int num3;
					switch (num)
					{
					default:
						cultivationNightDungeonData2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							cultivationNightDungeonData = cultivationNightDungeonData2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						cultivationNightDungeonData2 = cultivationNightDungeonData;
						num3 = TraceRt.WI((num2), (530818948));
						goto IL_004a;
					case 1:
						{
							cultivationNightDungeonData.<IsAllMatchConditionAchieved>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						cultivationNightDungeonData = cultivationNightDungeonData2;
						num = 1;
						break;
					}
				}
			}
		}

		public Dictionary<int, CultivationCharacterDungeonData> Characters
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				CultivationNightDungeonData cultivationNightDungeonData = default;
				Dictionary<int, CultivationCharacterDungeonData> dictionary = default;
				while (true)
				{
					CultivationNightDungeonData cultivationNightDungeonData2;
					Dictionary<int, CultivationCharacterDungeonData> dictionary2;
					switch (num)
					{
					case 1:
						cultivationNightDungeonData2 = cultivationNightDungeonData;
						dictionary2 = dictionary;
						TraceRt.WO((dictionary2), (ExprUtility.Multiply((33075455), (-971561077))));
						goto IL_005a;
					default:
						cultivationNightDungeonData2 = this;
						dictionary2 = value;
						if (TraceRt.On)
						{
							dictionary = dictionary2;
							cultivationNightDungeonData = cultivationNightDungeonData2;
							num = 1;
							break;
						}
						goto IL_005a;
					case 0:
						{
							cultivationNightDungeonData.<Characters>k__BackingField = dictionary;
							return;
						}
						IL_005a:
						dictionary = dictionary2;
						cultivationNightDungeonData = cultivationNightDungeonData2;
						num = 0;
						break;
					}
				}
			}
		}
	}
}
