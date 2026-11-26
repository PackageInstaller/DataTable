namespace Lens.Gameplay.Modules.BigWorld;

public class CameraLookAtNoticeArgs : BaseEventArgs
{
	public int monsterType;

	public new int entityId;

	public bool isLookAt;

	public string lockBoneName;
}
