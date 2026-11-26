using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageSoulEssenceTip")]
public class pageSoulEssenceTip : Page
{
	protected const string TXT_TIPS = "txt_tips";

	protected const string LIST_SOUL_ESSENCE = "list_soulEssence";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected LListBinderModuleWrap<CellBasicItem> m_listSoulEssence;

	protected const string MODULE_COMMON_TIP_MEDIUM = "moduleCommonTipMedium";

	protected RectTransform m_moduleCommonTipMedium;

	private ModuleCommonTipBase m_moduleCommonTipBase;

	private List<CellBasicItemParams> m_itemData = new List<CellBasicItemParams>();

	private Action m_confirmCallback;

	private Action m_cancelCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipMedium = bind.GetComponent<RectTransform>("moduleCommonTipMedium");
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_tips", bind);
		m_listSoulEssence = new LListBinderModuleWrap<CellBasicItem>("list_soulEssence", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listSoulEssence.Dispose();
	}

	public override void Created()
	{
		m_moduleCommonTipBase = AddModule<ModuleCommonTipBase, GameObject>(this, m_moduleCommonTipMedium.gameObject);
		m_listSoulEssence.SetOnAddAction(OnSoulEssenceItemAdd);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_confirmCallback = null;
		m_cancelCallback = null;
		m_itemData.Clear();
		string txtTitle = TDWordsTable.GetValue("notice_title_hint");
		string value = string.Empty;
		string txtConfirm = null;
		string txtCancel = null;
		bool hideCancel = false;
		if (options is pageSoulEssenceTipUIOptions pageSoulEssenceTipUIOptions2)
		{
			if (!string.IsNullOrEmpty(pageSoulEssenceTipUIOptions2.txtTitle))
			{
				txtTitle = pageSoulEssenceTipUIOptions2.txtTitle;
			}
			value = pageSoulEssenceTipUIOptions2.txtContent ?? string.Empty;
			txtConfirm = pageSoulEssenceTipUIOptions2.txtConfirm;
			txtCancel = pageSoulEssenceTipUIOptions2.txtCancel;
			hideCancel = pageSoulEssenceTipUIOptions2.hideCancel;
			m_confirmCallback = pageSoulEssenceTipUIOptions2.confirmCallback;
			m_cancelCallback = pageSoulEssenceTipUIOptions2.cancelCallback;
			if (pageSoulEssenceTipUIOptions2.itemList != null && pageSoulEssenceTipUIOptions2.itemList.Count > 0)
			{
				m_itemData.AddRange(pageSoulEssenceTipUIOptions2.itemList);
			}
		}
		m_txtTips.Value = value;
		InitCommonTipModule(txtTitle, txtConfirm, txtCancel, hideCancel);
		m_listSoulEssence.Count = m_itemData.Count;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_listSoulEssence.SetOnAddAction(null);
	}

	private void InitCommonTipModule(string txtTitle, string txtConfirm, string txtCancel, bool hideCancel)
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = ClassManager.Get<ModuleCommonTipBase.ModuleCommonTipBaseParams>();
		moduleCommonTipBaseParams.txtTitle = txtTitle;
		moduleCommonTipBaseParams.txtConfirm = txtConfirm;
		moduleCommonTipBaseParams.txtCancel = txtCancel;
		moduleCommonTipBaseParams.hideConfirm = false;
		moduleCommonTipBaseParams.hideCancel = hideCancel;
		m_moduleCommonTipBase.SetInitModule(moduleCommonTipBaseParams);
		ClassManager.Free(moduleCommonTipBaseParams);
		m_moduleCommonTipBase.SetGeneralCallBack(OnClickCancel, OnClickConfirm, OnClickCancel, OnClickCancel);
	}

	private void OnSoulEssenceItemAdd(GameObject go, int index, bool isAnim, CellBasicItem cell)
	{
		if (cell != null && index >= 0 && index < m_itemData.Count)
		{
			cell.SetDataContent(m_itemData.get_Item(index), index);
		}
	}

	private void OnClickConfirm()
	{
		Action confirmCallback = m_confirmCallback;
		UIManager.Close(name);
		confirmCallback?.Invoke();
	}

	private void OnClickCancel()
	{
		Action cancelCallback = m_cancelCallback;
		UIManager.Close(name);
		cancelCallback?.Invoke();
	}
}
