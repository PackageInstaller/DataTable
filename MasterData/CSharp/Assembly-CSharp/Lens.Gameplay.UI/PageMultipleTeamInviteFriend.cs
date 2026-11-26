using System;
using System.Collections.Generic;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate.FriendManager;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageMultipleTeamInviteFriend")]
public class PageMultipleTeamInviteFriend : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	protected const string ACTIVE_EMPTY = "active_empty";

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected const string TRAN_COMMON_TIP = "tran_commonTip";

	protected const string FRIENDS_LIST = "friendsList";

	protected RectTransform m_tranCommonTip;

	protected LGridView m_friendsList;

	private PageMultipleTeamInviteFriendParams m_param;

	private TeamMatchDataBeh m_dataBeh;

	private ModuleCommonTip m_moduleCommonTip;

	private TableComponent<CellMultipleTeamInviteFriendInfo> m_friendTableCom;

	private List<PlayerInfoData> m_friendInfoList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranCommonTip = bind.GetComponent<RectTransform>("tran_commonTip");
		m_friendsList = bind.GetComponent<LGridView>("friendsList");
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
	}

	public override void Created()
	{
		m_friendTableCom = AddComponent<TableComponent<CellMultipleTeamInviteFriendInfo>>();
		m_moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_tranCommonTip.gameObject);
		m_friendInfoList = new List<PlayerInfoData>();
		LGridView friendsList = m_friendsList;
		friendsList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(friendsList.cellOnUseDelegate, new CellOnUseDelegate(_OnFriendGridAddCell));
		m_param = options as PageMultipleTeamInviteFriendParams;
		EventAdapter<EFriendStoreEvent>.instance.RegisterEvent(EFriendStoreEvent.RefreshFriendIDList, _OnFriendIdRefresh);
		EventAdapter<EFriendStoreEvent>.instance.RegisterEvent(EFriendStoreEvent.SyncReqPlayerBaseInfos, _OnReqPlayerBaseInfos);
	}

	public override void OnClose()
	{
		LGridView friendsList = m_friendsList;
		friendsList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(friendsList.cellOnUseDelegate, new CellOnUseDelegate(_OnFriendGridAddCell));
		EventAdapter<EFriendStoreEvent>.instance.UnregisterEvent(EFriendStoreEvent.RefreshFriendIDList, _OnFriendIdRefresh);
		EventAdapter<EFriendStoreEvent>.instance.UnregisterEvent(EFriendStoreEvent.SyncReqPlayerBaseInfos, _OnReqPlayerBaseInfos);
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		_InitCommonTip();
		_InitFriendList();
	}

	private void _InitCommonTip()
	{
		CommonTipParams commonTipParams = ClassManager.Get<CommonTipParams>();
		commonTipParams.OnReset();
		commonTipParams.hideCancel = true;
		commonTipParams.hideConfirm = true;
		commonTipParams.txtTitle = TDWordsTable.GetValue("residual_code_pagemulticoopinvitetip_01");
		m_moduleCommonTip.InitModule(commonTipParams);
		ClassManager.Free(commonTipParams);
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		if ((uint)(eventId - 1) <= 2u)
		{
			_OnClickClose();
		}
	}

	private void _InitFriendList()
	{
		FriendStore store = StoreManager.GetStore<FriendStore>();
		if (store == null)
		{
			return;
		}
		Dictionary<uint, FriendId> friendInfoDict = store.GetFriendInfoDict();
		List<uint> list = new List<uint>(friendInfoDict.Count);
		foreach (FriendId value in friendInfoDict.Values)
		{
			list.Add(value.id);
		}
		if (list.Count <= 0)
		{
			m_activeEmpty.Value = true;
		}
		else
		{
			AzurWorld.IntegrateMgr.FriendModule.ReqDungeonInvitePlayerInfo(list, EReqPlayerBaseInfoSource.MultipleTeamInvitePlayerInfo, m_param.campType, m_param.systemId);
		}
	}

	private void _RefreshFriendList()
	{
		FriendStore store = StoreManager.GetStore<FriendStore>();
		if (store == null)
		{
			return;
		}
		Dictionary<uint, FriendId> friendInfoDict = store.GetFriendInfoDict();
		m_friendInfoList.Clear();
		foreach (FriendId value in friendInfoDict.Values)
		{
			PlayerInfoData playerBaseInfo = StoreManager.GetStore<FriendStore>().GetPlayerBaseInfo((int)value.id);
			if (playerBaseInfo != null && playerBaseInfo.dungeonUnlocks != null && playerBaseInfo.dungeonUnlocks.get_Item(0).unlock)
			{
				m_friendInfoList.Add(playerBaseInfo);
			}
		}
		m_activeEmpty.Value = m_friendInfoList.Count == 0;
		m_friendsList.totalCount = m_friendInfoList.Count;
		m_friendsList.ReloadData();
	}

	private void _OnFriendGridAddCell(LTableViewCell cell, bool isReload, bool isAnim)
	{
		int id = cell.id;
		if (id >= 0)
		{
			m_friendTableCom.Spawn(cell.gameObject, id).SetData(m_friendInfoList.get_Item(id), m_param.campType, m_param.systemId);
			navigationBinding.ResetCurrentArea();
		}
	}

	private void _OnFriendIdRefresh(EFriendStoreEvent id, VarList var)
	{
		_InitFriendList();
	}

	private void _OnClickClose()
	{
		UIManager.Close(name);
	}

	private void _OnReqPlayerBaseInfos(EFriendStoreEvent id, VarList var)
	{
		_RefreshFriendList();
	}
}
