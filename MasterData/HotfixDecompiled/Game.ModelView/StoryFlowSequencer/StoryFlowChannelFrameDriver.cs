namespace StoryFlowSequencer
{
	internal sealed class StoryFlowChannelFrameDriver : StoryFlowRuntimeBehaviourBase
	{
		private struct Binding(object key, Action callback)
		{
			public readonly object key = key;

			public readonly Action callback = callback;
		}

		private readonly List<Binding> _bindings = new List<Binding>();

		[SerializeField]
		private StoryFlowRuntimeRefreshLayer _layer;

		protected override StoryFlowRuntimeRefreshLayer refreshLayer => _layer;

		internal static StoryFlowChannelFrameDriver GetOrAdd(GameObject actor, StoryFlowRuntimeRefreshLayer layer)
		{
			int num = 1;
			int num2 = default;
			StoryFlowChannelFrameDriver[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 < array.Length) ? 4 : 3);
					break;
				default:
					array = ((GameObject)(actor)).GetComponents<StoryFlowChannelFrameDriver>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0059;
				case 5:
					return array[num2];
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0059;
				case 4:
					num = ((array[num2]._layer != layer) ? 2 : 5);
					break;
				case 3:
					{
						StoryFlowChannelFrameDriver storyFlowChannelFrameDriver = ((GameObject)(actor)).AddComponent<StoryFlowChannelFrameDriver>();
						storyFlowChannelFrameDriver._layer = layer;
						return storyFlowChannelFrameDriver;
					}
					IL_0059:
					num = 0;
					break;
				}
			}
		}

		internal void BindFrameCommit(object channelKey, Action refreshFrame)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_00a9;
				case 5:
					num = ((num2 < _bindings.Count) ? 4 : 2);
					break;
				case 4:
					num = ((_bindings[num2].key == channelKey) ? 3 : 0);
					break;
				case 3:
					_bindings[num2] = new Binding(channelKey, refreshFrame);
					return;
				case 0:
					num2 += 1;
					goto IL_00a9;
				case 2:
					{
						_bindings.Add(new Binding(channelKey, refreshFrame));
						return;
					}
					IL_00a9:
					num = 5;
					break;
				}
			}
		}

		internal void UnbindFrameCommit(object channelKey)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					_bindings.RemoveAt(num2);
					return;
				case 2:
					if (num2 >= _bindings.Count)
					{
						return;
					}
					num = 3;
					break;
				default:
					num2 = 0;
					goto IL_0055;
				case 3:
					num = ((_bindings[num2].key == channelKey) ? 4 : 1);
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0055;
					}
					IL_0055:
					num = 2;
					break;
				}
			}
		}

		internal static void UnbindFrameCommit(GameObject actor, StoryFlowRuntimeRefreshLayer layer, object channelKey)
		{
			int num = 0;
			StoryFlowChannelFrameDriver[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((StoryFlowChannelFrameDriver)(array[num2])).UnbindFrameCommit((channelKey));
					return;
				default:
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005e;
				case 5:
					array = ((GameObject)(actor)).GetComponents<StoryFlowChannelFrameDriver>();
					num2 = 0;
					goto IL_005e;
				case 1:
					num = ((array[num2]._layer == layer) ? 2 : 4);
					break;
				case 3:
					{
						if (num2 < array.Length)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_005e:
					num = 3;
					break;
				}
			}
		}

		protected override void OnStoryFlowRuntimeRefresh(StoryFlowRuntimeRefreshArgs args)
		{
			int num = 3;
			Action action = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					action();
					goto case 4;
				case 2:
					if (num2 >= _bindings.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					num = 0;
					continue;
				case 1:
				{
					Action callback = _bindings[num2].callback;
					if (callback == null)
					{
						action = callback;
						num = 4;
					}
					else
					{
						action = callback;
						num = 5;
					}
					continue;
				}
				default:
					num2 = 0;
					break;
				case 0:
					num2 += 1;
					break;
				}
				num = 2;
			}
		}
	}
}
