using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_BuyPanel : UIBaseData
{
	public int mallItemId;

	public bool showItemGet;

	public int initialCount;

	public static UD_BuyPanel Create(int mallItemId, bool showItemGet = true, int initialCount = 1)
	{
		UD_BuyPanel uD_BuyPanel = ClassPool<UD_BuyPanel>.Get();
		uD_BuyPanel.mallItemId = mallItemId;
		uD_BuyPanel.showItemGet = showItemGet;
		uD_BuyPanel.initialCount = initialCount;
		return uD_BuyPanel;
	}

	public override void OnPoolReset()
	{
		mallItemId = 0;
		showItemGet = false;
		initialCount = 0;
	}
}
