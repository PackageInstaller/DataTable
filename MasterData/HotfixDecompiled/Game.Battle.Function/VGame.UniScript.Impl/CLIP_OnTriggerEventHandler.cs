namespace VGame.UniScript.Impl
{
	public class CLIP_OnTriggerEventHandler<T> : AActionClipHandler<CLIP_OnTriggerEvent<T>>, IGenericEvtScriptHandler where T : IScriptEventArg
	{
		public override void OnEnter(CLIP_OnTriggerEvent<T> clip)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((409991236));
			}
			if (((IActor)(((ActionClip)(clip)).actor)).Parent() is Unit unit)
			{
				if (!clip.bOnlyCheckOwner)
				{
					((Entity)(((Entity)(unit)).ClientScene())).GetComponent<EventDispatcherComponent>().RegisterEvent<T>(clip.OnFireEvent, (byte)(0) != 0);
				}
				((Entity)(unit)).GetComponent<EventDispatcherComponent>().RegisterEvent<T>(clip.OnFireEvent, (byte)(0) != 0);
			}
		}

		public override void OnExit(CLIP_OnTriggerEvent<T> clip)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((0x5F0DAA47 ^ 1466717763));
			}
			if (((IActor)(((ActionClip)(clip)).actor)).Parent() is Unit unit)
			{
				if (!clip.bOnlyCheckOwner)
				{
					((Entity)(((Entity)(unit)).ClientScene())).GetComponent<EventDispatcherComponent>().UnRegisterEvent<T>(clip.OnFireEvent);
				}
				((Entity)(unit)).GetComponent<EventDispatcherComponent>().UnRegisterEvent<T>(clip.OnFireEvent);
			}
		}

		public override void OnRootDestroyed(CLIP_OnTriggerEvent<T> clip)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((391596195));
			}
			if (((IActor)(((ActionClip)(clip)).actor)).Parent() is Unit unit)
			{
				if (!clip.bOnlyCheckOwner)
				{
					((Entity)(((Entity)(unit)).ClientScene())).GetComponent<EventDispatcherComponent>().UnRegisterEvent<T>(clip.OnFireEvent);
				}
				((Entity)(unit)).GetComponent<EventDispatcherComponent>().UnRegisterEvent<T>(clip.OnFireEvent);
			}
		}
	}
}
