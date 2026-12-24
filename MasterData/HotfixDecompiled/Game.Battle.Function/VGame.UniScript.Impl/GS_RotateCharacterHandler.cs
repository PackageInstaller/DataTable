namespace VGame.UniScript.Impl
{
	public class GS_RotateCharacterHandler : AFlowNodeHandler<GS_RotateCharacter>
	{
		public override void RegisterPorts(GS_RotateCharacter flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				FlowOutput outPut = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
				ValueInput<Unit> unit = ((FlowNode)(flowNode)).AddValueInput<Unit>((string)("Unit"), (string)(""));
				ValueInput<TSVector> targetForward = ((FlowNode)(flowNode)).AddValueInput<TSVector>((string)("Forward"), (string)(""));
				((FlowNode)(flowNode)).AddValueInput<FP>((string)("AngleSpeed"), (string)(""));
				((ValueInput)(unit)).SetDefaultAndSerializedValue((((Node)(flowNode)).graphAgent));
				((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0098;
					IL_0098:
					num2 = 2;
					goto IL_0008;
					IL_0008:
					Unit unit2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							TSQuaternion tSQuaternion = TSQuaternion.LookRotation((((ValueInput<TSVector>)(targetForward)).value), (TSVector.up));
							((PhysicsComponent)(((Entity)(unit2)).GetComponent<PhysicsComponent>())).SetRotation((tSQuaternion), (((byte)(1))) != 0);
							goto IL_00a3;
						}
						case 2:
							unit2 = ((ValueInput<Unit>)(unit)).value;
							if (flowNode.Instant)
							{
								num2 = 1;
								continue;
							}
							goto IL_00a3;
						case 3:
							{
								((FlowOutput)(outPut)).Call((f));
								return;
							}
							IL_00a3:
							num2 = 3;
							continue;
						}
						break;
					}
					TraceRt.E0((0xB679332 ^ 449668283));
					goto IL_0098;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((ExprUtility.Add((-893695095), (946443245))));
			goto IL_0018;
		}
	}
}
