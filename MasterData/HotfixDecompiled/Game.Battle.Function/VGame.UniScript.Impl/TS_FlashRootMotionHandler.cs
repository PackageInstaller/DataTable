namespace VGame.UniScript.Impl
{
	public class TS_FlashRootMotionHandler : AFlowNodeHandler<TS_FlashRootMotion>
	{
		public override void RegisterPorts(TS_FlashRootMotion flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005c;
			IL_005c:
			num = 3;
			goto IL_0008;
			IL_0008:
			TS_FlashRootMotion tS_FlashRootMotion = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TS_FlashRootMotion tS_FlashRootMotion2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					tS_FlashRootMotion2 = tS_FlashRootMotion;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (192190052));
					goto IL_0091;
				case 3:
					tS_FlashRootMotion2 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_FlashRootMotion = tS_FlashRootMotion2;
						num = 2;
						continue;
					}
					goto IL_0091;
				case 1:
					{
						tS_FlashRootMotion.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0091:
					flowOutput = flowOutput2;
					tS_FlashRootMotion = tS_FlashRootMotion2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((377853334));
			goto IL_005c;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_01e7;
			IL_01e7:
			num = 6;
			goto IL_0009;
			IL_0009:
			object obj = default;
			Unit unit = default;
			CAnimation cAnimation = default;
			CAnimationPrefix cAnimationPrefix = default;
			TS_FlashRootMotion tS_FlashRootMotion = default;
			Unit unit2 = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 8:
				{
					RootMotionData rootMotionData = GameCfgDataCache.Load<RootMotionData>((string)(PathUtil.GetRootMotionPath((string)(obj))));
					int count = rootMotionData.rootMotionPositions.Count;
					TSVector tSVector = rootMotionData.rootMotionPositions[0];
					TSVector tSVector2 = rootMotionData.rootMotionPositions[ExprUtility.Subtract((count), (ExprUtility.Xor((-2097817526), (-2097817525))))];
					int count2 = rootMotionData.rootMotionRotations.Count;
					TSQuaternion tSQuaternion = rootMotionData.rootMotionRotations[0];
					TSQuaternion tSQuaternion2 = rootMotionData.rootMotionRotations[count2 - ExprUtility.Xor((-2097817526), (-2097817525))];
					TSVector tSVector3 = (TSQuaternion.Inverse((tSQuaternion))) * ((tSVector2) - (tSVector));
					TSQuaternion tSQuaternion3 = (TSQuaternion.Inverse((tSQuaternion))) * (tSQuaternion2);
					TSVector tSVector4 = (((Unit)(unit)).Rotation) * (tSVector3);
					TSVector tSVector5 = ((Unit)(unit)).Position;
					TSQuaternion tSQuaternion4 = ((Unit)(unit)).Rotation;
					tSVector5 = (tSVector5) + (tSVector4);
					tSQuaternion4 = (tSQuaternion4) * (tSQuaternion3);
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).SetPositionAndRotation((tSVector5), (tSQuaternion4), (((byte)(1))) != 0);
					goto IL_0340;
				}
				case 4:
					text = ((CAnimation)(cAnimation)).GetAnimFinalKey((CAnimationPrefix)(cAnimationPrefix));
					goto IL_034c;
				case 6:
					tS_FlashRootMotion = ((Flow*)((nint)(&flow)))->node as TS_FlashRootMotion;
					cAnimation = ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((tS_FlashRootMotion.animId));
					unit = ((Graph)(((Node)(tS_FlashRootMotion)).rootGraph)).Agent<Unit>();
					if (cAnimation != null && unit != null)
					{
						num = 0;
						continue;
					}
					goto IL_0340;
				case 2:
					cAnimationPrefix = ((TbAnimationPrefix)(((Tables)(CfgManager.tables)).TbAnimationPrefix)).GetOrDefault((((Unit)(unit)).ConfigId));
					if (cAnimation == null)
					{
						text = string.Empty;
						goto IL_034c;
					}
					num = 4;
					continue;
				case 1:
					unit2 = ((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).GetCurMainMember();
					if (unit2 != unit)
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 0:
					if (tS_FlashRootMotion.bMoveToMain)
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				case 7:
					((Unit)(unit)).Position = (((Unit)(unit2)).Position);
					((Unit)(unit)).Rotation = (((Unit)(unit2)).Rotation);
					goto IL_0039;
				case 3:
					{
						((FlowOutput)(tS_FlashRootMotion.output)).Call((flow));
						return;
					}
					IL_0340:
					num = 3;
					continue;
					IL_0039:
					num = 2;
					continue;
					IL_034c:
					obj = text;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((362470101));
			goto IL_01e7;
		}
	}
}
