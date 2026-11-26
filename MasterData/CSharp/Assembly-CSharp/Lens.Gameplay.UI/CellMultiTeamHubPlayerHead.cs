using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate.FriendManager;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMultiTeamHubPlayerHead : UIModule
{
	private const string ACTIVE_IS_FRIEND = "ACTIVE_IS_FRIEND";

	private const string ACTIVE_IS_LEADER = "ACTIVE_IS_LEADER";

	private const string TXT_LV = "TXT_LV";

	private const string IMG_HEAD_ICON = "IMG_HEAD_ICON";

	private const string ON_CLICK_ITEM = "ON_CLICK_ITEM";

	private const string ACTIVE_INFO = "ACTIVE_INFO";

	private const string ACTIVE_EMPTY = "ACTIVE_EMPTY";

	private GameObjectBinderWrapBool m_activeIsFriend;

	private GameObjectBinderWrapBool m_activeIsLeader;

	private LTextMeshProUGUIBinderWrap<string> m_txtLv;

	private LImageBinderWrap<string> m_imgHeadIcon;

	private LButtonBinderWrap<UnityAction> m_onClickItem;

	private GameObjectBinderWrapBool m_activeInfo;

	private GameObjectBinderWrapBool m_activeEmpty;

	private const string IMG_HEAD_TEX = "img_headTex";

	private LImage m_imgHeadTex;

	private int m_playerId;

	private bool m_bHasSetInfo;

	private Texture2D headTex;

	private Action<int> clickHandler;

	private string reqKey => AzurWorld.IntegrateMgr.FriendModule.GetReqKeyByEType(EReqPlayerBaseInfoSource.MultiTeamHubPlayerHead);

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgHeadTex = bind.GetComponent<LImage>("img_headTex");
		m_activeIsFriend = new GameObjectBinderWrapBool("ACTIVE_IS_FRIEND", bind);
		m_activeIsLeader = new GameObjectBinderWrapBool("ACTIVE_IS_LEADER", bind);
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("TXT_LV", bind);
		m_imgHeadIcon = new LImageBinderWrap<string>("IMG_HEAD_ICON", bind);
		m_onClickItem = new LButtonBinderWrap<UnityAction>("ON_CLICK_ITEM", bind);
		m_activeInfo = new GameObjectBinderWrapBool("ACTIVE_INFO", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("ACTIVE_EMPTY", bind);
	}

	public override void Created()
	{
		m_onClickItem.Add = OnClickItem;
		RegisterEvents();
	}

	public void RegisterEvents()
	{
		EventAdapter<EFriendStoreEvent>.instance.Listen(EFriendStoreEvent.RefreshFriendIDList, OnRefreshFriendIDList);
		EventAdapter<EFriendStoreEvent>.instance.Listen(EFriendStoreEvent.SyncReqPlayerBaseInfos, OnReqPlayerBaseInfos);
	}

	public void UnRegisterEvents()
	{
		EventAdapter<EFriendStoreEvent>.instance.Cancel(EFriendStoreEvent.RefreshFriendIDList, OnRefreshFriendIDList);
		EventAdapter<EFriendStoreEvent>.instance.Cancel(EFriendStoreEvent.SyncReqPlayerBaseInfos, OnReqPlayerBaseInfos);
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		if (headTex != null)
		{
			PhotoManager.ReleaseTexture(headTex);
			headTex = null;
		}
	}

	public void SetPlayerInfo(int playerId, bool isLeader)
	{
		if (m_playerId != playerId)
		{
			if (headTex != null)
			{
				PhotoManager.ReleaseTexture(headTex);
				headTex = null;
			}
			m_playerId = playerId;
		}
		m_activeIsLeader.Value = isLeader;
		m_bHasSetInfo = false;
		RefreshInfo();
	}

	public void RefreshInfo()
	{
		bool flag = m_playerId > 0;
		UpdateFriendState();
		m_activeInfo.Value = flag;
		m_activeEmpty.Value = !flag;
		if (m_playerId > 0)
		{
			TrySetPlayerInfo();
		}
	}

	private bool TrySetPlayerInfo(bool updateFlag = false)
	{
		if (m_bHasSetInfo)
		{
			return true;
		}
		PlayerInfoData playerBaseInfo = StoreManager.GetStore<FriendStore>().GetPlayerBaseInfo(m_playerId);
		if (playerBaseInfo != null && playerBaseInfo.level != 0)
		{
			m_txtLv.Value = TDWordsTable.Get("multiteamhub_nestcoop_ui_9", playerBaseInfo.level);
			if (!LuaShitManager.L_PlayerDisplayStore.DoFunc<int, Action<string, Texture2D>, bool>("loadHeadPicByPlayerId", m_playerId, OnTextureLoadFinished))
			{
				return false;
			}
			if (updateFlag)
			{
				m_bHasSetInfo = true;
			}
			return true;
		}
		return false;
	}

	private void OnTextureLoadFinished(string iconStr, Texture2D texture)
	{
		if (iconStr != null)
		{
			if (headTex != null)
			{
				PhotoManager.ReleaseTexture(headTex);
				headTex = null;
			}
			m_imgHeadIcon.Value = iconStr;
		}
		else if (texture != null)
		{
			if (headTex != null)
			{
				PhotoManager.ReleaseTexture(headTex);
				headTex = null;
			}
			if (SetHeadSprite(texture))
			{
				headTex = texture;
			}
			else
			{
				PhotoManager.ReleaseTexture(texture);
			}
		}
	}

	private bool SetHeadSprite(Texture2D tex)
	{
		if (m_imgHeadTex != null)
		{
			m_imgHeadTex.ClearLoadSpriteData();
			Rect rect = new Rect(0f, 0f, tex.width, tex.height);
			Vector2 pivot = Vector2.one * 0.5f;
			m_imgHeadTex.sprite = Sprite.Create(tex, rect, pivot);
			return true;
		}
		return false;
	}

	private void UpdateFriendState()
	{
		if (m_playerId > 0)
		{
			FriendStore store = StoreManager.GetStore<FriendStore>();
			m_activeIsFriend.Value = store.GetIsFriend(m_playerId);
		}
		else
		{
			m_activeIsFriend.Value = false;
		}
	}

	private void OnRefreshFriendIDList(EFriendStoreEvent id, VarList var)
	{
		UpdateFriendState();
	}

	private void OnReqPlayerBaseInfos(EFriendStoreEvent id, VarList var)
	{
		if (m_bHasSetInfo)
		{
			return;
		}
		for (int i = 0; i < var.count; i++)
		{
			if (var.GetString(i) == reqKey)
			{
				TrySetPlayerInfo(updateFlag: true);
				break;
			}
		}
	}

	public void SetClickHandler(Action<int> handler)
	{
		clickHandler = handler;
	}

	public void OnClickItem()
	{
		clickHandler?.Invoke(m_playerId);
	}
}
