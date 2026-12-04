using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_TempVideo : UIBaseData
{
	public string path;

	public override void OnPoolReset()
	{
		path = null;
	}

	public static UD_TempVideo Create(string path)
	{
		UD_TempVideo uD_TempVideo = ClassPool<UD_TempVideo>.Get();
		uD_TempVideo.path = path;
		return uD_TempVideo;
	}
}
