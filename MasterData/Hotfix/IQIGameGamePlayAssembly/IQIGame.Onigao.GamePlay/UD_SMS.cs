using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_SMS : UIBaseData
{
	public int npcCid { get; private set; }

	public static UD_SMS Create(int npcCid)
	{
		UD_SMS uD_SMS = ClassPool<UD_SMS>.Get();
		uD_SMS.npcCid = npcCid;
		return uD_SMS;
	}

	public override void OnPoolReset()
	{
		npcCid = 0;
	}
}
