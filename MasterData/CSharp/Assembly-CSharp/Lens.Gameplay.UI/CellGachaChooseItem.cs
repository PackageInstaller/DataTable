using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI;

public class CellGachaChooseItem : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string GO_OWN_LV = "go_ownLv";

	protected const string TXT_GRADE = "txt_grade";

	protected const string TAB_ID = "tabId";

	protected const string GO_OWN = "go_own";

	protected const string TXT_NAME = "txt_name";

	protected const string GO_DETAIL = "go_detail";

	protected const string GO_SEL = "go_sel";

	protected const string LIST_ELEMENT = "list_element";

	protected const string MODULE_HERO_PROPERTY = "moduleHeroProperty";

	protected const string IMG_ICON2 = "img_icon2";

	protected const string GO_FRAME = "go_frame";

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_goOwnLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGrade;

	protected LTabItemBinderWrapInt m_tabId;

	protected GameObjectBinderWrapBool m_goOwn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_goDetail;

	protected GameObjectBinderWrapBool m_goSel;

	protected LListBinderModuleWrap<CellHeroElement> m_listElement;

	protected UIBindingBinderWrap<ModuleHeroProfession> m_moduleHeroProperty;

	protected LImageBinderWrap<string> m_imgIcon2;

	protected GameObjectBinderWrapBool m_goFrame;

	protected const string RECT_TAB_ITEM = "rect_tabItem";

	protected const string ANIMATION_CONTENT = "animation_content";

	protected const string ANIMATOR = "animator";

	protected LTabItem m_rectTabItem;

	protected Animation m_animationContent;

	protected Animator m_animator;

	private List<TDElementType> elements;

	public Action onTabItemClick;

	private TabClickHandler m_tabClickHandler;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectTabItem = bind.GetComponent<LTabItem>("rect_tabItem");
		m_animationContent = bind.GetComponent<Animation>("animation_content");
		m_animator = bind.GetComponent<Animator>("animator");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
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
		m_goFrame = new GameObjectBinderWrapBool("go_frame", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listElement.Dispose();
		m_moduleHeroProperty.Dispose();
	}

	public override void Created()
	{
		m_listElement.SetOnAddAction(OnAddElement);
		m_tabClickHandler = m_rectTabItem.gameObject.AddComponent<TabClickHandler>();
		m_tabClickHandler.onClick = () =>
		{
			onTabItemClick?.Invoke();
		};
		InputManager.AddKeyListener(EInputKeyType.ESubmit, OnGamepadSubmit);
	}

	private void OnGamepadSubmit(bool isPressed)
	{
		if (!(EventSystem.current == null) && !(m_rectTabItem == null) && !(EventSystem.current.currentSelectedGameObject != m_rectTabItem.transform.parent.parent.gameObject))
		{
			onTabItemClick?.Invoke();
		}
	}

	public override void Destroy()
	{
		InputManager.RemoveKeyListener(EInputKeyType.ESubmit, OnGamepadSubmit);
		if (m_tabClickHandler != null)
		{
			UnityEngine.Object.Destroy(m_tabClickHandler);
		}
		base.Destroy();
	}

	public void SetData(int heroId, int index, LTabGroup tabGroup)
	{
		m_rectTabItem.Group = tabGroup;
		m_tabId.Value = index;
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId);
		TDHeroClothing heroClothingData = TDHeroClothingTable.GetHeroClothingData(heroId);
		if (data != null)
		{
			if (heroClothingData.rowOffset != 0 && heroClothingData.avatarTexture.Length > 11)
			{
				m_imgIcon.Value = heroClothingData.avatarTexture[11];
			}
			HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(heroId);
			bool num = heroByConfigId != null;
			int num2 = heroByConfigId?.heroGrade ?? 0;
			int intVal = TDGameTable.GetData("HERO_MAX_GRADE").intVal;
			int canGradeUpCount = PageGachaChoose.GetCanGradeUpCount(heroId);
			int num3 = Math.Min((num ? 1 : 0) + num2 + canGradeUpCount - 1, intVal);
			m_goOwn.Value = heroByConfigId != null && num3 == 0;
			m_goOwnLv.Value = heroByConfigId != null && num3 > 0;
			m_txtGrade.Value = ((num3 > 0) ? num3.ToString() : "");
			m_txtName.Value = data.name.value;
		}
		SetElements(heroId);
		m_moduleHeroProperty.Value.SetData(heroId);
	}

	private void OnAddElement(GameObject go, int index, bool isNew, CellHeroElement cell)
	{
		cell.SetData(elements.get_Item(index));
	}

	protected void SetElements(int heroid)
	{
		List<TDElementType> list = (elements = AzurWorld.heroMgr.GetElements(heroid));
		m_listElement.Count = list.Count;
	}

	public void SetSelect(bool selected, bool showFrame, bool playAnimation = true)
	{
		m_goDetail.Value = selected;
		m_goSel.Value = selected;
		m_animator.enabled = !selected;
		if (selected & playAnimation)
		{
			m_animationContent.Play("ani_cellgachachooseitem_content_select");
			m_animationContent.get_Item("ani_cellgachachooseitem_content_select").time = 0f;
		}
		m_goFrame.Value = selected & showFrame;
	}

	public void GamepadSubmit()
	{
		m_rectTabItem.OnSubmit(null);
	}
}
