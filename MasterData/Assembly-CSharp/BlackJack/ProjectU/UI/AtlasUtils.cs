using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class AtlasUtils
{
	public static bool IsAtlasItemOpen(int _1)
	{
		return ControllerUtility.PlayerContext.GamePlayer._0024Xtd().FirstOrDefault((int num) => num == _1) != 0;
	}

	public static void SetAtlasEnchantmentRareBg(Image _1, Rarity _1)
	{
		_1.sprite = AssetUtility.GetSprite(_1 switch
		{
			Rarity.Rarity_R => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_R.png@Linyanpu_R", 
			Rarity.Rarity_SR => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_SR.png@Linyanpu_SR", 
			Rarity.Rarity_SSR => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_SSR.png@Linyanpu_SSR", 
			_ => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_R.png@Linyanpu_R", 
		});
	}

	public static void SetAtlas3cSkillFrame(Image _1, ActorSign _1)
	{
		_1.sprite = AssetUtility.GetSprite(_1 switch
		{
			ActorSign.ActorSign_Fire => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_30.png@Linyanpu_30", 
			ActorSign.ActorSign_Ice => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_28.png@Linyanpu_28", 
			ActorSign.ActorSign_Electricity => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_27.png@Linyanpu_27", 
			ActorSign.ActorSign_Light => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_25.png@Linyanpu_25", 
			ActorSign.ActorSign_Shadow => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_29.png@Linyanpu_29", 
			ActorSign.ActorSign_Dusk => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_26.png@Linyanpu_26", 
			ActorSign.ActorSign_God => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_Gold.png@Linyanpu_Gold", 
			ActorSign.ActorSign_Demon => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_Demon.png@Linyanpu_Demon", 
			_ => "Assets/GameProject/RuntimeAssets/UI/UIImage/LinYanPu_ABS/Linyanpu_30.png@Linyanpu_30", 
		});
	}
}
