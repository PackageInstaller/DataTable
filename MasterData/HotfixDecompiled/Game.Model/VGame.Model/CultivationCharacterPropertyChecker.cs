namespace VGame.Model
{
	public abstract class CultivationCharacterPropertyChecker<TInfo, TEvt> : ICultivationCharacterPropertyChecker, IDisposable where TInfo : ICultivationCharacterPropertyChangeInfo where TEvt : ICultivationCharacterPropertyChangeEvt<TInfo>, new()
	{
		protected readonly List<TInfo> ChangeInfos = new List<TInfo>();

		public CultivationCheckerComponent Owner { get; set; }

		public bool Changed => (uint)ChangeInfos.Count > (uint)ExprUtility.Multiply((-1691519837), (0));

		public virtual void Prepare()
		{
		}

		public abstract void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter);

		public virtual void Notify(int notifyCmdID)
		{
			if (Owner != null && Changed)
			{
				Scene scene = ((Entity)(Owner)).ClientScene();
				TEvt val = new TEvt
				{
					CmdID = notifyCmdID
				};
				List<TInfo> changeInfos = ChangeInfos;
				val.ChangeInfos = changeInfos;
				TEvt val2 = val;
				((Entity)(scene)).GetComponent<EventDispatcherComponent>().FireEvent(val2);
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				TraceRt.ViewEnter((132039492));
				eventSystem.Publish(scene, val2);
				TraceRt.ViewExit();
			}
		}

		public virtual void Dispose()
		{
			ChangeInfos.Clear();
		}

		protected bool IsCharacterChanged(cfg.ip_character.IPCharacterEnum characterIP)
		{
			foreach (TInfo changeInfo in ChangeInfos)
			{
				if (changeInfo.CharacterIP == characterIP)
				{
					return (byte)(1) != 0;
				}
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
