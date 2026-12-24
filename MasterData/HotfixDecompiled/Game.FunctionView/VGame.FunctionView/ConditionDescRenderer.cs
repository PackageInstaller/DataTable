namespace VGame.FunctionView
{
	public static class ConditionDescRenderer
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public ConditionDescContext ctx;

			internal string <RenderTemplate>b__0(Match match)
			{
				int num = 0;
				object result = default;
				while (true)
				{
					string text;
					switch (num)
					{
					case 1:
						text = ((Capture)(match)).Value;
						goto IL_007e;
					default:
						text = ConditionDescRenderer.EvaluateExpression((string)(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value.Trim()), (ConditionDescContext)(ctx));
						if (text == null)
						{
							result = text;
							num = 1;
							break;
						}
						goto IL_007e;
					case 2:
						{
							return (string)result;
						}
						IL_007e:
						result = text;
						num = 2;
						break;
					}
				}
			}
		}

		private static readonly Regex PlaceholderRegex = new Regex("\\{([^{}]+)\\}", (RegexOptions)8);

		private static Dictionary<string, string> _byType;

		private static void EnsureIndex()
		{
			if (_byType != null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				_byType = new Dictionary<string, string>();
				List<CConditionDescByType>.Enumerator enumerator = ((TbConditionDescByType)(((Tables)(CfgManager.tables)).TbConditionDescByType)).DataList.GetEnumerator();
				try
				{
					CConditionDescByType current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								_byType[((CConditionDescByType)(current)).ConditionType] = ((CConditionDescByType)(current)).DescTemplate;
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							default:
								current = enumerator.Current;
								if (!string.IsNullOrEmpty(((CConditionDescByType)(current)).ConditionType))
								{
									num = 2;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static string RenderDesc(CultivationConditionBase condition)
		{
			ConditionDescContext conditionDescContext = default;
			string value = default;
						goto __obf_state_370_default;
			__obf_state_370_default:
				conditionDescContext = ConditionDescContext.Normalize((CultivationConditionBase)(condition));
				if (!string.IsNullOrEmpty(((ConditionDescContext)(conditionDescContext)).ConditionType))
				{
					goto __obf_state_370_3;
				}
				return "暂无描述";
			__obf_state_370_4:
				Log.LogWarning((string)("[ConditionDesc] 缺少模板: {0}"), (string)(((ConditionDescContext)(conditionDescContext)).ConditionType));
				return "暂无描述";
			__obf_state_370_3:
				ConditionDescRenderer.EnsureIndex();
				if (_byType.TryGetValue(((ConditionDescContext)(conditionDescContext)).ConditionType, out value))
				{
					goto __obf_state_370_0;
				}
				goto IL_0058;
			__obf_state_370_0:
				if (!string.IsNullOrEmpty(value))
				{
					goto __obf_state_370_1;
				}
				goto IL_0058;
			__obf_state_370_1:
				{
					return ConditionDescRenderer.RenderTemplate((string)(value), (ConditionDescContext)(conditionDescContext));
				}
			IL_0058:
				goto __obf_state_370_4;


		}

		public static void RenderDescList(List<CultivationConditionBase> conditions, List<string> output)
		{
			if (output == null || conditions == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<CultivationConditionBase>.Enumerator enumerator = conditions.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						CultivationConditionBase current = enumerator.Current;
						output.Add(ConditionDescRenderer.RenderDesc((CultivationConditionBase)(current)));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static string RenderTemplate(string template, ConditionDescContext ctx)
		{
			int num = 1;
			<>c__DisplayClass5_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass5_0();
					obj.ctx = ctx;
					if (string.IsNullOrEmpty(template))
					{
						return string.Empty;
					}
					break;
				case 0:
					return ((Regex)(PlaceholderRegex)).Replace((string)(template), (MatchEvaluator)(new MatchEvaluator(obj.<RenderTemplate>b__0)));
				}
				num = 0;
			}
		}

		private static string EvaluateExpression(string expr, ConditionDescContext ctx)
		{
			int num = 3;
			string text = default;
			object obj2 = default;
			object obj = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((!expr.StartsWith("condition.", (StringComparison)ExprUtility.Add((2018297415), (-2018297411)))) ? 9 : 7);
					break;
				case 4:
					Log.LogError((string)("[ConditionDesc] 字段不存在: {0}"), (string)(text));
					return null;
				case 5:
					return obj2.ToString();
				case 2:
					Log.LogError((string)("[ConditionDesc] 字段不存在: {0}"), (string)(expr));
					return null;
				case 8:
					obj = ((ConditionDescContext)(ctx)).ResolvePath((string)(text));
					goto IL_014a;
				case 0:
					text2 = expr.Substring(0, num2);
					text = expr.Substring(num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
					num = ((text == "condition") ? 1 : 8);
					break;
				case 1:
					obj = ((ConditionDescContext)(ctx)).SourceCondition;
					goto IL_014a;
				case 10:
					return ConditionDescResolverRegistry.Resolve((string)(text2), (ConditionDescContext)(ctx), (obj));
				case 7:
					obj2 = ((ConditionDescContext)(ctx)).ResolvePath((string)(expr));
					num = ((obj2 == null) ? 2 : 5);
					break;
				default:
					num2 = expr.IndexOf((char)ExprUtility.Multiply((1449687789), (-2044524574)));
					num = ((num2 > 0) ? 0 : 6);
					break;
				case 9:
					{
						Log.LogError((string)("[ConditionDesc] 非法占位符: {0}"), (string)(expr));
						return null;
					}
					IL_014a:
					num = ((obj == null) ? 4 : 10);
					break;
				}
			}
		}
	}
}
