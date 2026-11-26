using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.UI;

public class CellRogueSettleFormation : UIModule
{
	private const string IMG_HERO = "img_hero";

	private const string IMG_PET = "img_pet";

	private LImage m_ImgHero;

	private LImage m_ImgPet;

	public override void Created()
	{
		m_ImgHero = bind.GetComponent<LImage>("img_hero");
		m_ImgPet = bind.GetComponent<LImage>("img_pet");
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void Refresh(CSWearPet rogueHero)
	{
		HeroData hero = AzurWorld.heroMgr.GetHero(rogueHero.heroGuid);
		if (rogueHero.heroGuid != AzurWorld.heroMgr.GetDefaultHeroGuid())
		{
			int usingClothingId = AzurWorld.heroMgr.GetUsingClothingId(rogueHero.heroGuid, hero.configId);
			m_ImgHero.LoadSprite(GameUtil.GetAvatarTexturePath(usingClothingId, 1));
		}
		if (rogueHero.petGuid == 0L)
		{
			return;
		}
		LuaTable luaTable = LuaShitManager.L_PetStore.DoFunc<ulong, LuaTable>("getPetItem", rogueHero.petGuid);
		if (luaTable != null)
		{
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(luaTable.DoFunc<int>("petCfgId"));
			int num = 0;
			if (luaTable.ContainsKey("color"))
			{
				num = luaTable.DoFunc<int>("isSpecialPet");
			}
			string path = ((num <= 0) ? data.petIcon[0] : data.GetPetIconSp().get_Item(num - 1));
			m_ImgPet.LoadSprite(path);
		}
	}
}
