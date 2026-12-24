namespace VGame.UniScript.Impl
{
	public class GS_RandAndCdHandler : AFlowNodeHandler<GS_RandAndCd>
	{
		public override void RegisterPorts(GS_RandAndCd self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00f3;
			IL_00f3:
			num = 0;
			goto IL_000b;
			IL_000b:
			ValueInput<FP> valueInput3 = default;
			GS_RandAndCd gS_RandAndCd4 = default;
			GS_RandAndCd gS_RandAndCd3 = default;
			ValueInput<bool> valueInput2 = default;
			FlowOutput flowOutput = default;
			GS_RandAndCd gS_RandAndCd = default;
			while (true)
			{
				GS_RandAndCd gS_RandAndCd5;
				ValueInput<FP> valueInput4;
				GS_RandAndCd gS_RandAndCd6;
				FlowOutput flowOutput2;
				GS_RandAndCd gS_RandAndCd2;
				ValueInput<bool> valueInput;
				switch (num)
				{
				case 0:
					gS_RandAndCd5 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<FP>((string)("RandNum"), (string)("RandNum"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						gS_RandAndCd4 = gS_RandAndCd5;
						num = 3;
						continue;
					}
					goto IL_0155;
				case 6:
					gS_RandAndCd3.checkCd = valueInput2;
					gS_RandAndCd6 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Success"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_RandAndCd = gS_RandAndCd6;
						num = 7;
						continue;
					}
					goto IL_018d;
				case 7:
					gS_RandAndCd6 = gS_RandAndCd;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Xor((121548517), (393544087))));
					goto IL_018d;
				case 3:
					gS_RandAndCd5 = gS_RandAndCd4;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (328774273));
					goto IL_0155;
				case 1:
					gS_RandAndCd4.randNum = valueInput3;
					gS_RandAndCd2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<bool>((string)("CheckCd"), (string)("CheckCd"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_RandAndCd3 = gS_RandAndCd2;
						num = 4;
						continue;
					}
					goto IL_0170;
				case 4:
					gS_RandAndCd2 = gS_RandAndCd3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (ExprUtility.Add((843017461), (-483338515))));
					goto IL_0170;
				case 5:
					{
						gS_RandAndCd.success = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0170:
					valueInput2 = valueInput;
					gS_RandAndCd3 = gS_RandAndCd2;
					num = 6;
					continue;
					IL_0155:
					valueInput3 = valueInput4;
					gS_RandAndCd4 = gS_RandAndCd5;
					num = 1;
					continue;
					IL_018d:
					flowOutput = flowOutput2;
					gS_RandAndCd = gS_RandAndCd6;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((580107081 ^ 0x25AD597F));
			goto IL_00f3;
		}

		public override void OnPostGraphStarted(GS_RandAndCd self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_007a;
			IL_007a:
			num = 4;
			goto IL_000b;
			IL_000b:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj3 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					obj = buffGraph.buff.ownerSkill;
					goto IL_0110;
				case 1:
					passiveSkillInstance = (PassiveSkillInstance)obj3;
					if (passiveSkillInstance != null)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
				{
					VGame.Battle.Model.BuffGraph obj2 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj2 == null)
					{
						buffGraph = obj2;
						num = 2;
					}
					else
					{
						buffGraph = obj2;
						num = 5;
					}
					continue;
				}
				case 2:
					obj = null;
					goto IL_0110;
				case 0:
					{
						((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSelfBattleEvent)), (((byte)(0))) != 0);
						((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnEnemyBattleEvent)), (((byte)(0))) != 0);
						return;
					}
					IL_0110:
					obj3 = obj;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((239093843));
			goto IL_007a;
		}

		public override void OnGraphStoped(GS_RandAndCd self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0094;
			IL_0094:
			num = 4;
			goto IL_000b;
			IL_000b:
			PassiveSkillInstance passiveSkillInstance = default;
			object obj3 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					passiveSkillInstance = (PassiveSkillInstance)obj3;
					if (passiveSkillInstance != null)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					obj = null;
					goto IL_0103;
				case 2:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSelfBattleEvent)));
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnEnemyBattleEvent)));
					return;
				case 4:
				{
					VGame.Battle.Model.BuffGraph obj2 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj2 == null)
					{
						buffGraph = obj2;
						num = 0;
					}
					else
					{
						buffGraph = obj2;
						num = 5;
					}
					continue;
				}
				case 5:
					{
						obj = buffGraph.buff.ownerSkill;
						goto IL_0103;
					}
					IL_0103:
					obj3 = obj;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((41675578), (29683991))));
			goto IL_0094;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				GS_RandAndCdHandler.RunLogic((GS_RandAndCd)(((Flow*)((nint)(&f)))->node as GS_RandAndCd), (f));
				return;
			}
			TraceRt.E0((1557586130 ^ 0x581915FB));
			goto IL_0021;
		}

		private static void RunLogic(GS_RandAndCd self, Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0009;
			}
			goto IL_005f;
			IL_005f:
			num = 0;
			goto IL_0009;
			IL_0009:
			PassiveSkillInstance passiveSkillInstance = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			object obj2 = default;
			FP fP = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					if (!((PassiveSkillInstance)(passiveSkillInstance)).CanUseCharge((-1)))
					{
						return;
					}
					goto IL_008e;
				case 2:
					obj = buffGraph.buff.ownerSkill;
					goto IL_0190;
				case 0:
					buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph == null)
					{
						obj = null;
						goto IL_0190;
					}
					num = 2;
					continue;
				case 5:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 3;
						continue;
					}
					return;
				case 8:
				{
					Entity entity = ((PassiveSkillInstance)(passiveSkillInstance)).GetOwner();
					if (!NumericComponentSystem.GetSkillRandResult((buffGraph.buff.buffConfigId), (buffGraph.buff.level), (0), (fP), (Entity)(entity), (string)(BattleTestSession.RandomSite((Node)(self)))))
					{
						return;
					}
					num = 4;
					continue;
				}
				case 4:
					if (!((PassiveSkillInstance)(passiveSkillInstance)).TryUseCharge((-1)))
					{
						return;
					}
					num = 1;
					continue;
				case 3:
				{
					bool flag = ((ValueInput<bool>)(self.checkCd)).value;
					fP = ((ValueInput<FP>)(self.randNum)).value;
					if (flag)
					{
						num = 7;
						continue;
					}
					goto IL_008e;
				}
				case 1:
					{
						((FlowOutput)(self.success)).Call((f));
						return;
					}
					IL_008e:
					num = 8;
					continue;
					IL_0190:
					obj2 = obj;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((295598416));
			goto IL_005f;
		}
	}
}
