using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudHomePetComponent : HudSubBaseComponent
{
	public LImage transportIcon;

	public LImage transportFilterIcon;

	private bool lastIsShow;

	private Dictionary<uint, HudHomePetComponentProductIconInfo> productId2HudHomePetComponentProductIconInfo = new Dictionary<uint, HudHomePetComponentProductIconInfo>();

	public override void Reset2Cache()
	{
		base.Reset2Cache();
		if (productId2HudHomePetComponentProductIconInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, HudHomePetComponentProductIconInfo> item in productId2HudHomePetComponentProductIconInfo)
		{
			ClassManager.Free(item.Value);
		}
		productId2HudHomePetComponentProductIconInfo.Clear();
		productId2HudHomePetComponentProductIconInfo = null;
	}

	public override void Refresh()
	{
		if (!(((EntityToken)m_UserToken).owner.entity is HomePetEntity homePetEntity))
		{
			m_View.SetVisible(visible: false);
			return;
		}
		bool flag = homePetEntity.homePetData.GetPetObject()?.GetIsTransporting() ?? false;
		m_View.SetVisible(flag);
		if (lastIsShow == flag)
		{
			return;
		}
		lastIsShow = flag;
		if (!flag)
		{
			return;
		}
		Lens.Gameplay.UI.PetData storeData = homePetEntity.homePetData.GetPetObject().storeData;
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(storeData.workBuild);
		if (buildData.products.Count <= 0)
		{
			return;
		}
		HomeBuildProductData homeBuildProductData = null;
		for (int i = 0; i < buildData.products.Count; i++)
		{
			HomeBuildProductData homeBuildProductData2 = buildData.products.get_Item(i);
			if (!homeBuildProductData2.GetIsTransportByPet())
			{
				homeBuildProductData = homeBuildProductData2;
				break;
			}
		}
		if (homeBuildProductData != null)
		{
			uint productId = homeBuildProductData.productId;
			if (!productId2HudHomePetComponentProductIconInfo.ContainsKey(productId))
			{
				homeBuildProductData.SyncStateFromLua();
				productId2HudHomePetComponentProductIconInfo.set_Item(productId, ClassManager.Get<HudHomePetComponentProductIconInfo>());
				productId2HudHomePetComponentProductIconInfo.get_Item(productId).SyncStateFromLua();
			}
			HudHomePetComponentProductIconInfo hudHomePetComponentProductIconInfo = productId2HudHomePetComponentProductIconInfo.get_Item(productId);
			transportIcon.LoadSprite(hudHomePetComponentProductIconInfo.iconPath);
			transportFilterIcon.LoadSprite(hudHomePetComponentProductIconInfo.filterIconPath);
		}
	}
}
