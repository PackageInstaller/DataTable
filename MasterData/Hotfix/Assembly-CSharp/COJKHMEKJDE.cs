using IWanna;

public static class COJKHMEKJDE
{
	public static IWannaTriggerActionBase KJDKBIFNCLI(FOHNHKDCDHO PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			FOHNHKDCDHO.SpawnPlayerAction => (IWannaTriggerActionBase)new SpawnPlayerAction(), 
			FOHNHKDCDHO.SpawnPortalAction => new SpawnPortalAction(), 
			FOHNHKDCDHO.SpawnWalkerAction => new SpawnWalkerAction(), 
			FOHNHKDCDHO.LogAction => new PGCNJJKIIJG(), 
			FOHNHKDCDHO.ActorFadeAction => new HJGEFGGLKON(), 
			FOHNHKDCDHO.ActorRotateAction => new GDKEBIJOFOJ(), 
			FOHNHKDCDHO.ActorScaleAction => new CEHNIPKMOJN(), 
			FOHNHKDCDHO.ActorDoDieAction => new NEHDGEGMOHJ(), 
			FOHNHKDCDHO.TranslationAction => new TranslationTriggerAction(), 
			FOHNHKDCDHO.ActorTranslationAction => new GFLHDMJCPHM(), 
			FOHNHKDCDHO.ActorStartMoveAction => new JJMHANGODDD(), 
			FOHNHKDCDHO.ActorStopMoveAction => new BPMADBHGKCP(), 
			FOHNHKDCDHO.ActorShowAction => new DINOJCEOHDA(), 
			FOHNHKDCDHO.TriggerEventAction => new TriggerEventAction(), 
			FOHNHKDCDHO.TriggerTimerIDEventAction => new TriggerTimerIDEventAction(), 
			FOHNHKDCDHO.ActorEnableMoveControlAction => new LMLJPFJBBKD(), 
			FOHNHKDCDHO.LazerSpeedAction => new NHFIKBKOPEJ(), 
			FOHNHKDCDHO.LazerLengthAction => new KEPJOPEIBPK(), 
			FOHNHKDCDHO.LazerDirectionAction => new IGJALIBEJFB(), 
			FOHNHKDCDHO.BeltSpeedAction => new CJMKEDLNPFC(), 
			_ => null, 
		};
	}

	public static IWannaTriggerBase KNBPIGBPJNC(HFHNMKGMMKO PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			HFHNMKGMMKO.PlayerInput => (IWannaTriggerBase)new PlayerInputTrigger(), 
			HFHNMKGMMKO.TimerTick => new TimerTickTrigger(), 
			HFHNMKGMMKO.OnCreateTrigger => new OnCreateTrigger(), 
			HFHNMKGMMKO.NearTransform => new NearTransformTrigger(), 
			HFHNMKGMMKO.ActorEventTrigger => new IWannaActorEventTrigger(), 
			HFHNMKGMMKO.TriggerEventTrigger => new HGEEANLDHGH(), 
			HFHNMKGMMKO.TimerIDEventTrigger => new TimerIDEventTrigger(), 
			_ => null, 
		};
	}
}
