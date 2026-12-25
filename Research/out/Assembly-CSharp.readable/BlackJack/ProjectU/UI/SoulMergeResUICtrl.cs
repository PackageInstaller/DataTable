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

	public void ShowResult(List<SoulItemInfo> p1, SoulItemInfo p2)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		m_btnClose.SetActiveSafely(p2: false);
		m_resItems.ClearItem();
		if (p2 != null)
		{
			SoulMergeResItem soulMergeResItem = m_resItems.CreateItem();
			soulMergeResItem.ShowSoul(p2, p2);
			soulMergeResItem.OnSel = OnSelect;
		}
		foreach (SoulItemInfo item in p1)
		{
			SoulMergeResItem soulMergeResItem2 = m_resItems.CreateItem();
			soulMergeResItem2.ShowSoul(item, p2);
			soulMergeResItem2.OnSel = OnSelect;
		}
		OnSelect(m_resItems.m_ItemList.get_Item(0));
	}

	public void Close()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
	}

	public void OnSelect(SoulMergeResItem p1)
	{
		for (int i = 0; i < m_resItems.m_ItemList.Count; i++)
		{
			m_resItems.m_ItemList.get_Item(i).SetSelect(p1 == m_resItems.m_ItemList.get_Item(i));
		}
		m_SoulInstanceID = p1.soulInstanceID;
		m_btnState.SetToUIStateExtra("Normal");
	}
}
