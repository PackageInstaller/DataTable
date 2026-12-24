namespace VGame.Battle.Model
{
	public class UnitInfo
	{
		public TSVector Pos;

		public TSVector Forward;

		public int Group;

		public string Identifier;

		public int CreateTurn;

		public int TeamCode;

		public int Style;

		public Unit RootUnit;

		public int ConfigId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				UnitInfo unitInfo = default;
				while (true)
				{
					UnitInfo unitInfo2;
					int num3;
					switch (num)
					{
					default:
						unitInfo2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							unitInfo = unitInfo2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						unitInfo2 = unitInfo;
						num3 = TraceRt.WI((num2), (168049300));
						goto IL_004a;
					case 1:
						{
							unitInfo.<ConfigId>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						unitInfo = unitInfo2;
						num = 1;
						break;
					}
				}
			}
		}

		public int Type
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				UnitInfo unitInfo = default;
				while (true)
				{
					UnitInfo unitInfo2;
					int num3;
					switch (num)
					{
					default:
						unitInfo2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							unitInfo = unitInfo2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 1:
						unitInfo2 = unitInfo;
						num3 = TraceRt.WI((num2), (534152347));
						goto IL_0050;
					case 2:
						{
							unitInfo.<Type>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						unitInfo = unitInfo2;
						num = 2;
						break;
					}
				}
			}
		}
	}
}
