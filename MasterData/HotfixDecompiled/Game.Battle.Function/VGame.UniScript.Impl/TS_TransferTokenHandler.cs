namespace VGame.UniScript.Impl
{
	public class TS_TransferTokenHandler : AFlowNodeHandler<TS_TransferToken>
	{
		public override void RegisterPorts(TS_TransferToken flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_01b2;
			IL_01b2:
			num = 8;
			goto IL_000b;
			IL_000b:
			TS_TransferToken tS_TransferToken = default;
			FlowOutput flowOutput = default;
			TS_TransferToken tS_TransferToken8 = default;
			ValueInput<ETokenTransferRole> valueInput7 = default;
			ValueInput<bool> valueInput = default;
			TS_TransferToken tS_TransferToken2 = default;
			TS_TransferToken tS_TransferToken5 = default;
			ValueInput<ETokenTransferRole> valueInput4 = default;
			TS_TransferToken tS_TransferToken4 = default;
			ValueInput<int> valueInput3 = default;
			ValueInput<ETokenType> valueInput6 = default;
			TS_TransferToken tS_TransferToken7 = default;
			while (true)
			{
				TS_TransferToken tS_TransferToken11;
				FlowOutput flowOutput2;
				TS_TransferToken tS_TransferToken9;
				ValueInput<bool> valueInput8;
				TS_TransferToken tS_TransferToken6;
				ValueInput<ETokenTransferRole> valueInput5;
				TS_TransferToken tS_TransferToken10;
				ValueInput<ETokenTransferRole> valueInput9;
				TS_TransferToken tS_TransferToken3;
				ValueInput<int> valueInput2;
				TS_TransferToken tS_TransferToken12;
				ValueInput<ETokenType> valueInput10;
				switch (num)
				{
				case 9:
					tS_TransferToken11 = tS_TransferToken;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (104527225));
					goto IL_02ce;
				case 6:
					tS_TransferToken8.beneficiary = valueInput7;
					tS_TransferToken9 = flowNode;
					valueInput8 = ((FlowNode)(flowNode)).AddValueInput<bool>((string)("保留Token来源的Token"), (string)("KeepSource"));
					if (TraceRt.On)
					{
						valueInput = valueInput8;
						tS_TransferToken2 = tS_TransferToken9;
						num = 7;
						continue;
					}
					goto IL_0292;
				case 4:
					tS_TransferToken6 = tS_TransferToken5;
					valueInput5 = valueInput4;
					TraceRt.WO((valueInput5), (306545890));
					goto IL_0257;
				case 2:
					tS_TransferToken10 = tS_TransferToken8;
					valueInput9 = valueInput7;
					TraceRt.WO((valueInput9), (16106376));
					goto IL_0274;
				case 1:
					tS_TransferToken4.transferCount = valueInput3;
					tS_TransferToken11 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_TransferToken = tS_TransferToken11;
						num = 9;
						continue;
					}
					goto IL_02ce;
				case 7:
					tS_TransferToken9 = tS_TransferToken2;
					valueInput8 = valueInput;
					TraceRt.WO((valueInput8), (19682053));
					goto IL_0292;
				case 0:
					tS_TransferToken3 = tS_TransferToken4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (29472626));
					goto IL_02b0;
				case 8:
					tS_TransferToken12 = flowNode;
					valueInput10 = ((FlowNode)(flowNode)).AddValueInput<ETokenType>((string)("Token类型"), (string)("Type"));
					if (TraceRt.On)
					{
						valueInput6 = valueInput10;
						tS_TransferToken7 = tS_TransferToken12;
						num = 11;
						continue;
					}
					goto IL_023c;
				case 11:
					tS_TransferToken12 = tS_TransferToken7;
					valueInput10 = valueInput6;
					TraceRt.WO((valueInput10), (188286206));
					goto IL_023c;
				case 12:
					tS_TransferToken5.victim = valueInput4;
					tS_TransferToken10 = flowNode;
					valueInput9 = ((FlowNode)(flowNode)).AddValueInput<ETokenTransferRole>((string)("转移目标"), (string)("Beneficiary"));
					if (TraceRt.On)
					{
						valueInput7 = valueInput9;
						tS_TransferToken8 = tS_TransferToken10;
						num = 2;
						continue;
					}
					goto IL_0274;
				case 13:
					tS_TransferToken7.tokenType = valueInput6;
					tS_TransferToken6 = flowNode;
					valueInput5 = ((FlowNode)(flowNode)).AddValueInput<ETokenTransferRole>((string)("Token来源"), (string)("Victim"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput5;
						tS_TransferToken5 = tS_TransferToken6;
						num = 4;
						continue;
					}
					goto IL_0257;
				case 3:
					tS_TransferToken2.keepSource = valueInput;
					tS_TransferToken3 = flowNode;
					valueInput2 = ((ValueInput<int>)(((FlowNode)(flowNode)).AddValueInput<int>((string)("转移数量(0为全部)"), (string)("Count")))).SetDefaultAndSerializedValue((0));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						tS_TransferToken4 = tS_TransferToken3;
						num = 0;
						continue;
					}
					goto IL_02b0;
				case 10:
					{
						tS_TransferToken.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0257:
					valueInput4 = valueInput5;
					tS_TransferToken5 = tS_TransferToken6;
					num = 12;
					continue;
					IL_02ce:
					flowOutput = flowOutput2;
					tS_TransferToken = tS_TransferToken11;
					num = 10;
					continue;
					IL_0292:
					valueInput = valueInput8;
					tS_TransferToken2 = tS_TransferToken9;
					num = 3;
					continue;
					IL_023c:
					valueInput6 = valueInput10;
					tS_TransferToken7 = tS_TransferToken12;
					num = 13;
					continue;
					IL_02b0:
					valueInput3 = valueInput2;
					tS_TransferToken4 = tS_TransferToken3;
					num = 1;
					continue;
					IL_0274:
					valueInput7 = valueInput9;
					tS_TransferToken8 = tS_TransferToken10;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((149969142));
			goto IL_01b2;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 31;
				goto IL_000c;
			}
			goto IL_014d;
			IL_014d:
			num = 15;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			int num7 = default;
			int num2 = default;
			Unit unit = default;
			int num3 = default;
			Unit unit2 = default;
			Scene scene = default;
			Entity entity3 = default;
			FlyEffectParam param = default;
			TS_TransferToken tS_TransferToken = default;
			Entity entity = default;
			Entity entity2 = default;
			ETokenType eTokenType = default;
			int num4 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj2 = default;
			int num9 = default;
			int num5 = default;
			NumericComponent numericComponent2 = default;
			CToken cToken = default;
			BuffViewComponent buffViewComponent = default;
			BuffViewComponent buffViewComponent2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				int num8;
				int num6;
				object obj;
				switch (num)
				{
				case 22:
					flag = (byte)num7 != 0;
					num2 = ((Unit)(unit)).LogicId;
					num3 = ((Unit)(unit2)).LogicId;
					scene = ((Entity)(entity3)).DomainScene();
					param = tS_TransferToken.flyEffect;
					if (tS_TransferToken.playEffect)
					{
						num = 6;
						continue;
					}
					goto IL_05da;
				case 7:
					Log.Error((string)(ZString.Format((string)("TS_TransferToken同队转移不支持播放特效: graph={0} node={1} from={2} to={3}"), (((Graph)(((Node)(tS_TransferToken)).graph)).graphId), (tS_TransferToken.nodeIndex), (num2), (num3))));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_03e4;
				case 20:
					if (entity == entity2)
					{
						goto IL_05b2;
					}
					num = 28;
					continue;
				case 16:
					num = ((!tS_TransferToken.playEffect) ? 23 : 32);
					continue;
				case 6:
					if (((Entity)(unit)).BelongTeamId() == ((Entity)(unit2)).BelongTeamId())
					{
						num = 7;
						continue;
					}
					goto IL_05da;
				case 18:
					((FlowOutput)(tS_TransferToken.output)).Call((flow));
					return;
				case 3:
					Log.Info((string)(ZString.Format((string)("TransferToken: type={0} num={1} victim={2} beneficiary={3} keepSource={4}"), (ETokenType)((int)eTokenType), (num4), (((Unit)(unit)).Id), (((Unit)(unit2)).Id), ((((ValueInput<bool>)(tS_TransferToken.keepSource)).value ? ((byte)1) : ((byte)0))) != 0)));
					if (!((ValueInput<bool>)(tS_TransferToken.keepSource)).value)
					{
						num = 29;
						continue;
					}
					goto IL_043a;
				case 2:
					if (string.IsNullOrWhiteSpace(param.path))
					{
						num = 13;
						continue;
					}
					goto IL_03e4;
				case 11:
					((FlowOutput)(tS_TransferToken.output)).Call((flow));
					return;
				case 12:
					num = ((num4 > ExprUtility.Multiply((-1691519837), (0))) ? 3 : 11);
					continue;
				case 13:
					Log.Error((string)(ZString.Format((string)("TS_TransferToken已启用特效但未配置路径: graph={0} node={1}"), (((Graph)(((Node)(tS_TransferToken)).graph)).graphId), (tS_TransferToken.nodeIndex))));
					flag = (byte)(0) != 0;
					goto IL_03e4;
				case 21:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					entity3 = ((ATargetScriptBase)(tS_TransferToken)).Owner<Entity>();
					unit = TS_TransferTokenHandler.ResolveRole((Entity)(entity3), (ETokenTransferRole)((int)((ValueInput<ETokenTransferRole>)(tS_TransferToken.victim)).value));
					unit2 = TS_TransferTokenHandler.ResolveRole((Entity)(entity3), (ETokenTransferRole)((int)((ValueInput<ETokenTransferRole>)(tS_TransferToken.beneficiary)).value));
					num = ((unit == null || unit2 == null) ? 9 : 16);
					continue;
				case 5:
					num4 = num9;
					num5 = ((ValueInput<int>)(tS_TransferToken.transferCount)).value;
					if (num5 != 0)
					{
						num = 17;
						continue;
					}
					goto IL_034a;
				case 24:
				{
					FP fP = ((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)((int)((CToken)(cToken)).HoldNum));
					num8 = ((FP*)((nint)(&fP)))->AsInt();
					goto IL_06d2;
				}
				case 9:
					((FlowOutput)(tS_TransferToken.output)).Call((flow));
					return;
				case 14:
					num8 = 0;
					goto IL_06d2;
				case 30:
					entity = ((Unit)(unit)).GetTokenHolder((CToken)(cToken));
					entity2 = ((Unit)(unit2)).GetTokenHolder((CToken)(cToken));
					if (entity != null && entity2 != null)
					{
						num = 20;
						continue;
					}
					goto IL_05b2;
				case 10:
					eTokenType = ((ValueInput<ETokenType>)(tS_TransferToken.tokenType)).value;
					buffViewComponent = ((Entity)(unit)).GetComponent<BuffViewComponent>();
					buffViewComponent2 = ((Entity)(unit2)).GetComponent<BuffViewComponent>();
					num = ((buffViewComponent != null && buffViewComponent2 != null) ? 1 : 19);
					continue;
				case 27:
					((BuffViewComponent)(buffViewComponent2)).ModifyToken((ETokenType)((int)eTokenType), (num4), (PassiveSkillInstance)(passiveSkillInstance));
					if (flag)
					{
						num = 4;
						continue;
					}
					goto IL_047f;
				case 26:
					((FlowOutput)(tS_TransferToken.output)).Call((flow));
					return;
				case 15:
				{
					tS_TransferToken = ((Flow*)((nint)(&flow)))->node as TS_TransferToken;
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(((Flow*)((nint)(&flow)))->node)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 8;
					}
					else
					{
						buffGraph = obj3;
						num = 0;
					}
					continue;
				}
				case 32:
					num6 = (((((FlowNode)(tS_TransferToken)).isPreparing ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_06a8;
				case 29:
					((BuffViewComponent)(buffViewComponent)).ModifyToken((ETokenType)((int)eTokenType), (-num4), (PassiveSkillInstance)(passiveSkillInstance));
					goto IL_043a;
				case 23:
					num6 = 0;
					goto IL_06a8;
				case 0:
					obj = buffGraph.buff.ownerSkill;
					goto IL_069a;
				case 28:
				{
					NumericComponent numericComponent = ((Entity)(entity)).GetComponent<NumericComponent>();
					if (numericComponent == null)
					{
						numericComponent2 = numericComponent;
						num = 14;
					}
					else
					{
						numericComponent2 = numericComponent;
						num = 24;
					}
					continue;
				}
				case 17:
					num4 = Math.Min(num4, num5);
					goto IL_034a;
				case 1:
					cToken = ((ETokenType)((int)eTokenType)).GetTokenCfg((0));
					num = ((cToken == null) ? 26 : 30);
					continue;
				case 8:
					obj = null;
					goto IL_069a;
				case 4:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_PlayFlyEffect(num2, num3, in param, ExprUtility.Multiply((-1691519837), (0)))));
					goto IL_047f;
				case 19:
					((FlowOutput)(tS_TransferToken.output)).Call((flow));
					return;
				case 25:
					{
						((FlowOutput)(tS_TransferToken.output)).Call((flow));
						return;
					}
					IL_03e4:
					num = 10;
					continue;
					IL_069a:
					obj2 = obj;
					num = 21;
					continue;
					IL_06a8:
					num7 = num6;
					num = 22;
					continue;
					IL_047f:
					num = 25;
					continue;
					IL_05da:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto IL_03e4;
					IL_05b2:
					num = 18;
					continue;
					IL_043a:
					num = 27;
					continue;
					IL_06d2:
					num9 = num8;
					num = 5;
					continue;
					IL_034a:
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E0((77714925));
			goto IL_014d;
		}

		private static Unit ResolveRole(Entity owner, ETokenTransferRole role)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_007f;
			IL_007f:
			num = 10;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			bool flag = default;
			int num2 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((role != ETokenTransferRole.Self) ? 8 : 9);
					continue;
				case 2:
					num3 = 0;
					goto IL_003c;
				case 7:
					num3 = 1;
					goto IL_003c;
				case 8:
					flag = (((int)role < 4) ? 1 : 0) == 0;
					switch (role - (1))
					{
					case ETokenTransferRole.Self:
					case ETokenTransferRole.SelfSlot3:
						num = 1;
						break;
					case ETokenTransferRole.SelfSlot1:
					case ETokenTransferRole.EnemySlot1:
						num = 7;
						break;
					default:
						num = 2;
						break;
					case ETokenTransferRole.SelfSlot2:
					case ETokenTransferRole.EnemySlot2:
						num = 5;
						break;
					}
					continue;
				case 9:
					return ((Entity)(owner)).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as Unit;
				case 4:
					return null;
				case 5:
					num3 = 2;
					goto IL_003c;
				case 6:
				{
					num2 = num3;
					TeamEntity obj = ((Entity)(owner)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0) as TeamEntity;
					if (obj == null)
					{
						teamEntity = obj;
						num = 4;
					}
					else
					{
						teamEntity = obj;
						num = 0;
					}
					continue;
				}
				case 1:
					num3 = 0;
					goto IL_003c;
				case 0:
					{
						return ((TeamEntity)(teamEntity)).GetMemberByIdx((num2));
					}
					IL_003c:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((265219460));
			goto IL_007f;
		}
	}
}
