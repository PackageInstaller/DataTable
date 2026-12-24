namespace Game.Base.UniScript.CanvasCore
{
	public static class BlackboardEditorConfigManager
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<KeyValuePair<string, string>, BlackboardValue> <>9__11_0;

			public static Func<KeyValuePair<string, string>, BlackboardValue> <>9__22_0;

			public static Func<BlackboardValue, bool> <>9__22_1;

			public static Func<BlackboardValue, bool> <>9__23_0;

			internal BlackboardValue <Save>b__11_0(KeyValuePair<string, string> kvp)
			{
				int num = 1;
				BlackboardValue blackboardValue4 = default;
				BlackboardValue blackboardValue6 = default;
				string value = default;
				BlackboardValue blackboardValue = default;
				BlackboardValue blackboardValue2 = default;
				object paramType = default;
				while (true)
				{
					BlackboardValue blackboardValue3;
					BlackboardValue blackboardValue5;
					object obj;
					switch (num)
					{
					case 0:
						blackboardValue3 = blackboardValue4;
						blackboardValue5 = blackboardValue6;
						obj = value;
						goto IL_007b;
					case 3:
						blackboardValue3 = blackboardValue4;
						blackboardValue5 = blackboardValue6;
						obj = null;
						goto IL_007b;
					case 2:
						{
							BlackboardValue result = blackboardValue;
							blackboardValue2.paramType = (string)paramType;
							return result;
						}
						IL_007b:
						paramType = obj;
						blackboardValue2 = blackboardValue5;
						blackboardValue = blackboardValue3;
						num = 2;
						continue;
					}
					BlackboardValue blackboardValue7 = new BlackboardValue
					{
						displayName = kvp.Value,
						bbName = kvp.Key
					};
					if (!BlackboardParamTypes.TryGetValue(kvp.Key, out value))
					{
						blackboardValue6 = blackboardValue7;
						blackboardValue4 = blackboardValue7;
						num = 3;
					}
					else
					{
						blackboardValue6 = blackboardValue7;
						blackboardValue4 = blackboardValue7;
						num = 0;
					}
				}
			}

			internal BlackboardValue <GetAllConfigList>b__22_0(KeyValuePair<string, string> kvp)
			{
				int num = 2;
				BlackboardValue blackboardValue4 = default;
				BlackboardValue blackboardValue6 = default;
				string value = default;
				BlackboardValue blackboardValue = default;
				BlackboardValue blackboardValue2 = default;
				object paramType = default;
				while (true)
				{
					BlackboardValue blackboardValue3;
					BlackboardValue blackboardValue5;
					object obj;
					switch (num)
					{
					case 0:
						blackboardValue3 = blackboardValue4;
						blackboardValue5 = blackboardValue6;
						obj = null;
						goto IL_007b;
					case 1:
						blackboardValue3 = blackboardValue4;
						blackboardValue5 = blackboardValue6;
						obj = value;
						goto IL_007b;
					case 3:
						{
							BlackboardValue result = blackboardValue;
							blackboardValue2.paramType = (string)paramType;
							return result;
						}
						IL_007b:
						paramType = obj;
						blackboardValue2 = blackboardValue5;
						blackboardValue = blackboardValue3;
						num = 3;
						continue;
					}
					BlackboardValue blackboardValue7 = new BlackboardValue
					{
						bbName = kvp.Key,
						displayName = kvp.Value
					};
					if (!BlackboardParamTypes.TryGetValue(kvp.Key, out value))
					{
						blackboardValue6 = blackboardValue7;
						blackboardValue4 = blackboardValue7;
						num = 0;
					}
					else
					{
						blackboardValue6 = blackboardValue7;
						blackboardValue4 = blackboardValue7;
						num = 1;
					}
				}
			}

			internal bool <GetAllConfigList>b__22_1(BlackboardValue x)
			{
				return (string.IsNullOrEmpty(x.bbName) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}

			internal bool <GetTemplateConfigList>b__23_0(BlackboardValue x)
			{
				return (BlackboardEditorConfigManager.IsDefaultVariableName((string)(x.bbName)) ? 1 : 0) == 0;
			}
		}

		public static readonly string ConfigPath = GameCfgPath.Key((string)(GameCfgPath.Temp((string)("BlackboardEditorConfig.json"))));

		public const string DefaultVariableName = "NewValue";

		private static readonly Dictionary<string, string> BlackboardConfigs = new Dictionary<string, string>();

		private static readonly Dictionary<string, string> BlackboardParamTypes = new Dictionary<string, string>();

		private static bool _initialized;

		private static BlackboardEditorConfig _config;

		public static void Init()
		{
			if (!_initialized)
			{
				switch (0)
				{
				}
				BlackboardEditorConfigManager.Load();
			}
		}

		public static void Release()
		{
			BlackboardEditorConfigManager.Save();
			_initialized = (byte)(0) != 0;
			BlackboardConfigs.Clear();
			BlackboardParamTypes.Clear();
			_config = null;
		}

		public static void Reload()
		{
			_initialized = (byte)(0) != 0;
			BlackboardEditorConfigManager.Load();
		}

		private static void Load()
		{
			switch (0)
			{
			}
			BlackboardConfigs.Clear();
			BlackboardParamTypes.Clear();
			try
			{
				int num = 1;
				BlackboardEditorConfig blackboardEditorConfig = default;
				object obj3 = default;
				Dictionary<string, string> dictionary2 = default;
				object obj2 = default;
				BlackboardValue current = default;
				object value = default;
				while (true)
				{
					object obj4;
					switch (num)
					{
					case 5:
						obj4 = blackboardEditorConfig.commonBlackboardValues;
						goto IL_00ce;
					case 0:
					{
						_config = JSONSerializer.Deserialize<BlackboardEditorConfig>((string)(File.ReadAllText(ConfigPath)));
						BlackboardEditorConfig config = _config;
						if (config == null)
						{
							blackboardEditorConfig = config;
							num = 2;
						}
						else
						{
							blackboardEditorConfig = config;
							num = 5;
						}
						break;
					}
					default:
						if (File.Exists(ConfigPath))
						{
							num = 0;
							break;
						}
						BlackboardEditorConfigManager.CreateDefaultConfig();
						return;
					case 4:
						if (obj3 != null)
						{
							num = 3;
							break;
						}
						return;
					case 2:
						obj4 = null;
						goto IL_00ce;
					case 3:
						{
							List<BlackboardValue>.Enumerator enumerator = _config.commonBlackboardValues.GetEnumerator();
							try
							{
								while (true)
								{
									IL_017b:
									num = 2;
									while (true)
									{
										Dictionary<string, string> dictionary;
										object obj;
										string text;
										switch (num)
										{
										case 1:
											dictionary = dictionary2;
											obj = obj2;
											text = current.bbName;
											goto IL_01ad;
										case 2:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00f3;
											}
											num = 4;
											continue;
										default:
											current = enumerator.Current;
											if (!string.IsNullOrEmpty(current.bbName))
											{
												num = 3;
												continue;
											}
											break;
										case 0:
											dictionary2[(string)obj2] = (string)value;
											BlackboardParamTypes[current.bbName] = current.paramType;
											break;
										case 3:
											{
												dictionary = BlackboardConfigs;
												obj = current.bbName;
												text = current.displayName;
												if (text == null)
												{
													value = text;
													obj2 = obj;
													dictionary2 = dictionary;
													num = 1;
													continue;
												}
												goto IL_01ad;
											}
											IL_01ad:
											value = text;
											obj2 = obj;
											dictionary2 = dictionary;
											num = 0;
											continue;
										}
										goto IL_017b;
										continue;
										end_IL_00f3:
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
							}
							_initialized = (byte)(1) != 0;
							return;
						}
						IL_00ce:
						obj3 = obj4;
						num = 4;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Log.Error((Exception)(ex));
				BlackboardEditorConfigManager.CreateDefaultConfig();
			}
		}

		private static void CreateDefaultConfig()
		{
			switch (0)
			{
			default:
			{
				_config = new BlackboardEditorConfig
				{
					commonBlackboardValues = new List<BlackboardValue>
					{
						new BlackboardValue
						{
							displayName = "displayName",
							bbName = "bbName"
						}
					}
				};
				BlackboardEditorConfigManager.Save();
				_initialized = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				List<BlackboardValue>.Enumerator enumerator = _config.commonBlackboardValues.GetEnumerator();
				try
				{
					Dictionary<string, string> dictionary2 = default;
					object obj2 = default;
					object value = default;
					BlackboardValue current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							Dictionary<string, string> dictionary;
							object obj;
							string text;
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 4:
								dictionary2[(string)obj2] = (string)value;
								BlackboardParamTypes[current.bbName] = current.paramType;
								break;
							case 1:
								dictionary = BlackboardConfigs;
								obj = current.bbName;
								text = current.displayName;
								if (text == null)
								{
									value = text;
									obj2 = obj;
									dictionary2 = dictionary;
									num = 3;
									continue;
								}
								goto IL_013f;
							default:
								current = enumerator.Current;
								if (!string.IsNullOrEmpty(current.bbName))
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								{
									dictionary = dictionary2;
									obj = obj2;
									text = current.bbName;
									goto IL_013f;
								}
								IL_013f:
								value = text;
								obj2 = obj;
								dictionary2 = dictionary;
								num = 4;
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static void Save()
		{
			if (_config == null)
			{
				_config = new BlackboardEditorConfig();
			}
			int num = 1;
			BlackboardEditorConfig blackboardEditorConfig = default;
			Dictionary<string, string> dictionary = default;
			Func<KeyValuePair<string, string>, BlackboardValue> func = default;
			while (true)
			{
				BlackboardEditorConfig blackboardEditorConfig2;
				Dictionary<string, string> dictionary2;
				Func<KeyValuePair<string, string>, BlackboardValue> func2;
				switch (num)
				{
				case 0:
					blackboardEditorConfig2 = blackboardEditorConfig;
					dictionary2 = dictionary;
					func2 = (<>c.<>9__11_0 = (KeyValuePair<string, string> kvp) =>
					{
						int num2 = 1;
						BlackboardValue blackboardValue5 = default;
						BlackboardValue blackboardValue4 = default;
						string value = default;
						BlackboardValue blackboardValue = default;
						BlackboardValue blackboardValue2 = default;
						object paramType = default;
						while (true)
						{
							BlackboardValue blackboardValue6;
							BlackboardValue blackboardValue7;
							object obj;
							switch (num2)
							{
							case 0:
								blackboardValue6 = blackboardValue5;
								blackboardValue7 = blackboardValue4;
								obj = value;
								goto IL_007b;
							case 3:
								blackboardValue6 = blackboardValue5;
								blackboardValue7 = blackboardValue4;
								obj = null;
								goto IL_007b;
							default:
							{
								BlackboardValue blackboardValue3 = new BlackboardValue
								{
									displayName = kvp.Value,
									bbName = kvp.Key
								};
								if (!BlackboardParamTypes.TryGetValue(kvp.Key, out value))
								{
									blackboardValue4 = blackboardValue3;
									blackboardValue5 = blackboardValue3;
									num2 = 3;
								}
								else
								{
									blackboardValue4 = blackboardValue3;
									blackboardValue5 = blackboardValue3;
									num2 = 0;
								}
								break;
							}
							case 2:
								{
									BlackboardValue result = blackboardValue;
									blackboardValue2.paramType = (string)paramType;
									return result;
								}
								IL_007b:
								paramType = obj;
								blackboardValue2 = blackboardValue7;
								blackboardValue = blackboardValue6;
								num2 = 2;
								break;
							}
						}
					});
					goto IL_0074;
				default:
					blackboardEditorConfig2 = _config;
					dictionary2 = BlackboardConfigs;
					func2 = <>c.<>9__11_0;
					if (func2 == null)
					{
						func = func2;
						dictionary = dictionary2;
						blackboardEditorConfig = blackboardEditorConfig2;
						num = 0;
						break;
					}
					goto IL_0074;
				case 2:
					{
						blackboardEditorConfig.commonBlackboardValues = ((IEnumerable<BlackboardValue>)(((IEnumerable<KeyValuePair<string, string>>)(dictionary)).Select((Func<KeyValuePair<string, string>, BlackboardValue>)(func)))).ToList();
						JSONSerializer.SerializeToFile((string)(ConfigPath), (Type)(_config.GetType()), (_config), (((byte)(0))) != 0, (((byte)(1))) != 0);
						return;
					}
					IL_0074:
					func = func2;
					dictionary = dictionary2;
					blackboardEditorConfig = blackboardEditorConfig2;
					num = 2;
					break;
				}
			}
		}

		public static List<string> GetAvailableVariableNames()
		{
			if (!_initialized)
			{
				BlackboardEditorConfigManager.Init();
			}
			return 0 switch
			{
				_ => ((IEnumerable<string>)(BlackboardConfigs.Keys)).ToList(), 
			};
		}

		public static List<string> GetAvailableDisplayNames()
		{
			if (!_initialized)
			{
				BlackboardEditorConfigManager.Init();
			}
			return 0 switch
			{
				_ => ((IEnumerable<string>)(BlackboardConfigs.Values)).ToList(), 
			};
		}

		public static bool TryGetDisplayName(string bbName, out string displayName)
		{
			BlackboardEditorConfigManager.Load();
			return BlackboardConfigs.TryGetValue(bbName, out displayName);
		}

		public unsafe static string GetDisplayName(string bbName)
		{
			switch (0)
			{
			default:
			{
				string result = default;
				if (BlackboardEditorConfigManager.TryGetDisplayName((string)(bbName), out *(string*)((UIntPtr)(&result))))
				{
					return result;
				}
				return bbName;
			}
			}
		}

		public static void AddOrUpdateConfig(string bbName, string displayName)
		{
			int num = 3;
			object value = default;
			object obj = default;
			Dictionary<string, string> dictionary = default;
			while (true)
			{
				Dictionary<string, string> dictionary2;
				object obj2;
				string text;
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(bbName))
					{
						return;
					}
					num = 0;
					break;
				case 0:
					dictionary2 = BlackboardConfigs;
					obj2 = bbName;
					text = displayName;
					if (text == null)
					{
						value = text;
						obj = obj2;
						dictionary = dictionary2;
						num = 1;
						break;
					}
					goto IL_0057;
				case 1:
					dictionary2 = dictionary;
					obj2 = obj;
					text = bbName;
					goto IL_0057;
				case 2:
					{
						dictionary[(string)obj] = (string)value;
						BlackboardEditorConfigManager.Save();
						return;
					}
					IL_0057:
					value = text;
					obj = obj2;
					dictionary = dictionary2;
					num = 2;
					break;
				}
			}
		}

		public static void AddOrUpdateConfig(string bbName, string displayName, string paramType)
		{
			int num = 2;
			object value = default;
			object obj = default;
			Dictionary<string, string> dictionary = default;
			while (true)
			{
				Dictionary<string, string> dictionary2;
				object obj2;
				string text;
				switch (num)
				{
				case 0:
					dictionary2 = BlackboardConfigs;
					obj2 = bbName;
					text = displayName;
					if (text == null)
					{
						value = text;
						obj = obj2;
						dictionary = dictionary2;
						num = 3;
						break;
					}
					goto IL_0057;
				default:
					if (string.IsNullOrEmpty(bbName))
					{
						return;
					}
					num = 0;
					break;
				case 3:
					dictionary2 = dictionary;
					obj2 = obj;
					text = bbName;
					goto IL_0057;
				case 1:
					{
						dictionary[(string)obj] = (string)value;
						BlackboardParamTypes[bbName] = paramType;
						BlackboardEditorConfigManager.Save();
						return;
					}
					IL_0057:
					value = text;
					obj = obj2;
					dictionary = dictionary2;
					num = 1;
					break;
				}
			}
		}

		public static void RemoveConfig(string bbName)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					BlackboardParamTypes.Remove(bbName);
					BlackboardEditorConfigManager.Save();
					return;
				}
				if (BlackboardConfigs.Remove(bbName))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static bool ContainsVariable(string bbName)
		{
			if (!_initialized)
			{
				BlackboardEditorConfigManager.Init();
			}
			return 0 switch
			{
				_ => BlackboardConfigs.ContainsKey(bbName), 
			};
		}

		public static bool IsDefaultVariableName(string bbName)
		{
			return string.Equals(bbName, "NewValue", (StringComparison)(4));
		}

		public static Dictionary<string, string> GetAllConfigs()
		{
			if (!_initialized)
			{
				BlackboardEditorConfigManager.Init();
			}
			return 0 switch
			{
				_ => new Dictionary<string, string>(BlackboardConfigs), 
			};
		}

		public static List<BlackboardValue> GetAllConfigList()
		{
			if (!_initialized)
			{
				BlackboardEditorConfigManager.Init();
			}
			int num = 1;
			IEnumerable<BlackboardValue> enumerable = default;
			Dictionary<string, string> dictionary2 = default;
			Func<KeyValuePair<string, string>, BlackboardValue> func3 = default;
			Func<BlackboardValue, bool> func = default;
			while (true)
			{
				IEnumerable<BlackboardValue> enumerable2;
				Func<BlackboardValue, bool> func4;
				Dictionary<string, string> dictionary;
				Func<KeyValuePair<string, string>, BlackboardValue> func2;
				switch (num)
				{
				case 0:
					enumerable2 = enumerable;
					func4 = (<>c.<>9__22_1 = (BlackboardValue x) => (string.IsNullOrEmpty(x.bbName) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)));
					goto IL_00c8;
				case 2:
					dictionary = dictionary2;
					func2 = (<>c.<>9__22_0 = (KeyValuePair<string, string> kvp) =>
					{
						int num2 = 2;
						string value = default;
						BlackboardValue blackboardValue6 = default;
						BlackboardValue blackboardValue4 = default;
						BlackboardValue blackboardValue = default;
						BlackboardValue blackboardValue2 = default;
						object paramType = default;
						while (true)
						{
							BlackboardValue blackboardValue3;
							BlackboardValue blackboardValue5;
							object obj;
							switch (num2)
							{
							default:
							{
								BlackboardValue blackboardValue7 = new BlackboardValue
								{
									bbName = kvp.Key,
									displayName = kvp.Value
								};
								if (!BlackboardParamTypes.TryGetValue(kvp.Key, out value))
								{
									blackboardValue6 = blackboardValue7;
									blackboardValue4 = blackboardValue7;
									num2 = 0;
								}
								else
								{
									blackboardValue6 = blackboardValue7;
									blackboardValue4 = blackboardValue7;
									num2 = 1;
								}
								break;
							}
							case 0:
								blackboardValue3 = blackboardValue4;
								blackboardValue5 = blackboardValue6;
								obj = null;
								goto IL_007b;
							case 1:
								blackboardValue3 = blackboardValue4;
								blackboardValue5 = blackboardValue6;
								obj = value;
								goto IL_007b;
							case 3:
								{
									BlackboardValue result = blackboardValue;
									blackboardValue2.paramType = (string)paramType;
									return result;
								}
								IL_007b:
								paramType = obj;
								blackboardValue2 = blackboardValue5;
								blackboardValue = blackboardValue3;
								num2 = 3;
								break;
							}
						}
					});
					goto IL_00ad;
				case 4:
					enumerable2 = ((IEnumerable<KeyValuePair<string, string>>)(dictionary2)).Select((Func<KeyValuePair<string, string>, BlackboardValue>)(func3));
					func4 = <>c.<>9__22_1;
					if (func4 == null)
					{
						func = func4;
						enumerable = enumerable2;
						num = 0;
						break;
					}
					goto IL_00c8;
				default:
					dictionary = BlackboardConfigs;
					func2 = <>c.<>9__22_0;
					if (func2 == null)
					{
						func3 = func2;
						dictionary2 = dictionary;
						num = 2;
						break;
					}
					goto IL_00ad;
				case 3:
					{
						return ((IEnumerable<BlackboardValue>)(((IEnumerable<BlackboardValue>)(enumerable)).Where((Func<BlackboardValue, bool>)(func)))).ToList();
					}
					IL_00c8:
					func = func4;
					enumerable = enumerable2;
					num = 3;
					break;
					IL_00ad:
					func3 = func2;
					dictionary2 = dictionary;
					num = 4;
					break;
				}
			}
		}

		public static List<BlackboardValue> GetTemplateConfigList()
		{
			int num = 2;
			Func<BlackboardValue, bool> func = default;
			List<BlackboardValue> list = default;
			while (true)
			{
				List<BlackboardValue> list2;
				Func<BlackboardValue, bool> func2;
				switch (num)
				{
				default:
					list2 = BlackboardEditorConfigManager.GetAllConfigList();
					func2 = <>c.<>9__23_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_005b;
				case 0:
					list2 = list;
					func2 = (<>c.<>9__23_0 = (BlackboardValue x) => (BlackboardEditorConfigManager.IsDefaultVariableName((string)(x.bbName)) ? 1 : 0) == 0);
					goto IL_005b;
				case 1:
					{
						return ((IEnumerable<BlackboardValue>)(((IEnumerable<BlackboardValue>)(list)).Where((Func<BlackboardValue, bool>)(func)))).ToList();
					}
					IL_005b:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}
	}
}
