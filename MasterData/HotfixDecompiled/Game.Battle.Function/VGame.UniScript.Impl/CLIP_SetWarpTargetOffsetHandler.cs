namespace VGame.UniScript.Impl
{
	public class CLIP_SetWarpTargetOffsetHandler : AActionClipHandler<CLIP_SetWarpTargetOffset>
	{
		public override void OnEnter(CLIP_SetWarpTargetOffset clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00bc;
			IL_00bc:
			num = 2;
			goto IL_000b;
			IL_000b:
			SimpleMoveComponent simpleMoveComponent = default;
			Unit unit = default;
			CLIP_SetWarpTargetOffset cLIP_SetWarpTargetOffset2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_SetWarpTargetOffset cLIP_SetWarpTargetOffset;
				int num2;
				switch (num)
				{
				case 3:
					simpleMoveComponent = ((Entity)(unit)).GetComponent<SimpleMoveComponent>();
					if (simpleMoveComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					((SimpleMoveComponent)(simpleMoveComponent)).SetOverrideOffset((clip.MotionWarpOffset));
					return;
				case 1:
					cLIP_SetWarpTargetOffset2.bEnter = (byte)num3 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					cLIP_SetWarpTargetOffset = cLIP_SetWarpTargetOffset2;
					num2 = TraceRt.WI((num3), (122365866));
					goto IL_0101;
				case 2:
					{
						cLIP_SetWarpTargetOffset = clip;
						num2 = 1;
						if (TraceRt.On)
						{
							num3 = num2;
							cLIP_SetWarpTargetOffset2 = cLIP_SetWarpTargetOffset;
							num = 0;
							continue;
						}
						goto IL_0101;
					}
					IL_0101:
					num3 = num2;
					cLIP_SetWarpTargetOffset2 = cLIP_SetWarpTargetOffset;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((513076372));
			goto IL_00bc;
		}

		public override void OnExit(CLIP_SetWarpTargetOffset clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0103;
			IL_0103:
			num = 2;
			goto IL_0008;
			IL_0008:
			SimpleMoveComponent simpleMoveComponent = default;
			CLIP_SetWarpTargetOffset cLIP_SetWarpTargetOffset2 = default;
			int num3 = default;
			Unit unit = default;
			while (true)
			{
				CLIP_SetWarpTargetOffset cLIP_SetWarpTargetOffset;
				int num2;
				switch (num)
				{
				case 7:
					((SimpleMoveComponent)(simpleMoveComponent)).ClearOverrideOffset();
					goto IL_00c2;
				case 3:
					cLIP_SetWarpTargetOffset = cLIP_SetWarpTargetOffset2;
					num2 = TraceRt.WI((num3), (507098765));
					goto IL_013b;
				case 4:
					cLIP_SetWarpTargetOffset = clip;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_SetWarpTargetOffset2 = cLIP_SetWarpTargetOffset;
						num = 3;
						continue;
					}
					goto IL_013b;
				case 5:
					cLIP_SetWarpTargetOffset2.bEnter = (byte)num3 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					goto IL_00c2;
				case 2:
					if (clip.bEnter)
					{
						num = 4;
						continue;
					}
					goto IL_00c2;
				case 0:
					simpleMoveComponent = ((Entity)(unit)).GetComponent<SimpleMoveComponent>();
					if (simpleMoveComponent != null)
					{
						num = 7;
						continue;
					}
					goto IL_00c2;
				case 1:
					{
						((AActionClipHandler<CLIP_SetWarpTargetOffset>)(this)).OnExit((CLIP_SetWarpTargetOffset)(clip));
						return;
					}
					IL_013b:
					num3 = num2;
					cLIP_SetWarpTargetOffset2 = cLIP_SetWarpTargetOffset;
					num = 5;
					continue;
					IL_00c2:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-398134953), (-192127453))));
			goto IL_0103;
		}

		public override void OnRootDestroyed(CLIP_SetWarpTargetOffset clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 1;
			goto IL_0008;
			IL_0008:
			CLIP_SetWarpTargetOffset cLIP_SetWarpTargetOffset2 = default;
			int num3 = default;
			SimpleMoveComponent simpleMoveComponent = default;
			Unit unit = default;
			while (true)
			{
				CLIP_SetWarpTargetOffset cLIP_SetWarpTargetOffset;
				int num2;
				switch (num)
				{
				case 7:
					cLIP_SetWarpTargetOffset = cLIP_SetWarpTargetOffset2;
					num2 = TraceRt.WI((num3), (95399400));
					goto IL_0111;
				case 0:
					((SimpleMoveComponent)(simpleMoveComponent)).ClearOverrideOffset();
					goto IL_00cd;
				case 4:
					simpleMoveComponent = ((Entity)(unit)).GetComponent<SimpleMoveComponent>();
					if (simpleMoveComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_00cd;
				case 6:
					cLIP_SetWarpTargetOffset2.bEnter = (byte)num3 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 4;
						continue;
					}
					goto IL_00cd;
				case 1:
					if (clip.bEnter)
					{
						num = 3;
						continue;
					}
					goto IL_00cd;
				case 3:
					cLIP_SetWarpTargetOffset = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_SetWarpTargetOffset2 = cLIP_SetWarpTargetOffset;
						num = 7;
						continue;
					}
					goto IL_0111;
				case 5:
					{
						((AActionClipHandler<CLIP_SetWarpTargetOffset>)(this)).OnRootDestroyed((CLIP_SetWarpTargetOffset)(clip));
						return;
					}
					IL_00cd:
					num = 5;
					continue;
					IL_0111:
					num3 = num2;
					cLIP_SetWarpTargetOffset2 = cLIP_SetWarpTargetOffset;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((325750771));
			goto IL_004a;
		}
	}
}
