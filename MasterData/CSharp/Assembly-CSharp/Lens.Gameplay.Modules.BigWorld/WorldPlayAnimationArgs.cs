using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldPlayAnimationArgs : BaseTransmitArgs
{
	public EWorldPlayAnimationOperateType operateType;

	public string animName;

	public int handlerID;

	public float maxTime;

	public Action<bool> endCall;

	public Action<int> createCall;

	public Action<bool> preloadFinishCall;

	public int weaponId;

	public override void OnReset()
	{
		base.OnReset();
		endCall = null;
		createCall = null;
		preloadFinishCall = null;
		animName = string.Empty;
		handlerID = -1;
		operateType = EWorldPlayAnimationOperateType.Start;
		maxTime = 0f;
		weaponId = 0;
	}
}
