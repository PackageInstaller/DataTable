using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_FormationEditName : UIBaseData
{
	public int tabIndex;

	public override void OnPoolReset()
	{
		tabIndex = 0;
	}
}
