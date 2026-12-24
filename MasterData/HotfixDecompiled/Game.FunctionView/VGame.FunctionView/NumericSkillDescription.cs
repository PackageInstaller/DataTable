namespace VGame.FunctionView
{
	public static class NumericSkillDescription
	{
		public static string GetText(int numericSkillId, NumericSkillDescriptionKind kind, bool getEn = false)
		{
			int num = 4;
			int num2 = default;
			CNumericSkill cNumericSkill = default;
			BattleTextConfigData battleTextConfigData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ((CNumericSkill)(cNumericSkill)).BattleDescID;
					goto IL_005c;
				case 6:
					Log.Error((string)(ZString.Format((string)("NumericSkill description: NumericSkill={0}, Kind={1}, 配置不存在。"), (numericSkillId), (NumericSkillDescriptionKind)((int)kind))));
					return string.Empty;
				case 5:
					Log.Error((string)(ZString.Format((string)("NumericSkill description: NumericSkill={0}, 未知描述类型={1}。"), (numericSkillId), (NumericSkillDescriptionKind)((int)kind))));
					return string.Empty;
				case 2:
					num2 = ((CNumericSkill)(cNumericSkill)).DetailID;
					goto IL_005c;
				case 3:
					num2 = ((CNumericSkill)(cNumericSkill)).DescID;
					goto IL_005c;
				case 1:
					{
						return NumericSkillDescription.GetText((BattleTextConfigData)(battleTextConfigData), (CNumericSkill)(cNumericSkill), (numericSkillId), (num2), (string)(kind.ToString()), ((getEn ? ((byte)1) : ((byte)0))) != 0);
					}
					IL_005c:
					num = 1;
					continue;
				}
				battleTextConfigData = new BattleTextConfigData();
				cNumericSkill = ((BattleTextConfigData)(battleTextConfigData)).GetNumeric((numericSkillId));
				num = ((cNumericSkill == null) ? 6 : (kind switch
				{
					NumericSkillDescriptionKind.Short => 3, 
					NumericSkillDescriptionKind.Detail => 2, 
					NumericSkillDescriptionKind.Battle => 0, 
					_ => 5, 
				}));
			}
		}

		public static string GetTextByTemplate(int numericSkillId, string template)
		{
			int num = 3;
			BattleTextConfigData battleTextConfigData = default;
			CNumericSkill cNumericSkill = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					battleTextConfigData = new BattleTextConfigData();
					cNumericSkill = ((BattleTextConfigData)(battleTextConfigData)).GetNumeric((numericSkillId));
					num = ((cNumericSkill == null) ? 0 : 1);
					continue;
				case 0:
					Log.Error((string)(ZString.Format((string)("NumericSkill description: NumericSkill={0}, Kind={1}, 配置不存在。"), (numericSkillId), (string)("自定义描述"))));
					return string.Empty;
				case 1:
					return NumericSkillDescription.ReplaceTemplate((BattleTextConfigData)(battleTextConfigData), (CNumericSkill)(cNumericSkill), (numericSkillId), (string)(template), (string)("自定义描述"), (0));
				}
				if (string.IsNullOrEmpty(template))
				{
					return string.Empty;
				}
				num = 2;
			}
		}

		private static string GetText(BattleTextConfigData data, CNumericSkill skill, int numericSkillId, int textId, string kind, bool getEn)
		{
			if (textId != 0)
			{
				int num = 5;
				object obj3 = default;
				object obj = default;
				cfg.common.Text text3 = default;
				while (true)
				{
					object obj2;
					string text2;
					switch (num)
					{
					case 0:
						obj2 = obj3;
						if (obj2 == null)
						{
							obj = obj2;
							num = 4;
							break;
						}
						goto IL_0103;
					case 4:
						obj2 = string.Empty;
						goto IL_0103;
					case 6:
						Log.Error((string)(ZString.Format((string)("NumericSkill description: NumericSkill={0}, Kind={1}, TextID={2}, 文本不存在。"), (numericSkillId), (string)(kind), (textId))));
						return string.Empty;
					case 3:
						text2 = ((cfg.common.Text)(text3)).Zh;
						goto IL_00ea;
					default:
						text3 = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((textId));
						if (text3 == null)
						{
							num = 6;
						}
						else
						{
							num = (getEn ? 1 : 3);
						}
						break;
					case 1:
						text2 = ((cfg.common.Text)(text3)).En;
						goto IL_00ea;
					case 2:
						{
							string text = (string)obj;
							return NumericSkillDescription.ReplaceTemplate((BattleTextConfigData)(data), (CNumericSkill)(skill), (numericSkillId), (string)(text), (string)(kind), (textId));
						}
						IL_0103:
						obj = obj2;
						num = 2;
						break;
						IL_00ea:
						obj3 = text2;
						num = 0;
						break;
					}
				}
			}
			return string.Empty;
		}

		private unsafe static string ReplaceTemplate(BattleTextConfigData data, CNumericSkill skill, int numericSkillId, string template, string kind, int textId)
		{
			int num = 1;
			BattleTextReplaceResult battleTextReplaceResult = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					BattleTextReplaceError battleTextReplaceError = ((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Error;
					Log.Error((string)(ZString.Format((string)("NumericSkill description: NumericSkill={0}, Kind={1}, TextID={2}, PassiveSkill={3}/{4}, Code={5}, Address={6}, Position={7}, Length={8}: {9}"), (numericSkillId), (string)(kind), (textId), (((CNumericSkill)(skill)).PSkillID), (((CNumericSkill)(skill)).PSkillLevel), (BattleTextErrorCode)((int)((BattleTextReplaceError)(battleTextReplaceError)).Code), (string)(((BattleTextReplaceError)(battleTextReplaceError)).Address), (((BattleTextReplaceError)(battleTextReplaceError)).Position), (((BattleTextReplaceError)(battleTextReplaceError)).Length), (string)(((BattleTextReplaceError)(battleTextReplaceError)).Message))));
					return string.Empty;
				}
				default:
				{
					BattleReplacementMethods battleReplacementMethods = new BattleReplacementMethods(data, numericSkillId);
					battleTextReplaceResult = BattleNumericTextReplacer.ReplacePlaceholders((string)(template), (IBattleTextArgs)(battleReplacementMethods));
					num = ((!((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Success) ? 0 : 2);
					break;
				}
				case 2:
					return EscapeCharUtil.ToEscape((string)(((BattleTextReplaceResult*)((nint)(&battleTextReplaceResult)))->Text));
				}
			}
		}
	}
}
