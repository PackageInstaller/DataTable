namespace VGame.UniScript.Impl
{
	[Attachable(new Type[] { typeof(NestedTimelineTrack) })]
	[Name("播放时间轴引用", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("时间轴引用")]
	public class CLIP_TimelineReferenceHandler : AActionClipHandler<CLIP_TimelineReference>
	{
		public override bool OnInitialize(CLIP_TimelineReference clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0047;
			IL_0047:
			num = 2;
			goto IL_000b;
			IL_000b:
			Timeline timeline = default;
			int num2 = default;
			Timeline timeline5 = default;
			Timeline timeline4 = default;
			Timeline timeline3 = default;
			Timeline timeline7 = default;
			int num4 = default;
			while (true)
			{
				Timeline timeline8;
				int num5;
				Timeline timeline2;
				int num3;
				switch (num)
				{
				case 9:
					timeline8 = timeline;
					num5 = TraceRt.WI((num2), (0x215D7C45 ^ 880114327));
					goto IL_0194;
				case 4:
					return (byte)(0) != 0;
				case 6:
				{
					Timeline timeline6 = timeline5;
					timeline4 = ((ActionClip)(clip)).root as Timeline;
					if (timeline4 != null)
					{
						timeline3 = timeline6;
						num = 7;
					}
					else
					{
						timeline3 = timeline6;
						num = 8;
					}
					continue;
				}
				case 10:
					((Timeline)(timeline7)).PreInitializeForPlayback((((byte)num4)) != 0);
					timeline8 = timeline5;
					num5 = 0;
					if (TraceRt.On)
					{
						num2 = num5;
						timeline = timeline8;
						num = 9;
						continue;
					}
					goto IL_0194;
				case 3:
					num = (((CLIP_TimelineReference)(clip)).SyncSettingsFromRootTimeline((Timeline)(timeline5)) ? 6 : 1);
					continue;
				case 8:
					timeline2 = timeline3;
					num3 = 0;
					goto IL_0176;
				case 1:
					return (byte)(0) != 0;
				case 2:
					timeline5 = ((CLIP_TimelineReference)(clip)).RefTimeline;
					num = ((timeline5 == null) ? 4 : 3);
					continue;
				case 7:
					timeline2 = timeline3;
					num3 = (((Timeline)(timeline4)).GetDeferViewClips() ? 1 : 0);
					goto IL_0176;
				case 0:
					{
						timeline.Fail = (byte)num2 != 0;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0176:
					num4 = num3;
					timeline7 = timeline2;
					num = 10;
					continue;
					IL_0194:
					num2 = num5;
					timeline = timeline8;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((180023721));
			goto IL_0047;
		}

		public override void OnEnter(CLIP_TimelineReference clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((ETTask)(((Timeline)(((CLIP_TimelineReference)(clip)).RefTimeline)).PlayAsync())).Coroutine();
				((Timeline)(((CLIP_TimelineReference)(clip)).RefTimeline)).Play();
				return;
			}
			TraceRt.E0((304841685));
			goto IL_002f;
		}

		public override void OnReverseEnter(CLIP_TimelineReference clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((ETTask)(((Timeline)(((CLIP_TimelineReference)(clip)).RefTimeline)).PlayAsync())).Coroutine();
				((Timeline)(((CLIP_TimelineReference)(clip)).RefTimeline)).PlayReverse();
				return;
			}
			TraceRt.E0((89600933));
			goto IL_0032;
		}

		public override void OnExit(CLIP_TimelineReference clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Timeline)(((CLIP_TimelineReference)(clip)).RefTimeline)).Stop();
				return;
			}
			TraceRt.E0((182408061));
			goto IL_0032;
		}

		public override void OnResume(CLIP_TimelineReference clip, bool inEditor = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Timeline)(((CLIP_TimelineReference)(clip)).RefTimeline)).Resume(((inEditor ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
			TraceRt.E1((441760283), (inEditor ? 1 : 0));
			goto IL_0041;
		}

		public override void OnTimeUpdate(CLIP_TimelineReference clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((Timeline)(((CLIP_TimelineReference)(clip)).RefTimeline)).lockFrame = ((((IDirector)(((ActionClip)(clip)).root)).lockFrame ? ((byte)1) : ((byte)0))) != 0;
				((Timeline)(((CLIP_TimelineReference)(clip)).RefTimeline)).SampleAll((time));
				return;
			}
			int num2 = 312788486;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0049;
		}

		[LogTrackIgnore]
		public override void OnViewUpdate(CLIP_TimelineReference clip, FP time)
		{
			((Timeline)(((CLIP_TimelineReference)(clip)).RefTimeline)).ViewUpdate(((time) - (((Timeline)(((CLIP_TimelineReference)(clip)).RefTimeline)).currentViewTime)));
		}
	}
}
