namespace VGame.FunctionView
{
	public class EscapeCharUtil
	{
		public const string SELF_NAME = "selfname";

		public const string SP_NAME = "spname";

		public const string PRESSURE_SP = "pressure.sp";

		public const string PRESSURE_CH = "pressure.character";

		public const string STATE = "state";

		public const string HIGH_LIGHT = "highlight";

		public const string TPS = "tps";

		public const string VALUE = "value";

		public const string GET_TEXT = "text";

		public const string GET_ICON = "icon";

		public const string CHAR_NAME = "character";

		private static readonly Dictionary<string, Func<int, string>> _commands = new Dictionary<string, Func<int, string>>
		{
			["selfname"] = GetPlayerName,
			["spname"] = GetSpName,
			["pressure.sp"] = GetSpPressure,
			["pressure.character"] = GetCharPressure,
			["state"] = GetStateName,
			["highlight"] = GetHighLightName,
			["tps"] = GetTPSStr,
			["value"] = GetValueStr,
			["text"] = GetText,
			["icon"] = GetReplaceIcon,
			["character"] = GetCharcterName
		};

		public static string ToEscape(string text)
		{
			if (text != null)
			{
				int num = 2;
				List<KeyValuePair<string, string>> list2 = default;
				object obj3 = default;
				object obj2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						list2 = EscapeCharUtil.ParseToTupleArray((string)(text));
						if (list2 != null)
						{
							num = 3;
							continue;
						}
						goto IL_004a;
					case 3:
						if (list2.Count != 0)
						{
							num = 0;
							continue;
						}
						goto IL_004a;
					case 0:
						{
							string text2 = EscapeCharUtil.ReplaceWithIndex((string)(text));
							List<string> list = new List<string>();
							List<KeyValuePair<string, string>>.Enumerator enumerator = list2.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00af:
									num = 2;
									while (true)
									{
										object obj;
										string text3;
										switch (num)
										{
										case 0:
											goto IL_00b8;
										case 2:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0096;
											}
											num = 1;
											continue;
										default:
										{
											KeyValuePair<string, string> current = enumerator.Current;
											obj = current.Key;
											text3 = current.Value;
											if (text3 == null)
											{
												obj3 = text3;
												obj2 = obj;
												num = 3;
												continue;
											}
											break;
										}
										case 3:
											obj = obj2;
											text3 = "";
											break;
										}
										obj3 = text3;
										obj2 = obj;
										num = 0;
										continue;
										IL_00b8:
										object obj4 = obj2;
										string text4 = (string)obj3;
										string item = EscapeCharUtil.GetEscapeResult((string)(obj4), (string)(text4));
										list.Add(item);
										goto IL_00af;
										continue;
										end_IL_0096:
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
							switch (0)
							{
							default:
								text = EscapeCharUtil.ReplaceIndexByEscapeRes((string)(text2), (List<string>)(list));
								return text;
							}
						}
						IL_004a:
						return text;
					}
					if (text.Length != 0)
					{
						num = 1;
						continue;
					}
					break;
				}
			}
			return text;
		}

		public static string GetEscapeResult(string key, string param)
		{
			int num = 1;
			int arg = default;
			string result = default;
			Func<int, string> value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					arg = int.Parse(param);
					goto IL_0062;
				case 3:
					result = value(arg);
					break;
				case 0:
					if (param.Length > 0)
					{
						num = 4;
						continue;
					}
					goto IL_0062;
				case 2:
					if (_commands.TryGetValue(key, out value))
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						result = "";
						arg = 0;
						if (param != null)
						{
							num = 0;
							continue;
						}
						goto IL_0062;
					}
					IL_0062:
					num = 2;
					continue;
				}
				break;
			}
			return result;
		}

		public static string GetPlayerName(int param)
		{
			int num = 4;
			PlayerComponent playerComponent = default;
			Scene scene = default;
			object value = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 2:
					return ((PlayerComponent)(playerComponent)).Name;
				case 0:
					obj3 = ((PlayerComponent)(playerComponent)).Name;
					goto IL_00b3;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 1;
					}
					else
					{
						scene = clientScene;
						num = 5;
					}
					break;
				}
				case 5:
					obj = ((Entity)(scene)).PlayerComp();
					goto IL_00a7;
				case 6:
					if (!string.IsNullOrEmpty((string)value))
					{
						num = 2;
						break;
					}
					return "[玩家名称]";
				case 3:
					playerComponent = (PlayerComponent)obj2;
					if (playerComponent == null)
					{
						obj3 = null;
						goto IL_00b3;
					}
					num = 0;
					break;
				case 1:
					{
						obj = null;
						goto IL_00a7;
					}
					IL_00b3:
					value = obj3;
					num = 6;
					break;
					IL_00a7:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		public static string GetSpName(int param)
		{
			IStoryDataProvider storyDataProvider = default;
			IPCharacterEnum iPCharacterEnum = default;
						goto __obf_state_371_default;
			__obf_state_371_default:
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider != null)
				{
					goto __obf_state_371_1;
				}
				return "";
			__obf_state_371_0:
				return ((IStoryDataProvider)(storyDataProvider)).GetCharacterNameByIP((IPCharacterEnum)((int)iPCharacterEnum));
			__obf_state_371_1:
				iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((param));
				if (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum)))
				{
					goto __obf_state_371_0;
				}
				return "";


		}

		public static string GetCharcterName(int param)
		{
			IStoryDataProvider storyDataProvider = default;
			IPCharacterEnum iPCharacterEnum = default;
						goto __obf_state_372_default;
			__obf_state_372_2:
				return ((IStoryDataProvider)(storyDataProvider)).GetCharacterNameByIP((IPCharacterEnum)((int)iPCharacterEnum));
			__obf_state_372_default:
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider != null)
				{
					goto __obf_state_372_0;
				}
				return "";
			__obf_state_372_0:
				iPCharacterEnum = (IPCharacterEnum)param;
				if (!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum)))
				{
					return "";
				}
				goto __obf_state_372_2;


		}

		public static string GetTPSStr(int param)
		{
			int num = 2;
			cfg.common.Text text = default;
			int num2 = default;
			PlayerComponent playerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					text = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((num2));
					if (text != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					playerComponent = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
					if (playerComponent != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					num2 = 200004;
					goto IL_00c5;
				case 1:
					num2 = 200003;
					goto IL_00c5;
				case 5:
					return ((cfg.common.Text)(text)).Zh;
				case 3:
					{
						num2 = 0;
						switch (((PlayerComponent)(playerComponent)).Gender)
						{
						case EnumGenderType.EGenderTypePrivate:
							return "ta";
						case EnumGenderType.EGenderTypeFemale:
							num = 0;
							continue;
						case EnumGenderType.EGenderTypeMale:
							num = 1;
							continue;
						}
						goto IL_00c5;
					}
					IL_00c5:
					num = 4;
					continue;
				}
				break;
			}
			return "ta";
		}

		public static string GetValueStr(int param)
		{
			return param.ToString();
		}

		public static string GetText(int param)
		{
			int num = 0;
			cfg.common.Text text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((param));
					if (text != null)
					{
						break;
					}
					return "";
				case 1:
					return ((cfg.common.Text)(text)).Zh;
				}
				num = 1;
			}
		}

		public static string GetReplaceIcon(int param)
		{
			return ZString.Format((string)("<sprite={0}>"), (param));
		}

		public static string GetSpPressure(int param)
		{
			IStoryDataProvider storyDataProvider = default;
			IPCharacterEnum iPCharacterEnum = default;
						goto __obf_state_373_default;
			__obf_state_373_default:
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider != null)
				{
					goto __obf_state_373_1;
				}
				return "";
			__obf_state_373_1:
				iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((param));
				if (!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum)))
				{
					return "";
				}
				goto __obf_state_373_2;
			__obf_state_373_2:
				return ((IStoryDataProvider)(storyDataProvider)).GetCharacterPressureByIP((IPCharacterEnum)((int)iPCharacterEnum)).ToString();


		}

		public static string GetCharPressure(int param)
		{
			IStoryDataProvider storyDataProvider = default;
			IPCharacterEnum iPCharacterEnum = default;
						goto __obf_state_374_default;
			__obf_state_374_1:
				return ((IStoryDataProvider)(storyDataProvider)).GetCharacterPressureByIP((IPCharacterEnum)((int)iPCharacterEnum)).ToString();
			__obf_state_374_default:
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider != null)
				{
					goto __obf_state_374_0;
				}
				return "";
			__obf_state_374_0:
				iPCharacterEnum = (IPCharacterEnum)param;
				if (!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum)))
				{
					return "";
				}
				goto __obf_state_374_1;


		}

		public static string GetStateName(int param)
		{
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			cfg.common.Text text = default;
						goto __obf_state_375_default;
			__obf_state_375_1:
				{
					int num2 = ((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).NameTextID;
					text = ((TbText)(((Tables)(CfgManager.tables)).TbText)).Get((num2));
					if (text != null)
					{
						goto __obf_state_375_2;
					}
					return "";
				}
			__obf_state_375_default:
				cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((param));
				if (cCultivationStatus == null)
				{
					return "";
				}
				goto __obf_state_375_1;
			__obf_state_375_2:
				return ((cfg.common.Text)(text)).Zh;


		}

		public static string GetHighLightName(int param)
		{
			int num = 1;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((PassiveSkill)(passiveSkill)).Type != (EPSkillType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						return "";
					}
					num = 2;
					continue;
				case 2:
					return ((PassiveSkill)(passiveSkill)).Name;
				}
				passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((param), (ExprUtility.Xor((-2097817526), (-2097817525))));
				if (passiveSkill != null)
				{
					num = 0;
					continue;
				}
				return "";
			}
		}

		public static List<KeyValuePair<string, string>> ParseToTupleArray(string input)
		{
			switch (0)
			{
			default:
			{
				List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
				IEnumerator enumerator = Regex.Matches((string)(input), (string)("\\{([^}:]*)(?::([^}]*))?\\}")).GetEnumerator();
				try
				{
					Match match = default;
					string value = default;
					object obj2 = default;
					string key = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							object obj;
							switch (num)
							{
							case 4:
								obj = ((Capture)(((GroupCollection)(((Match)(match)).Groups))[(2)])).Value;
								goto IL_017a;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								return list;
							default:
								match = (Match)enumerator.Current;
								if (((Group)(match)).Success)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								value = (string)obj2;
								if (_commands.ContainsKey(key))
								{
									num = 1;
									continue;
								}
								break;
							case 0:
								key = ((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value;
								if (!((Group)(((GroupCollection)(((Match)(match)).Groups))[(2)])).Success)
								{
									obj = null;
									goto IL_017a;
								}
								num = 4;
								continue;
							case 1:
								{
									list.Add(new KeyValuePair<string, string>(key, value));
									break;
								}
								IL_017a:
								obj2 = obj;
								num = 2;
								continue;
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
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
		}

		public static string ReplaceWithIndex(string input)
		{
			int index = ExprUtility.Multiply((-1691519837), (0));
			return Regex.Replace((string)(input), (string)("\\{([^}:]*)(?::([^}]*))?\\}"), (MatchEvaluator)((MatchEvaluator)((Match match) =>
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = (_commands.ContainsKey(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value) ? 1 : 0);
						break;
					case 1:
					{
						int num2 = index;
						index = num2 + (1);
						return $"<{num2}>";
					}
					case 0:
						return ZString.Concat((string)("{"), (string)(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value.ToString()), (string)("}"));
					}
				}
			})));
		}

		public static string ReplaceIndexByEscapeRes(string input, List<string> escapeRes)
		{
			int num = 15;
			int num2 = default;
			int num3 = default;
			StringBuilder stringBuilder = default;
			int result = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (char.IsDigit(input[num2 + (1)]))
					{
						num = 18;
						break;
					}
					goto IL_0216;
				case 7:
					num = ((num2 < input.Length) ? 17 : 1);
					break;
				case 12:
					if (input[num3] == 62)
					{
						num = 2;
						break;
					}
					goto IL_0216;
				case 10:
					stringBuilder = new StringBuilder();
					num2 = 0;
					goto IL_00c5;
				case 5:
					if (num3 < input.Length)
					{
						num = 12;
						break;
					}
					goto IL_0216;
				case 11:
					if (!char.IsDigit(input[num3]))
					{
						goto IL_0109;
					}
					num = 16;
					break;
				case 16:
					num3 += 1;
					goto IL_0196;
				case 14:
					if (result >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_0216;
				case 9:
					if (input[num2] == 60)
					{
						num = 8;
						break;
					}
					goto IL_0216;
				case 13:
					if (num3 < input.Length)
					{
						num = 11;
						break;
					}
					goto IL_0109;
				case 3:
					stringBuilder.Append(input[num2]);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c5;
				case 2:
					if (int.TryParse(input.AsSpan(num4, num3 - num4), out result))
					{
						num = 14;
						break;
					}
					goto IL_0216;
				case 4:
					stringBuilder.Append(escapeRes[result]);
					num2 = ExprUtility.Add((num3), (1));
					goto IL_00c5;
				case 18:
					num4 = num2 + (1);
					num3 = num4;
					goto IL_0196;
				default:
					if (!string.IsNullOrEmpty(input) && escapeRes != null)
					{
						num = 0;
						break;
					}
					goto IL_015a;
				case 6:
					if (result < escapeRes.Count)
					{
						num = 4;
						break;
					}
					goto IL_0216;
				case 0:
					if (escapeRes.Count != 0)
					{
						num = 10;
						break;
					}
					goto IL_015a;
				case 17:
					if (num2 < ExprUtility.Subtract((input.Length), (2)))
					{
						num = 9;
						break;
					}
					goto IL_0216;
				case 1:
					{
						return stringBuilder.ToString();
					}
					IL_0109:
					num = 5;
					break;
					IL_015a:
					return input;
					IL_00c5:
					num = 7;
					break;
					IL_0216:
					num = 3;
					break;
					IL_0196:
					num = 13;
					break;
				}
			}
		}
	}
}
