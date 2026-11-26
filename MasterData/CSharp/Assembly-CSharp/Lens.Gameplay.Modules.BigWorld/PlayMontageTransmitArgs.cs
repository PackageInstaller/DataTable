using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayMontageTransmitArgs : BaseTransmitArgs
{
	public string animName;

	[FormerlySerializedAs("stopOther")]
	public bool stopAll;

	public override void OnReset()
	{
		animName = string.Empty;
		stopAll = false;
	}
}
