using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_PlayerProfileSetting : UIBaseData
{
	public int index;

	public override void OnPoolReset()
	{
		index = 0;
	}
}
