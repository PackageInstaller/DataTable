namespace VGame.FunctionView
{
	public class GetWeatherIdNodeHandler : ATriggerNodeHandler<GetWeatherIdNode>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static ValueHandler<int> <>9__0_0;

			internal int <RegisterPorts>b__0_0()
			{
				int num = 1;
				IStoryDataProvider storyDataProvider = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return 0;
					case 2:
						return ((IStoryDataProvider)(storyDataProvider)).GetWeatherID();
					}
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 0 : 2);
				}
			}
		}

		public override void RegisterPorts(GetWeatherIdNode flowNode)
		{
			int num = 0;
			ValueHandler<int> valueHandler2 = default;
			object obj2 = default;
			GetWeatherIdNode getWeatherIdNode2 = default;
			while (true)
			{
				GetWeatherIdNode getWeatherIdNode3;
				object obj3;
				ValueHandler<int> valueHandler3;
				switch (num)
				{
				default:
					getWeatherIdNode3 = flowNode;
					obj3 = "WeatherId";
					valueHandler3 = <>c.<>9__0_0;
					if (valueHandler3 == null)
					{
						valueHandler2 = valueHandler3;
						obj2 = obj3;
						getWeatherIdNode2 = getWeatherIdNode3;
						num = 1;
						break;
					}
					goto IL_0059;
				case 1:
					getWeatherIdNode3 = getWeatherIdNode2;
					obj3 = obj2;
					valueHandler3 = (<>c.<>9__0_0 = () =>
					{
						int num2 = 1;
						IStoryDataProvider storyDataProvider = default;
						while (true)
						{
							switch (num2)
							{
							default:
								storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
								num2 = ((storyDataProvider == null) ? 0 : 2);
								break;
							case 0:
								return 0;
							case 2:
								return ((IStoryDataProvider)(storyDataProvider)).GetWeatherID();
							}
						}
					});
					goto IL_0059;
				case 2:
					{
						GetWeatherIdNode getWeatherIdNode = getWeatherIdNode2;
						object obj = obj2;
						ValueHandler<int> valueHandler = valueHandler2;
						TraceRt.ViewEnter((ExprUtility.Add((-1666547716), (1848185159))));
						((FlowNode)(getWeatherIdNode)).AddValueOutput((string)(obj), (ValueHandler<int>)(valueHandler), (string)(""));
						TraceRt.ViewExit();
						return;
					}
					IL_0059:
					valueHandler2 = valueHandler3;
					obj2 = obj3;
					getWeatherIdNode2 = getWeatherIdNode3;
					num = 2;
					break;
				}
			}
		}
	}
}
