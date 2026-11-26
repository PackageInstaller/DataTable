using Assets.Scripts.Gameplay.UI;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class TeamMatchMaterialHeroICardItem : UIModule
{
	protected const string IMG_HERO = "img_hero";

	protected const string TXT_LV = "txt_lv";

	protected const string IMG_PET = "img_pet";

	protected const string GB_EMPTY_HERO = "gb_emptyHero";

	protected const string GB_EMPTY_PET = "gb_emptyPet";

	protected const string GB_HERO = "gb_hero";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLv;

	protected GameObjectBinderWrapBool m_gbEmptyHero;

	protected GameObjectBinderWrapBool m_gbEmptyPet;

	protected GameObjectBinderWrapBool m_gbHero;

	private LImage m_imgPet;

	private LPhotoImage m_imgHero;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("txt_lv", bind);
		m_gbEmptyHero = new GameObjectBinderWrapBool("gb_emptyHero", bind);
		m_gbEmptyPet = new GameObjectBinderWrapBool("gb_emptyPet", bind);
		m_gbHero = new GameObjectBinderWrapBool("gb_hero", bind);
	}

	public override void Created()
	{
		m_imgHero = bind.Get<RectTransform>("img_hero").GetComponent<LPhotoImage>();
		m_imgPet = bind.Get<RectTransform>("img_pet").GetComponent<LImage>();
	}

	public void SetData(TeamV2Hero info, uint playerId = 0u)
	{
		m_gbEmptyHero.Value = false;
		m_imgHero.gameObject.SetActive(value: false);
		m_gbEmptyPet.Value = false;
		m_imgPet.transform.parent.SetActive(_active: false);
		m_txtLv.Value = "";
		if (info == null || info.heroId == 0)
		{
			m_gbEmptyHero.Value = true;
			m_gbHero.Value = false;
			return;
		}
		m_gbHero.Value = true;
		m_imgHero.gameObject.SetActive(value: true);
		m_txtLv.Value = "Lv." + info.heroLevel;
		StoreManager.GetStore<TeamMatchStore>().Beh.GetRoleInfo(playerId);
		uint num = info.heroSkinId;
		if (num == 0)
		{
			num = (uint)AzurWorld.heroMgr.GetUsingClothingId(0uL, (int)info.heroId);
		}
		UIUtils.SetRoleTeamHead(m_imgHero, info.heroId, num, GetPhotoPath(playerId, info.heroId));
		if (info.pet.petId != 0)
		{
			m_imgPet.transform.parent.SetActive(_active: true);
			string petIcon = TDBaseTable<TDPetTable, TDPet, int>.GetData((int)info.pet.petId).GetPetIcon((int)info.pet.color);
			m_imgPet.LoadSprite(petIcon);
		}
	}

	private string GetPhotoPath(uint playerId, uint heroCid)
	{
		TeamMatchDataBeh beh = StoreManager.GetStore<TeamMatchStore>().Beh;
		if (!beh.IsCreateSTeamed())
		{
			if (beh.IsMySelf(playerId))
			{
				return AzurWorld.playerMgr.myPlayerData.GetPlayerWardrobeDataBySex((int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex).halfBodyUrl;
			}
			return null;
		}
		if (GameUtil.IsMainHero((int)heroCid) && playerId != 0)
		{
			return UIUtils.GetAutoHeadPath(beh.GetRoleInfo(playerId).data.wardrobe, "head2");
		}
		return null;
	}
}
