namespace VGame.UniScript.Impl
{
	public class CLIP_LogicTimeScaleHandler : AActionClipHandler<CLIP_LogicTimeScale>
	{
		public override void OnEnter(CLIP_LogicTimeScale clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((TimeScaleComponent)(((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Entity)).DomainScene())).GetComponent<TimeScaleComponent>())).AddTask((List<FP>)(clip.serializeTimeScale), (clip.priority));
				return;
			}
			TraceRt.E0((422065916));
			goto IL_002f;
		}

		public override void OnExit(CLIP_LogicTimeScale clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((TimeScaleComponent)(((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Entity)).DomainScene())).GetComponent<TimeScaleComponent>())).RemoveTaskIfCurrent((List<FP>)(clip.serializeTimeScale));
				return;
			}
			TraceRt.E0((8064894));
			goto IL_0031;
		}

		public override void OnRootDestroyed(CLIP_LogicTimeScale clip)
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
				((TimeScaleComponent)(((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Entity)).DomainScene())).GetComponent<TimeScaleComponent>())).RemoveTaskIfCurrent((List<FP>)(clip.serializeTimeScale));
				return;
			}
			TraceRt.E0((156902021));
			goto IL_0032;
		}
	}
}
