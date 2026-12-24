namespace VGame.UniScript.Impl
{
	public static class CLIP_OnTriggerEventSystem
	{
		public static void OnFireEvent<T>(this CLIP_OnTriggerEvent<T> clip, T evt)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Multiply((-476470619), (695071690))));
			}
			if (!(((IActor)(((ActionClip)(clip)).actor)).Parent() is Unit unit))
			{
				return;
			}
			bool flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			if (clip.example is IScriptNeedCheckEvent && clip.bNeedCheckEvent)
			{
				flag = (byte)(0) != 0;
				IScriptNeedCheckEvent scriptNeedCheckEvent = evt as IScriptNeedCheckEvent;
				foreach (T checkExample in clip.CheckExamples)
				{
					IScriptNeedCheckEvent scriptNeedCheckEvent2 = checkExample as IScriptNeedCheckEvent;
					flag = ((IScriptNeedCheckEvent)(scriptNeedCheckEvent)).check((IScriptNeedCheckEvent)(scriptNeedCheckEvent2));
					if (flag)
					{
						break;
					}
				}
			}
			if (flag)
			{
				SimpleTask.ExecuteList((List<SimpleTask>)(clip.actionList), (IUniAgent)(unit), (ActionClip)(clip), (Graph)(((IDirector)(((ActionClip)(clip)).root)).graph));
			}
		}
	}
}
