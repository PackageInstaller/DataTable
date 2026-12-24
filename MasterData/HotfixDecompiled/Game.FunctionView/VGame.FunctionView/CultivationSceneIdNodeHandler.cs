namespace VGame.FunctionView
{
	public class CultivationSceneIdNodeHandler : ATriggerNodeHandler<CultivationSceneIdNode>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static ValueHandler<int> <>9__0_2;

			internal int <RegisterPorts>b__0_2()
			{
				int num = 2;
				IStoryDataProvider storyDataProvider = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return 0;
					case 1:
						return ((IStoryDataProvider)(storyDataProvider)).GetWeatherID();
					}
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 1 : 0);
				}
			}
		}

		public override void RegisterPorts(CultivationSceneIdNode flowNode)
		{
			int num = 2;
			CultivationSceneIdNode cultivationSceneIdNode2 = default;
			object obj2 = default;
			ValueHandler<int> valueHandler2 = default;
			while (true)
			{
				CultivationSceneIdNode cultivationSceneIdNode3;
				object obj3;
				ValueHandler<int> valueHandler5;
				switch (num)
				{
				case 0:
					cultivationSceneIdNode3 = cultivationSceneIdNode2;
					obj3 = obj2;
					valueHandler5 = (<>c.<>9__0_2 = () =>
					{
						int num2 = 2;
						IStoryDataProvider storyDataProvider = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								return 0;
							default:
								storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
								num2 = ((storyDataProvider != null) ? 1 : 0);
								break;
							case 1:
								return ((IStoryDataProvider)(storyDataProvider)).GetWeatherID();
							}
						}
					});
					goto IL_00f9;
				default:
				{
					CCultivationStandby standbyCfg = CultivationDisplayUtility.GetStandbyCfg();
					ValueHandler<int> valueHandler3 = () =>
					{
						int result = default;
												goto __obf_state_170_default;
						__obf_state_170_0:
							{
								int num3 = ((CCultivationStandby)(standbyCfg)).SceneID;
								if (((TbStoryScene)(((Tables)(CfgManager.tables)).TbStoryScene)).GetOrDefault((num3)) != null)
								{
									result = num3;
								}
								return result;
							}
						__obf_state_170_default:
							result = 0;
							if (standbyCfg == null)
							{
								return result;
							}
							goto __obf_state_170_0;


					};
					TraceRt.ViewEnter((453124655));
					((FlowNode)(flowNode)).AddValueOutput((string)("SceneId"), (ValueHandler<int>)(valueHandler3), (string)(""));
					TraceRt.ViewExit();
					ValueHandler<int> valueHandler4 = () =>
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
							{
								int result = 0;
								if (standbyCfg == null)
								{
									return result;
								}
								break;
							}
							case 0:
								return (int)((CCultivationStandby)(standbyCfg)).SceneSubLevelType;
							}
							num2 = 0;
						}
					};
					TraceRt.ViewEnter((388669220));
					((FlowNode)(flowNode)).AddValueOutput((string)("SceneStateId"), (ValueHandler<int>)(valueHandler4), (string)(""));
					TraceRt.ViewExit();
					cultivationSceneIdNode3 = flowNode;
					obj3 = "WeatherId";
					valueHandler5 = <>c.<>9__0_2;
					if (valueHandler5 == null)
					{
						valueHandler2 = valueHandler5;
						obj2 = obj3;
						cultivationSceneIdNode2 = cultivationSceneIdNode3;
						num = 0;
						break;
					}
					goto IL_00f9;
				}
				case 1:
					{
						CultivationSceneIdNode cultivationSceneIdNode = cultivationSceneIdNode2;
						object obj = obj2;
						ValueHandler<int> valueHandler = valueHandler2;
						TraceRt.ViewEnter((442714072));
						((FlowNode)(cultivationSceneIdNode)).AddValueOutput((string)(obj), (ValueHandler<int>)(valueHandler), (string)(""));
						TraceRt.ViewExit();
						return;
					}
					IL_00f9:
					valueHandler2 = valueHandler5;
					obj2 = obj3;
					cultivationSceneIdNode2 = cultivationSceneIdNode3;
					num = 1;
					break;
				}
			}
		}
	}
}
