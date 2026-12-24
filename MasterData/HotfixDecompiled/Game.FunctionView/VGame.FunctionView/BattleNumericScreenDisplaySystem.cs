namespace VGame.FunctionView
{
	[FriendOf(typeof(BattleNumericScreenDisplayHolder))]
	public static class BattleNumericScreenDisplaySystem
	{
		[Event(SceneType.Current)]
		public class NumericDisplay_InitEvent : AEvent<Evt_InitLogShowrOnGUI>
		{
			protected override void Run(Scene scene, Evt_InitLogShowrOnGUI argv)
			{
				int num = 1;
				BattleNumericScreenDisplay battleNumericScreenDisplay = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						battleNumericScreenDisplay = new BattleNumericScreenDisplay(scene);
						TraceRt.ViewEnter((430021328));
						BattleNumericScreenDisplayHolder battleNumericScreenDisplayHolder = ((Entity)(scene)).GetOrAddComponent<BattleNumericScreenDisplayHolder>();
						TraceRt.ViewExit();
						BattleNumericScreenDisplaySystem.SetupDisplay((BattleNumericScreenDisplayHolder)(battleNumericScreenDisplayHolder), (BattleNumericScreenDisplay)(battleNumericScreenDisplay));
						if ((UnityEngine.Object)(UnityEngine.ResourceManagement.Util.ComponentSingleton<OnGuiTransponder>.Instance) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					}
					case 0:
						((OnGuiTransponder)(UnityEngine.ResourceManagement.Util.ComponentSingleton<OnGuiTransponder>.Instance)).ShowLogToScreenEvent += (OnGuiTransponder.ShowLogToScreenDelegate)(new OnGuiTransponder.ShowLogToScreenDelegate(battleNumericScreenDisplay.OnGUI));
						return;
					}
					num = 0;
				}
			}
		}

		[Event(SceneType.Current)]
		public class NumericDisplay_UnInitEvent : AEvent<Evt_UnInitLogShowrOnGUI>
		{
			protected override void Run(Scene scene, Evt_UnInitLogShowrOnGUI argv)
			{
				BattleNumericScreenDisplayHolder battleNumericScreenDisplayHolder = default;
				BattleNumericScreenDisplay battleNumericScreenDisplay = default;
								goto __obf_state_71_default;
				__obf_state_71_4:
					if ((UnityEngine.Object)(UnityEngine.ResourceManagement.Util.ComponentSingleton<OnGuiTransponder>.Instance) != (UnityEngine.Object)(null))
					{
						goto __obf_state_71_2;
					}
					goto IL_006e;
				__obf_state_71_default:
					battleNumericScreenDisplayHolder = ((Entity)(scene)).GetComponent<BattleNumericScreenDisplayHolder>();
					if (battleNumericScreenDisplayHolder == null)
					{
						return;
					}
					goto __obf_state_71_0;
				__obf_state_71_2:
					((OnGuiTransponder)(UnityEngine.ResourceManagement.Util.ComponentSingleton<OnGuiTransponder>.Instance)).ShowLogToScreenEvent -= (OnGuiTransponder.ShowLogToScreenDelegate)(new OnGuiTransponder.ShowLogToScreenDelegate(battleNumericScreenDisplay.OnGUI));
					goto IL_006e;
				__obf_state_71_0:
					battleNumericScreenDisplay = BattleNumericScreenDisplaySystem.GetDisplay((BattleNumericScreenDisplayHolder)(battleNumericScreenDisplayHolder));
					if (battleNumericScreenDisplay != null)
					{
						goto __obf_state_71_4;
					}
					goto IL_006e;
				__obf_state_71_3:
					{
						TraceRt.ViewEnter((39271835));
						((Entity)(scene)).RemoveComponent<BattleNumericScreenDisplayHolder>();
						TraceRt.ViewExit();
						return;
					}
				IL_006e:
					goto __obf_state_71_3;


			}
		}

		[EntitySystem]
		public class VGame_FunctionView_BattleNumericScreenDisplayHolder_AwakeSystem : AwakeSystem<BattleNumericScreenDisplayHolder>
		{
			protected override void Awake(BattleNumericScreenDisplayHolder self)
			{
				BattleNumericScreenDisplaySystem.Awake((BattleNumericScreenDisplayHolder)(self));
			}
		}

		[EntitySystem]
		public class VGame_FunctionView_BattleNumericScreenDisplayHolder_DestroySystem : DestroySystem<BattleNumericScreenDisplayHolder>
		{
			protected override void Destroy(BattleNumericScreenDisplayHolder self)
			{
				BattleNumericScreenDisplaySystem.Destroy((BattleNumericScreenDisplayHolder)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this BattleNumericScreenDisplayHolder self)
		{
		}

		[EntitySystem]
		private static void Destroy(this BattleNumericScreenDisplayHolder self)
		{
						goto __obf_state_72_default;
			__obf_state_72_1:
				((BattleNumericScreenDisplay)(self.Display)).Dispose();
				goto IL_005d;
			__obf_state_72_2:
				if ((UnityEngine.Object)(UnityEngine.ResourceManagement.Util.ComponentSingleton<OnGuiTransponder>.Instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_72_4;
				}
				goto IL_004d;
			__obf_state_72_4:
				((OnGuiTransponder)(UnityEngine.ResourceManagement.Util.ComponentSingleton<OnGuiTransponder>.Instance)).ShowLogToScreenEvent -= (OnGuiTransponder.ShowLogToScreenDelegate)(new OnGuiTransponder.ShowLogToScreenDelegate(self.Display.OnGUI));
				goto IL_004d;
			__obf_state_72_default:
				if (self.Display != null)
				{
					goto __obf_state_72_2;
				}
				goto IL_005d;
			__obf_state_72_3:
				{
					self.Display = null;
					return;
				}
			IL_005d:
				goto __obf_state_72_3;
			IL_004d:
				goto __obf_state_72_1;


		}

		public static void SetupDisplay(BattleNumericScreenDisplayHolder holder, BattleNumericScreenDisplay display)
		{
			holder.Display = display;
		}

		public static BattleNumericScreenDisplay GetDisplay(BattleNumericScreenDisplayHolder holder)
		{
			return holder.Display;
		}
	}
}
