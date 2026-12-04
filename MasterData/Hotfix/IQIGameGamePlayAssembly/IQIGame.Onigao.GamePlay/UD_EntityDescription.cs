using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_EntityDescription : UIBaseData
{
	public int cid { get; private set; }

	public override void OnPoolReset()
	{
		cid = 0;
	}

	public static UD_EntityDescription Create(int cid)
	{
		UD_EntityDescription uD_EntityDescription = ClassPool<UD_EntityDescription>.Get();
		uD_EntityDescription.cid = cid;
		return uD_EntityDescription;
	}
}
