using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UIKeyItemObtainedNotice : UIBaseData
{
	public int itemCid { get; set; }

	public int count { get; set; }

	public override void OnPoolReset()
	{
		itemCid = 0;
		count = 0;
	}

	public static UD_UIKeyItemObtainedNotice Create(int itemCid, int count)
	{
		UD_UIKeyItemObtainedNotice uD_UIKeyItemObtainedNotice = ClassPool<UD_UIKeyItemObtainedNotice>.Get();
		uD_UIKeyItemObtainedNotice.itemCid = itemCid;
		uD_UIKeyItemObtainedNotice.count = count;
		return uD_UIKeyItemObtainedNotice;
	}
}
