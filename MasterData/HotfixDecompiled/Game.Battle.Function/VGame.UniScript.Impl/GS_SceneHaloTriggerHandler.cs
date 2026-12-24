namespace VGame.UniScript.Impl
{
	public class GS_SceneHaloTriggerHandler : AFlowNodeHandler<GS_SceneHaloTrigger>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SceneHaloTriggerHandler <>4__this;

			public GS_SceneHaloTrigger self;

			internal void <RegisterPorts>b__0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((GS_SceneHaloTriggerHandler)(<>4__this)).Exec((flow), (GS_SceneHaloTrigger)(self));
					return;
				}
				TraceRt.E0((395086014));
				goto IL_0029;
			}
		}

		public override void RegisterPorts(GS_SceneHaloTrigger self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0055;
			IL_0055:
			num = 3;
			goto IL_0008;
			IL_0008:
			GS_SceneHaloTrigger gS_SceneHaloTrigger = default;
			FlowOutput flowOutput = default;
			GS_SceneHaloTrigger gS_SceneHaloTrigger3 = default;
			ValueInput<Entity> valueInput2 = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				GS_SceneHaloTrigger gS_SceneHaloTrigger4;
				FlowOutput flowOutput2;
				GS_SceneHaloTrigger gS_SceneHaloTrigger2;
				ValueInput<Entity> valueInput;
				switch (num)
				{
				case 4:
					gS_SceneHaloTrigger4 = gS_SceneHaloTrigger;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (178038843));
					goto IL_0125;
				case 0:
					gS_SceneHaloTrigger2 = gS_SceneHaloTrigger3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (243173356));
					goto IL_0109;
				case 2:
					gS_SceneHaloTrigger3.owner = valueInput2;
					gS_SceneHaloTrigger4 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SceneHaloTrigger = gS_SceneHaloTrigger4;
						num = 4;
						continue;
					}
					goto IL_0125;
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.<>4__this = this;
					obj.self = self;
					gS_SceneHaloTrigger2 = obj.self;
					valueInput = ((FlowNode)(obj.self)).AddValueInput<Entity>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_SceneHaloTrigger3 = gS_SceneHaloTrigger2;
						num = 0;
						continue;
					}
					goto IL_0109;
				case 5:
					{
						gS_SceneHaloTrigger.output = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0125:
					flowOutput = flowOutput2;
					gS_SceneHaloTrigger = gS_SceneHaloTrigger4;
					num = 5;
					continue;
					IL_0109:
					valueInput2 = valueInput;
					gS_SceneHaloTrigger3 = gS_SceneHaloTrigger2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((323708576));
			goto IL_0055;
		}

		private void Exec(Flow flow, GS_SceneHaloTrigger self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0167;
			IL_0167:
			num = 4;
			goto IL_000b;
			IL_000b:
			Entity entity2 = default;
			TeamEntity teamEntity = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
				{
					Entity entity = ((ValueInput<Entity>)(self.owner)).value;
					if (entity == null)
					{
						entity2 = entity;
						num = 0;
					}
					else
					{
						entity2 = entity;
						num = 3;
					}
					continue;
				}
				case 0:
					obj2 = null;
					goto IL_01a5;
				case 6:
					((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireLogicAndViewEvent((new Evt_RoundScoreEvent
					{
						team = teamEntity,
						TeamId = ((TeamEntity)(teamEntity)).TeamId,
						isWinner = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
						roundScoreChangeType = (EScenePassiveUIType)(1)
					}));
					goto IL_0078;
				case 3:
					obj2 = ((Entity)(entity2)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01a5;
				case 4:
					if (((BattleScriptComponent)(((Entity)(((Node)(self)).GraphAgent<Entity>())).GetBattleScriptComponent())).BInit)
					{
						num = 1;
						continue;
					}
					goto IL_0078;
				case 7:
					teamEntity = obj as TeamEntity;
					if (teamEntity != null)
					{
						num = 6;
						continue;
					}
					goto IL_0078;
				case 5:
					{
						((FlowOutput)(self.output)).Call((flow));
						return;
					}
					IL_01a5:
					obj = obj2;
					num = 7;
					continue;
					IL_0078:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((238090856));
			goto IL_0167;
		}
	}
}
