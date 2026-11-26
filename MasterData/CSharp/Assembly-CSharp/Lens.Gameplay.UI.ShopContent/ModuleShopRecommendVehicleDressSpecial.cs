using AK.Wwise;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendVehicleDressSpecial : ModuleShopRecommendDressSpecial
{
	protected override void InitShopData()
	{
		m_resType = DataConst.ResType.vehicle;
		base.InitShopData();
	}

	public override void OnSumTabChanged(int sumTabId)
	{
		base.OnSumTabChanged(sumTabId);
		AudioManager.Play("Play_SFX_System_UI_Shop_Tab_Switch_L5");
	}
}
