using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay.Param;

public class UD_LevelUpTips : UIBaseData
{
	public int lastLevel;

	public int currentLevel;

	public static UD_LevelUpTips Create(int lastLevel, int currentLevel)
	{
		UD_LevelUpTips uD_LevelUpTips = ClassPool<UD_LevelUpTips>.Get();
		uD_LevelUpTips.lastLevel = lastLevel;
		uD_LevelUpTips.currentLevel = currentLevel;
		return uD_LevelUpTips;
	}

	public override void OnPoolReset()
	{
		lastLevel = 0;
		currentLevel = 0;
	}
}
