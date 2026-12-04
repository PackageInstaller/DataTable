using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Dating : UIBaseData
{
	public int soulCid { get; set; }

	public static UD_Dating Create(int soulid)
	{
		UD_Dating uD_Dating = ClassPool<UD_Dating>.Get();
		uD_Dating.soulCid = soulid;
		return uD_Dating;
	}

	public override void OnPoolReset()
	{
		soulCid = 0;
	}
}
