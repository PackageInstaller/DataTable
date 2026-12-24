namespace VGame.Battle.API
{
	public static class SystemDomainUtil
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<(int priority, CSceneLoading cfg)> <>9__10_0;

			public static Comparison<(int priority, CSystemLoading cfg)> <>9__13_0;

			internal int <GetSceneLoadingName>b__10_0((int priority, CSceneLoading cfg) lhs, (int priority, CSceneLoading cfg) rhs)
			{
				return rhs.priority.CompareTo(lhs.priority);
			}

			internal int <GetSystemLoadingConfig>b__13_0((int priority, CSystemLoading cfg) lhs, (int priority, CSystemLoading cfg) rhs)
			{
				return rhs.priority.CompareTo(lhs.priority);
			}
		}

		public static bool IsValidDomain(ESystemDomainType domainType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (uint)domainType > (uint)ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return (byte)(0) != 0;
				}
				num = ((domainType == (ESystemDomainType)-1) ? 1 : 0);
			}
		}

		public static bool IsDomainBelongToScene(ESystemDomainType domainType, ESceneType sceneType)
		{
			int num = 11;
			while (true)
			{
				switch (num)
				{
				case 13:
					return ((domainType == (ESystemDomainType)991) ? 1 : 0) == 0;
				case 16:
					if (domainType != (ESystemDomainType)201)
					{
						num = 2;
						break;
					}
					goto IL_0093;
				case 14:
					num = ((sceneType == (ESceneType)(91)) ? 9 : 4);
					break;
				case 15:
					return (byte)(0) != 0;
				case 2:
					if (domainType != (ESystemDomainType)990)
					{
						num = 13;
						break;
					}
					goto IL_0093;
				case 7:
					return domainType == (ESystemDomainType)(101);
				case 1:
					num = ((sceneType != (ESceneType)90) ? 14 : 3);
					break;
				case 12:
					return domainType == (ESystemDomainType)201;
				case 10:
					return (byte)(1) != 0;
				case 9:
					return domainType == (ESystemDomainType)991;
				default:
					num = ((domainType == (ESystemDomainType)-1 || domainType == ESystemDomainType.Common) ? 15 : 8);
					break;
				case 8:
					num = ((domainType == (ESystemDomainType)(301)) ? 10 : 6);
					break;
				case 5:
					if (domainType != (ESystemDomainType)(101))
					{
						num = 16;
						break;
					}
					goto IL_0093;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ExprUtility.Subtract(((int)sceneType), (2)) switch
					{
						0 => 7, 
						1 => 5, 
						2 => 12, 
						_ => 1, 
					};
					break;
				case 3:
					return domainType == (ESystemDomainType)990;
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0093:
					num = 0;
					break;
				}
			}
		}

		public static ESystemDomainType GetDefaultDomainOfScene(ESceneType sceneType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (ESystemDomainType)(101);
				case 1:
					if (sceneType != (ESceneType)90)
					{
						num = 2;
						continue;
					}
					return (ESystemDomainType)990;
				case 4:
					return (ESystemDomainType)(1);
				case 2:
					if (sceneType == (ESceneType)(91))
					{
						return (ESystemDomainType)991;
					}
					return (ESystemDomainType)-1;
				}
				switch (sceneType - 2)
				{
				case ESceneType.None:
					num = 3;
					break;
				default:
					num = 1;
					break;
				case ESceneType.Default:
					num = 4;
					break;
				case ESceneType.Boot:
					return (ESystemDomainType)201;
				}
			}
		}

		internal static bool IsSwitchToBaseDomain(ESystemDomainSwitchType switchType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return switchType == (ESystemDomainSwitchType)3;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((switchType != (ESystemDomainSwitchType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 2);
			}
		}

		internal static bool IsSwitchToAdditionalDomain(ESystemDomainSwitchType switchType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return switchType == (ESystemDomainSwitchType)(4);
				case 0:
					return (byte)(1) != 0;
				}
				num = ((switchType != (ESystemDomainSwitchType)2) ? 1 : 0);
			}
		}

		public static SceneSwitchContext BuildSceneContext(Scene clientScene, SceneSwitchOptions options)
		{
			int num = 4;
			GameScene gameScene = default;
			DungeonComponent dungeonComponent = default;
			Func<ETTask> func4 = default;
			Func<ETTask> func2 = default;
			object obj2 = default;
			int num9 = default;
			int num7 = default;
			int num5 = default;
			int? num3 = default;
			int? prevSceneID = default;
			int prevSceneType = default;
			int sceneID = default;
			int sceneType = default;
			object sceneRes = default;
			Func<ETTask> sceneCreated = default;
			Func<ETTask> beforeCloseLoading = default;
			int dungeonID = default;
			while (true)
			{
				int? num2;
				int num4;
				int num6;
				int num8;
				object obj;
				Func<ETTask> func;
				Func<ETTask> func3;
				int num10;
				switch (num)
				{
				default:
					gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault((options.SceneID));
					if (gameScene != null)
					{
						num = 3;
						break;
					}
					return null;
				case 3:
				{
					SceneComponent sceneComponent = ((Entity)(clientScene)).GetComponent<SceneComponent>();
					dungeonComponent = ((Entity)(clientScene)).GetComponent<DungeonComponent>();
					int? num11 = ((SceneComponent)(sceneComponent)).GetCurrentSceneID();
					ESceneType eSceneType = ((SceneComponent)(sceneComponent)).GetCurrentSceneType();
					int sceneID2 = options.SceneID;
					ESceneType eSceneType2 = ((GameScene)(gameScene)).SceneType;
					string text = ((CBasesScene)(gameScene)).SceneReskey;
					Func<ETTask> sceneCreated2 = options.SceneCreated;
					Func<ETTask> beforeCloseLoading2 = options.BeforeCloseLoading;
					if (dungeonComponent == null)
					{
						func4 = beforeCloseLoading2;
						func2 = sceneCreated2;
						obj2 = text;
						num9 = (int)eSceneType2;
						num7 = sceneID2;
						num5 = (int)eSceneType;
						num3 = num11;
						num = 2;
					}
					else
					{
						func4 = beforeCloseLoading2;
						func2 = sceneCreated2;
						obj2 = text;
						num9 = (int)eSceneType2;
						num7 = sceneID2;
						num5 = (int)eSceneType;
						num3 = num11;
						num = 1;
					}
					break;
				}
				case 2:
					num2 = num3;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					obj = obj2;
					func = func2;
					func3 = func4;
					num10 = 0;
					goto IL_0122;
				case 1:
					num2 = num3;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					obj = obj2;
					func = func2;
					func3 = func4;
					num10 = dungeonComponent.DungeonID;
					goto IL_0122;
				case 0:
					{
						return new SceneSwitchContext(prevSceneID, (ESceneType)prevSceneType, sceneID, (ESceneType)sceneType, (string)sceneRes, sceneCreated, beforeCloseLoading, dungeonID, options.LoadingPanelName, options.BattleLoadMode, options.EntrySetup);
					}
					IL_0122:
					dungeonID = num10;
					beforeCloseLoading = func3;
					sceneCreated = func;
					sceneRes = obj;
					sceneType = num8;
					sceneID = num6;
					prevSceneType = num4;
					prevSceneID = num2;
					num = 0;
					break;
				}
			}
		}

		public unsafe static SystemDomainSwitchContext BuildDependentDomainContext(Scene clientScene, SceneSwitchContext sceneContext, SystemDomainSwitchOptions options)
		{
			int num = 0;
			ESystemDomainSwitchType eSystemDomainSwitchType = default;
			SystemDomainComponent systemDomainComponent = default;
			ISwitchableSystemDomainHandler switchableSystemDomainHandler = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					eSystemDomainSwitchType = ((SystemDomainComponent)(systemDomainComponent)).GetSwitchType((ESystemDomainCategory)((int)((ISystemDomainHandler)(switchableSystemDomainHandler)).DomainCategory));
					num = ((eSystemDomainSwitchType != ESystemDomainSwitchType.None) ? 2 : 4);
					break;
				case 1:
					Log.LogError((string)("[System][Domain] 系统未注册处理程序，系统类型：{0}"), (ESystemDomainType)((int)options.DomainType));
					return null;
				case 4:
					Log.LogError((string)("[System][Domain] 系统无法执行指定切换，系统类型：{0}"), (ESystemDomainType)((int)options.DomainType));
					return null;
				default:
					systemDomainComponent = ((Entity)(clientScene)).SystemDomainComp();
					num = (((SystemDomainComponent)(systemDomainComponent)).TryGetSwitchableHandler((ESystemDomainType)((int)options.DomainType), out *(ISwitchableSystemDomainHandler*)((UIntPtr)(&switchableSystemDomainHandler))) ? 3 : 1);
					break;
				case 2:
				{
					ESystemDomainCategory prevDomainCategory = ((SystemDomainComponent)(systemDomainComponent)).GetActiveCategory();
					ESystemDomainType prevDomainType = ((SystemDomainComponent)(systemDomainComponent)).GetActiveDomain();
					bool flag = ((SystemDomainComponent)(systemDomainComponent)).IsDomainEntered((ESystemDomainType)((int)options.DomainType));
					return new SystemDomainSwitchContext(sceneContext.PrevSceneType, sceneContext.SceneType, prevDomainCategory, ((ISystemDomainHandler)(switchableSystemDomainHandler)).DomainCategory, prevDomainType, options.DomainType, eSystemDomainSwitchType, (byte)(1) != 0, flag, flag, options.PanelOpenOptions, string.Empty);
				}
				}
			}
		}

		public unsafe static SystemDomainSwitchContext BuildIndependentDomainContext(Scene clientScene, SystemDomainSwitchOptions options)
		{
			int num = 4;
			ESceneType eSceneType = default;
			SystemDomainComponent systemDomainComponent = default;
			ISwitchableSystemDomainHandler switchableSystemDomainHandler = default;
			ESystemDomainSwitchType eSystemDomainSwitchType = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.LogError((string)("[System][Domain] 系统不属于当前场景，系统类型：{0}，场景类型：{1}"), (ESystemDomainType)((int)options.DomainType), (ESceneType)((int)eSceneType));
					return null;
				default:
					systemDomainComponent = ((Entity)(clientScene)).SystemDomainComp();
					num = ((!((SystemDomainComponent)(systemDomainComponent)).TryGetSwitchableHandler((ESystemDomainType)((int)options.DomainType), out *(ISwitchableSystemDomainHandler*)((UIntPtr)(&switchableSystemDomainHandler)))) ? 1 : 0);
					break;
				case 0:
					eSystemDomainSwitchType = ((SystemDomainComponent)(systemDomainComponent)).GetSwitchType((ESystemDomainCategory)((int)((ISystemDomainHandler)(switchableSystemDomainHandler)).DomainCategory));
					num = ((eSystemDomainSwitchType == ESystemDomainSwitchType.None) ? 2 : 5);
					break;
				case 5:
					eSceneType = ((SceneComponent)(((Entity)(clientScene)).GetComponent<SceneComponent>())).GetCurrentSceneType();
					num = ((!SystemDomainUtil.IsDomainBelongToScene((ESystemDomainType)((int)options.DomainType), (ESceneType)((int)eSceneType))) ? 3 : 6);
					break;
				case 1:
					Log.LogError((string)("[System][Domain] 系统未注册处理程序，系统类型：{0}"), (ESystemDomainType)((int)options.DomainType));
					return null;
				case 2:
					Log.LogError((string)("[System][Domain] 系统无法执行指定切换，系统类型：{0}"), (ESystemDomainType)((int)options.DomainType));
					return null;
				case 6:
				{
					ESystemDomainCategory prevDomainCategory = ((SystemDomainComponent)(systemDomainComponent)).GetActiveCategory();
					ESystemDomainType prevDomainType = ((SystemDomainComponent)(systemDomainComponent)).GetActiveDomain();
					bool isNextDomainEntered = ((SystemDomainComponent)(systemDomainComponent)).IsDomainEntered((ESystemDomainType)((int)options.DomainType));
					bool isNextDomainReentered = ((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)((int)options.DomainType));
					return new SystemDomainSwitchContext(eSceneType, eSceneType, prevDomainCategory, ((ISystemDomainHandler)(switchableSystemDomainHandler)).DomainCategory, prevDomainType, options.DomainType, eSystemDomainSwitchType, (byte)(0) != 0, isNextDomainEntered, isNextDomainReentered, options.PanelOpenOptions, options.LoadingPanelName);
				}
				}
			}
		}

		public static ISystemDomainSwitchPipeline CreateDependentPipeline(Scene clientScene, SceneSwitchContext sceneContext, SystemDomainSwitchContext domainContext)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (domainContext.SwitchType == ESystemDomainSwitchType.None)
					{
						return null;
					}
					break;
				case 0:
					return new SceneDependentDomainSwitchPipeline(clientScene, sceneContext, domainContext);
				}
				num = 0;
			}
		}

		public static ISystemDomainSwitchPipeline CreateIndependentPipeline(Scene clientScene, SystemDomainSwitchContext domainContext)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					return new IndependentBaseToBasePipeline(clientScene, domainContext);
				case 2:
					return new IndependentAdditionalToAdditionalPipeline(clientScene, domainContext);
				case 0:
					return new IndependentBaseToAdditionalPipeline(clientScene, domainContext);
				case 4:
					return new IndependentAdditionalToBasePipeline(clientScene, domainContext);
				}
				ESystemDomainSwitchType switchType = domainContext.SwitchType;
				switch (switchType - (1))
				{
				case ESystemDomainSwitchType.BaseToBase:
					num = 0;
					break;
				case ESystemDomainSwitchType.BaseToAdditional:
					num = 4;
					break;
				case ESystemDomainSwitchType.None:
					num = 1;
					break;
				case ESystemDomainSwitchType.AdditionalToBase:
					num = 2;
					break;
				default:
					return null;
				}
			}
		}

		public static string GetSceneLoadingName(SceneSwitchContext context)
		{
			int num = 1;
			CSceneLoading current = default;
			string text = default;
			List<(int, CSceneLoading)> list3 = default;
			Comparison<(int, CSceneLoading)> comparison2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!context.PrevSceneID.HasValue)
					{
						return string.Empty;
					}
					break;
				case 0:
				{
					List<(int, CSceneLoading)> list = new List<(int, CSceneLoading)>();
					List<CSceneLoading>.Enumerator enumerator = ((TBSceneLoading)(((Tables)(CfgManager.tables)).TBSceneLoading)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00db:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
								{
									int item = SystemDomainUtil.GetSceneLoadingConfigPriority((CSceneLoading)(current));
									list.Add((item, current));
									break;
								}
								default:
									current = enumerator.Current;
									if (SystemDomainUtil.IsSceneLoadingConfigMatch((CSceneLoading)(current), (SceneSwitchContext)(context)))
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0072;
									}
									num = 1;
									continue;
								}
								goto IL_00db;
								continue;
								end_IL_0072:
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
					num = 2;
					while (true)
					{
						List<(int, CSceneLoading)> list2;
						Comparison<(int priority, CSceneLoading cfg)> comparison;
						switch (num)
						{
						case 0:
						{
							CSceneLoading item2 = list[0].Item2;
							Log.LogInfo((string)("[Loading] 成功获取场景级别 Loading 配置，配置序号：{0}, 界面名称：{1}"), (((CSceneLoading)(item2)).LoadingID), (string)(((CSceneLoading)(item2)).UIPath));
							text = ((CSceneLoading)(item2)).UIPath;
							goto IL_01f0;
						}
						default:
							text = string.Empty;
							if (list.Count != 0)
							{
								num = 6;
								continue;
							}
							goto IL_01f0;
						case 3:
							list2 = list3;
							comparison = (<>c.<>9__10_0 = ((int priority, CSceneLoading cfg) lhs, (int priority, CSceneLoading cfg) rhs) => rhs.priority.CompareTo(lhs.priority));
							goto IL_0249;
						case 6:
							if (list.Count > (1))
							{
								num = 5;
								continue;
							}
							goto IL_01c7;
						case 1:
							list3.Sort(Comparer<(int, CSceneLoading)>.Create(comparison2));
							goto IL_01c7;
						case 4:
							if (string.IsNullOrEmpty(text))
							{
								text = "CommonLoadingPanel";
							}
							break;
						case 5:
							{
								list2 = list;
								comparison = <>c.<>9__10_0;
								if (comparison == null)
								{
									comparison2 = comparison;
									list3 = list2;
									num = 3;
									continue;
								}
								goto IL_0249;
							}
							IL_01f0:
							num = 4;
							continue;
							IL_01c7:
							num = 0;
							continue;
							IL_0249:
							comparison2 = comparison;
							list3 = list2;
							num = 1;
							continue;
						}
						break;
					}
					return text;
				}
				}
				num = 0;
			}
		}

		private unsafe static bool IsSceneLoadingConfigMatch(CSceneLoading cfg, SceneSwitchContext context)
		{
			int num = 10;
			<>c__DisplayClass11_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (((CSceneLoading)(cfg)).PreGameSceneID != obj.context.PrevSceneID.Value)
					{
						num = 14;
						break;
					}
					goto IL_00c8;
				case 12:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 13:
					if (((CSceneLoading)(cfg)).NextGameSceneID != obj.context.SceneID)
					{
						num = 5;
						break;
					}
					goto IL_024a;
				case 0:
					if (((CSceneLoading)(cfg)).PreGameSceneID != 0)
					{
						num = 11;
						break;
					}
					goto IL_00c8;
				case 2:
					if (((CSceneLoading)(cfg)).PreGameSceneID != 0)
					{
						num = 15;
						break;
					}
					goto IL_00c8;
				case 8:
					if (!CheckValidDungeonID((((CSceneLoading)(cfg)).PreGameSceneID), (((CSceneLoading)(cfg)).PrevDungeonID), (ESceneType)((int)obj.context.PrevSceneType), ref *(SystemDomainUtil.<>c__DisplayClass11_0*)((UIntPtr)(&obj))))
					{
						num = 12;
						break;
					}
					goto IL_00c8;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!obj.context.PrevSceneID.HasValue) ? 2 : 0);
					break;
				case 9:
					num = ((((CSceneLoading)(cfg)).PrevDungeonID == 0) ? 7 : 8);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					if (!CheckValidDungeonID((((CSceneLoading)(cfg)).NextGameSceneID), (((CSceneLoading)(cfg)).NextDungeonID), (ESceneType)((int)obj.context.SceneType), ref *(SystemDomainUtil.<>c__DisplayClass11_0*)((UIntPtr)(&obj))))
					{
						num = 1;
						break;
					}
					goto IL_024a;
				case 3:
					if (((CSceneLoading)(cfg)).NextGameSceneID != 0)
					{
						num = 13;
						break;
					}
					goto IL_024a;
				case 15:
					return (byte)(0) != 0;
				default:
					obj.context = context;
					num = ((((CSceneLoading)(cfg)).NextDungeonID != 0) ? 6 : 3);
					break;
				case 4:
					{
						return (byte)(1) != 0;
					}
					IL_00c8:
					num = 4;
					break;
					IL_024a:
					num = 9;
					break;
				}
			}
		}

		private static int GetSceneLoadingConfigPriority(CSceneLoading cfg)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Add((-201418147), (201418157));
					goto IL_0124;
				case 9:
					if (((CSceneLoading)(cfg)).NextDungeonID == 0)
					{
						num = 8;
						continue;
					}
					goto IL_003e;
				default:
					num2 = 0;
					if (((CSceneLoading)(cfg)).NextDungeonID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0124;
				case 8:
					if (((CSceneLoading)(cfg)).NextGameSceneID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_003e;
				case 7:
					num2 += 1;
					goto IL_003e;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 6:
					num2 += 10;
					goto IL_006a;
				case 2:
					if (((CSceneLoading)(cfg)).PrevDungeonID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_006a;
				case 4:
					if (((CSceneLoading)(cfg)).PrevDungeonID == 0)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					{
						if (((CSceneLoading)(cfg)).PreGameSceneID != 0)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0124:
					num = 2;
					continue;
					IL_006a:
					num = 9;
					continue;
					IL_003e:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		public static LoadingConfig GetSystemLoadingConfig(SystemDomainSwitchContext context)
		{
			switch (0)
			{
			default:
			{
				List<(int, CSystemLoading)> list = new List<(int, CSystemLoading)>();
				List<CSystemLoading>.Enumerator enumerator = ((TBSsytemLoading)(((Tables)(CfgManager.tables)).TBSsytemLoading)).DataList.GetEnumerator();
				int num;
				try
				{
					CSystemLoading current = default;
					while (true)
					{
						IL_00b9:
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (SystemDomainUtil.IsSystemLoadingConfigMatch((CSystemLoading)(current), (SystemDomainSwitchContext)(context)))
								{
									num = 0;
									continue;
								}
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0050;
								}
								num = 2;
								continue;
							case 0:
							{
								int item = SystemDomainUtil.GetSystemLoadingConfigPriority((CSystemLoading)(current));
								list.Add((item, current));
								break;
							}
							}
							goto IL_00b9;
							continue;
							end_IL_0050:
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
				num = 1;
				List<(int, CSystemLoading)> list2 = default;
				Comparison<(int, CSystemLoading)> comparison = default;
				while (true)
				{
					List<(int, CSystemLoading)> list3;
					Comparison<(int priority, CSystemLoading cfg)> comparison2;
					switch (num)
					{
					case 5:
						list3 = list2;
						comparison2 = (<>c.<>9__13_0 = ((int priority, CSystemLoading cfg) lhs, (int priority, CSystemLoading cfg) rhs) => rhs.priority.CompareTo(lhs.priority));
						goto IL_01b1;
					case 4:
						list2.Sort(Comparer<(int, CSystemLoading)>.Create(comparison));
						goto IL_0129;
					case 0:
						if (list.Count > (1))
						{
							num = 3;
							break;
						}
						goto IL_0129;
					case 3:
						list3 = list;
						comparison2 = <>c.<>9__13_0;
						if (comparison2 == null)
						{
							comparison = comparison2;
							list2 = list3;
							num = 5;
							break;
						}
						goto IL_01b1;
					default:
						if (list.Count == 0)
						{
							return LoadingConfig.Default;
						}
						num = 0;
						break;
					case 2:
						{
							CSystemLoading item2 = list[0].Item2;
							Log.LogInfo((string)("[Loading] 成功获取系统级别 Loading 配置，配置序号：{0}, 界面名称：{1}，是否覆盖场景级别：{2}"), (((CSystemLoading)(item2)).LoadingID), (string)(((CSystemLoading)(item2)).UIPath), ((((uint)((CSystemLoading)(item2)).OverrideSceneLoading > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
							return new LoadingConfig
							{
								UIPath = ((CSystemLoading)(item2)).UIPath,
								OverrideSceneLevel = ((uint)((CSystemLoading)(item2)).OverrideSceneLoading > (uint)(0))
							};
						}
						IL_0129:
						num = 2;
						break;
						IL_01b1:
						comparison = comparison2;
						list2 = list3;
						num = 4;
						break;
					}
				}
			}
			}
		}

		private static bool IsSystemLoadingConfigMatch(CSystemLoading cfg, SystemDomainSwitchContext context)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (((CSystemLoading)(cfg)).NextDomainType != context.NextDomainType)
					{
						num = 7;
						break;
					}
					goto IL_00b5;
				case 11:
					if (((CSystemLoading)(cfg)).NextDomainCategory != (ESystemDomainCategory)-1)
					{
						num = 8;
						break;
					}
					goto IL_00b5;
				case 7:
					return (byte)(0) != 0;
				case 6:
					if (((CSystemLoading)(cfg)).PrevDomainCategory != (ESystemDomainCategory)-1)
					{
						num = 5;
						break;
					}
					goto IL_014d;
				case 9:
					return (byte)(0) != 0;
				case 12:
					num = ((((CSystemLoading)(cfg)).PrevDomainType == (ESystemDomainType)-1) ? 6 : 3);
					break;
				case 3:
					if (((CSystemLoading)(cfg)).PrevDomainType != context.PrevDomainType)
					{
						num = 9;
						break;
					}
					goto IL_014d;
				case 5:
					if (((CSystemLoading)(cfg)).PrevDomainCategory != context.PrevDomainCategory)
					{
						num = 2;
						break;
					}
					goto IL_014d;
				default:
					num = ((((CSystemLoading)(cfg)).NextDomainType == (ESystemDomainType)-1) ? 11 : 10);
					break;
				case 2:
					return (byte)(0) != 0;
				case 8:
					if (((CSystemLoading)(cfg)).NextDomainCategory != context.NextDomainCategory)
					{
						num = 0;
						break;
					}
					goto IL_00b5;
				case 0:
					return (byte)(0) != 0;
				case 1:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_014d:
					num = 1;
					break;
					IL_00b5:
					num = 12;
					break;
				}
			}
		}

		private static int GetSystemLoadingConfigPriority(CSystemLoading cfg)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((CSystemLoading)(cfg)).NextDomainType != (ESystemDomainType)-1)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				case 2:
					if (((CSystemLoading)(cfg)).PrevDomainType != (ESystemDomainType)-1)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_003e;
					}
					IL_003e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}
	}
}
