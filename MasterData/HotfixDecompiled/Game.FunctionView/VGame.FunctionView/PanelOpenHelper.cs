namespace VGame.FunctionView
{
	public static class PanelOpenHelper
	{
		private static readonly System.Type[] GenericOpenTypes;

		private static readonly MethodInfo[] EventPublishMethods;

		private static readonly Dictionary<System.Type, Action<string, object[]>> Publishers;

		private static readonly System.Type[] ParamFactoryParamTypes;

		private static Dictionary<string, System.Type> _panelTypes;

		private static Dictionary<string, MethodInfo> _panelParamFactories;

		private const string OpenParamFactoryMethodName = "CreateOpenParams";

		public unsafe static bool OpenPanel(int jumpId)
		{
			int num = 1;
			string text = default;
			object[] array = default;
			System.Type type2 = default;
			ESystemDomainType eSystemDomainType2 = default;
			ESystemType eSystemType = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					PanelOpenHelper.PublishShowPanel((string)(text), (array), (System.Type)(type2));
					return (byte)(1) != 0;
				case 2:
					num = (PanelOpenHelper.TryRedirectSelectInstanceWhenInCultivate((string)(text), (array)) ? 3 : 7);
					break;
				case 3:
					return (byte)(1) != 0;
				case 7:
					num = ((!SystemDomainUtil.IsValidDomain((ESystemDomainType)((int)eSystemDomainType2))) ? 5 : 0);
					break;
				default:
					num = (PanelOpenHelper.TryGetJumpConfig((jumpId), out *(ESystemDomainType*)((UIntPtr)(&eSystemDomainType2)), out *(string*)((UIntPtr)(&text)), out *(object[]*)((UIntPtr)(&array)), out *(System.Type*)((UIntPtr)(&type2)), out *(ESystemType*)((UIntPtr)(&eSystemType))) ? 8 : 6);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 8:
					num = (PanelOpenHelper.IsJumpSystemUnlocked((ESystemType)((int)eSystemType)) ? 2 : 4);
					break;
				case 0:
				{
					PanelOpenOptions panelOpenOptions = new PanelOpenOptions
					{
						PanelName = text,
						Parameters = array,
						RequiredUnlockedSystem = eSystemType
					};
					Scene clientScene = YIUIComponent.ClientScene;
					ESystemDomainType eSystemDomainType = eSystemDomainType2;
					TraceRt.ViewEnter((438125016));
					ETTask eTTask = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)((int)eSystemDomainType), (string)(""), (panelOpenOptions));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return (byte)(1) != 0;
				}
				}
			}
		}

		public unsafe static bool OpenPanel(PanelOpenOptions options)
		{
			int num = 12;
			string panelName = default;
			System.Type type2 = default;
			System.Type type3 = default;
			object[] parameters = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					Log.LogError((string)("[UIFramework] 打开参数对应的界面非法，不存在匹配的界面类型定义，界面名称：{0}"), (string)(panelName));
					return (byte)(0) != 0;
				case 7:
					num = (PanelOpenHelper.TryRedirectSelectInstanceWhenInCultivate((string)(options.PanelName), (options.Parameters)) ? 2 : 6);
					break;
				case 10:
					type2 = PanelOpenHelper.GetMatchGenericOpenType((System.Type)(type3), (parameters));
					num = ((!(type2 == null)) ? 9 : 3);
					break;
				default:
					num = (((PanelOpenOptions*)((nint)(&options)))->IsValid ? 4 : 8);
					break;
				case 3:
					Log.LogError((string)("[UIFramework] 打开参数对应的参数与界面打开接口参数不匹配，界面名称：{0}，配置参数：{1}"), (string)(panelName), (string)(ZString.Join((string)(", "), (parameters))));
					return (byte)(0) != 0;
				case 11:
					if (parameters.Length == 0)
					{
						goto IL_013d;
					}
					num = 5;
					break;
				case 4:
					num = (PanelOpenHelper.IsJumpSystemUnlocked((ESystemType)((int)options.RequiredUnlockedSystem)) ? 7 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				case 5:
					type3 = PanelOpenHelper.GetPanelType((string)(panelName));
					num = ((!(type3 == null)) ? 10 : 13);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					PanelOpenHelper.PublishShowPanel((string)(panelName), (null), (System.Type)(null));
					return (byte)(1) != 0;
				case 8:
					return (byte)(0) != 0;
				case 6:
					panelName = options.PanelName;
					parameters = options.Parameters;
					if (parameters != null)
					{
						num = 11;
						break;
					}
					goto IL_013d;
				case 9:
					{
						PanelOpenHelper.PublishShowPanel((string)(panelName), (parameters), (System.Type)(type2));
						return (byte)(1) != 0;
					}
					IL_013d:
					num = 0;
					break;
				}
			}
		}

		private unsafe static bool TryGetJumpConfig(int jumpId, out ESystemDomainType domainType, out string panelName, out object[] parameters, out System.Type genericOpenType, out ESystemType requiredUnlockedSystem)
		{
			int num = 9;
			string[] array = default;
			CSystemJumpConf cSystemJumpConf = default;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					Log.LogError((string)("[UIFramework] 跳转配置对应的参数与界面打开接口参数不匹配，配置 ID：{0}，界面名称：{1}，配置参数：{2}（复合参数需该面板提供 static object[] {3}(string[]) ）"), (jumpId), (string)(panelName), (string)(ZString.Join((string)(", "), (array))), (string)("CreateOpenParams"));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					Log.LogError((string)("[UIFramework] 跳转配置未指定系统时，对应的界面不能为空，配置 ID：{0}"), (jumpId));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					domainType = (ESystemDomainType)-1;
					panelName = null;
					parameters = null;
					genericOpenType = null;
					requiredUnlockedSystem = (ESystemType)(0);
					cSystemJumpConf = ((TbSystemJump)(((Tables)(CfgManager.tables)).TbSystemJump)).GetOrDefault((jumpId));
					num = ((cSystemJumpConf == null) ? 12 : 6);
					break;
				case 0:
					Log.LogError((string)("[UIFramework] 跳转配置对应的界面非法，不存在匹配的界面类型定义，配置 ID：{0}，界面名称：{1}"), (jumpId), (string)(panelName));
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 7:
					num = ((!PanelOpenHelper.TryParseJumpParameters((string)(panelName), (System.Type)(type2), (array), out parameters, out genericOpenType)) ? 13 : 3);
					break;
				case 12:
					Log.LogError((string)("[UIFramework] 跳转配置不存在，配置 ID：{0}"), (jumpId));
					return (byte)(0) != 0;
				case 11:
					type2 = PanelOpenHelper.GetPanelType((string)(panelName));
					num = ((type2 == null) ? 0 : 7);
					break;
				case 6:
				{
					domainType = ((CSystemJumpConf)(cSystemJumpConf)).NavigationSystem;
					panelName = ((CSystemJumpConf)(cSystemJumpConf)).NavigationPanel;
					requiredUnlockedSystem = ((CSystemJumpConf)(cSystemJumpConf)).RequiredUnlockedSystem;
					bool flag = SystemDomainUtil.IsValidDomain((ESystemDomainType)((int)domainType));
					bool flag2 = (string.IsNullOrWhiteSpace(panelName) ? 1 : 0) == 0;
					if (!flag && !flag2)
					{
						num = 5;
					}
					else
					{
						num = ((flag && !flag2) ? 1 : 10);
					}
					break;
				}
				case 2:
					Log.LogError((string)("[UIFramework] 跳转配置对应的参数必须连续填写，禁止被空字符截断，配置 ID：{0}，界面名称：{1}"), (jumpId), (string)(panelName));
					return (byte)(0) != 0;
				case 8:
					num = ((array.Length != 0) ? 11 : 4);
					break;
				case 10:
					num = (PanelOpenHelper.TryGetJumpParameters((CSystemJumpConf)(cSystemJumpConf), out *(string[]*)((UIntPtr)(&array))) ? 8 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(1) != 0;
				}
			}
		}

		private static bool TryRedirectSelectInstanceWhenInCultivate(string panelName, object[] openParams)
		{
			int num = 0;
			object obj = default;
			int targetScriptId = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (((SystemDomainComponent)(((Entity)(YIUIComponent.ClientScene)).SystemDomainComp())).IsDomainActive((ESystemDomainType)(6)) ? 8 : 4);
					break;
				case 6:
				{
					int num2 = (int)obj;
					targetScriptId = num2;
					goto IL_011c;
				}
				case 8:
					return (byte)(0) != 0;
				default:
					if (panelName != "SelectInstancePanel")
					{
						num = 3;
						break;
					}
					goto IL_0104;
				case 1:
					obj = openParams[ExprUtility.Multiply((-1691519837), (0))];
					if (obj is int)
					{
						num = 6;
						break;
					}
					goto IL_011c;
				case 2:
					return (byte)(0) != 0;
				case 7:
					if (openParams.Length != 0)
					{
						num = 1;
						break;
					}
					goto IL_011c;
				case 3:
					if (panelName != "EnterInstancePanel")
					{
						num = 2;
						break;
					}
					goto IL_0104;
				case 4:
					targetScriptId = ExprUtility.Multiply((-1691519837), (0));
					if (openParams != null)
					{
						num = 7;
						break;
					}
					goto IL_011c;
				case 9:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_TryEnterCultivation evt_TryEnterCultivation = new Evt_TryEnterCultivation
						{
							TargetScriptId = targetScriptId
						};
						TraceRt.ViewEnter((ExprUtility.Xor((2096521204), (1891789711))));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_TryEnterCultivation));
						TraceRt.ViewExit();
						return (byte)(1) != 0;
					}
					IL_0104:
					num = 5;
					break;
					IL_011c:
					num = 9;
					break;
				}
			}
		}

		private static bool IsJumpSystemUnlocked(ESystemType requiredUnlockedSystem)
		{
			int num = ((requiredUnlockedSystem == ESystemType.Unknown) ? 3 : 4);
			CSystemUnlockConf cSystemUnlockConf = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((FunctionUnlockComponent)(((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)((int)requiredUnlockedSystem))) ? 5 : 2);
					break;
				case 5:
					cSystemUnlockConf = ((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)((int)requiredUnlockedSystem));
					num = ((cSystemUnlockConf == null) ? 0 : 1);
					break;
				default:
					return (byte)(1) != 0;
				case 2:
					return (byte)(1) != 0;
				case 0:
					return (byte)(1) != 0;
				case 1:
				{
					string text = Lang.GetText((((CSystemUnlockConf)(cSystemUnlockConf)).LockTextID), (((byte)(0))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((169882603));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				}
			}
		}

		private static System.Type GetPanelType(string panelName)
		{
			switch ((_panelTypes == null) ? 1 : 0)
			{
			default:
				return _panelTypes.GetValueOrDefault(panelName);
			case 1:
				PanelOpenHelper.EnsurePanelTypeCache();
				return _panelTypes.GetValueOrDefault(panelName);
			}
		}

		private unsafe static void EnsurePanelTypeCache()
		{
			if (_panelTypes != null)
			{
				return;
			}
			switch (0)
			{
			}
			Dictionary<string, System.Type> dictionary = new Dictionary<string, System.Type>();
			Dictionary<string, MethodInfo> dictionary2 = new Dictionary<string, MethodInfo>();
			HashSet<System.Type>.Enumerator enumerator = ((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).GetTypes((System.Type)(typeof(PanelEvent))).GetEnumerator();
			try
			{
				System.Type type2 = default;
				MethodInfo method = default;
				while (true)
				{
					IL_00c2:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							dictionary2[type2.Name] = method;
							break;
						default:
							type2 = ((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->Current;
							if (typeof(BasePanel).IsAssignableFrom(type2))
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							dictionary[type2.Name] = type2;
							method = type2.GetMethod("CreateOpenParams", (BindingFlags)(24), null, ParamFactoryParamTypes, null);
							if (method != null)
							{
								num = 3;
								continue;
							}
							break;
						case 3:
							if (method.ReturnType == typeof(object[]))
							{
								num = 0;
								continue;
							}
							break;
						case 1:
							if (((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
							{
								num = 4;
								continue;
							}
							goto end_IL_0062;
						}
						goto IL_00c2;
						continue;
						end_IL_0062:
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
			_panelParamFactories = dictionary2;
			_panelTypes = dictionary;
		}

		private static bool TryGetJumpParameters(CSystemJumpConf jumpCfg, out string[] configParams)
		{
			int num = 4;
			int num2 = default;
			string[] array = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0121;
				default:
				{
					string[] array2 = new string[5];
					array2[0] = ((CSystemJumpConf)(jumpCfg)).Parameter1;
					array2[1] = ((CSystemJumpConf)(jumpCfg)).Parameter2;
					array2[2] = ((CSystemJumpConf)(jumpCfg)).Parameter3;
					array2[3] = ((CSystemJumpConf)(jumpCfg)).Parameter4;
					array2[4] = ((CSystemJumpConf)(jumpCfg)).Parameter5;
					array = array2;
					num2 = 0;
					goto IL_0121;
				}
				case 0:
					num3 = num2;
					goto IL_019a;
				case 6:
					if (string.IsNullOrWhiteSpace(array[num2]))
					{
						goto IL_010b;
					}
					num = 3;
					break;
				case 7:
					if (num2 < array.Length)
					{
						num = 6;
						break;
					}
					goto IL_010b;
				case 1:
					configParams = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num3 += 1;
					goto IL_019a;
				case 9:
					num = (string.IsNullOrWhiteSpace(array[num3]) ? 2 : 1);
					break;
				case 5:
					num = ((num3 < array.Length) ? 9 : 8);
					break;
				case 8:
					{
						configParams = new string[num2];
						Array.Copy(array, configParams, num2);
						return (byte)(1) != 0;
					}
					IL_0121:
					num = 7;
					break;
					IL_019a:
					num = 5;
					break;
					IL_010b:
					num = 0;
					break;
				}
			}
		}

		private unsafe static bool TryParseJumpParameters(string panelName, System.Type panelType, string[] configParams, out object[] parameters, out System.Type genericOpenType)
		{
			int num = 6;
			int num3 = default;
			int num2 = default;
			System.Type[] interfaces = default;
			object[] array2 = default;
			bool flag = default;
			System.Type[] array = default;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (num3 >= configParams.Length)
					{
						goto IL_01df;
					}
					num = 2;
					break;
				case 12:
					num2 += 1;
					goto IL_0089;
				case 5:
					num = ((num2 < interfaces.Length) ? 10 : 14);
					break;
				case 11:
					num3 += 1;
					goto IL_016c;
				case 7:
					array2 = new object[configParams.Length];
					flag = (byte)(1) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_016c;
				case 2:
					num = ((!PanelOpenHelper.TryConvertParameter((string)(configParams[num3]), (System.Type)(array[num3]), out array2[num3])) ? 9 : 11);
					break;
				case 4:
					if (array.Length == configParams.Length)
					{
						num = 7;
						break;
					}
					goto IL_0129;
				default:
					parameters = null;
					genericOpenType = null;
					interfaces = panelType.GetInterfaces();
					num2 = 0;
					goto IL_0089;
				case 3:
					num = ((parameters == null) ? 13 : 8);
					break;
				case 13:
					parameters = array2;
					genericOpenType = type2;
					goto IL_0129;
				case 14:
					num = ((parameters == null) ? 0 : 1);
					break;
				case 9:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_01df;
				case 1:
					return (byte)(1) != 0;
				case 10:
					type2 = interfaces[num2];
					if (PanelOpenHelper.TryGetMatchGenericOpenParamTypes((System.Type)(type2), out *(System.Type[]*)((UIntPtr)(&array))))
					{
						num = 4;
						break;
					}
					goto IL_0129;
				case 8:
					parameters = null;
					genericOpenType = null;
					return (byte)(0) != 0;
				case 0:
					{
						return PanelOpenHelper.TryCreateParamsByFactory((string)(panelName), (System.Type)(panelType), (configParams), out parameters, out genericOpenType);
					}
					IL_016c:
					num = 15;
					break;
					IL_01df:
					if (flag)
					{
						num = 3;
						break;
					}
					goto IL_0129;
					IL_0129:
					num = 12;
					break;
					IL_0089:
					num = 5;
					break;
				}
			}
		}

		private static bool TryCreateParamsByFactory(string panelName, System.Type panelType, string[] configParams, out object[] parameters, out System.Type genericOpenType)
		{
			int num = 0;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				parameters = null;
				genericOpenType = null;
				MethodInfo methodInfo = PanelOpenHelper.GetParamFactory((string)(panelName));
				if (methodInfo == null)
				{
					num = 1;
					continue;
				}
				object[] array2;
				try
				{
					switch (0)
					{
					default:
					{
						object[] array = new object[1];
						array[0] = configParams;
						array2 = methodInfo.Invoke(null, array) as object[];
						break;
					}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						Log.LogError((string)("[UIFramework] 面板参数工厂执行异常，界面名称：{0}，错误：{1}"), (string)(panelName), (string)(ex2.Message));
						return (byte)(0) != 0;
					}
					}
				}
				num = ((array2 == null) ? 2 : 0);
				while (true)
				{
					switch (num)
					{
					case 0:
						type2 = PanelOpenHelper.GetMatchGenericOpenType((System.Type)(panelType), (array2));
						num = ((type2 == null) ? 3 : 1);
						break;
					case 1:
						parameters = array2;
						genericOpenType = type2;
						return (byte)(1) != 0;
					case 3:
						Log.LogError((string)("[UIFramework] 面板参数工厂返回的参数与界面打开接口参数不匹配，界面名称：{0}"), (string)(panelName));
						return (byte)(0) != 0;
					default:
						return (byte)(0) != 0;
					}
				}
			}
		}

		private static MethodInfo GetParamFactory(string panelName)
		{
			if (_panelTypes == null)
			{
				PanelOpenHelper.EnsurePanelTypeCache();
			}
			if (_panelParamFactories == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => _panelParamFactories.GetValueOrDefault(panelName), 
			};
		}

		private unsafe static System.Type GetMatchGenericOpenType(System.Type panelType, object[] openParams)
		{
			int num = 4;
			System.Type result = default;
			System.Type type2 = default;
			int num3 = default;
			int num4 = default;
			System.Type[] interfaces = default;
			object obj = default;
			int num2 = default;
			System.Type type4 = default;
			System.Type[] array = default;
			bool flag2 = default;
			bool flag = default;
			System.Type type3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					result = type2;
					num3 += 1;
					goto IL_012d;
				case 1:
					num = ((num4 < interfaces.Length) ? 0 : 7);
					break;
				case 2:
					obj = openParams[num2];
					type4 = array[num2];
					num = ((obj == null) ? 11 : 15);
					break;
				case 11:
					flag2 = (byte)(0) != 0;
					if (type4.IsValueType)
					{
						num = 14;
						break;
					}
					goto IL_0217;
				case 14:
					if (Nullable.GetUnderlyingType(type4) == null)
					{
						num = 6;
						break;
					}
					goto IL_0217;
				case 6:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_029a;
				case 12:
					flag2 = (byte)(0) != 0;
					if (!(Nullable.GetUnderlyingType(type4) == type3))
					{
						num = 13;
						break;
					}
					goto IL_0217;
				case 0:
					type2 = interfaces[num4];
					if (PanelOpenHelper.TryGetMatchGenericOpenParamTypes((System.Type)(type2), out *(System.Type[]*)((UIntPtr)(&array))))
					{
						num = 10;
						break;
					}
					goto IL_012d;
				case 17:
					flag = (byte)(1) != 0;
					flag2 = (byte)(1) != 0;
					num2 = 0;
					goto IL_02b2;
				case 13:
					if (!type4.IsAssignableFrom(type3))
					{
						num = 8;
						break;
					}
					goto IL_0217;
				case 16:
					num4 += 1;
					goto IL_007c;
				case 7:
					if (num3 != (1))
					{
						return null;
					}
					return result;
				default:
					result = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					interfaces = panelType.GetInterfaces();
					num4 = 0;
					goto IL_007c;
				case 10:
					if (array.Length == openParams.Length)
					{
						num = 17;
						break;
					}
					goto IL_012d;
				case 8:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_029a;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02b2;
				case 15:
					type3 = obj.GetType();
					if (!(type4 == type3))
					{
						num = 12;
						break;
					}
					goto IL_0217;
				case 9:
					{
						if (num2 < openParams.Length)
						{
							num = 2;
							break;
						}
						goto IL_029a;
					}
					IL_029a:
					if (flag)
					{
						if (!flag2)
						{
							num = 3;
							break;
						}
						return type2;
					}
					goto IL_012d;
					IL_0217:
					num = 5;
					break;
					IL_007c:
					num = 1;
					break;
					IL_012d:
					num = 16;
					break;
					IL_02b2:
					num = 9;
					break;
				}
			}
		}

		private static bool TryGetMatchGenericOpenParamTypes(System.Type interfaceType, out System.Type[] parameterTypes)
		{
						goto __obf_state_334_default;
			__obf_state_334_2:
				parameterTypes = interfaceType.GetGenericArguments();
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_334_default:
				if (interfaceType.IsGenericType)
				{
					goto __obf_state_334_1;
				}
				goto IL_0053;
			__obf_state_334_1:
				if (Array.IndexOf(GenericOpenTypes, interfaceType.GetGenericTypeDefinition()) >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_334_2;
				}
				goto IL_0053;
			__obf_state_334_0:
				{
					parameterTypes = null;
					return (byte)(0) != 0;
				}
			IL_0053:
				goto __obf_state_334_0;


		}

		private static bool TryConvertParameter(string value, System.Type targetType, out object result)
		{
			int num = 19;
			string a = default;
			int num2 = default;
			int result4 = default;
			bool result6 = default;
			float result5 = default;
			double result3 = default;
			TypeCode typeCode = default;
			long result2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					a = value.Substring(0, num2);
					if (!string.Equals(a, targetType.Name, (StringComparison)(4)))
					{
						num = 21;
						break;
					}
					goto IL_017d;
				case 14:
					result = result4;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 15:
					if (bool.TryParse(value, out result6))
					{
						num = 1;
						break;
					}
					goto IL_0280;
				case 4:
					result = result5;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 16:
					num2 = value.LastIndexOf((char)(46));
					if (num2 > 0)
					{
						num = 10;
						break;
					}
					goto IL_02dd;
				case 10:
					if (num2 == value.Length - (1))
					{
						goto IL_02dd;
					}
					num = 9;
					break;
				case 23:
					if (float.TryParse(value, (NumberStyles)167, CultureInfo.InvariantCulture, out result5))
					{
						num = 4;
						break;
					}
					goto IL_0280;
				case 2:
					if (double.TryParse(value, (NumberStyles)167, CultureInfo.InvariantCulture, out result3))
					{
						num = 3;
						break;
					}
					goto IL_0280;
				case 17:
					switch (typeCode - 9)
					{
					case TypeCode.SByte:
						num = 2;
						goto end_IL_0009;
					case TypeCode.DBNull:
						num = 8;
						goto end_IL_0009;
					case TypeCode.Char:
						num = 23;
						goto end_IL_0009;
					case TypeCode.Empty:
						num = 12;
						goto end_IL_0009;
					}
					goto IL_0280;
				case 21:
					if (!string.Equals(a, targetType.FullName, (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 13;
						break;
					}
					goto IL_017d;
				case 11:
					num = ((!targetType.IsEnum) ? 0 : 16);
					break;
				case 20:
					return Enum.TryParse(targetType, value.Substring(ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))))), (byte)(1) != 0, out result);
				case 0:
					typeCode = System.Type.GetTypeCode(targetType);
					num = ((typeCode == (TypeCode)3) ? 15 : 17);
					break;
				case 1:
					result = result6;
					return (byte)(1) != 0;
				case 3:
					result = result3;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 13:
					result = null;
					return (byte)(0) != 0;
				case 7:
					num = ((!(targetType == typeof(string))) ? 11 : 18);
					break;
				case 18:
					result = value;
					return (byte)(1) != 0;
				default:
				{
					System.Type underlyingType = Nullable.GetUnderlyingType(targetType);
					if (underlyingType != null)
					{
						targetType = underlyingType;
					}
					num = 7;
					break;
				}
				case 12:
					if (int.TryParse(value, (NumberStyles)7, CultureInfo.InvariantCulture, out result4))
					{
						num = 14;
						break;
					}
					goto IL_0280;
				case 8:
					if (long.TryParse(value, (NumberStyles)7, CultureInfo.InvariantCulture, out result2))
					{
						num = 5;
						break;
					}
					goto IL_0280;
				case 5:
					result = result2;
					return (byte)(1) != 0;
				case 6:
					result = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 22:
					{
						result = null;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_017d:
					num = 20;
					break;
					IL_0280:
					num = 22;
					break;
					IL_02dd:
					num = 6;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		private static void PublishShowPanel(string panelName, object[] openParams, System.Type genericOpenType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(genericOpenType == null)) ? 0 : 2);
					break;
				case 2:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
					{
						PanelName = panelName
					};
					TraceRt.ViewEnter((157739972));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					PanelOpenHelper.GetPublisher((System.Type)(genericOpenType))(panelName, openParams);
					return;
				}
			}
		}

		private static Action<string, object[]> GetPublisher(System.Type genericOpenType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (Publishers.TryGetValue(genericOpenType, out var action))
					{
						return action;
					}
					break;
				}
				case 1:
				{
					System.Type[] genericArguments = genericOpenType.GetGenericArguments();
					Action<string, object[]> action = (Action<string, object[]>)EventPublishMethods[genericArguments.Length - ExprUtility.Xor((-2097817526), (-2097817525))].MakeGenericMethod(genericArguments).CreateDelegate(typeof(Action<string, object[]>));
					Publishers.Add(genericOpenType, action);
					return action;
				}
				}
				num = 1;
			}
		}

		private static void PublishOpenPanelEvent1<P1>(string panelName, object[] openParams)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_ShowUIPanel<P1> a = new Evt_ShowUIPanel<P1>
			{
				PanelName = panelName,
				p1 = (P1)openParams[0]
			};
			TraceRt.ViewEnter((ExprUtility.Multiply((-1277043087), (553029255))));
			eventSystem.Publish(clientScene, a);
			TraceRt.ViewExit();
		}

		private static void PublishOpenPanelEvent2<P1, P2>(string panelName, object[] openParams)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_ShowUIPanel<P1, P2> a = new Evt_ShowUIPanel<P1, P2>
			{
				PanelName = panelName,
				p1 = (P1)openParams[0],
				p2 = (P2)openParams[1]
			};
			TraceRt.ViewEnter((426054003));
			eventSystem.Publish(clientScene, a);
			TraceRt.ViewExit();
		}

		private static void PublishOpenPanelEvent3<P1, P2, P3>(string panelName, object[] openParams)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_ShowUIPanel<P1, P2, P3> a = new Evt_ShowUIPanel<P1, P2, P3>
			{
				PanelName = panelName,
				p1 = (P1)openParams[ExprUtility.Multiply((-1691519837), (0))],
				p2 = (P2)openParams[1],
				p3 = (P3)openParams[2]
			};
			TraceRt.ViewEnter((467958881));
			eventSystem.Publish(clientScene, a);
			TraceRt.ViewExit();
		}

		private static void PublishOpenPanelEvent4<P1, P2, P3, P4>(string panelName, object[] openParams)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_ShowUIPanel<P1, P2, P3, P4> a = new Evt_ShowUIPanel<P1, P2, P3, P4>
			{
				PanelName = panelName,
				p1 = (P1)openParams[0],
				p2 = (P2)openParams[ExprUtility.Xor((-2097817526), (-2097817525))],
				p3 = (P3)openParams[2],
				p4 = (P4)openParams[3]
			};
			TraceRt.ViewEnter((437751148));
			eventSystem.Publish(clientScene, a);
			TraceRt.ViewExit();
		}

		private static void PublishOpenPanelEvent5<P1, P2, P3, P4, P5>(string panelName, object[] openParams)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_ShowUIPanel<P1, P2, P3, P4, P5> a = new Evt_ShowUIPanel<P1, P2, P3, P4, P5>
			{
				PanelName = panelName,
				p1 = (P1)openParams[0],
				p2 = (P2)openParams[ExprUtility.Xor((-2097817526), (-2097817525))],
				p3 = (P3)openParams[2],
				p4 = (P4)openParams[3],
				p5 = (P5)openParams[ExprUtility.Add((2018297415), (-2018297411))]
			};
			TraceRt.ViewEnter((ExprUtility.Xor((563662897), (954259343))));
			eventSystem.Publish(clientScene, a);
			TraceRt.ViewExit();
		}

		static PanelOpenHelper()
		{
			System.Type[] array = new System.Type[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = typeof(IYIUIOpen<>);
			array[1] = typeof(IYIUIOpen<, >);
			array[2] = typeof(IYIUIOpen<, , >);
			array[3] = typeof(IYIUIOpen<, , , >);
			array[4] = typeof(IYIUIOpen<, , , , >);
			GenericOpenTypes = array;
			MethodInfo[] array2 = new MethodInfo[5];
			array2[ExprUtility.Multiply((-1691519837), (0))] = typeof(PanelOpenHelper).GetMethod("PublishOpenPanelEvent1", (BindingFlags)(40));
			array2[1] = typeof(PanelOpenHelper).GetMethod("PublishOpenPanelEvent2", (BindingFlags)(40));
			array2[2] = typeof(PanelOpenHelper).GetMethod("PublishOpenPanelEvent3", (BindingFlags)(40));
			array2[3] = typeof(PanelOpenHelper).GetMethod("PublishOpenPanelEvent4", (BindingFlags)(40));
			array2[4] = typeof(PanelOpenHelper).GetMethod("PublishOpenPanelEvent5", (BindingFlags)(40));
			EventPublishMethods = array2;
			Publishers = new Dictionary<System.Type, Action<string, object[]>>();
			System.Type[] array3 = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
			array3[0] = typeof(string[]);
			ParamFactoryParamTypes = array3;
		}
	}
}
