using System;

namespace Azur.Gameplay.WorldPlayable.HanyouyouChase;

public struct HanyouyouChaseInitData
{
	public bool debugMode;

	public HanyouyouChaseConfig config;

	public Action OnStartPlay;

	public Action OnFleeStart;

	public Action OnSuccess;

	public Action OnFail;

	public Action OnRestart;

	public Action<string> OnPathEvent;

	public Action<bool> OnPlayerWaypointFlightDone;
}
