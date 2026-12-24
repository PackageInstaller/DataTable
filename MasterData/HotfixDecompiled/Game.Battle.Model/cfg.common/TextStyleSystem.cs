namespace cfg.common
{
	public static class TextStyleSystem
	{
		public static string ToStyle(this string text, ETextStyle style, bool replaceDefault = true)
		{
			int num;
			if (replaceDefault)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0046;
			IL_0046:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				text = ((cfg.common.ETextStyle)((int)style)).ReplaceColor((string)(text));
				return text;
			}
			text = ZString.Concat((string)("<color="), (string)(((cfg.common.ETextStyle)((int)style)).DefaultColor()), (string)(">"), (string)(text), (string)("</color>"));
			goto IL_0046;
		}

		public static string DefaultColor(this ETextStyle style)
		{
			return ((TextStyle)(((TbTextStyle)(((Tables)(CfgManager.tables)).TbTextStyle)).GetOrDefault((cfg.common.ETextStyle)((int)style)))).DefaultColor;
		}

		public static string ReplaceColor(this ETextStyle style, string text)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, string>.Enumerator enumerator = ((TextStyle)(((TbTextStyle)(((Tables)(CfgManager.tables)).TbTextStyle)).GetOrDefault((cfg.common.ETextStyle)(0)))).TextMapping.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0075:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_005b;
							}
							KeyValuePair<string, string> current = enumerator.Current;
							text = text.Replace(current.Key, current.Value, (StringComparison)5);
							goto IL_0075;
							continue;
							end_IL_005b:
							break;
						}
						break;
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
				if (style != ETextStyle.Common)
				{
					switch (0)
					{
					}
					enumerator = ((TextStyle)(((TbTextStyle)(((Tables)(CfgManager.tables)).TbTextStyle)).GetOrDefault((cfg.common.ETextStyle)((int)style)))).TextMapping.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0171:
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0132;
								}
								KeyValuePair<string, string> current2 = enumerator.Current;
								text = text.Replace(current2.Key, current2.Value, (StringComparison)5);
								goto IL_0171;
								continue;
								end_IL_0132:
								break;
							}
							break;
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
				return text;
			}
			}
		}
	}
}
