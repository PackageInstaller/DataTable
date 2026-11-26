namespace Lens.Gameplay.Modules.BigWorld.Service;

public class TransmitArgRecvHurt : BaseTransmitArgs
{
	public bool isCurHp;

	public uint curHp;

	public bool isCurSp;

	public float curSp;

	public bool isDeltaSp;

	public float deltaSp;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		isCurHp = false;
		curHp = 0u;
		isCurSp = false;
		curSp = 0f;
		isDeltaSp = false;
		deltaSp = 0f;
	}
}
