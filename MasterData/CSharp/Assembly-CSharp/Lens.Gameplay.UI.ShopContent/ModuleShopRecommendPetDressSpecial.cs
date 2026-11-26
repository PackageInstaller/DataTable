using AK.Wwise;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendPetDressSpecial : ModuleShopRecommendDressSpecial
{
	protected override void InitShopData()
	{
		m_resType = DataConst.ResType.petSkin;
		base.InitShopData();
	}

	public override void OnSumTabChanged(int sumTabId)
	{
		base.OnSumTabChanged(sumTabId);
		AudioManager.Play("Play_SFX_System_UI_Shop_Tab_Switch_L3");
	}
}
