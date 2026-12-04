using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Loading : UIBaseData
{
	public string customBgPath { get; private set; }

	public static UD_Loading Create(string customBgPath)
	{
		UD_Loading uD_Loading = ClassPool<UD_Loading>.Get();
		uD_Loading.customBgPath = customBgPath;
		return uD_Loading;
	}

	public override void OnPoolReset()
	{
		customBgPath = null;
	}
}
