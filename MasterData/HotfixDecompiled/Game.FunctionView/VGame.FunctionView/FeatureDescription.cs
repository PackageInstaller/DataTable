namespace VGame.FunctionView
{
	public static class FeatureDescription
	{
		private const int LogicHintWithTotalTextId = 201040;

		private const int LogicHintTextId = 201041;

		public static string GetText(CFeature feature, string template, FP? totalLogic = null)
		{
			int num = ((feature == null) ? 2 : 1);
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					num3 = ((CFeature)(feature)).PSkillID;
					break;
				case 0:
					return PassiveDescription.GetText((num2), (1), (string)(template), (totalLogic));
				}
				num2 = num3;
				num = 0;
			}
		}

		public unsafe static string GetText(CFeature feature, string template, FP? totalLogic, out bool scalesWithLogic)
		{
			int num = ((feature != null) ? 1 : 0);
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					num3 = 0;
					break;
				case 1:
					num3 = ((CFeature)(feature)).PSkillID;
					break;
				case 2:
					return PassiveDescription.GetText((num2), (1), (string)(template), (totalLogic), (((byte)(1))) != 0, out scalesWithLogic);
				}
				num2 = num3;
				num = 2;
			}
		}

		public unsafe static string GetTextWithLogicHint(CFeature feature, string template, FP? totalLogic = null)
		{
			int num = 0;
			string text = default;
			string text2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ZString.Concat((string)(text), (string)("\n"), (string)(text2));
				}
				text2 = FeatureDescription.GetText((CFeature)(feature), (string)(template), (totalLogic), out *(bool*)((UIntPtr)(&flag)));
				text = FeatureDescription.GetLogicHint((totalLogic), ((flag ? ((byte)1) : ((byte)0))) != 0);
				if (!string.IsNullOrEmpty(text))
				{
					num = 1;
					continue;
				}
				return text2;
			}
		}

		public static string GetCoreBoxTipTemplate(CFeature feature)
		{
			int num = 1;
			string text = default;
			int num3 = default;
			List<CConditionTask> list = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0146;
				case 6:
				{
					string text2 = ((CFeature)(feature)).EffectCondiDesc.Replace(" <重点色2>", "<重点色2>").Replace("<End> ", "<End>");
					text = ZString.Concat((string)(text), (string)("\n（"), (string)(text2), (string)("）"));
					break;
				}
				default:
					text = ((CFeature)(feature)).Desc;
					if (!string.IsNullOrEmpty(text))
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (num3 != 0)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					if (!string.IsNullOrEmpty(((CFeature)(feature)).EffectCondiDesc))
					{
						num = 6;
						continue;
					}
					break;
				case 4:
				{
					text = ZString.Concat((string)(((CFeature)(feature)).Name), (string)("\n"), (string)(text));
					List<CConditionTask> list2 = ((CFeature)(feature)).ConditionList;
					if (list2 == null)
					{
						list = list2;
						num = 3;
					}
					else
					{
						list = list2;
						num = 0;
					}
					continue;
				}
				case 0:
					{
						num2 = ((list.Count > 0) ? 1 : 0);
						goto IL_0146;
					}
					IL_0146:
					num3 = num2;
					num = 2;
					continue;
				}
				break;
			}
			return text;
		}

		public static string GetLogicHint(FP? totalLogic, bool scalesWithLogic)
		{
			if (scalesWithLogic)
			{
								goto __obf_state_376_default;
				__obf_state_376_2:
					return Lang.GetText((201041), (((byte)(0))) != 0);
				__obf_state_376_3:
					if (!(totalLogic.Value) == (FP.Zero))
					{
						goto __obf_state_376_0;
					}
					goto IL_005e;
				__obf_state_376_default:
					if (totalLogic.HasValue)
					{
						goto __obf_state_376_3;
					}
					goto IL_005e;
				__obf_state_376_0:
					{
						string text = ZString.Format((string)("<color=#FFFB50>{0}</color>"), (totalLogic.Value));
						return ZString.Format((string)(Lang.GetText((201040), (((byte)(0))) != 0)), (string)(text));
					}
				IL_005e:
					goto __obf_state_376_2;


			}
			return string.Empty;
		}
	}
}
