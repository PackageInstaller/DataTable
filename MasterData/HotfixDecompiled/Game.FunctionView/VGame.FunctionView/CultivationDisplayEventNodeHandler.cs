namespace VGame.FunctionView
{
	public class CultivationDisplayEventNodeHandler : AExecTriggerNodeHandler<CultivationDisplayEventNode>
	{
		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(CultivationDisplayEventNode node)
		{
			TraceRt.ViewEnter((ExprUtility.Xor((2063884831), (1980662499))));
			FlowOutput globalInteractOutput = ((FlowNode)(node)).AddFlowOutput((string)("GlobalInteractOut"), (string)(""));
			TraceRt.ViewExit();
			node.globalInteractOutput = globalInteractOutput;
		}

		protected override void Exec(Flow flow, CultivationDisplayEventNode node)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((FlowNode)(node)).isPreparing)
					{
						return;
					}
					break;
				case 0:
					node.cachedFlow = flow;
					((CultivationDisplayEventNodeHandler)(this)).RegisterEvents((CultivationDisplayEventNode)(node));
					return;
				}
				num = 0;
			}
		}

		public override void OnGraphStoped(CultivationDisplayEventNode node)
		{
			((CultivationDisplayEventNodeHandler)(this)).UnRegisterEvents((CultivationDisplayEventNode)(node));
		}

		private void RegisterEvents(CultivationDisplayEventNode node)
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = ((CultivationDisplayEventNode)(node)).eventDispatcherComponent;
					if (eventDispatcherComponent != null)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationInteract>)(new Action<Evt_CultivationInteract>(node.OnCultivationInteract)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationSchedule>)(new Action<Evt_CultivationSchedule>(node.OnCultivationSchedule)), (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void UnRegisterEvents(CultivationDisplayEventNode node)
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationInteract>)(new Action<Evt_CultivationInteract>(node.OnCultivationInteract)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationSchedule>)(new Action<Evt_CultivationSchedule>(node.OnCultivationSchedule)));
					return;
				}
				eventDispatcherComponent = ((CultivationDisplayEventNode)(node)).eventDispatcherComponent;
				if (eventDispatcherComponent != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private bool IsNight(CultivationDisplayEventNode node)
		{
			int num = 4;
			CultivationComponent cultivationComponent = default;
			object obj = default;
			Scene scene = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					cultivationComponent = (CultivationComponent)obj;
					if (cultivationComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_004f;
				case 6:
					obj2 = ((Entity)(scene)).CultivationComp();
					goto IL_00b8;
				case 0:
					obj2 = null;
					goto IL_00b8;
				case 3:
					if (CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleStage())) == (cfg.Cultivation.EActionStage)2)
					{
						num = 1;
						continue;
					}
					goto IL_004f;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_004f:
					num = 5;
					continue;
					IL_00b8:
					obj = obj2;
					num = 2;
					continue;
				}
				Scene scene2 = ((Node)(node)).ClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 0;
				}
				else
				{
					scene = scene2;
					num = 6;
				}
			}
		}

		public void OnCultivationInteract(CultivationDisplayEventNode node, Evt_CultivationInteract evt)
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_154_default;
			__obf_state_154_default:
				eventDispatcherComponent = ((CultivationDisplayEventNode)(node)).eventDispatcherComponent;
				if (eventDispatcherComponent == null)
				{
					return;
				}
				goto __obf_state_154_2;
			__obf_state_154_2:
				if (!((CultivationDisplayEventNodeHandler)(this)).IsNight((CultivationDisplayEventNode)(node)))
				{
					goto __obf_state_154_1;
				}
				return;
			__obf_state_154_1:
				((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_CultivationInteract_StopCutscene
				{
					CharacterPosition = evt.CharacterPosition
				}));
				((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_CultivationInteract_CallOutput
				{
					CharacterPosition = evt.CharacterPosition
				}));
				if (evt.CharacterPosition == -1)
				{
					goto __obf_state_154_0;
				}
				return;
			__obf_state_154_0:
				{
					FlowOutput globalInteractOutput = node.globalInteractOutput;
					Flow cachedFlow = node.cachedFlow;
					TraceRt.ViewEnter((ExprUtility.Xor((1845334501), (1634070935))));
					((FlowOutput)(globalInteractOutput)).Call((cachedFlow));
					TraceRt.ViewExit();
					return;
				}


		}

		public void OnCultivationInteractCancel(CultivationDisplayEventNode node, Evt_CultivationInteractCancel evt)
		{
		}

		public void OnCultivationSchedule(CultivationDisplayEventNode node, Evt_CultivationSchedule evt)
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = ((CultivationDisplayEventNode)(node)).eventDispatcherComponent;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					break;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_CultivationSchedule_StopCutscene
					{
						StoryCharacterID = evt.StoryCharacterID,
						CharacterPosition = evt.CharacterPosition
					}));
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_CultivationSchedule_CallOutput
					{
						StoryCharacterID = evt.StoryCharacterID,
						CharacterPosition = evt.CharacterPosition
					}));
					return;
				}
				num = 1;
			}
		}
	}
}
