using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_ChooseGift : UIBaseData
{
	public ItemData itemData;

	public static UD_ChooseGift Create(ItemData itemData)
	{
		UD_ChooseGift uD_ChooseGift = ClassPool<UD_ChooseGift>.Get();
		uD_ChooseGift.itemData = itemData;
		return uD_ChooseGift;
	}

	public override void OnPoolReset()
	{
		itemData = null;
	}
}
