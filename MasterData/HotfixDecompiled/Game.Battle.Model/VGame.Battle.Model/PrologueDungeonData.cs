namespace VGame.Battle.Model
{
	public class PrologueDungeonData : ICultivationDungeonData, ISystemAdditionalDungeonData
	{
		public int MatchRegionTextID
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				PrologueDungeonData prologueDungeonData = default;
				int num2 = default;
				while (true)
				{
					PrologueDungeonData prologueDungeonData2;
					int num3;
					switch (num)
					{
					case 1:
						prologueDungeonData2 = prologueDungeonData;
						num3 = TraceRt.WI((num2), (123681084));
						goto IL_0050;
					default:
						prologueDungeonData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							prologueDungeonData = prologueDungeonData2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						{
							prologueDungeonData.<MatchRegionTextID>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						prologueDungeonData = prologueDungeonData2;
						num = 0;
						break;
					}
				}
			}
		}

		public int MatchNameTextID
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				PrologueDungeonData prologueDungeonData = default;
				while (true)
				{
					PrologueDungeonData prologueDungeonData2;
					int num3;
					switch (num)
					{
					default:
						prologueDungeonData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							prologueDungeonData = prologueDungeonData2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						prologueDungeonData2 = prologueDungeonData;
						num3 = TraceRt.WI((num2), (261426874));
						goto IL_004a;
					case 0:
						{
							prologueDungeonData.<MatchNameTextID>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						prologueDungeonData = prologueDungeonData2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool IsAllMatchConditionAchieved
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				PrologueDungeonData prologueDungeonData = default;
				while (true)
				{
					PrologueDungeonData prologueDungeonData2;
					int num3;
					switch (num)
					{
					default:
						prologueDungeonData2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							prologueDungeonData = prologueDungeonData2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						prologueDungeonData2 = prologueDungeonData;
						num3 = TraceRt.WI((num2), (535240621));
						goto IL_004a;
					case 1:
						{
							prologueDungeonData.<IsAllMatchConditionAchieved>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						prologueDungeonData = prologueDungeonData2;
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
				int num = 1;
				PrologueDungeonData prologueDungeonData = default;
				Dictionary<int, CultivationCharacterDungeonData> dictionary = default;
				while (true)
				{
					PrologueDungeonData prologueDungeonData2;
					Dictionary<int, CultivationCharacterDungeonData> dictionary2;
					switch (num)
					{
					case 0:
						prologueDungeonData2 = prologueDungeonData;
						dictionary2 = dictionary;
						TraceRt.WO((dictionary2), (521316972));
						goto IL_004b;
					default:
						prologueDungeonData2 = this;
						dictionary2 = value;
						if (TraceRt.On)
						{
							dictionary = dictionary2;
							prologueDungeonData = prologueDungeonData2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 2:
						{
							prologueDungeonData.<Characters>k__BackingField = dictionary;
							return;
						}
						IL_004b:
						dictionary = dictionary2;
						prologueDungeonData = prologueDungeonData2;
						num = 2;
						break;
					}
				}
			}
		}
	}
}
