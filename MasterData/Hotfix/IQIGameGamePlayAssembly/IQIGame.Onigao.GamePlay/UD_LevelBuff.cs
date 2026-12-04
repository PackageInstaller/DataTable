using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_LevelBuff : UIBaseData
{
	public LevelBuffData buffData;

	public static UD_LevelBuff Create(LevelBuffData buffData)
	{
		UD_LevelBuff uD_LevelBuff = ClassPool<UD_LevelBuff>.Get();
		uD_LevelBuff.buffData = buffData;
		return uD_LevelBuff;
	}

	public override void OnPoolReset()
	{
		buffData = null;
	}
}
