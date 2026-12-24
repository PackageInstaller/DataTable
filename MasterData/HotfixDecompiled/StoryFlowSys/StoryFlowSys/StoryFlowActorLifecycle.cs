namespace StoryFlowSys
{
	public static class StoryFlowActorLifecycle
	{
		private static readonly List<IStoryFlowActorComponent> s_dormancyTargets = new List<IStoryFlowActorComponent>(8);

		private static readonly List<IStoryFlowActorComponent> s_sessionTargets = new List<IStoryFlowActorComponent>(8);

		public static void Initialize()
		{
			GameObjectExtensions.FakeActiveChanged -= (Action<GameObject, bool>)(new Action<GameObject, bool>(OnFakeActiveChanged));
			GameObjectExtensions.FakeActiveChanged += (Action<GameObject, bool>)(new Action<GameObject, bool>(OnFakeActiveChanged));
		}

		public static void Shutdown()
		{
			GameObjectExtensions.FakeActiveChanged -= (Action<GameObject, bool>)(new Action<GameObject, bool>(OnFakeActiveChanged));
		}

		public static void Wake(LogicPerformGraphBase graph)
		{
					goto __obf_state_3_default;
			__obf_state_3_0:
				if (((LogicPerformGraphBase)(graph)).IsDormant)
				{
					goto __obf_state_3_1;
				}
				return;
			__obf_state_3_default:
				if ((UnityEngine.Object)(graph) != (UnityEngine.Object)(null))
				{
					goto __obf_state_3_0;
				}
				return;
			__obf_state_3_1:
				StoryFlowActorLifecycle.SetDormant((LogicPerformGraphBase)(graph), (((byte)(0))) != 0);
				return;


		}

		public unsafe static void EndSession(GameObject actor)
		{
			int num = 4;
			CharacterPerformGraph characterPerformGraph = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!((LogicPerformGraphBase)(characterPerformGraph)).IsDormant)
					{
						num = 5;
						break;
					}
					goto IL_00fe;
				case 5:
					StoryFlowActorLifecycle.SetDormant((LogicPerformGraphBase)(characterPerformGraph), (((byte)(1))) != 0);
					goto IL_00fe;
				case 1:
					((IStoryFlowActorComponent)(s_sessionTargets[num2])).OnActorSessionEnd();
					num2 += 1;
					goto IL_00a2;
				case 7:
					((GameObject)(actor)).GetComponents((List<IStoryFlowActorComponent>)(s_sessionTargets));
					num2 = 0;
					goto IL_00a2;
				case 6:
					num = ((num2 < s_sessionTargets.Count) ? 1 : 3);
					break;
				default:
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 0:
					if (((GameObject)(actor)).TryGetComponent(out *(CharacterPerformGraph*)((UIntPtr)(&characterPerformGraph))))
					{
						num = 2;
						break;
					}
					goto IL_00fe;
				case 3:
					{
						s_sessionTargets.Clear();
						return;
					}
					IL_00a2:
					num = 6;
					break;
					IL_00fe:
					num = 7;
					break;
				}
			}
		}

		private unsafe static void OnFakeActiveChanged(GameObject actor, bool visible)
		{
			CharacterPerformGraph characterPerformGraph = default;
					goto __obf_state_4_default;
			__obf_state_4_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_4_1;
			__obf_state_4_0:
				StoryFlowActorLifecycle.SetDormant((LogicPerformGraphBase)(characterPerformGraph), ((((visible ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_4_2:
				if (((LogicPerformGraphBase)(characterPerformGraph)).IsDormant == visible)
				{
					goto __obf_state_4_0;
				}
				return;
			__obf_state_4_1:
				if (((GameObject)(actor)).TryGetComponent(out *(CharacterPerformGraph*)((UIntPtr)(&characterPerformGraph))))
				{
					goto __obf_state_4_2;
				}
				return;


		}

		private static void SetDormant(LogicPerformGraphBase graph, bool dormant)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((LogicPerformGraphBase)(graph)).IsDormant = ((dormant ? ((byte)1) : ((byte)0))) != 0;
					((GameObject)(((UnityEngine.Component)(graph)).gameObject)).GetComponents((List<IStoryFlowActorComponent>)(s_dormancyTargets));
					num2 = 0;
					goto IL_0026;
				case 5:
					if (num2 < s_dormancyTargets.Count)
					{
						num = ((!dormant) ? 1 : 3);
					}
					else
					{
						num = 2;
					}
					break;
				case 1:
					((IStoryFlowActorComponent)(s_dormancyTargets[num2])).OnActorWake();
					goto IL_00a6;
				case 3:
					((IStoryFlowActorComponent)(s_dormancyTargets[num2])).OnActorSleep();
					goto IL_00a6;
				case 4:
					num2 += 1;
					goto IL_0026;
				case 2:
					{
						s_dormancyTargets.Clear();
						return;
					}
					IL_00a6:
					num = 4;
					break;
					IL_0026:
					num = 5;
					break;
				}
			}
		}
	}
}
