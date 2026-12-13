using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulPackSetConfirmPanel : UIControllerBase
{
	public Action onConfirm;

	public UIItemList<SoulPackSetConfirmItem> m_itemList = new UIItemList<SoulPackSetConfirmItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./QuitBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnQuit;

	[AutoBind("./Detail/MainRoot/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./Detail/MainRoot/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemRoot;

	[AutoBind("./Detail/MainRoot/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemProtype;

	[AutoBind("./Detail/ButtonGroup/CoveredButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCancel;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnOK;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/PromptToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonStateToggleUIController m_toggle;

	public void Close()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
	}

	public void Show(List<KeyValuePair<long, int>> _1, Action _1, CharacterDetailDataType _1)
	{
		m_txtTitle.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulSetTip2), _1.Count);
		m_stateCtrl.SetToUIStateExtra("Open");
		onConfirm = _1;
		m_itemList.ClearItem();
		for (int i = 0; i < _1.Count; i++)
		{
			m_itemList.CreateItem().Show(_1.get_Item(i).Key, _1.get_Item(i).Value, _1);
		}
		m_toggle.SetToggle(false, true);
	}

	public void Show(int _1, SoulStonePackViewInfo _1, Action _1, CharacterDetailDataType _1 = CharacterDetailDataType.Normal)
	{
		int num = Array.FindAll(_1.m_hostCharIds, (int num3) => num3 != 0 && num3 != _1).Length;
		m_txtTitle.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulSetTip2), num);
		m_stateCtrl.SetToUIStateExtra("Open");
		onConfirm = _1;
		m_itemList.ClearItem();
		SoulItemInfo[] soulStones = _1.m_soulStones;
		int[] hostCharIds = _1.m_hostCharIds;
		for (int num2 = 0; num2 < hostCharIds.Length; num2++)
		{
			if (soulStones[num2] != null && hostCharIds[num2] != 0 && hostCharIds[num2] != _1)
			{
				m_itemList.CreateItem().Show(soulStones[num2].InstanceId, hostCharIds[num2], _1);
			}
		}
		m_toggle.SetToggle(false, true);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnQuit.OnClick.AddListener(Close);
		m_btnClose.OnClick.AddListener(Close);
		m_btnCancel.OnClick.AddListener(Close);
		m_btnOK.OnClick.AddListener(OnConfirm);
		m_itemList.Create(m_ItemRoot.gameObject, m_ItemRoot.transform, m_ItemProtype, 3);
		m_toggle.Initlize();
		m_toggle.actionOnToggleChanged = OnToggleChanged;
	}

	public void OnConfirm()
	{
		Close();
		if (onConfirm != null)
		{
			onConfirm();
		}
	}

	public void OnToggleChanged(bool _1)
	{
		MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.SoulInLayWarning, !_1);
	}
}
