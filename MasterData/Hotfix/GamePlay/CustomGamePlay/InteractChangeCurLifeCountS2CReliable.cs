using CSnap.Core;

namespace CustomGamePlay;

public class InteractChangeCurLifeCountS2CReliable : BaseReliableMsg
{
	public uint InteractId;

	public int MinValue;

	public int MaxValue;

	public int CurValue;

	public int ChangePerSec;

	public float LastChangeTime;

	public override void OnReset()
	{
		InteractId = 0u;
		MinValue = 0;
		MaxValue = 0;
		CurValue = 0;
		ChangePerSec = 0;
		LastChangeTime = 0f;
	}
}
