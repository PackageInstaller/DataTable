namespace VGame.FunctionView
{
	public static class CharacterStyleDescription
	{
		public unsafe static string GetText(CCharacterStyle style)
		{
			int num = 3;
			BattleTextReplaceResult battleTextReplaceResult = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					battleTextReplaceResult = BattleNumericTextReplacer.ReplacePlaceholders((string)(text), (IBattleTextArgs)(new BattleReplacementMethods(new BattleTextConfigData())));
					num = (((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Success ? 1 : 0);
					continue;
				case 0:
				{
					BattleTextReplaceError battleTextReplaceError = ((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Error;
					Log.LogWarning((string)(ZString.Format((string)("CharacterStyle {0}/{1}, Desc[{2}], {3}, {4}: {5}"), (((CCharacterStyle)(style)).ConfigID), (((CCharacterStyle)(style)).StyleID), (((BattleTextReplaceError)(battleTextReplaceError)).Position), (BattleTextErrorCode)((int)((BattleTextReplaceError)(battleTextReplaceError)).Code), (string)(((BattleTextReplaceError)(battleTextReplaceError)).Address), (string)(((BattleTextReplaceError)(battleTextReplaceError)).Message))));
					return string.Empty;
				}
				case 1:
					return ((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Text;
				}
				text = ((CCharacterStyle)(style)).Desc;
				if (text.IndexOf("@(args:", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) < 0)
				{
					return text;
				}
				num = 2;
			}
		}
	}
}
