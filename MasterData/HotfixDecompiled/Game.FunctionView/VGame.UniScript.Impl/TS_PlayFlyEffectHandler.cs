namespace VGame.UniScript.Impl
{
	public class TS_PlayFlyEffectHandler : AFlowNodeHandler<TS_PlayFlyEffect>
	{
		public override void RegisterPorts(TS_PlayFlyEffect flowNode)
		{
			TraceRt.ViewEnter((129008625));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((28161320));
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
		}

		private unsafe void Exec(Flow flow)
		{
			TS_PlayFlyEffect tS_PlayFlyEffect = default;
						goto __obf_state_17_default;
			__obf_state_17_default:
				tS_PlayFlyEffect = ((Flow*)((nint)(&flow)))->node as TS_PlayFlyEffect;
				if (!((FlowNode)(tS_PlayFlyEffect)).isPreparing)
				{
					goto __obf_state_17_0;
				}
				goto IL_0022;
			__obf_state_17_0:
				TS_PlayFlyEffectHandler.Play((TS_PlayFlyEffect)(tS_PlayFlyEffect));
				goto IL_0022;
			__obf_state_17_1:
				{
					FlowOutput output = tS_PlayFlyEffect.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((440422131));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
			IL_0022:
				goto __obf_state_17_1;


		}

		private unsafe static void Play(TS_PlayFlyEffect flowNode)
		{
			int num = 7;
			ET.EventSystem eventSystem8 = default;
			Scene scene8 = default;
			ref Evt_PlayFlyEffect reference6 = default;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num6 = default;
			int num8 = default;
			IViewMirrorSource viewMirrorSource = default;
			Entity entity = default;
			int num4 = default;
			Scene scene10 = default;
			int num3 = default;
			int num9 = default;
			ET.EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_PlayFlyEffect reference3 = default;
			bool flag = default;
			Evt_PlayFlyEffect evt_PlayFlyEffect = default;
			ET.EventSystem eventSystem6 = default;
			Scene scene6 = default;
			ref Evt_PlayFlyEffect reference4 = default;
			int fromId = default;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_PlayFlyEffect reference = default;
			int toId = default;
			while (true)
			{
				ET.EventSystem eventSystem7;
				Scene scene7;
				ref Evt_PlayFlyEffect reference5;
				int num7;
				ET.EventSystem eventSystem3;
				Scene scene3;
				ref Evt_PlayFlyEffect reference2;
				int num5;
				switch (num)
				{
				case 1:
					eventSystem7 = eventSystem8;
					scene7 = scene8;
					reference5 = ref reference6;
					num7 = num2;
					goto IL_03b2;
				case 2:
					if (result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num6)).Type == (EEntityType)(4))
					{
						num = 0;
						break;
					}
					goto IL_0304;
				case 0:
					num8 = ((BattleWorldSnapshot)(battleWorldSnapshot)).DirectorSkillTeamId;
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((num8)) < 0)
					{
						num = 11;
						break;
					}
					goto IL_02c1;
				case 9:
					if (num6 >= 0)
					{
						num = 2;
						break;
					}
					goto IL_0304;
				case 4:
					num6 = -1;
					viewMirrorSource = entity as IViewMirrorSource;
					if (viewMirrorSource != null)
					{
						num = 18;
						break;
					}
					goto IL_028a;
				case 5:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((num8));
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((((BattleWorldSnapshot)(battleWorldSnapshot)).OtherTeamOf((num8))));
					goto IL_0310;
				case 15:
				{
					scene10 = ((Entity)(entity)).DomainScene();
					Scene scene11 = scene10;
					TraceRt.ViewEnter((182835778));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene11));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 4;
					break;
				}
				case 11:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount > 0)
					{
						num = 17;
						break;
					}
					goto IL_02c1;
				case 8:
					BattleViewActor.OwnerIdsOf((Entity)(entity), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num9)));
					num = ((num9 == 0) ? 20 : 10);
					break;
				case 14:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num5 = num2;
					goto IL_03ea;
				case 6:
				{
					flag = flowNode.direction == (TS_PlayFlyEffect.EFlyDirection)ExprUtility.Multiply((-1691519837), (0));
					ET.EventSystem eventSystem9 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene9 = scene10;
					evt_PlayFlyEffect = new Evt_PlayFlyEffect
					{
						SelfId = num2
					};
					if (!flag)
					{
						reference6 = ref evt_PlayFlyEffect;
						scene8 = scene9;
						eventSystem8 = eventSystem9;
						num = 16;
					}
					else
					{
						reference6 = ref evt_PlayFlyEffect;
						scene8 = scene9;
						eventSystem8 = eventSystem9;
						num = 1;
					}
					break;
				}
				case 18:
					num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((((IViewMirrorSource)(viewMirrorSource)).ViewId));
					goto IL_028a;
				case 10:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((num9));
					num4 = BattleWorldView.EnemyMainOfTeam((BattleWorldSnapshot)(battleWorldSnapshot), (num9));
					goto IL_0310;
				case 17:
					num8 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((0)).TeamId;
					goto IL_02c1;
				case 16:
					eventSystem7 = eventSystem8;
					scene7 = scene8;
					reference5 = ref reference6;
					num7 = num4;
					goto IL_03b2;
				default:
					if (string.IsNullOrEmpty(flowNode.res))
					{
						return;
					}
					num = 3;
					break;
				case 3:
					entity = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
					if (entity == null)
					{
						return;
					}
					num = 15;
					break;
				case 12:
				{
					ET.EventSystem eventSystem5 = eventSystem6;
					Scene scene5 = scene6;
					reference4.FromId = fromId;
					if (!flag)
					{
						reference3 = ref evt_PlayFlyEffect;
						scene4 = scene5;
						eventSystem4 = eventSystem5;
						num = 14;
					}
					else
					{
						reference3 = ref evt_PlayFlyEffect;
						scene4 = scene5;
						eventSystem4 = eventSystem5;
						num = 19;
					}
					break;
				}
				case 19:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num5 = num4;
					goto IL_03ea;
				case 20:
					num2 = BattleWorldView.SelfUnitOfUnit((BattleWorldSnapshot)(battleWorldSnapshot), (num3));
					num4 = BattleWorldView.EnemyMainOfUnit((BattleWorldSnapshot)(battleWorldSnapshot), (num3));
					goto IL_0310;
				case 13:
					{
						ET.EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.ToId = toId;
						evt_PlayFlyEffect.Param = new FlyEffectParam
						{
							path = ZString.Format((string)("Effects/{0}"), (string)(System.IO.Path.GetFileName(flowNode.res))),
							count = flowNode.count,
							speed = (flowNode.speed),
							arcOffset = (flowNode.arcOffset),
							arcHeight = (flowNode.arcHeight),
							arcRandom = (flowNode.arcRandom),
							arriveDistance = (flowNode.arriveDistance),
							fromPointID = flowNode.fromPointID,
							toPointID = flowNode.toPointID,
							fromOffset = TS_PlayFlyEffectHandler.ToTSVector((flowNode.fromOffset)),
							toOffset = TS_PlayFlyEffectHandler.ToTSVector((flowNode.toOffset))
						};
						Evt_PlayFlyEffect evt_PlayFlyEffect2 = evt_PlayFlyEffect;
						TraceRt.ViewEnter((239894254));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_PlayFlyEffect2));
						TraceRt.ViewExit();
						return;
					}
					IL_0310:
					if (num2 == 0 || num4 == 0)
					{
						return;
					}
					num = 6;
					break;
					IL_02c1:
					num = 5;
					break;
					IL_03b2:
					fromId = num7;
					reference4 = ref reference5;
					scene6 = scene7;
					eventSystem6 = eventSystem7;
					num = 12;
					break;
					IL_028a:
					num = 9;
					break;
					IL_03ea:
					toId = num5;
					reference = ref reference2;
					scene2 = scene3;
					eventSystem2 = eventSystem3;
					num = 13;
					break;
					IL_0304:
					num = 8;
					break;
				}
			}
		}

		private static TSVector ToTSVector(Vector3 value)
		{
			return new TSVector((value.x), (value.y), (value.z));
		}
	}
}
