using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_FloatNotice : UIBaseData
{
	public string text { get; private set; }

	public static UD_FloatNotice Create(string text)
	{
		UD_FloatNotice uD_FloatNotice = ClassPool<UD_FloatNotice>.Get();
		uD_FloatNotice.text = text;
		return uD_FloatNotice;
	}

	public override void OnPoolReset()
	{
		text = null;
	}
}
