using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_FoodBuffTip : UIBaseData
{
	public ItemData itemData { get; set; }

	public override void OnPoolReset()
	{
		itemData = null;
	}

	public static UD_FoodBuffTip Create(ItemData itemData)
	{
		UD_FoodBuffTip uD_FoodBuffTip = ClassPool<UD_FoodBuffTip>.Get();
		uD_FoodBuffTip.itemData = itemData;
		return uD_FoodBuffTip;
	}
}
