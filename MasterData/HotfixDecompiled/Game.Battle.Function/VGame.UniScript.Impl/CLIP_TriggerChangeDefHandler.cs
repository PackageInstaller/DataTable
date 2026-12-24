namespace VGame.UniScript.Impl
{
	public class CLIP_TriggerChangeDefHandler : AActionClipHandler<CLIP_TriggerChangeDef>
	{
		public override void OnEnter(CLIP_TriggerChangeDef clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0046;
			IL_0046:
			num = 8;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			CLIP_TriggerChangeDef cLIP_TriggerChangeDef5 = default;
			TeamEntity teamEntity = default;
			CLIP_TriggerChangeDef cLIP_TriggerChangeDef = default;
			int num2 = default;
			CLIP_TriggerChangeDef cLIP_TriggerChangeDef3 = default;
			int num4 = default;
			while (true)
			{
				CLIP_TriggerChangeDef cLIP_TriggerChangeDef4;
				int num5;
				CLIP_TriggerChangeDef cLIP_TriggerChangeDef2;
				int num3;
				switch (num)
				{
				case 4:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 6;
						continue;
					}
					return;
				case 0:
					cLIP_TriggerChangeDef4 = cLIP_TriggerChangeDef5;
					num5 = ((((((TeamEntity)(teamEntity)).GetActiveTeamMemberCount() > (1)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_01a7;
				case 9:
					teamEntity = ((BattleScriptComponent)(((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit));
					if (teamEntity != null)
					{
						cLIP_TriggerChangeDef5 = clip;
						num = 0;
					}
					else
					{
						cLIP_TriggerChangeDef5 = clip;
						num = 1;
					}
					continue;
				case 8:
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					cLIP_TriggerChangeDef2 = cLIP_TriggerChangeDef;
					num3 = TraceRt.WI((num2), (502016278));
					goto IL_01c5;
				case 6:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 9;
						continue;
					}
					return;
				case 1:
					cLIP_TriggerChangeDef4 = cLIP_TriggerChangeDef5;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01a7;
				case 7:
					cLIP_TriggerChangeDef2 = cLIP_TriggerChangeDef3;
					num3 = num4;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_TriggerChangeDef = cLIP_TriggerChangeDef2;
						num = 3;
						continue;
					}
					goto IL_01c5;
				case 2:
					{
						cLIP_TriggerChangeDef.bTriggered = (byte)num2 != 0;
						return;
					}
					IL_01a7:
					num4 = num5;
					cLIP_TriggerChangeDef3 = cLIP_TriggerChangeDef4;
					num = 7;
					continue;
					IL_01c5:
					num2 = num3;
					cLIP_TriggerChangeDef = cLIP_TriggerChangeDef2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1616991421), (2086050141))));
			goto IL_0046;
		}

		public override void OnUpdate(CLIP_TriggerChangeDef clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_0009;
			}
			goto IL_02df;
			IL_02df:
			num = 15;
			goto IL_0009;
			IL_0009:
			CLIP_TriggerChangeDef cLIP_TriggerChangeDef4 = default;
			int num5 = default;
			CLIP_TriggerChangeDef cLIP_TriggerChangeDef6 = default;
			int num7 = default;
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			TeamEntity teamEntity2 = default;
			int num2 = default;
			CLIP_TriggerChangeDef cLIP_TriggerChangeDef = default;
			bool flag = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				CLIP_TriggerChangeDef cLIP_TriggerChangeDef3;
				int num4;
				CLIP_TriggerChangeDef cLIP_TriggerChangeDef5;
				int num6;
				CLIP_TriggerChangeDef cLIP_TriggerChangeDef2;
				int num3;
				switch (num)
				{
				case 3:
					cLIP_TriggerChangeDef3 = cLIP_TriggerChangeDef4;
					num4 = TraceRt.WI((num5), (336635982));
					goto IL_0377;
				case 16:
					if (clip.ChangeID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0200;
				case 6:
					cLIP_TriggerChangeDef5 = cLIP_TriggerChangeDef6;
					num6 = TraceRt.WI((num7), (403344193));
					goto IL_03b7;
				case 10:
					((BattleScriptComponent)(battleScriptComponent)).ForceGenerateChangeDef((Unit)(unit), (TeamEntity)(teamEntity2), (clip.ChangeID), (((byte)(0))) != 0, (0));
					cLIP_TriggerChangeDef2 = clip;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_TriggerChangeDef = cLIP_TriggerChangeDef2;
						num = 17;
						continue;
					}
					goto IL_0397;
				case 9:
					cLIP_TriggerChangeDef.bTriggered = (byte)num2 != 0;
					return;
				case 14:
					cLIP_TriggerChangeDef4.bTriggered = (byte)num5 != 0;
					flag = (byte)(1) != 0;
					goto IL_0198;
				case 17:
					cLIP_TriggerChangeDef2 = cLIP_TriggerChangeDef;
					num3 = TraceRt.WI((num2), (314935624));
					goto IL_0397;
				case 4:
					((TeamEntity)(teamEntity)).UseFakeAtkResult();
					if (teamEntity2 != null)
					{
						num = 1;
						continue;
					}
					goto IL_0198;
				case 5:
					cLIP_TriggerChangeDef6.bTriggered = (byte)num7 != 0;
					return;
				case 13:
					if (clip.bForceTrigger)
					{
						num = 16;
						continue;
					}
					goto IL_0200;
				case 15:
					((AActionClipHandler<CLIP_TriggerChangeDef>)(this)).OnUpdate((CLIP_TriggerChangeDef)(clip), (time));
					if (!clip.bTriggered)
					{
						num = 12;
						continue;
					}
					return;
				case 7:
					((BattleScriptComponent)(battleScriptComponent)).ForceGenerateChangeDef((Unit)(unit), (TeamEntity)(teamEntity2), (((TeamEntity)(teamEntity)).GetFakeChangeDefID()), (((byte)(1))) != 0, (((TeamEntity)(teamEntity)).GetFakeChangeDefTarget()));
					cLIP_TriggerChangeDef3 = clip;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num5 = num4;
						cLIP_TriggerChangeDef4 = cLIP_TriggerChangeDef3;
						num = 3;
						continue;
					}
					goto IL_0377;
				case 2:
					cLIP_TriggerChangeDef5 = clip;
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num7 = num6;
						cLIP_TriggerChangeDef6 = cLIP_TriggerChangeDef5;
						num = 6;
						continue;
					}
					goto IL_03b7;
				case 8:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 12:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 8;
					continue;
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<BattleScriptComponent>();
					teamEntity2 = ((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((Unit)(unit));
					teamEntity = ((BattleScriptComponent)(battleScriptComponent)).GetTeam((Unit)(unit));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (((BattleScriptComponent)(battleScriptComponent)).bFake)
					{
						num = 4;
						continue;
					}
					goto IL_0198;
				case 1:
					{
						if (((TeamEntity)(teamEntity)).IsFakeAtkChangeDef())
						{
							num = 7;
							continue;
						}
						goto IL_0198;
					}
					IL_0200:
					num = 2;
					continue;
					IL_0397:
					num2 = num3;
					cLIP_TriggerChangeDef = cLIP_TriggerChangeDef2;
					num = 9;
					continue;
					IL_03b7:
					num7 = num6;
					cLIP_TriggerChangeDef6 = cLIP_TriggerChangeDef5;
					num = 5;
					continue;
					IL_0377:
					num5 = num4;
					cLIP_TriggerChangeDef4 = cLIP_TriggerChangeDef3;
					num = 14;
					continue;
					IL_0198:
					if (!flag)
					{
						num = 13;
						continue;
					}
					return;
				}
				break;
			}
			int num8 = 207223488;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num8), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_02df;
		}

		public override void OnExit(CLIP_TriggerChangeDef clip)
		{
		}

		public override void OnRootDestroyed(CLIP_TriggerChangeDef clip)
		{
		}
	}
}
