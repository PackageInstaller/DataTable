namespace VGame.Model
{
	public abstract class CultivationTeamPropertyChecker<TInfo, TEvt> : ICultivationTeamPropertyChecker, IDisposable where TInfo : ICultivationTeamPropertyChangeInfo where TEvt : ICultivationTeamPropertyChangeEvt<TInfo>, new()
	{
		protected TInfo ChangeInfo;

		public CultivationCheckerComponent Owner { get; set; }

		public bool Changed { get; protected set; }

		public virtual void Prepare()
		{
		}

		public abstract void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID);

		public virtual void Notify(int notifyCmdID)
		{
			if (Owner != null && Changed)
			{
				Scene scene = ((Entity)(Owner)).ClientScene();
				TEvt val = new TEvt
				{
					CmdID = notifyCmdID
				};
				TInfo changeInfo = ChangeInfo;
				val.ChangeInfo = changeInfo;
				TEvt val2 = val;
				((Entity)(scene)).GetComponent<EventDispatcherComponent>().FireEvent(val2);
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				TraceRt.ViewEnter((383872343));
				eventSystem.Publish(scene, val2);
				TraceRt.ViewExit();
			}
		}

		public virtual void Dispose()
		{
			ChangeInfo = default;
			Changed = (byte)(0) != 0;
		}
	}
}
