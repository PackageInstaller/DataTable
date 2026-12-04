using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_LandmarkPopup : UIBaseData
{
	public int cid;

	public override void OnPoolReset()
	{
		cid = 0;
	}

	public static UD_LandmarkPopup Create(int cid)
	{
		UD_LandmarkPopup uD_LandmarkPopup = ClassPool<UD_LandmarkPopup>.Get();
		uD_LandmarkPopup.cid = cid;
		return uD_LandmarkPopup;
	}
}
