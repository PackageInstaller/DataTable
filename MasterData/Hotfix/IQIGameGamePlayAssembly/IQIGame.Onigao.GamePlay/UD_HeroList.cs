using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_HeroList : UIBaseData
{
	public int tabIndex;

	public float scrollValue = -1f;

	public override void OnPoolReset()
	{
		tabIndex = 0;
		scrollValue = -1f;
	}
}
