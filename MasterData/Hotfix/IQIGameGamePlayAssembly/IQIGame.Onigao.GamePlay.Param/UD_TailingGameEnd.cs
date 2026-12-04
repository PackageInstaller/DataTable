using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay.Param;

public class UD_TailingGameEnd : UIBaseData
{
	public int cid;

	public static UD_TailingGameEnd Create(int cid = 0)
	{
		UD_TailingGameEnd uD_TailingGameEnd = ClassPool<UD_TailingGameEnd>.Get();
		uD_TailingGameEnd.cid = cid;
		return uD_TailingGameEnd;
	}

	public override void OnPoolReset()
	{
		cid = 0;
	}
}
