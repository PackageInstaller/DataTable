namespace VGame.UniScript.Impl
{
	public class CLIP_SetOnStageShowModeHandler : AActionClipHandler<CLIP_SetOnStageShowMode>
	{
		public override void OnEnter(CLIP_SetOnStageShowMode clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0047:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			CLIP_SetOnStageShowMode cLIP_SetOnStageShowMode = default;
			while (true)
			{
				CLIP_SetOnStageShowMode cLIP_SetOnStageShowMode2;
				int num3;
				switch (num)
				{
				case 1:
					cLIP_SetOnStageShowMode2 = clip;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_SetOnStageShowMode = cLIP_SetOnStageShowMode2;
						num = 0;
						continue;
					}
					goto IL_0098;
				case 0:
					cLIP_SetOnStageShowMode2 = cLIP_SetOnStageShowMode;
					num3 = TraceRt.WI((num2), (532739593));
					goto IL_0098;
				case 3:
					{
						cLIP_SetOnStageShowMode.bEnter = (byte)num2 != 0;
						Unit unit = ((ActionClip)(clip)).actor as Unit;
						((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).SetOnStageShowMode((Unit)(unit), (EOnStageShowMode)((int)clip.mode));
						return;
					}
					IL_0098:
					num2 = num3;
					cLIP_SetOnStageShowMode = cLIP_SetOnStageShowMode2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1722353783), (-1612959220))));
			goto IL_0047;
		}

		public override void OnExit(CLIP_SetOnStageShowMode clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 2;
			goto IL_0008;
			IL_0008:
			CLIP_SetOnStageShowMode cLIP_SetOnStageShowMode2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_SetOnStageShowMode cLIP_SetOnStageShowMode;
				int num2;
				switch (num)
				{
				case 1:
					cLIP_SetOnStageShowMode = cLIP_SetOnStageShowMode2;
					num2 = TraceRt.WI((num3), (439290713));
					goto IL_00f9;
				case 4:
				{
					cLIP_SetOnStageShowMode2.bEnter = (byte)num3 != 0;
					Unit unit = ((ActionClip)(clip)).actor as Unit;
					((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).RemoveOnStageShowMode((Unit)(unit));
					goto IL_0042;
				}
				case 3:
					cLIP_SetOnStageShowMode = clip;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_SetOnStageShowMode2 = cLIP_SetOnStageShowMode;
						num = 1;
						continue;
					}
					goto IL_00f9;
				case 2:
					if (clip.bEnter)
					{
						num = 3;
						continue;
					}
					goto IL_0042;
				case 5:
					{
						((AActionClipHandler<CLIP_SetOnStageShowMode>)(this)).OnExit((CLIP_SetOnStageShowMode)(clip));
						return;
					}
					IL_00f9:
					num3 = num2;
					cLIP_SetOnStageShowMode2 = cLIP_SetOnStageShowMode;
					num = 4;
					continue;
					IL_0042:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((421565550));
			goto IL_004a;
		}

		public override void OnRootDestroyed(CLIP_SetOnStageShowMode clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00ed;
			IL_00ed:
			num = 3;
			goto IL_0008;
			IL_0008:
			CLIP_SetOnStageShowMode cLIP_SetOnStageShowMode2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_SetOnStageShowMode cLIP_SetOnStageShowMode;
				int num2;
				switch (num)
				{
				case 0:
				{
					cLIP_SetOnStageShowMode2.bEnter = (byte)num3 != 0;
					Unit unit = ((ActionClip)(clip)).actor as Unit;
					((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).RemoveOnStageShowMode((Unit)(unit));
					goto IL_0034;
				}
				case 3:
					if (clip.bEnter)
					{
						num = 5;
						continue;
					}
					goto IL_0034;
				case 2:
					cLIP_SetOnStageShowMode = cLIP_SetOnStageShowMode2;
					num2 = TraceRt.WI((num3), (846636001 ^ 0x3E7187EF));
					goto IL_0105;
				case 5:
					cLIP_SetOnStageShowMode = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_SetOnStageShowMode2 = cLIP_SetOnStageShowMode;
						num = 2;
						continue;
					}
					goto IL_0105;
				case 4:
					{
						((AActionClipHandler<CLIP_SetOnStageShowMode>)(this)).OnRootDestroyed((CLIP_SetOnStageShowMode)(clip));
						return;
					}
					IL_0105:
					num3 = num2;
					cLIP_SetOnStageShowMode2 = cLIP_SetOnStageShowMode;
					num = 0;
					continue;
					IL_0034:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((833246662), (-541914537))));
			goto IL_00ed;
		}
	}
}
