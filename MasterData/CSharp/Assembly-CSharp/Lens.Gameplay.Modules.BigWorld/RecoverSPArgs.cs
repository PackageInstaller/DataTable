using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class RecoverSPArgs : BaseTransmitArgs
{
	public ulong id;

	public float baseDelta;

	public float delta;

	public float interval;

	public TSpElementParams.ERecoverTagType tagType;

	public int skillId;

	public float sharePercent;

	public float petSharePercent;

	public float petDelta;

	public bool isAddition;

	public int additionId;

	public float mainPetSharePercent;

	public bool petUseAtkUp;

	public override void OnReset()
	{
		base.OnReset();
		id = 0uL;
		baseDelta = 0f;
		delta = 0f;
		interval = 0f;
		tagType = TSpElementParams.ERecoverTagType.AttackRecoverySp;
		skillId = 0;
		sharePercent = 0f;
		petSharePercent = 0f;
		petDelta = 0f;
		isAddition = false;
		additionId = 0;
		mainPetSharePercent = 0f;
		petUseAtkUp = false;
	}
}
