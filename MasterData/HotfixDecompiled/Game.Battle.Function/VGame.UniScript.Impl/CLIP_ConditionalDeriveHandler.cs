namespace VGame.UniScript.Impl
{
	public class CLIP_ConditionalDeriveHandler : AActionClipHandler<CLIP_ConditionalDerive>
	{
		public override void OnEnter(CLIP_ConditionalDerive clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0117;
			IL_0117:
			num = 1;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent2 = default;
			CLIP_ConditionalDerive cLIP_ConditionalDerive3 = default;
			int num4 = default;
			int num2 = default;
			CLIP_ConditionalDerive cLIP_ConditionalDerive = default;
			BattleScriptComponent battleScriptComponent4 = default;
			Unit unit = default;
			while (true)
			{
				BattleScriptComponent battleScriptComponent3;
				CLIP_ConditionalDerive cLIP_ConditionalDerive4;
				int num5;
				BattleScriptComponent battleScriptComponent;
				CLIP_ConditionalDerive cLIP_ConditionalDerive2;
				int num3;
				switch (num)
				{
				case 8:
					battleScriptComponent3 = battleScriptComponent2;
					cLIP_ConditionalDerive3.regID = num4;
					cLIP_ConditionalDerive4 = clip;
					num5 = 1;
					if (TraceRt.On)
					{
						num2 = num5;
						cLIP_ConditionalDerive = cLIP_ConditionalDerive4;
						battleScriptComponent4 = battleScriptComponent3;
						num = 3;
						continue;
					}
					goto IL_0197;
				case 4:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 5;
					continue;
				case 1:
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 4;
					continue;
				case 5:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					cLIP_ConditionalDerive2 = clip;
					num3 = ((ActionClip)(clip)).ID;
					if (TraceRt.On)
					{
						num4 = num3;
						cLIP_ConditionalDerive3 = cLIP_ConditionalDerive2;
						battleScriptComponent2 = battleScriptComponent;
						num = 2;
						continue;
					}
					goto IL_0177;
				case 3:
					battleScriptComponent3 = battleScriptComponent4;
					cLIP_ConditionalDerive4 = cLIP_ConditionalDerive;
					num5 = TraceRt.WI((num2), (ExprUtility.Multiply((78360709), (1109874026))));
					goto IL_0197;
				case 2:
					battleScriptComponent = battleScriptComponent2;
					cLIP_ConditionalDerive2 = cLIP_ConditionalDerive3;
					num3 = TraceRt.WI((num4), (183588648));
					goto IL_0177;
				case 7:
					{
						cLIP_ConditionalDerive.bInit = (byte)num2 != 0;
						return;
					}
					IL_0177:
					num4 = num3;
					cLIP_ConditionalDerive3 = cLIP_ConditionalDerive2;
					battleScriptComponent2 = battleScriptComponent;
					num = 8;
					continue;
					IL_0197:
					num2 = num5;
					cLIP_ConditionalDerive = cLIP_ConditionalDerive4;
					battleScriptComponent4 = battleScriptComponent3;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((271073656));
			goto IL_0117;
		}

		public override void OnExit(CLIP_ConditionalDerive clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_004c;
			IL_004c:
			num = 0;
			goto IL_0008;
			IL_0008:
			CLIP_ConditionalDerive cLIP_ConditionalDerive = default;
			int num2 = default;
			while (true)
			{
				CLIP_ConditionalDerive cLIP_ConditionalDerive2;
				int num3;
				switch (num)
				{
				case 3:
					cLIP_ConditionalDerive2 = cLIP_ConditionalDerive;
					num3 = TraceRt.WI((num2), (104661579));
					goto IL_00e9;
				case 0:
					if (clip.bInit)
					{
						num = 1;
						continue;
					}
					goto IL_00d1;
				case 1:
					((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).Domain)).GetComponent<BattleScriptComponent>();
					cLIP_ConditionalDerive2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_ConditionalDerive = cLIP_ConditionalDerive2;
						num = 3;
						continue;
					}
					goto IL_00e9;
				case 5:
					cLIP_ConditionalDerive.bInit = (byte)num2 != 0;
					goto IL_00d1;
				case 2:
					{
						((AActionClipHandler<CLIP_ConditionalDerive>)(this)).OnExit((CLIP_ConditionalDerive)(clip));
						return;
					}
					IL_00e9:
					num2 = num3;
					cLIP_ConditionalDerive = cLIP_ConditionalDerive2;
					num = 5;
					continue;
					IL_00d1:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((457880798));
			goto IL_004c;
		}

		public override void OnRootDestroyed(CLIP_ConditionalDerive clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_004e;
			IL_004e:
			num = 3;
			goto IL_0008;
			IL_0008:
			CLIP_ConditionalDerive cLIP_ConditionalDerive2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_ConditionalDerive cLIP_ConditionalDerive;
				int num2;
				switch (num)
				{
				case 0:
					cLIP_ConditionalDerive = cLIP_ConditionalDerive2;
					num2 = TraceRt.WI((num3), (297818010));
					goto IL_00d7;
				case 2:
					cLIP_ConditionalDerive2.bInit = (byte)num3 != 0;
					return;
				case 3:
					if (clip.bInit)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					{
						((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).Domain)).GetComponent<BattleScriptComponent>();
						cLIP_ConditionalDerive = clip;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							cLIP_ConditionalDerive2 = cLIP_ConditionalDerive;
							num = 0;
							continue;
						}
						goto IL_00d7;
					}
					IL_00d7:
					num3 = num2;
					cLIP_ConditionalDerive2 = cLIP_ConditionalDerive;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((156020779));
			goto IL_004e;
		}
	}
}
