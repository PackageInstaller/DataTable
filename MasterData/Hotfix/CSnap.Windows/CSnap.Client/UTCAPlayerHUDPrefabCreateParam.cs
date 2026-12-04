namespace CSnap.Client;

public class UTCAPlayerHUDPrefabCreateParam : UTCAParamBase
{
	public bool Enable;

	public override void Reset()
	{
		Enable = false;
		base.Reset();
	}
}
