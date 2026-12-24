namespace VGame.UniScript.Impl
{
	public class CLIP_SpChapterHandler : AActionClipHandler<CLIP_SpChapter>
	{
		public unsafe override void OnEnter(CLIP_SpChapter clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_0008;
			}
			goto IL_00c0;
			IL_00c0:
			num = 5;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			CLIP_SpChapter cLIP_SpChapter = default;
			CLIP_SpChapter cLIP_SpChapter3 = default;
			int num4 = default;
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			while (true)
			{
				CLIP_SpChapter cLIP_SpChapter2;
				int num3;
				CLIP_SpChapter cLIP_SpChapter4;
				int num5;
				switch (num)
				{
				case 7:
					cLIP_SpChapter2 = clip;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_SpChapter = cLIP_SpChapter2;
						num = 1;
						continue;
					}
					goto IL_01c4;
				case 2:
					cLIP_SpChapter3.regID = num4;
					if (battleScriptComponent != null)
					{
						num = 6;
						continue;
					}
					goto IL_0084;
				case 3:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 10;
					continue;
				case 8:
					cLIP_SpChapter4 = cLIP_SpChapter3;
					num5 = TraceRt.WI((num4), (277734443));
					goto IL_01a7;
				case 10:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					cLIP_SpChapter4 = clip;
					num5 = ((ActionClip)(clip)).ID;
					if (TraceRt.On)
					{
						num4 = num5;
						cLIP_SpChapter3 = cLIP_SpChapter4;
						num = 8;
						continue;
					}
					goto IL_01a7;
				case 6:
					((BattleScriptComponent)(battleScriptComponent)).RegisterSpChapterTrigger((Unit)(unit), (List<int>)(clip.spIDs), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref clip.regID)));
					goto IL_0084;
				case 5:
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					cLIP_SpChapter2 = cLIP_SpChapter;
					num3 = TraceRt.WI((num2), (420176266));
					goto IL_01c4;
				case 0:
					{
						cLIP_SpChapter.bInit = (byte)num2 != 0;
						return;
					}
					IL_01c4:
					num2 = num3;
					cLIP_SpChapter = cLIP_SpChapter2;
					num = 0;
					continue;
					IL_0084:
					num = 7;
					continue;
					IL_01a7:
					num4 = num5;
					cLIP_SpChapter3 = cLIP_SpChapter4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((22566472));
			goto IL_00c0;
		}

		public override void OnExit(CLIP_SpChapter clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00c7;
			IL_00c7:
			num = 0;
			goto IL_000b;
			IL_000b:
			CLIP_SpChapter cLIP_SpChapter = default;
			int num2 = default;
			while (true)
			{
				CLIP_SpChapter cLIP_SpChapter2;
				int num3;
				switch (num)
				{
				case 3:
					cLIP_SpChapter2 = cLIP_SpChapter;
					num3 = TraceRt.WI((num2), (334186973));
					goto IL_00fe;
				case 2:
					((BattleScriptComponent)(((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).Domain)).GetComponent<BattleScriptComponent>())).UnRegisterSpChapterTrigger((clip.regID));
					cLIP_SpChapter2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_SpChapter = cLIP_SpChapter2;
						num = 3;
						continue;
					}
					goto IL_00fe;
				case 0:
					if (clip.bInit)
					{
						num = 2;
						continue;
					}
					goto IL_00e6;
				case 1:
					cLIP_SpChapter.bInit = (byte)num2 != 0;
					goto IL_00e6;
				case 4:
					{
						((AActionClipHandler<CLIP_SpChapter>)(this)).OnExit((CLIP_SpChapter)(clip));
						return;
					}
					IL_00e6:
					num = 4;
					continue;
					IL_00fe:
					num2 = num3;
					cLIP_SpChapter = cLIP_SpChapter2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((150677128));
			goto IL_00c7;
		}

		public override void OnRootDestroyed(CLIP_SpChapter clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0058;
			IL_0058:
			num = 1;
			goto IL_0008;
			IL_0008:
			CLIP_SpChapter cLIP_SpChapter2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_SpChapter cLIP_SpChapter;
				int num2;
				switch (num)
				{
				case 0:
					cLIP_SpChapter = cLIP_SpChapter2;
					num2 = TraceRt.WI((num3), (95919200));
					goto IL_00fe;
				case 4:
					((BattleScriptComponent)(((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).Domain)).GetComponent<BattleScriptComponent>())).UnRegisterSpChapterTrigger((clip.regID));
					cLIP_SpChapter = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_SpChapter2 = cLIP_SpChapter;
						num = 0;
						continue;
					}
					goto IL_00fe;
				case 3:
					cLIP_SpChapter2.bInit = (byte)num3 != 0;
					goto IL_0050;
				case 1:
					if (clip.bInit)
					{
						num = 4;
						continue;
					}
					goto IL_0050;
				case 5:
					{
						((AActionClipHandler<CLIP_SpChapter>)(this)).OnRootDestroyed((CLIP_SpChapter)(clip));
						return;
					}
					IL_0050:
					num = 5;
					continue;
					IL_00fe:
					num3 = num2;
					cLIP_SpChapter2 = cLIP_SpChapter;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((192477795));
			goto IL_0058;
		}
	}
}
