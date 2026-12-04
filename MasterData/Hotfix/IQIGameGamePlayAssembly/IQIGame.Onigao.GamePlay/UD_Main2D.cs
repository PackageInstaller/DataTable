using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Main2D : UIBaseData
{
	public int bgmCid { get; private set; }

	public float bgmProgress { get; private set; }

	public override void OnPoolReset()
	{
		bgmCid = 0;
		bgmProgress = 0f;
	}

	public static UD_Main2D Create(int bgmCid, float bgmProgress)
	{
		UD_Main2D uD_Main2D = ClassPool<UD_Main2D>.Get();
		uD_Main2D.bgmCid = bgmCid;
		uD_Main2D.bgmProgress = bgmProgress;
		return uD_Main2D;
	}
}
