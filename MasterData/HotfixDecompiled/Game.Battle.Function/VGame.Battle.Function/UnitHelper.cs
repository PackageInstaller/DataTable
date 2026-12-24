namespace VGame.Battle.Function
{
	public static class UnitHelper
	{
		public static UnitInfo CreateUnitInfo(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0167;
			IL_0167:
			num = 6;
			goto IL_000b;
			IL_000b:
			TSVector tSVector2 = default;
			UnitInfo unitInfo6 = default;
			UnitInfo unitInfo4 = default;
			UnitInfo unitInfo = default;
			UnitInfo unitInfo2 = default;
			object obj = default;
			UnitInfo unitInfo10 = default;
			UnitInfo unitInfo9 = default;
			TSVector tSVector4 = default;
			while (true)
			{
				UnitInfo unitInfo3;
				UnitInfo unitInfo5;
				TSVector tSVector;
				UnitInfo unitInfo11;
				UnitInfo unitInfo12;
				object obj2;
				UnitInfo unitInfo7;
				UnitInfo unitInfo8;
				TSVector tSVector3;
				switch (num)
				{
				case 6:
					unitInfo3 = new UnitInfo();
					((Entity)(unit)).GetComponent<NumericComponent>();
					((UnitInfo)(unitInfo3)).ConfigId = (((Unit)(unit)).ConfigId);
					((UnitInfo)(unitInfo3)).Type = ((int)((Unit)(unit)).Type);
					unitInfo5 = unitInfo3;
					tSVector = ((Unit)(unit)).Position;
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						unitInfo6 = unitInfo5;
						unitInfo4 = unitInfo3;
						num = 0;
						continue;
					}
					goto IL_0180;
				case 2:
					unitInfo11 = unitInfo;
					unitInfo12 = unitInfo2;
					obj2 = obj;
					TraceRt.WO((obj2), (ExprUtility.Multiply((-1914519007), (-1680149106))));
					goto IL_01c1;
				case 7:
					unitInfo7 = unitInfo10;
					unitInfo8 = unitInfo9;
					tSVector3 = __TraceHelpers.W_TSVector((tSVector4), (518096497));
					goto IL_019f;
				case 5:
					unitInfo11 = unitInfo10;
					unitInfo9.Forward = tSVector4;
					unitInfo12 = unitInfo11;
					obj2 = ((Unit)(unit)).Identifier;
					if (TraceRt.On)
					{
						obj = obj2;
						unitInfo2 = unitInfo12;
						unitInfo = unitInfo11;
						num = 2;
						continue;
					}
					goto IL_01c1;
				case 1:
					unitInfo7 = unitInfo4;
					unitInfo6.Pos = tSVector2;
					unitInfo8 = unitInfo7;
					tSVector3 = ((Unit)(unit)).Forward;
					if (TraceRt.On)
					{
						tSVector4 = tSVector3;
						unitInfo9 = unitInfo8;
						unitInfo10 = unitInfo7;
						num = 7;
						continue;
					}
					goto IL_019f;
				case 0:
					unitInfo3 = unitInfo4;
					unitInfo5 = unitInfo6;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (ExprUtility.Add((1140032426), (-666767945))));
					goto IL_0180;
				case 3:
					{
						UnitInfo result = unitInfo;
						unitInfo2.Identifier = (string)obj;
						return result;
					}
					IL_0180:
					tSVector2 = tSVector;
					unitInfo6 = unitInfo5;
					unitInfo4 = unitInfo3;
					num = 1;
					continue;
					IL_019f:
					tSVector4 = tSVector3;
					unitInfo9 = unitInfo8;
					unitInfo10 = unitInfo7;
					num = 5;
					continue;
					IL_01c1:
					obj = obj2;
					unitInfo2 = unitInfo12;
					unitInfo = unitInfo11;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((371784122));
			goto IL_0167;
		}
	}
}
