using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Formation : UIBaseData
{
	public int tabIndex;

	public static UD_Formation Create(int formId)
	{
		UD_Formation uD_Formation = ClassPool<UD_Formation>.Get();
		uD_Formation.tabIndex = formId - 1;
		return uD_Formation;
	}

	public override void OnPoolReset()
	{
		tabIndex = 0;
	}
}
