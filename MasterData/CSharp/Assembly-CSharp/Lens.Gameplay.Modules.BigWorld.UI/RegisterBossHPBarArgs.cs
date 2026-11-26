namespace Lens.Gameplay.Modules.BigWorld.UI;

public class RegisterBossHPBarArgs : BaseTransmitArgs
{
	public string displayName;

	public AliveData data;

	public bool addOrDel = true;

	public override void OnReset()
	{
		addOrDel = true;
		data = null;
	}
}
