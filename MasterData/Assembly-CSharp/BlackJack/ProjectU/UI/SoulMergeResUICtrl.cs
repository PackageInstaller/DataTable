using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulMergeResUICtrl : UIControllerBase
{
	private UIItemList<SoulMergeResItem> m_resItems = new UIItemList<SoulMergeResItem>();

	public long m_SoulInstanceID;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/ItemGroup/", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemRoot;

	[AutoBind("./Detail/ItemGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItem;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btnConfirm;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnState;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		m_resItems.Create(m_goItemRoot, m_goItemRoot.transform, m_goItem, 3);
		base.OnBindFiledsCompleted();
	}

	public void ShowResult(List<SoulItemInfo> _1, SoulItemInfo _1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		m_btnClose.SetActiveSafely(_1: false);
		m_resItems.ClearItem();
		if (_1 != null)
		{
			SoulMergeResItem soulMergeResItem = m_resItems.CreateItem();
			soulMergeResItem.ShowSoul(_1, _1);
			soulMergeResItem.OnSel = OnSelect;
		}
		foreach (SoulItemInfo item in _1)
		{
			SoulMergeResItem soulMergeResItem2 = m_resItems.CreateItem();
			soulMergeResItem2.ShowSoul(item, _1);
			soulMergeResItem2.OnSel = OnSelect;
		}
		OnSelect(m_resItems.m_ItemList.get_Item(0));
	}

	public void Close()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
	}

	public void OnSelect(SoulMergeResItem _1)
	{
		for (int i = 0; i < m_resItems.m_ItemList.Count; i++)
		{
			m_resItems.m_ItemList.get_Item(i).SetSelect(_1 == m_resItems.m_ItemList.get_Item(i));
		}
		m_SoulInstanceID = _1.soulInstanceID;
		m_btnState.SetToUIStateExtra("Normal");
	}
}
