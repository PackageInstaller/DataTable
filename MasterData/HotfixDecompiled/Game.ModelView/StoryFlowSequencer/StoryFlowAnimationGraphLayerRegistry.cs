namespace StoryFlowSequencer
{
	internal static class StoryFlowAnimationGraphLayerRegistry
	{
		private static readonly Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationGraphLayerFactory> Factories;

		static StoryFlowAnimationGraphLayerRegistry()
		{
			Factories = new Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationGraphLayerFactory>();
			StoryFlowAnimationGraphLayerRegistry.RegisterClipLayer((StoryFlowAnimationLayerType)(ExprUtility.Multiply((-1691519837), (0))));
			StoryFlowAnimationGraphLayerRegistry.RegisterClipLayer((StoryFlowAnimationLayerType)(12));
			StoryFlowAnimationGraphLayerRegistry.RegisterClipLayer((StoryFlowAnimationLayerType)(2));
			StoryFlowAnimationGraphLayerRegistry.RegisterClipLayer((StoryFlowAnimationLayerType)(6));
			StoryFlowAnimationGraphLayerRegistry.RegisterClipLayer((StoryFlowAnimationLayerType)(8));
			StoryFlowAnimationGraphLayerRegistry.RegisterClipLayer((StoryFlowAnimationLayerType)(9));
			StoryFlowAnimationGraphLayerRegistry.Register((StoryFlowAnimationLayerType)(7), (StoryFlowAnimationGraphLayerFactory)((StoryFlowAnimationGraphLayerFactory)(() => new StoryFlowEyesOverrideGraphLayer())));
			StoryFlowAnimationGraphLayerRegistry.Register((StoryFlowAnimationLayerType)(3), (StoryFlowAnimationGraphLayerFactory)((StoryFlowAnimationGraphLayerFactory)(() => new StoryFlowFaceBlendShapeGraphLayer())));
		}

		internal static void Register(StoryFlowAnimationLayerType layerType, StoryFlowAnimationGraphLayerFactory factory)
		{
			if (factory != null)
			{
				switch (0)
				{
				}
				Factories[layerType] = factory;
			}
		}

		internal static void RegisterClipLayer(StoryFlowAnimationLayerType layerType)
		{
			StoryFlowAnimationGraphLayerRegistry.Register((StoryFlowAnimationLayerType)((int)layerType), (StoryFlowAnimationGraphLayerFactory)((StoryFlowAnimationGraphLayerFactory)(() => new StoryFlowClipAnimationGraphLayer(layerType))));
		}

		internal static void CreateGraphLayers(Dictionary<StoryFlowAnimationLayerType, IStoryFlowAnimationGraphLayer> results)
		{
			if (results == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationGraphLayerFactory>.Enumerator enumerator = Factories.GetEnumerator();
				try
				{
					KeyValuePair<StoryFlowAnimationLayerType, StoryFlowAnimationGraphLayerFactory> current = default;
					IStoryFlowAnimationGraphLayer storyFlowAnimationGraphLayer = default;
					object obj2 = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							object obj;
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current.Value == null)
								{
									obj = null;
									goto IL_00c1;
								}
								num = 3;
								continue;
							case 3:
								obj = current.Value();
								goto IL_00c1;
							case 2:
								results[((IStoryFlowAnimationGraphLayer)(storyFlowAnimationGraphLayer)).layerType] = storyFlowAnimationGraphLayer;
								break;
							case 4:
								storyFlowAnimationGraphLayer = (IStoryFlowAnimationGraphLayer)obj2;
								if (storyFlowAnimationGraphLayer != null)
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								{
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								IL_00c1:
								obj2 = obj;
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
	}
}
