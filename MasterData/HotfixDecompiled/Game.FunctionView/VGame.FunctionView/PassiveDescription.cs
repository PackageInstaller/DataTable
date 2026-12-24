namespace VGame.FunctionView
{
	public static class PassiveDescription
	{
		public unsafe static string GetText(int passiveId, int passiveLevel, string template, FP? totalLogic = null)
		{
			bool flag = default;
			return PassiveDescription.GetText((passiveId), (passiveLevel), (string)(template), (totalLogic), (((byte)(0))) != 0, out *(bool*)((UIntPtr)(&flag)));
		}

		internal unsafe static string GetText(int passiveId, int passiveLevel, string template, FP? totalLogic, bool trackLogicGrowth, out bool scalesWithLogic)
		{
			int num = 9;
			BattleTextConfigData battleTextConfigData = default;
			FP? fP2 = default;
			int num5 = default;
			int num3 = default;
			BattleTextConfigData battleTextConfigData3 = default;
			object obj2 = default;
			BattleTextReplaceResult battleTextReplaceResult = default;
			BattleReplacementMethods battleReplacementMethods = default;
			BattleTextConfigData data = default;
			int passiveId2 = default;
			int passiveLevel2 = default;
			FP totalLogic2 = default;
			while (true)
			{
				object obj;
				BattleTextConfigData battleTextConfigData2;
				int num2;
				int num4;
				FP fP;
				switch (num)
				{
				case 3:
					obj = new BattleReplacementMethods(battleTextConfigData, passiveId, passiveLevel, (FP)(3000));
					goto IL_0208;
				case 8:
				{
					battleTextConfigData = new BattleTextConfigData();
					BattleTextConfigData battleTextConfigData4 = battleTextConfigData;
					fP2 = totalLogic;
					if (!fP2.HasValue)
					{
						num5 = passiveLevel;
						num3 = passiveId;
						battleTextConfigData3 = battleTextConfigData4;
						num = 6;
					}
					else
					{
						num5 = passiveLevel;
						num3 = passiveId;
						battleTextConfigData3 = battleTextConfigData4;
						num = 1;
					}
					break;
				}
				case 0:
				{
					BattleReplacementMethods battleReplacementMethods3 = (BattleReplacementMethods)obj2;
					battleTextReplaceResult = BattleNumericTextReplacer.ReplacePlaceholders((string)(template), (IBattleTextArgs)(battleReplacementMethods), (IBattleTextArgs)(battleReplacementMethods3));
					num = (((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Success ? 2 : 5);
					break;
				}
				case 1:
					battleTextConfigData2 = battleTextConfigData3;
					num2 = num3;
					num4 = num5;
					fP = fP2.GetValueOrDefault();
					goto IL_01f4;
				default:
					scalesWithLogic = (byte)(0) != 0;
					if (template != null)
					{
						num = 4;
						break;
					}
					goto IL_00f6;
				case 6:
					battleTextConfigData2 = battleTextConfigData3;
					num2 = num3;
					num4 = num5;
					fP = FP.Zero;
					goto IL_01f4;
				case 4:
					if (template.IndexOf("@(args:", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) >= 0)
					{
						num = 8;
						break;
					}
					goto IL_00f6;
				case 5:
				{
					BattleTextReplaceError battleTextReplaceError = ((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Error;
					Log.Error((string)(ZString.Format((string)("Passive description: PassiveID={0}, Level={1}, Code={2}, Address={3}, Position={4}, Length={5}: {6}"), (passiveId), (passiveLevel), (BattleTextErrorCode)((int)((BattleTextReplaceError)(battleTextReplaceError)).Code), (string)(((BattleTextReplaceError)(battleTextReplaceError)).Address), (((BattleTextReplaceError)(battleTextReplaceError)).Position), (((BattleTextReplaceError)(battleTextReplaceError)).Length), (string)(((BattleTextReplaceError)(battleTextReplaceError)).Message))));
					return string.Empty;
				}
				case 7:
				{
					BattleReplacementMethods battleReplacementMethods2 = new BattleReplacementMethods(data, passiveId2, passiveLevel2, totalLogic2);
					((BattleReplacementMethods)(battleReplacementMethods2)).TrackLogicGrowth = ((trackLogicGrowth ? ((byte)1) : ((byte)0))) != 0;
					battleReplacementMethods = battleReplacementMethods2;
					if (!totalLogic.HasValue)
					{
						num = 3;
						break;
					}
					obj = null;
					goto IL_0208;
				}
				case 2:
					{
						scalesWithLogic = ((BattleReplacementMethods)(battleReplacementMethods)).ScalesWithLogic;
						return EscapeCharUtil.ToEscape((string)(((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Text));
					}
					IL_0208:
					obj2 = obj;
					num = 0;
					break;
					IL_00f6:
					return template;
					IL_01f4:
					totalLogic2 = fP;
					passiveLevel2 = num4;
					passiveId2 = num2;
					data = battleTextConfigData2;
					num = 7;
					break;
				}
			}
		}
	}
}
