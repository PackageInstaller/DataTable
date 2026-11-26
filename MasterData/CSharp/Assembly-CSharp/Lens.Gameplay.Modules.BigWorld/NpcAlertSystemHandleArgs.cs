using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class NpcAlertSystemHandleArgs : ITransmitArgs, IClass
{
	public bool isActivate;

	public float strongAlertRadius;

	public float weakAlertRadius;

	public float weakAlertAngle;

	public float alertHeight;

	public float alertValueKeepTime;

	public float weakAlertValueAdd;

	public float strongAlertValueAdd;

	public float commonAlertValueDel;

	public float strongAlertValueEdge;

	public EAlertHudShowMode showMode;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		strongAlertRadius = 0f;
		weakAlertRadius = 0f;
		weakAlertAngle = 0f;
		alertHeight = 0f;
		alertValueKeepTime = 0f;
		weakAlertValueAdd = 0f;
		strongAlertValueAdd = 0f;
		commonAlertValueDel = 0f;
		strongAlertValueEdge = 0f;
		showMode = EAlertHudShowMode.WorldHud;
	}
}
