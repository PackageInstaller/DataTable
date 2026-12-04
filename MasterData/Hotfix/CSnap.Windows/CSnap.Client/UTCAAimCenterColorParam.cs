namespace CSnap.Client;

public class UTCAAimCenterColorParam : UTCAParamBase
{
	public bool crosshairHitEnemyEtc;

	public override void Reset()
	{
		crosshairHitEnemyEtc = false;
		base.Reset();
	}
}
