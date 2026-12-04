using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_SubmitItem : UIBaseData
{
	public int submitItemCid;

	public static UD_SubmitItem Create(int submitItemCid)
	{
		UD_SubmitItem uD_SubmitItem = ClassPool<UD_SubmitItem>.Get();
		uD_SubmitItem.submitItemCid = submitItemCid;
		return uD_SubmitItem;
	}

	public override void OnPoolReset()
	{
		submitItemCid = 0;
	}
}
