namespace VGame.FunctionView
{
	public static class PlayCutsceneNodeSystem
	{
		public static void OnDialogueSelectComplete(this PlayCutsceneNode self, Evt_DialogueSelectComplete param)
		{
			TraceRt.ViewEnter((10976362 ^ 0xBAC534B));
			PlayCutsceneNodeHandler playCutsceneNodeHandler = ((Node)(self)).GetHandler<PlayCutsceneNodeHandler>();
			TraceRt.ViewExit();
			((PlayCutsceneNodeHandler)(playCutsceneNodeHandler)).NextAction((PlayCutsceneNode)(self), (System.Type)(typeof(SayAction)), (((DialogueText)(param.Cfg)).GroupID), (param.SelectIdx));
		}

		public static void OnDialogueTimeout(this PlayCutsceneNode self, Evt_DialogueTimeout param)
		{
			TraceRt.ViewEnter((408589158));
			PlayCutsceneNodeHandler playCutsceneNodeHandler = ((Node)(self)).GetHandler<PlayCutsceneNodeHandler>();
			TraceRt.ViewExit();
			((PlayCutsceneNodeHandler)(playCutsceneNodeHandler)).Timeout((PlayCutsceneNode)(self), (Evt_DialogueTimeout)(param));
		}
	}
}
