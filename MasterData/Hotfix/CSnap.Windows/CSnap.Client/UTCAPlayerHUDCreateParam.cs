using cfg.common;

namespace CSnap.Client;

public class UTCAPlayerHUDCreateParam : UTCAParamBase
{
	public EPropertyEnum type;

	public override void Reset()
	{
		type = EPropertyEnum.None;
		base.Reset();
	}
}
