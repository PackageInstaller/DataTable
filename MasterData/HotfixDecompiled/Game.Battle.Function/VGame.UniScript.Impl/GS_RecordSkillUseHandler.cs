namespace VGame.UniScript.Impl
{
	public class GS_RecordSkillUseHandler : AFlowNodeHandler<GS_RecordSkillUse>
	{
		public override void RegisterPorts(GS_RecordSkillUse flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			GS_RecordSkillUse gS_RecordSkillUse = default;
			while (true)
			{
				GS_RecordSkillUse gS_RecordSkillUse2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					gS_RecordSkillUse2 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_RecordSkillUse = gS_RecordSkillUse2;
						num = 3;
						continue;
					}
					goto IL_009a;
				case 3:
					gS_RecordSkillUse2 = gS_RecordSkillUse;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (86867218));
					goto IL_009a;
				case 2:
					{
						gS_RecordSkillUse.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_009a:
					flowOutput = flowOutput2;
					gS_RecordSkillUse = gS_RecordSkillUse2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((463319822));
			goto IL_0040;
		}

		private unsafe static void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_016c;
			IL_016c:
			num = 13;
			goto IL_000b;
			IL_000b:
			BattleStatisticComponent battleStatisticComponent2 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			GS_RecordSkillUse gS_RecordSkillUse = default;
			Scene scene2 = default;
			SimpleBuff simpleBuff = default;
			object obj3 = default;
			object obj2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					((BattleStatisticComponent)(battleStatisticComponent2)).RecordGraphSkillUse((PassiveSkillInstance)(passiveSkillInstance));
					goto case 0;
				case 8:
					obj = null;
					goto IL_019c;
				case 13:
					gS_RecordSkillUse = ((Flow*)((nint)(&flow)))->node as GS_RecordSkillUse;
					if (gS_RecordSkillUse == null)
					{
						return;
					}
					num = 12;
					continue;
				case 10:
				{
					BattleStatisticComponent battleStatisticComponent = ((Entity)(scene2)).GetComponent<BattleStatisticComponent>();
					if (battleStatisticComponent == null)
					{
						battleStatisticComponent2 = battleStatisticComponent;
						num = 9;
					}
					else
					{
						battleStatisticComponent2 = battleStatisticComponent;
						num = 1;
					}
					continue;
				}
				case 5:
				{
					Scene scene = ((Entity)(passiveSkillInstance)).DomainScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 0;
					}
					else
					{
						scene2 = scene;
						num = 10;
					}
					continue;
				}
				case 4:
					simpleBuff = (SimpleBuff)obj3;
					obj2 = simpleBuff?.ownerSkill;
					num = 6;
					continue;
				case 7:
					if (!((Entity)(passiveSkillInstance)).IsDisposed)
					{
						num = 2;
						continue;
					}
					goto case 0;
				case 12:
				{
					VGame.Battle.Model.BuffGraph obj4 = ((Node)(gS_RecordSkillUse)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj4 == null)
					{
						buffGraph = obj4;
						num = 8;
					}
					else
					{
						buffGraph = obj4;
						num = 3;
					}
					continue;
				}
				case 2:
					if (((PassiveSkillInstance)(passiveSkillInstance)).buff == simpleBuff)
					{
						num = 5;
						continue;
					}
					goto case 0;
				case 0:
				case 9:
					num = 14;
					continue;
				case 6:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 7;
						continue;
					}
					goto case 0;
				case 3:
					obj = buffGraph.buff;
					goto IL_019c;
				case 14:
					{
						((FlowOutput)(gS_RecordSkillUse.output)).Call((flow));
						return;
					}
					IL_019c:
					obj3 = obj;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((199003235));
			goto IL_016c;
		}
	}
}
