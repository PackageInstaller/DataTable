using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_SmallTheatre : UIBaseData
{
	public int cid { get; private set; }

	public int dialogCid { get; private set; }

	public override void OnPoolReset()
	{
		cid = 0;
		dialogCid = 0;
	}

	public static UD_SmallTheatre Create(int cid, int dialogCid = 0)
	{
		UD_SmallTheatre uD_SmallTheatre = ClassPool<UD_SmallTheatre>.Get();
		uD_SmallTheatre.cid = cid;
		uD_SmallTheatre.dialogCid = dialogCid;
		return uD_SmallTheatre;
	}
}
