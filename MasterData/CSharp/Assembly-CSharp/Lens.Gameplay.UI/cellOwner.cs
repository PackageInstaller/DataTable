using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class cellOwner : UIModule
{
	protected const string IMG_OWNER = "img_owner";

	protected LImageBinderWrap<string> m_imgOwner;

	protected const string IMG_COMP = "img_comp";

	protected RectTransform m_imgComp;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgComp = bind.GetComponent<RectTransform>("img_comp");
		m_imgOwner = new LImageBinderWrap<string>("img_owner", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		LuaShitManager.PhotoManager.DoAction("releaseHead", (object)this, LuaCallMode.Self);
		base.Destroy();
	}

	public void Refresh(int itemType, ulong guid)
	{
		switch (itemType)
		{
		case 9:
		case 15:
			RefreshHero(guid);
			break;
		case 1:
			RefreshPet(guid);
			break;
		}
	}

	public void RefreshHero(ulong heroGuid)
	{
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		int configId = hero.configId;
		int num = 1;
		if (hero.type == num)
		{
			LuaShitManager.PhotoManager.DoAction<object, GameObject, object, int>("fillMainHead", this, m_imgComp.gameObject, null, 3);
			return;
		}
		LuaShitManager.PhotoManager.DoAction("releaseHead", (object)this, LuaCallMode.Self);
		m_imgOwner.Value = AzurWorld.ItemMgr.getHeroItem(configId).icon_small;
	}

	public void RefreshPet(ulong petGuid)
	{
		PetData petItem = AzurWorld.petMgr.GetPetItem(petGuid);
		if (petItem != null)
		{
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petItem.configId);
			if (!(data == null))
			{
				m_imgOwner.Value = data.GetPetIcon((int)petItem.IsSpecialPet());
			}
		}
	}
}
