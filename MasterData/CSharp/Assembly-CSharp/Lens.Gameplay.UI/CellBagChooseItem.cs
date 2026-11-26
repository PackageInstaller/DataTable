using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellBagChooseItem : CellGachaChooseItem
{
	protected const string IMG_ICON1 = "img_icon1";

	protected new const string GO_OWN_LV = "go_ownLv";

	protected new const string TXT_GRADE = "txt_grade";

	protected new const string TAB_ID = "tabId";

	protected new const string GO_OWN = "go_own";

	protected new const string TXT_NAME = "txt_name";

	protected new const string GO_DETAIL = "go_detail";

	protected new const string GO_SEL = "go_sel";

	protected new const string LIST_ELEMENT = "list_element";

	protected new const string MODULE_HERO_PROPERTY = "moduleHeroProperty";

	protected new const string IMG_ICON2 = "img_icon2";

	protected const string GO_NARROW = "go_narrow";

	protected const string GO_WIDE = "go_wide";

	protected const string IMG_ICON3 = "img_icon3";

	protected const string IMG_ICON4 = "img_icon4";

	protected const string GO_SML = "go_sml";

	protected LImageBinderWrap<string> m_imgIcon1;

	protected new GameObjectBinderWrapBool m_goOwnLv;

	protected new LTextMeshProUGUIBinderWrap<string> m_txtGrade;

	protected new LTabItemBinderWrapInt m_tabId;

	protected new GameObjectBinderWrapBool m_goOwn;

	protected new LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected new GameObjectBinderWrapBool m_goDetail;

	protected new GameObjectBinderWrapBool m_goSel;

	protected new LListBinderModuleWrap<CellHeroElement> m_listElement;

	protected new UIBindingBinderWrap<ModuleHeroProfession> m_moduleHeroProperty;

	protected new LImageBinderWrap<string> m_imgIcon2;

	protected GameObjectBinderWrapBool m_goNarrow;

	protected GameObjectBinderWrapBool m_goWide;

	protected LImageBinderWrap<string> m_imgIcon3;

	protected LImageBinderWrap<string> m_imgIcon4;

	protected GameObjectBinderWrapBool m_goSml;

	protected new const string RECT_TAB_ITEM = "rect_tabItem";

	protected new const string ANIMATION_CONTENT = "animation_content";

	protected new const string ANIMATOR = "animator";

	protected new LTabItem m_rectTabItem;

	protected new Animation m_animationContent;

	protected new Animator m_animator;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectTabItem = bind.GetComponent<LTabItem>("rect_tabItem");
		m_animationContent = bind.GetComponent<Animation>("animation_content");
		m_animator = bind.GetComponent<Animator>("animator");
		m_imgIcon1 = new LImageBinderWrap<string>("img_icon1", bind);
		m_goOwnLv = new GameObjectBinderWrapBool("go_ownLv", bind);
		m_txtGrade = new LTextMeshProUGUIBinderWrap<string>("txt_grade", bind);
		m_tabId = new LTabItemBinderWrapInt("tabId", bind);
		m_goOwn = new GameObjectBinderWrapBool("go_own", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goDetail = new GameObjectBinderWrapBool("go_detail", bind);
		m_goSel = new GameObjectBinderWrapBool("go_sel", bind);
		m_listElement = new LListBinderModuleWrap<CellHeroElement>("list_element", bind, this);
		m_moduleHeroProperty = new UIBindingBinderWrap<ModuleHeroProfession>("moduleHeroProperty", bind, this);
		m_imgIcon2 = new LImageBinderWrap<string>("img_icon2", bind);
		m_goNarrow = new GameObjectBinderWrapBool("go_narrow", bind);
		m_goWide = new GameObjectBinderWrapBool("go_wide", bind);
		m_imgIcon3 = new LImageBinderWrap<string>("img_icon3", bind);
		m_imgIcon4 = new LImageBinderWrap<string>("img_icon4", bind);
		m_goSml = new GameObjectBinderWrapBool("go_sml", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listElement.Dispose();
		m_moduleHeroProperty.Dispose();
	}

	public void SetData(int heroId, int index, BagChooseStyle style, LTabGroup tabGroup)
	{
		m_rectTabItem.Group = tabGroup;
		m_tabId.Value = index;
		m_goNarrow.Value = style == BagChooseStyle.narrow;
		m_goWide.Value = style == BagChooseStyle.wide;
		m_goSml.Value = style == BagChooseStyle.sml;
		m_goDetail.Value = false;
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId);
		TDHeroClothing heroClothingData = TDHeroClothingTable.GetHeroClothingData(heroId);
		if (data != null)
		{
			if (heroClothingData.rowOffset != 0 && heroClothingData.avatarTexture.Length > 11)
			{
				m_imgIcon1.Value = heroClothingData.avatarTexture[11];
				m_imgIcon2.Value = heroClothingData.avatarTexture[11];
				m_imgIcon3.Value = heroClothingData.avatarTexture[11];
				m_imgIcon4.Value = heroClothingData.avatarTexture[11];
			}
			HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(heroId);
			int num = ((heroByConfigId != null) ? 1 : 0);
			int num2 = heroByConfigId?.heroGrade ?? 0;
			int intVal = TDGameTable.GetData("HERO_MAX_GRADE").intVal;
			int num3 = 0;
			if (data.gradeUpItem != null)
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				for (int i = num2; i < Math.Min(data.gradeUpItem.Count, intVal); i++)
				{
					List<int> list = data.gradeUpItem.get_Item(i);
					if (list == null || list.Count < 2)
					{
						break;
					}
					int num4 = list.get_Item(0);
					int num5 = list.get_Item(1);
					if (!dictionary.ContainsKey(num4))
					{
						dictionary.set_Item(num4, AzurWorld.BagMgr.getItemNumByItemId(num4));
					}
					if (dictionary.get_Item(num4) < num5)
					{
						break;
					}
					dictionary.get_Item(num4) -= num5;
					num3++;
				}
			}
			int num6 = Math.Min(num + num2 + num3 - 1, intVal);
			m_goOwn.Value = heroByConfigId != null && num6 == 0;
			m_goOwnLv.Value = heroByConfigId != null && num6 > 0;
			m_txtGrade.Value = ((num6 > 0) ? num6.ToString() : "");
			m_txtName.Value = data.name.value;
		}
		SetElements(heroId);
		m_moduleHeroProperty.Value.SetData(heroId);
	}

	public void SetSelect(bool selected)
	{
		m_goDetail.Value = selected;
		m_goSel.Value = selected;
		m_animator.enabled = !selected;
		if (selected)
		{
			m_animationContent.Play("anim_cellBagChooseItem_select");
			m_animationContent.get_Item("anim_cellBagChooseItem_select").time = 0f;
		}
	}
}
