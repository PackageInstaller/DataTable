using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UIMall : UIBaseData
{
	public int mallTypeCid;

	public override void OnPoolReset()
	{
		mallTypeCid = 0;
	}
}
