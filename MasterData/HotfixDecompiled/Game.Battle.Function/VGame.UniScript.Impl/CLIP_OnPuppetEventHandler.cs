namespace VGame.UniScript.Impl
{
	public class CLIP_OnPuppetEventHandler : EventClipHandler<CLIP_OnPuppetEvent>
	{
		public override void OnEnter(CLIP_OnPuppetEvent clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0099;
			IL_0099:
			num = 3;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((AActionClipHandler<CLIP_OnPuppetEvent>)(this)).OnEnter((CLIP_OnPuppetEvent)(clip));
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnPupetEvent>)(new Action<Evt_OnPupetEvent>(clip.OnPupetEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((249823740));
			goto IL_0099;
		}

		public override void OnExit(CLIP_OnPuppetEvent clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnPupetEvent>)(new Action<Evt_OnPupetEvent>(clip.OnPupetEvent)));
					((AActionClipHandler<CLIP_OnPuppetEvent>)(this)).OnExit((CLIP_OnPuppetEvent)(clip));
					return;
				}
				break;
			}
			TraceRt.E0((514190570));
			goto IL_003f;
		}

		public override void OnRootDestroyed(CLIP_OnPuppetEvent clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0064;
			IL_0064:
			num = 3;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnPupetEvent>)(new Action<Evt_OnPupetEvent>(clip.OnPupetEvent)));
					((AActionClipHandler<CLIP_OnPuppetEvent>)(this)).OnRootDestroyed((CLIP_OnPuppetEvent)(clip));
					return;
				}
				break;
			}
			TraceRt.E0((245115199));
			goto IL_0064;
		}
	}
}
