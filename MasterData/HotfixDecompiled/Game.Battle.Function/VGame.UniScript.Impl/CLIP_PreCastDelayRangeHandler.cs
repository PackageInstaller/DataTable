namespace VGame.UniScript.Impl
{
	public class CLIP_PreCastDelayRangeHandler : AActionClipHandler<CLIP_PreCastDelayRange>
	{
		public override void OnEnter(CLIP_PreCastDelayRange clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			CLIP_PreCastDelayRange cLIP_PreCastDelayRange2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_PreCastDelayRange cLIP_PreCastDelayRange;
				int num2;
				switch (num)
				{
				case 4:
					((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).SetInPreCast((((byte)(1))) != 0);
					return;
				case 2:
					cLIP_PreCastDelayRange2.bEnter = (byte)num3 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					cLIP_PreCastDelayRange = cLIP_PreCastDelayRange2;
					num2 = TraceRt.WI((num3), (430403983));
					goto IL_00e4;
				case 1:
					{
						cLIP_PreCastDelayRange = clip;
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (TraceRt.On)
						{
							num3 = num2;
							cLIP_PreCastDelayRange2 = cLIP_PreCastDelayRange;
							num = 3;
							continue;
						}
						goto IL_00e4;
					}
					IL_00e4:
					num3 = num2;
					cLIP_PreCastDelayRange2 = cLIP_PreCastDelayRange;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((161277124));
			goto IL_0049;
		}

		public override void OnUpdate(CLIP_PreCastDelayRange clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006b;
			IL_006b:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						goto IL_00a9;
					}
					return;
				case 1:
					((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).SetPerCastRestTime(((((ActionClip)(clip)).length) - (time)));
					return;
				}
				break;
				IL_00a9:
				num = 1;
			}
			int num2 = 335161528;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_006b;
		}

		public override void OnExit(CLIP_PreCastDelayRange clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00e7;
			IL_00e7:
			num = 4;
			goto IL_000b;
			IL_000b:
			CLIP_PreCastDelayRange cLIP_PreCastDelayRange = default;
			int num2 = default;
			Unit unit = default;
			while (true)
			{
				CLIP_PreCastDelayRange cLIP_PreCastDelayRange2;
				int num3;
				switch (num)
				{
				case 1:
					cLIP_PreCastDelayRange2 = cLIP_PreCastDelayRange;
					num3 = TraceRt.WI((num2), (125575792));
					goto IL_0115;
				case 4:
					if (clip.bEnter)
					{
						num = 6;
						continue;
					}
					goto IL_00fd;
				case 2:
					((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).SetInPreCast((((byte)(0))) != 0);
					goto IL_00fd;
				case 6:
					cLIP_PreCastDelayRange2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_PreCastDelayRange = cLIP_PreCastDelayRange2;
						num = 1;
						continue;
					}
					goto IL_0115;
				case 0:
					cLIP_PreCastDelayRange.bEnter = (byte)num2 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 2;
						continue;
					}
					goto IL_00fd;
				case 5:
					{
						((AActionClipHandler<CLIP_PreCastDelayRange>)(this)).OnExit((CLIP_PreCastDelayRange)(clip));
						return;
					}
					IL_00fd:
					num = 5;
					continue;
					IL_0115:
					num2 = num3;
					cLIP_PreCastDelayRange = cLIP_PreCastDelayRange2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((414650600));
			goto IL_00e7;
		}

		public override void OnRootDestroyed(CLIP_PreCastDelayRange clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 5;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			CLIP_PreCastDelayRange cLIP_PreCastDelayRange2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_PreCastDelayRange cLIP_PreCastDelayRange;
				int num2;
				switch (num)
				{
				case 4:
					((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).SetInPreCast((((byte)(0))) != 0);
					goto IL_00f2;
				case 2:
					cLIP_PreCastDelayRange2.bEnter = (byte)num3 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 4;
						continue;
					}
					goto IL_00f2;
				case 3:
					cLIP_PreCastDelayRange = cLIP_PreCastDelayRange2;
					num2 = TraceRt.WI((num3), (170470652));
					goto IL_0115;
				case 6:
					cLIP_PreCastDelayRange = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_PreCastDelayRange2 = cLIP_PreCastDelayRange;
						num = 3;
						continue;
					}
					goto IL_0115;
				case 5:
					if (clip.bEnter)
					{
						num = 6;
						continue;
					}
					goto IL_00f2;
				case 1:
					{
						((AActionClipHandler<CLIP_PreCastDelayRange>)(this)).OnRootDestroyed((CLIP_PreCastDelayRange)(clip));
						return;
					}
					IL_00f2:
					num = 1;
					continue;
					IL_0115:
					num3 = num2;
					cLIP_PreCastDelayRange2 = cLIP_PreCastDelayRange;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((34162164), (504700815))));
			goto IL_0082;
		}
	}
}
