using CustomGamePlay;

namespace CSnap.Client;

public class UTCAShowAutoFireParam : UTCAParamBase
{
	public EAutoFireType isAutoFire;

	public override void Reset()
	{
		isAutoFire = EAutoFireType.Disable;
		base.Reset();
	}
}
