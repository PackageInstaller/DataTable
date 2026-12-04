using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_FloatNoticeItem : UIBaseData
{
	public int itemCid;

	public int itemNum;

	public static UD_FloatNoticeItem Create(int itemCid, int itemNum)
	{
		UD_FloatNoticeItem uD_FloatNoticeItem = ClassPool<UD_FloatNoticeItem>.Get();
		uD_FloatNoticeItem.itemCid = itemCid;
		uD_FloatNoticeItem.itemNum = itemNum;
		return uD_FloatNoticeItem;
	}

	public override void OnPoolReset()
	{
		itemCid = 0;
		itemNum = 0;
	}
}
