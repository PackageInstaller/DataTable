namespace StoryFlowSequencer
{
	public static class StoryFlowSceneAnchorIntegration
	{
		private static readonly List<StoryFlowSceneManager.StoryFlowSceneAnchorEntry> ScratchEntries;

		static StoryFlowSceneAnchorIntegration()
		{
			ScratchEntries = new List<StoryFlowSceneManager.StoryFlowSceneAnchorEntry>();
			StoryFlowSceneManager.sceneAnchorProvider = CollectSceneAnchors;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void InitializeOnLoadRuntime()
		{
			StoryFlowSceneManager.sceneAnchorProvider = CollectSceneAnchors;
		}

		private unsafe static IReadOnlyList<StoryFlowSceneManager.StoryFlowSceneAnchorEntry> CollectSceneAnchors()
		{
			int num = 5;
			int num3 = default;
			GameObject[] array = default;
			UnityEngine.SceneManagement.Scene scene = default;
			int num2 = default;
			GameObject gameObject = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					if (num3 >= array.Length)
					{
						goto IL_0064;
					}
					num = 3;
					break;
				case 8:
					scene = SceneManager.GetSceneAt((num2));
					if (((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->isLoaded)
					{
						num = 4;
						break;
					}
					goto IL_0064;
				case 3:
					gameObject = array[num3];
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_0171;
					}
					num = 6;
					break;
				case 6:
					obj2 = ((GameObject)(gameObject)).transform;
					goto IL_0171;
				default:
					ScratchEntries.Clear();
					num2 = 0;
					goto IL_007f;
				case 4:
					array = ((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->GetRootGameObjects();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0097;
				case 7:
					StoryFlowSceneAnchorIntegration.CollectFromSceneRoot((Transform)(obj));
					num3 += 1;
					goto IL_0097;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007f;
				case 2:
					{
						if (num2 < SceneManager.sceneCount)
						{
							num = 8;
							break;
						}
						return ScratchEntries;
					}
					IL_0097:
					num = 1;
					break;
					IL_007f:
					num = 2;
					break;
					IL_0064:
					num = 0;
					break;
					IL_0171:
					obj = obj2;
					num = 7;
					break;
				}
			}
		}

		private static void CollectFromSceneRoot(Transform sceneRoot)
		{
			int num = 5;
			StationTemplatePicker[] array = default;
			int num2 = default;
			StationTemplatePicker stationTemplatePicker = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					array = ((UnityEngine.Component)(sceneRoot)).GetComponentsInChildren<StationTemplatePicker>((((byte)(1))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 0:
					ScratchEntries.Add(new StoryFlowSceneManager.StoryFlowSceneAnchorEntry
					{
						name = ((UnityEngine.Object)(stationTemplatePicker)).name,
						transform = ((UnityEngine.Component)(stationTemplatePicker)).transform
					});
					goto IL_006e;
				default:
					if (!(UnityEngine.Object)(sceneRoot) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					stationTemplatePicker = array[num2];
					if (!(UnityEngine.Object)(stationTemplatePicker) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_006e;
				case 4:
					{
						if (num2 < array.Length)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_006e:
					num = 1;
					continue;
				}
				num = 4;
			}
		}
	}
}
