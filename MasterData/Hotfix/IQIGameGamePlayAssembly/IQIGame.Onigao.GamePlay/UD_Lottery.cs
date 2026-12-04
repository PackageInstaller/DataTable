using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Lottery : UIBaseData
{
	public int tabIndex;

	public int defaultSelectLotteryCid;

	public int autoDrawCount;

	public override void OnPoolReset()
	{
		tabIndex = 0;
		defaultSelectLotteryCid = 0;
		autoDrawCount = 0;
	}

	public static UD_Lottery Create(int tabIndex, int defaultSelectLotteryCid, int autoDrawCount = 0)
	{
		UD_Lottery uD_Lottery = ClassPool<UD_Lottery>.Get();
		uD_Lottery.tabIndex = tabIndex;
		uD_Lottery.defaultSelectLotteryCid = defaultSelectLotteryCid;
		uD_Lottery.autoDrawCount = autoDrawCount;
		return uD_Lottery;
	}
}
