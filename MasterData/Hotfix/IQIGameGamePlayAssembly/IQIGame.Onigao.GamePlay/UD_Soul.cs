using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Soul : UIBaseData
{
	public SoulData soul;

	public override void OnPoolReset()
	{
		soul = null;
	}

	public static UD_Soul Create(SoulData soul)
	{
		UD_Soul uD_Soul = ClassPool<UD_Soul>.Get();
		uD_Soul.soul = soul;
		return uD_Soul;
	}
}
