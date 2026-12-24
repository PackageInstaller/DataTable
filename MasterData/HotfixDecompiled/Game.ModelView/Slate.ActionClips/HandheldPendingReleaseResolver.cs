namespace Slate.ActionClips
{
	internal static class HandheldPendingReleaseResolver
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<HandheldManage> <>9__2_0;

			internal bool <MarkPendingRelease>b__2_0(HandheldManage m)
			{
				return (UnityEngine.Object)(m) == (UnityEngine.Object)(null);
			}
		}

		private static readonly List<HandheldManage> PendingManagers = new List<HandheldManage>();

		private static bool _subscribed;

		public static void MarkPendingRelease(HandheldManage manager, int slotID, object owner)
		{
			int num = 1;
			Predicate<HandheldManage> match = default;
			List<HandheldManage> list2 = default;
			while (true)
			{
				List<HandheldManage> list;
				Predicate<HandheldManage> predicate;
				switch (num)
				{
				case 7:
					if (!((HandheldManage)(manager)).ClipRelevanceMarkPendingRelease((slotID), (owner)))
					{
						return;
					}
					num = 5;
					break;
				case 3:
					HandheldManage.PendingReleaseHoldCondition = DialogueUtil.GetHasPreExecution;
					goto IL_00a2;
				case 5:
					list = PendingManagers;
					predicate = <>c.<>9__2_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list;
						num = 2;
						break;
					}
					goto IL_011a;
				default:
					if (!(UnityEngine.Object)(manager) == (UnityEngine.Object)(null))
					{
						if (HandheldManage.PendingReleaseHoldCondition == null)
						{
							num = 3;
							break;
						}
						goto IL_00a2;
					}
					return;
				case 0:
					list2.RemoveAll(match);
					if (!PendingManagers.Contains(manager))
					{
						num = 4;
						break;
					}
					goto IL_00f4;
				case 2:
					list = list2;
					predicate = (<>c.<>9__2_0 = (HandheldManage m) => (UnityEngine.Object)(m) == (UnityEngine.Object)(null));
					goto IL_011a;
				case 4:
					PendingManagers.Add(manager);
					goto IL_00f4;
				case 6:
					{
						Cutscene.OnCutsceneStarted += (Action<Cutscene>)(new Action<Cutscene>(OnCutsceneStarted));
						_subscribed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_00f4:
					if (_subscribed)
					{
						return;
					}
					num = 6;
					break;
					IL_011a:
					match = predicate;
					list2 = list;
					num = 0;
					break;
					IL_00a2:
					num = 7;
					break;
				}
			}
		}

		private static void OnCutsceneStarted(Cutscene cutscene)
		{
			HandheldManage handheldManage = default;
			HandheldManage[] array = default;
			int num2 = default;
			int num3 = default;
						goto __obf_state_644_default;
			__obf_state_644_0:
				handheldManage = array[num2];
				if ((UnityEngine.Object)(handheldManage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_644_3;
				}
				goto IL_00d3;
			__obf_state_644_3:
				((HandheldManage)(handheldManage)).ScheduleResolveClipPendingRelease((num3));
				goto IL_00d3;
			__obf_state_644_default:
				{
					Cutscene.OnCutsceneStarted -= (Action<Cutscene>)(new Action<Cutscene>(OnCutsceneStarted));
					_subscribed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = HandheldManage.CurrentPendingSequence;
					HandheldManage[] array2 = PendingManagers.ToArray();
					PendingManagers.Clear();
					array = array2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003e;
				}
			__obf_state_644_2:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_003e;
			__obf_state_644_4:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_644_0;
					}
					return;
				}
			IL_00d3:
				goto __obf_state_644_2;
			IL_003e:
				goto __obf_state_644_4;


		}
	}
}
