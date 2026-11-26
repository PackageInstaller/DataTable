using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageSkillEntryTips")]
public class PageSkillEntryTips : Page
{
	protected const string TXT_CUR_LV = "txt_curLv";

	protected const string LIST_SKILL_1 = "list_skill_1";

	protected const string LIST_SKILL_2 = "list_skill_2";

	protected const string CLICK_LEFT = "click_left";

	protected const string CLICK_RIGHT = "click_right";

	protected const string TXT_NAME = "txt_Name";

	protected const string TXT_DESC = "txt_desc";

	protected const string IMG_SKILL_ICON = "img_skillIcon";

	protected const string ACTIVE_IMG_UP = "active_img_up";

	protected const string ACTIVE_IMG_DOWN = "active_img_down";

	protected const string TXT_BASE_UP = "txt_base_up";

	protected const string TXT_BASE_DOWN = "txt_base_down";

	protected const string LIST_PAGE_INDEX = "list_pageIndex";

	protected const string TXT_UP = "txt_up";

	protected const string TXT_DOWN = "txt_down";

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurLv;

	protected LListBinderModuleWrap<cellSkillEntryItem> m_listSkill1;

	protected LListBinderModuleWrap<cellSkillEntryItem> m_listSkill2;

	protected LButtonBinderWrap<UnityAction> m_clickLeft;

	protected LButtonBinderWrap<UnityAction> m_clickRight;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LImageBinderWrap<string> m_imgSkillIcon;

	protected GameObjectBinderWrapBool m_activeImgUp;

	protected GameObjectBinderWrapBool m_activeImgDown;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBaseUp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBaseDown;

	protected LListBinderModuleWrap<cellPageIndex> m_listPageIndex;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDown;

	protected const string MODULE_COMMON_TIP_LARGE = "moduleCommonTipLarge";

	protected RectTransform m_moduleCommonTipLarge;

	private int m_curIndex;

	private int m_maxIndex;

	private int m_Id;

	private int m_skillEntryId;

	private int m_curLv;

	private bool m_curLvLocked;

	private List<TDSkillEntry> m_allEntries;

	private readonly List<cellSkillEntryItemParams> m_listData1 = new List<cellSkillEntryItemParams>();

	private readonly List<cellSkillEntryItemParams> m_listData2 = new List<cellSkillEntryItemParams>();

	private PageSkillEntryTipsOptions Option;

	private ModuleCommonTipBase m_moduleCommonTipBase;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipLarge = bind.GetComponent<RectTransform>("moduleCommonTipLarge");
		m_txtCurLv = new LTextMeshProUGUIBinderWrap<string>("txt_curLv", bind);
		m_listSkill1 = new LListBinderModuleWrap<cellSkillEntryItem>("list_skill_1", bind, this);
		m_listSkill2 = new LListBinderModuleWrap<cellSkillEntryItem>("list_skill_2", bind, this);
		m_clickLeft = new LButtonBinderWrap<UnityAction>("click_left", bind);
		m_clickRight = new LButtonBinderWrap<UnityAction>("click_right", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_Name", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_imgSkillIcon = new LImageBinderWrap<string>("img_skillIcon", bind);
		m_activeImgUp = new GameObjectBinderWrapBool("active_img_up", bind);
		m_activeImgDown = new GameObjectBinderWrapBool("active_img_down", bind);
		m_txtBaseUp = new LTextMeshProUGUIBinderWrap<string>("txt_base_up", bind);
		m_txtBaseDown = new LTextMeshProUGUIBinderWrap<string>("txt_base_down", bind);
		m_listPageIndex = new LListBinderModuleWrap<cellPageIndex>("list_pageIndex", bind, this);
		m_txtUp = new LTextMeshProUGUIBinderWrap<string>("txt_up", bind);
		m_txtDown = new LTextMeshProUGUIBinderWrap<string>("txt_down", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listSkill1.Dispose();
		m_listSkill2.Dispose();
		m_listPageIndex.Dispose();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		Option = ClassManager.Get<PageSkillEntryTipsOptions>();
		if (options is PageSkillEntryTipsOptions option)
		{
			Option = option;
		}
		else if (options is LuaUIOptions { table: var table })
		{
			Option.id = table.SafeGet<int>("id");
			Option.skillEntryId = table.SafeGet<int>("skillEntryId");
			Option.Lv = table.SafeGet<int>("Lv");
			Option.needCompare = table.SafeGet<bool>("needCompare");
			Option.previewSkillLv = table.SafeGet<int>("previewSkillLv");
			Option.locked = table.SafeGet<bool>("locked");
		}
	}

	public override void Created()
	{
		m_moduleCommonTipBase = AddModule<ModuleCommonTipBase, GameObject>(this, m_moduleCommonTipLarge.gameObject);
		m_listSkill1.SetOnAddAction(OnAddSkillCell1);
		m_listSkill2.SetOnAddAction(OnAddSkillCell2);
		m_listPageIndex.SetOnAddAction(OnAddPageIndex);
		m_clickLeft.Add = OnClickLeft;
		m_clickRight.Add = OnClickRight;
		PageSkillEntryTipsOptions option = Option;
		if (option != null)
		{
			m_Id = option.id;
			m_skillEntryId = option.skillEntryId;
			m_curLv = (option.needCompare ? option.previewSkillLv : option.Lv);
			m_curLvLocked = option.locked;
		}
		m_allEntries = TDSkillEntryTable.GetTplBySkillEntryId(m_skillEntryId);
		m_curIndex = 1;
		if (m_curLv != 0)
		{
			m_curIndex = ((m_curLv % 10 == 0) ? (m_curLv / 10) : (m_curLv / 10 + 1));
		}
		m_maxIndex = ((m_allEntries.Count % 10 == 0) ? (m_allEntries.Count / 10) : (m_allEntries.Count / 10 + 1));
		InitCommonTipModule();
		RefreshView();
	}

	public override void OnClose()
	{
		m_listSkill1.SetOnAddAction(null);
		m_listSkill2.SetOnAddAction(null);
		m_listPageIndex.SetOnAddAction(null);
		m_listData1.Clear();
		m_listData2.Clear();
	}

	private void OnClosePage()
	{
		UIManager.Close(name);
	}

	public void InitCommonTipModule()
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = new ModuleCommonTipBase.ModuleCommonTipBaseParams();
		moduleCommonTipBaseParams.txtTitle = TDWordsTable.GetData("menu_skill_desc").words.value;
		moduleCommonTipBaseParams.hideConfirm = true;
		moduleCommonTipBaseParams.hideCancel = true;
		m_moduleCommonTipBase.SetInitModule(moduleCommonTipBaseParams);
		m_moduleCommonTipBase.SetGeneralCallBack(OnClosePage, OnClosePage, OnClosePage);
	}

