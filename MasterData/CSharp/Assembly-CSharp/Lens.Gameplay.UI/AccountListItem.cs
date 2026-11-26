using System;
using System.Collections.Generic;
using Assets.Scripts.Gameplay.UI;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class AccountListItem : UIModule
{
	private const string GB_STATE_RUNING = "gb_stateRuning";

	private const string GB_STATE_EXIT = "gb_stateExit";

	private const string GB_STATE_DES = "gb_stateDes";

	private const string TXT_STATE_DES = "txt_stateDes";

	private const string IMG_RANKE1BG = "img_Ranke1bg";

	private const string IMG_HEAD = "img_head";

	private const string TXT_NAME = "txt_name";

	private const string M_TXT_NAME_SELF = "m_txtName_self";

	private const string BTN_HEAD = "btn_head";

	private const string IMG_WIN = "img_win";

	private GameObjectBinderWrapBool m_gbStateRuning;

	private GameObjectBinderWrapBool m_gbStateExit;

	private GameObjectBinderWrapBool m_gbStateDes;

	private LTextMeshProUGUIBinderWrap<string> m_txtStateDes;

	private GameObjectBinderWrapBool m_imgRanke1bg;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_mTxtNameSelf;

	private GameObjectBinderWrapBool m_imgWin;

	private LPhotoImage m_img_head;

	private LuaTable m_photoEntity;

	private PopperPartyPlayerPlayStateInfo m_info;

	private LButton btn_head;

	private Transform m_rankNode;

	private Transform m_rankNode1;

	private List<Transform> nodeList = new List<Transform>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_gbStateRuning = new GameObjectBinderWrapBool("gb_stateRuning", bind);
		m_gbStateExit = new GameObjectBinderWrapBool("gb_stateExit", bind);
		m_gbStateDes = new GameObjectBinderWrapBool("gb_stateDes", bind);
		m_txtStateDes = new LTextMeshProUGUIBinderWrap<string>("txt_stateDes", bind);
		m_imgRanke1bg = new GameObjectBinderWrapBool("img_Ranke1bg", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_mTxtNameSelf = new LTextMeshProUGUIBinderWrap<string>("m_txtName_self", bind);
		m_imgWin = new GameObjectBinderWrapBool("img_win", bind);
	}

	public override void Created()
	{
		m_img_head = bind.Get<RectTransform>("img_head").GetComponent<LPhotoImage>();
		btn_head = bind.Get<RectTransform>("btn_head").GetComponent<LButton>();
	}

	public void SetData(PopperPartyStore.AccountRank info)
	{
		m_info = info.Info;
		PopperPartyStore store = StoreManager.GetStore<PopperPartyStore>();
		PopperPartyPlayerInfo roleInfo = store.GetRoleInfo(m_info.playerId);
		SetRank(info.Rank, m_info);
		m_txtName.Value = "";
		m_mTxtNameSelf.Value = "";
		if (store.IsSelf(m_info.playerId))
		{
			m_mTxtNameSelf.Value = roleInfo.playerName;
		}
		else
		{
			m_txtName.Value = roleInfo.playerName;
		}
		string arg = new DateTime(1, 1, 1).AddSeconds(m_info.playTime).ToString("mm:ss");
		m_txtStateDes.Value = "";
		m_gbStateExit.Value = false;
		m_gbStateRuning.Value = false;
		m_gbStateDes.Value = false;
		if (m_info.state == PopperPartyPlayerPlayState.PpppsQuit)
		{
			if (AzurWorld.popperPartyMgr.IsDead(m_info.playerId))
			{
				m_txtStateDes.Value = string.Format(TDWordsTable.Get("ui_partygame_result_time"), arg);
				m_gbStateDes.Value = true;
			}
			else
			{
				m_gbStateExit.Value = true;
			}
		}
		else if (m_info.state == PopperPartyPlayerPlayState.PpppsPlay)
		{
			m_gbStateRuning.Value = true;
		}
		else
		{
			m_txtStateDes.Value = string.Format(TDWordsTable.Get("ui_partygame_result_time"), arg);
			m_gbStateDes.Value = true;
		}
		UIUtils.SetRoleHead(m_img_head, roleInfo.controlHero, roleInfo.wardrobe);
		btn_head.GetComponent<LButton>().onClick.RemoveAllListeners();
		btn_head.GetComponent<LButton>().onClick.AddListener(OnHeadClick);
	}

	private void SetRank(int rank, PopperPartyPlayerPlayStateInfo info)
	{
		m_imgRanke1bg.Value = rank == 1;
		m_imgWin.Value = info.state == PopperPartyPlayerPlayState.PpppsWin;
		if (m_rankNode1 != null)
		{
			m_rankNode1.SetActive(_active: false);
		}
		if (nodeList.Count == 0)
		{
			for (int i = 1; i < 4; i++)
			{
				Transform item = gameObject.transform.Find("rank" + i);
				nodeList.Add(item);
			}
			nodeList.Add(gameObject.transform.Find("rankother"));
		}
		foreach (Transform node in nodeList)
		{
			node.SetActive(_active: false);
		}
		if (rank >= 1 && rank <= 3)
		{
			m_rankNode = nodeList.get_Item(rank - 1);
		}
		else
		{
			m_rankNode = nodeList.get_Item(3);
			m_rankNode1 = m_rankNode.Find("img_cellRank" + rank);
		}
		if (m_rankNode != null)
		{
			m_rankNode.SetActive(_active: true);
		}
		if (m_rankNode1 != null)
		{
			m_rankNode1.SetActive(_active: true);
		}
	}

	private void OnHeadClick()
	{
		ShowPlayerInfo(m_img_head.transform, 0, (int)m_info.playerId);
	}

	private void ShowPlayerInfo(Transform trans, int teamId, int playerId)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		if (playerId != (int)myPlayerId)
		{
			Vector2 zero = Vector2.zero;
			Vector3 vector = UIManager.root.InverseTransformPoint(trans.position);
			_ = AppConfigManager.IsPcPlatformForUI;
			int num = 500;
			zero.x = vector.x + (float)num;
			zero.y = -143f;
			AzurWorld.FriendManager.ViewPlayerInfoWithBgCloseNoConsume((uint)playerId, null, EFriendTeamType.Normal, zero, null);
		}
	}
}
