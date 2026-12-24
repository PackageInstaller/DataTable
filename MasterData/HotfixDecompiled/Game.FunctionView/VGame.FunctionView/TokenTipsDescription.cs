namespace VGame.FunctionView
{
	public static class TokenTipsDescription
	{
		public unsafe static bool Request(Scene scene, int logicId, int teamId, ETokenType type, Action<string, string> completed)
		{
			return BattleWorldView.RequestTokenTips((Scene)(scene), (logicId), (teamId), (ETokenType)((int)type), (Action<BattleWorldView.TokenTipsData>)((Action<BattleWorldView.TokenTipsData>)((BattleWorldView.TokenTipsData data) =>
			{
				completed(((BattleWorldView.TokenTipsData*)((nint)(&data)))->Name, TokenTipsDescription.Format((Tables)(((BattleWorldView.TokenTipsData*)((nint)(&data)))->Tables), (string)(((BattleWorldView.TokenTipsData*)((nint)(&data)))->Desc), (Func<string, FP?>)(new Func<string, FP?>(((BattleWorldView.TokenTipsData)data).ReadLiveValue))));
			})));
		}

		internal unsafe static string Format(Tables tables, string template, Func<string, FP?> liveValue)
		{
			BattleTextReplaceResult battleTextReplaceResult = default;
						goto __obf_state_384_default;
			__obf_state_384_1:
				{
					BattleReplacementMethods battleReplacementMethods = new BattleReplacementMethods(new BattleTextConfigData(tables), liveValue);
					battleTextReplaceResult = BattleNumericTextReplacer.ReplacePlaceholders((string)(template), (IBattleTextArgs)(battleReplacementMethods));
					if (!((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Success)
					{
						goto __obf_state_384_2;
					}
					goto IL_0084;
				}
			__obf_state_384_4:
				if (template.IndexOf("@(args:", (StringComparison)(4)) < 0)
				{
					goto IL_00f8;
				}
				goto __obf_state_384_1;
			__obf_state_384_2:
				{
					BattleTextReplaceError battleTextReplaceError = ((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Error;
					Log.Error((string)(ZString.Format((string)("[TokenTips] 文案展开失败 {0} {1}: {2}"), (BattleTextErrorCode)((int)((BattleTextReplaceError)(battleTextReplaceError)).Code), (string)(((BattleTextReplaceError)(battleTextReplaceError)).Address), (string)(((BattleTextReplaceError)(battleTextReplaceError)).Message))));
					goto IL_0084;
				}
			__obf_state_384_default:
				if (!string.IsNullOrEmpty(template))
				{
					goto __obf_state_384_4;
				}
				goto IL_00f8;
			__obf_state_384_3:
				{
					return ((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Text;
				}
			IL_00f8:
				return template;
			IL_0084:
				goto __obf_state_384_3;


		}
	}
}
