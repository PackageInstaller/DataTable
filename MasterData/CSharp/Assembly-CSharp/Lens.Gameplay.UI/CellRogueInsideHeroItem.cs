using System;
using Assets.Scripts.Gameplay.UI;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellRogueInsideHeroItem : UIModule
{
	private const string BTN_CLICK = "btn_click";

	private const string IMG_HEROICON = "img_heroIcon";

	private const string IMG_TYPE = "img_type";

	private const string IMG_TYPEBG = "img_typeBg";

	private const string TXT_LEVEL = "txt_level";

	private const string IMG_SELECT = "img_select";

	private const string RECT_DEADMASK = "rect_deadmask";

	private const string IMG_HP = "img_hp";

	private const string LIST_STARS = "list_stars";

	private LButton m_btnClick;

	private LImage m_imgHeroIcon;

	private LImage m_imgType;

	private LTextMeshProUGUI m_txtLevel;

	private LImage m_imgSelect;

	private LImage m_hp;

	private LImage m_imgTypeBg;

	public Action<CellRogueInsideHeroItem> OnClickCallBack;

	private RectTransform m_deadMaskRect;

	private LList m_listStars;

	private LuaTable m_photoEntity;

	public ulong heroGuid;

	public override void Created()
	{
		m_btnClick = bind.GetComponent<LButton>("btn_click");
		m_imgHeroIcon = bind.GetComponent<LImage>("img_heroIcon");
		m_imgType = bind.GetComponent<LImage>("img_type");
		m_txtLevel = bind.GetComponent<LTextMeshProUGUI>("txt_level");
		m_imgSelect = bind.GetComponent<LImage>("img_select");
		m_deadMaskRect = bind.GetComponent<RectTransform>("rect_deadmask");
		m_hp = bind.GetComponent<LImage>("img_hp");
		m_imgTypeBg = bind.GetComponent<LImage>("img_typeBg");
		m_btnClick.onClick.AddListener(OnButtonClick);
		m_imgSelect.gameObject.SetActive(value: false);
		m_listStars = bind.GetComponent<LList>("list_stars");
	}

	public void SetHeroGuid(ulong guid)
	{
		ClearHPChangeEvent();
		heroGuid = guid;
		RefreshDataByGuid(heroGuid);
		if (heroGuid != 0)
		{
			HeroEntity heroEntity = EntityManager.GetAliveEntityByUUID(heroGuid)?.GetEntity<HeroEntity>();
			if (heroEntity != null)
			{
				((AliveEntity)heroEntity)?.data.aliveProperty.RegisterSpHpChangeEvent(RefreshHpSp);
			}
		}
	}

	private void ClearHPChangeEvent()
	{
		if (heroGuid != 0)
		{
			HeroEntity heroEntity = EntityManager.GetAliveEntityByUUID(heroGuid)?.GetEntity<HeroEntity>();
			if (heroEntity != null)
			{
				((AliveEntity)heroEntity)?.data.aliveProperty.RemoveSpHpChangeEvent(RefreshHpSp);
			}
		}
	}

	private void RefreshDataByGuid(ulong heroGuid)
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero == null)
		{
			return;
		}
		int totalCount = 0;
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(hero.configId);
		if (data != null)
		{
			int usingClothingId = AzurWorld.heroMgr.GetUsingClothingId(heroGuid, data.id);
			UIUtils.SetRoleHead(m_imgHeroIcon, (uint)data.id, m_photoEntity, usingClothingId);
			m_imgTypeBg.LoadSprite($"Atlas/ProfessionRectangle/tex_common_icon_bg_ty{data.element}.png");
			totalCount = data.rarity + 1;
			TDProfession data2 = TDBaseTable<TDProfessionTable, TDProfession, int>.GetData(data.position);
			if (data2 != null && data2.icon.Length >= 1)
			{
				m_imgType.LoadSprite(data2.icon[0]);
			}
		}
		m_listStars.totalCount = totalCount;
		m_listStars.ReloadData();
		int num = 0;
		int val = 0;
		HeroEntity heroEntity = EntityManager.GetAliveEntityByUUID(heroGuid)?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			num = Mathf.FloorToInt(heroEntity.data.aliveProperty.hp);
			val = Mathf.FloorToInt(heroEntity.data.aliveProperty.maxHp);
		}
		val = Math.Max(num, val);
		m_txtLevel.text = hero.lv.ToString();
		m_deadMaskRect.gameObject.SetActive(num == 0);
		m_hp.fillAmount = 1f * (float)num / (float)val;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClick.onClick.RemoveListener(OnButtonClick);
		ClearHPChangeEvent();
		heroGuid = 0uL;
	}

	private void OnButtonClick()
	{
		OnClickCallBack?.Invoke(this);
	}

	public void SetSelectedStatus(bool selected)
	{
		m_imgSelect.gameObject.SetActive(selected);
	}

	private void RefreshHpSp(EAliveSpHpChangeType type = EAliveSpHpChangeType.MaxHpChange, int v = 0)
	{
		RefreshDataByGuid(heroGuid);
	}

	public void RestHeroItem()
	{
		if (m_hp != null)
		{
			m_hp.fillAmount = 1f;
		}
		m_deadMaskRect.gameObject.SetActive(value: false);
	}
}
