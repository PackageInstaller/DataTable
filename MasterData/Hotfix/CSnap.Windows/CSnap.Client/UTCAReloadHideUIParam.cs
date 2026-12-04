namespace CSnap.Client;

public class UTCAReloadHideUIParam : UTCAParamBase
{
	public bool isShow;

	public override void Reset()
	{
		isShow = false;
		base.Reset();
	}
}
