using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FormationConfirmTipUIController : UIControllerBase
{
	private Action EventOnConfirmButtonClick;

	private List<ConfirmTipUIController> m_tipItems = new List<ConfirmTipUIController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainUIState;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_parent;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ListItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_listItem;

	[AutoBind("./Detail/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_toggle;

	[AutoBind("./Detail/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_toggleUIState;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_confirmButton;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_cancelButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_toggle", OnFormationToggleButtonClick);
		SetButtonClickListener("m_confirmButton", OnFormationConfirmButtonClick);
		SetButtonClickListener("m_cancelButton", OnFormationCancelButtonClick);
		m_listItem.SetActiveSafely(p2: false);
		m_mainUIState.SetActiveSafely(p2: false);
	}

	public void UpdateInfo(List<string> p1, Action p2)
	{
		EventOnConfirmButtonClick = p2;
		m_tipItems.ForEach((ConfirmTipUIController confirmTipUIController) =>
		{
			confirmTipUIController.Hide();
		});
		for (int num = 0; num < p1.Count; num++)
		{
			if (num >= m_tipItems.Count)
			{
				ConfirmTipUIController item = GameObjectUtility.AddControllerToGameObject<ConfirmTipUIController>(GameObjectInstanteUtil.Instantiate(m_listItem, m_parent));
				m_tipItems.Add(item);
			}
			m_tipItems.get_Item(num).UpdateInfo(p1.get_Item(num));
		}
		m_toggleUIState.SetToUIStateExtra("Unselect");
		m_mainUIState.SetToUIStateExtra("Show");
	}

	private void OnFormationToggleButtonClick(UIControllerBase p1)
	{
		bool flag = MessageBox.NeedConfirm(ENMessageBoxConfirmMask.BattleAssistNotActive);
		m_toggleUIState.SetToUIStateExtra(flag ? "Select" : "Unselect");
		MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.BattleAssistNotActive, !flag);
	}

	private void OnFormationConfirmButtonClick(UIControllerBase p1)
	{
		if (EventOnConfirmButtonClick != null)
		{
			EventOnConfirmButtonClick();
			EventOnConfirmButtonClick = null;
		}
		m_mainUIState.SetToUIStateExtra("Close");
	}

	private void OnFormationCancelButtonClick(UIControllerBase p1)
	{
		m_mainUIState.SetToUIStateExtra("Close");
	}
}
