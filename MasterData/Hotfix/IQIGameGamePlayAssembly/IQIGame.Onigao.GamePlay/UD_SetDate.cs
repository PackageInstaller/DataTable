using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_SetDate : UIBaseData
{
	public int birthDay { get; private set; }

	public override void OnPoolReset()
	{
		birthDay = 0;
	}

	public static UD_SetDate Create(int birthDay)
	{
		UD_SetDate uD_SetDate = ClassPool<UD_SetDate>.Get();
		uD_SetDate.birthDay = birthDay;
		return uD_SetDate;
	}
}