	private void RefreshView()
	{
		m_txtName.Value = TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetData(m_Id).skillName.ToString();
		m_txtCurLv.Value = $"lv.{m_curLv}";
		m_imgSkillIcon.Value = TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetData(m_Id).icon[0];
		m_txtDesc.Value = TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetData(m_Id).skillCommonDesc.ToString();
		m_listData1.Clear();
		for (int i = 1; i <= 5; i++)
		{
			int num = i + (m_curIndex - 1) * 10;
			if (num <= m_allEntries.Count)
			{
				TDSkillEntry tplBySkillEntryIdAndLv = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(m_skillEntryId, num);
				m_listData1.Add(new cellSkillEntryItemParams
				{
					skillLv = num,
					originSkillDesc = TDSkillEntryTable.GetSkillDescribe(tplBySkillEntryIdAndLv, null),
					skillDesc = TDSkillEntryTable.GetSkillDescribe(tplBySkillEntryIdAndLv, new Color32(162, 126, 81, byte.MaxValue)),
					bLock = (m_curLvLocked || num > m_curLv),
					bSel = (num == m_curLv),
					bNeedCompare = Option.needCompare,
					isLower = (Option.needCompare && Option.previewSkillLv < num && num <= Option.Lv),
					isUpper = (Option.needCompare && Option.previewSkillLv >= num && num > Option.Lv)
				});
			}
		}
		m_listSkill1.Count = m_listData1.Count;
		m_listData2.Clear();
		for (int j = 6; j <= 10; j++)
		{
			int num2 = j + (m_curIndex - 1) * 10;
			TDSkillEntry tplBySkillEntryIdAndLv2 = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(m_skillEntryId, num2);
			if (num2 <= m_allEntries.Count)
			{
				m_listData2.Add(new cellSkillEntryItemParams
				{
					skillLv = num2,
					originSkillDesc = TDSkillEntryTable.GetSkillDescribe(tplBySkillEntryIdAndLv2, null),
					skillDesc = TDSkillEntryTable.GetSkillDescribe(tplBySkillEntryIdAndLv2, new Color32(162, 126, 81, byte.MaxValue)),
					bLock = (m_curLvLocked || num2 > m_curLv),
					bSel = (num2 == m_curLv),
					bNeedCompare = Option.needCompare,
					isLower = (Option.needCompare && Option.previewSkillLv < num2 && num2 <= Option.Lv),
					isUpper = (Option.needCompare && Option.previewSkillLv >= num2 && num2 > Option.Lv)
				});
			}
		}
		m_listSkill2.Count = m_listData2.Count;
		if (Option.needCompare)
		{
			m_activeImgDown.Value = Option.previewSkillLv < Option.Lv;
			m_activeImgUp.Value = Option.previewSkillLv > Option.Lv;
			m_txtBaseUp.Value = $"lv.{Option.previewSkillLv}";
			m_txtBaseDown.Value = $"lv.{Option.previewSkillLv}";
			if (m_activeImgDown.Value)
			{
				m_txtDown.Value = (Option.Lv - Option.previewSkillLv).ToString();
			}
			else if (m_activeImgUp.Value)
			{
				m_txtUp.Value = (Option.previewSkillLv - Option.Lv).ToString();
			}
		}
		else
		{
			m_activeImgDown.Value = false;
			m_activeImgUp.Value = false;
		}
		RefreshPageIndex();
	}

	private void RefreshPageIndex()
	{
		m_listPageIndex.Count = m_maxIndex;
	}

	private void OnClickLeft()
	{
		if (m_maxIndex > 0)
		{
			m_curIndex = ((m_curIndex <= 1) ? m_maxIndex : (m_curIndex - 1));
			RefreshView();
		}
	}

	private void OnClickRight()
	{
		if (m_maxIndex > 0)
		{
			m_curIndex = ((m_curIndex >= m_maxIndex) ? 1 : (m_curIndex + 1));
			RefreshView();
		}
	}

	private void OnAddSkillCell1(GameObject go, int index, bool isAnim, cellSkillEntryItem cell)
	{
		cell.Refresh(m_listData1.get_Item(index));
	}

	private void OnAddSkillCell2(GameObject go, int index, bool isAnim, cellSkillEntryItem cell)
	{
		m_listData2.get_Item(index);
		cell.Refresh(m_listData2.get_Item(index));
	}

	private void OnAddPageIndex(GameObject go, int index, bool isAnim, cellPageIndex cell)
	{
		cell.Refresh(index == m_curIndex - 1);
	}
}
