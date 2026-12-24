namespace VGame.FunctionView
{
	public sealed class CompiledBattleText
	{
		private readonly BattleTextPart[] _parts;

		internal CompiledBattleText(BattleTextPart[] parts)
		{
			_parts = parts;
		}

		public BattleTextReplaceResult ReplacePlaceholders(IBattleTextArgs args)
		{
			return ((CompiledBattleText)(this)).ReplacePlaceholders((IBattleTextArgs)(args), (IBattleTextArgs)(null));
		}

		public unsafe BattleTextReplaceResult ReplacePlaceholders(IBattleTextArgs args, IBattleTextArgs endArgs)
		{
			int num = 8;
			BattleTextPart battleTextPart = default;
			BattleTextPart[] parts = default;
			int num2 = default;
			BattleTextReplaceResult result = default;
			BattleTextReplaceResult result2 = default;
			StringBuilder stringBuilder = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					battleTextPart = parts[num2];
					num = ((battleTextPart.Literal != null) ? 4 : 7);
					break;
				case 7:
					result = CompiledBattleText.ReplacePart((battleTextPart), (IBattleTextArgs)(args));
					if (!((BattleTextReplaceResult*)((nint)(&result)))->Success)
					{
						return result;
					}
					num = ((endArgs == null) ? 6 : 2);
					break;
				case 11:
					num = ((!string.Equals(((BattleTextReplaceResult*)((nint)(&result)))->Text, ((BattleTextReplaceResult*)((nint)(&result2)))->Text, (StringComparison)(4))) ? 0 : 3);
					break;
				case 0:
					stringBuilder.Append(((BattleTextReplaceResult*)((nint)(&result)))->Text).Append((char)126).Append(((BattleTextReplaceResult*)((nint)(&result2)))->Text);
					goto IL_0150;
				case 3:
					stringBuilder.Append(((BattleTextReplaceResult*)((nint)(&result)))->Text);
					goto IL_0150;
				default:
					stringBuilder = new StringBuilder();
					parts = _parts;
					num2 = 0;
					goto IL_00a0;
				case 2:
					result2 = CompiledBattleText.ReplacePart((battleTextPart), (IBattleTextArgs)(endArgs));
					if (!((BattleTextReplaceResult*)((nint)(&result2)))->Success)
					{
						return result2;
					}
					num = 11;
					break;
				case 6:
					stringBuilder.Append(((BattleTextReplaceResult*)((nint)(&result)))->Text);
					goto IL_0150;
				case 10:
					num = ((num2 < parts.Length) ? 9 : 5);
					break;
				case 1:
					num2 += 1;
					goto IL_00a0;
				case 4:
					stringBuilder.Append(battleTextPart.Literal);
					goto IL_0150;
				case 5:
					{
						return new BattleTextReplaceResult(stringBuilder.ToString(), null);
					}
					IL_0150:
					num = 1;
					break;
					IL_00a0:
					num = 10;
					break;
				}
			}
		}

		private unsafe static BattleTextReplaceResult ReplacePart(BattleTextPart part, IBattleTextArgs args)
		{
			int num = 10;
			BattleTextValueResult battleTextValueResult2 = default;
			BattleTextValueResult battleTextValueResult4 = default;
			BattleTextValue battleTextValue2 = default;
			BattleTextReplaceError error = default;
			BattleTextValueResult battleTextValueResult = default;
			while (true)
			{
				BattleTextValueResult battleTextValueResult3;
				switch (num)
				{
				case 0:
					battleTextValueResult2 = battleTextValueResult4;
					num = (((BattleTextValueResult*)((nint)(&battleTextValueResult2)))->Success ? 7 : 6);
					break;
				case 5:
					if (!((BattleNumericExpression)(part.Expression)).TryEvaluate((IBattleTextArgs)(args), out *(BattleTextValue*)((UIntPtr)(&battleTextValue2)), out *(BattleTextReplaceError*)((UIntPtr)(&error))))
					{
						num = 9;
						break;
					}
					goto IL_012b;
				case 7:
					battleTextValue2 = ((BattleTextValueResult*)((nint)(&battleTextValueResult2)))->Value;
					goto IL_012b;
				case 9:
					return new BattleTextReplaceResult(null, error);
				case 6:
					return CompiledBattleText.Failure((part), (BattleTextErrorCode)((int)((BattleTextValueResult*)((nint)(&battleTextValueResult2)))->ErrorCode), (string)(((BattleTextValueResult*)((nint)(&battleTextValueResult2)))->Message));
				case 1:
					battleTextValueResult = BattleTextValueFormatter.Format((battleTextValue2), (string)(part.Format));
					num = ((!((BattleTextValueResult*)((nint)(&battleTextValueResult)))->Success) ? 3 : 8);
					break;
				case 4:
					battleTextValueResult3 = ((IBattleTextArgs)(args)).Read((string)(part.Address));
					goto IL_01a5;
				case 2:
					battleTextValueResult3 = BattleTextValueResult.Fail((BattleTextErrorCode)(2), (string)("未提供描述 args。"));
					goto IL_01a5;
				case 3:
					return CompiledBattleText.Failure((part), (BattleTextErrorCode)((int)((BattleTextValueResult*)((nint)(&battleTextValueResult)))->ErrorCode), (string)(((BattleTextValueResult*)((nint)(&battleTextValueResult)))->Message));
				default:
					if (part.Expression != null)
					{
						num = 5;
					}
					else
					{
						num = ((args == null) ? 2 : 4);
					}
					break;
				case 8:
					{
						BattleTextValue battleTextValue = ((BattleTextValueResult*)((nint)(&battleTextValueResult)))->Value;
						return new BattleTextReplaceResult(((BattleTextValue*)((nint)(&battleTextValue)))->Text, null);
					}
					IL_01a5:
					battleTextValueResult4 = battleTextValueResult3;
					num = 0;
					break;
					IL_012b:
					num = 1;
					break;
				}
			}
		}

		private static BattleTextReplaceResult Failure(BattleTextPart part, BattleTextErrorCode code, string message)
		{
			return new BattleTextReplaceResult(null, new BattleTextReplaceError(code, message, part.Position, part.Length, part.Address));
		}
	}
}
