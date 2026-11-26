using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveVoiceTransmitArgs : BaseTransmitArgs
{
	public TDBattleMessageUnitrule rule;

	public string sfxPath;

	public string dynamicText;

	public float time;

	public override void OnReset()
	{
		base.OnReset();
		rule = default;
		sfxPath = string.Empty;
		dynamicText = string.Empty;
		time = 0f;
	}
}
