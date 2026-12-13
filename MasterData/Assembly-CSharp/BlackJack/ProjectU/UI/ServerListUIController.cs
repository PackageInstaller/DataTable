using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ServerListUIController : UIControllerBase
{
	public Action<int, int> EventOnConfirmButtonClick;

	private int m_currentSelectedServerId = 1;

	private int m_currentSelectedAreaId = -1;

	private LoginUIServerInfo mServerInfos;

	[AutoBind("", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_serverStateUICtrl;

	[AutoBind("./Detail/Margin/ServerListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_serverContent;

	[AutoBind("./Detail/Margin/ServerListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_serverPool;

	[AutoBind("./Detail/Margin/ServerListScrollView/Viewport/Content/ServerListItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_serverItemPrefab;

	[AutoBind("./Detail/Margin/AreaListGroup/AreaListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_areaContent;

	[AutoBind("./Detail/Margin/AreaListGroup/AreaListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_areaPool;

	[AutoBind("./Detail/Margin/AreaListGroup/AreaListScrollView/Viewport/Content/AreaListItem", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_areaItemPrefab;

	[AutoBind("./Detail/Margin/CharListGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_charListState;

	[AutoBind("./Detail/Margin/CharListGroup/DetailGroup/CharListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_charContent;

	[AutoBind("./Detail/Margin/CharListGroup/DetailGroup/CharListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_charPool;

	[AutoBind("./Detail/Margin/CharListGroup/DetailGroup/CharListScrollView/Viewport/Content/PlayerItem", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_charItemPrefab;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_blackBackButton;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_backButton", OnConfirmButtonClick);
		SetButtonClickListener("m_blackBackButton", OnConfirmButtonClick);
		m_serverPool.Init(OnServerItemInit);
		m_charPool.Init(OnCharaItemInit);
		m_areaPool.Init(OnAreaItemInit);
	}

	private void OnServerItemInit(GameObjectPool.PoolObjHolder _1)
	{
		_1.AddComponent(GameObjectUtility.AddControllerToGameObject<ServerListItemUIController>(_1.obj));
	}

	private void OnCharaItemInit(GameObjectPool.PoolObjHolder _1)
	{
		_1.AddComponent(GameObjectUtility.AddControllerToGameObject<ServerListCharaUIController>(_1.obj));
	}

	private void OnAreaItemInit(GameObjectPool.PoolObjHolder _1)
	{
		_1.AddComponent(GameObjectUtility.AddControllerToGameObject<ServerListAreaItemController>(_1.obj));
	}

	public void SetAreaServerId(int _1, int _1)
	{
		m_currentSelectedAreaId = _1;
		m_currentSelectedServerId = _1;
	}

	public void SetAreaId(int _1)
	{
		m_currentSelectedAreaId = _1;
	}

	public void UpdateAreaList(LoginUIServerInfo _1)
	{
		List<LoginUIServerInfo.AreaInfo> areaInfoList = _1.GetAreaInfoList();
		if (areaInfoList == null)
		{
			return;
		}
		mServerInfos = _1;
		m_areaPool.ReleaseAll();
		foreach (LoginUIServerInfo.AreaInfo item in areaInfoList)
		{
			ServerListAreaItemController serverListAreaItemController = m_areaPool.FetchComponent<ServerListAreaItemController>();
			serverListAreaItemController.UpdateInfo(item);
			serverListAreaItemController.Select(item.m_areaId == m_currentSelectedAreaId);
			serverListAreaItemController.EventOnAreaSelected = (int num) =>
			{
				if (num != m_currentSelectedAreaId)
				{
					SetAreaId(num);
					UpdateAndShowServerList(_1: false);
					m_areaPool.HandleFunc(OnAreaItemSelected, num);
				}
			};
		}
	}

	private void OnAreaItemSelected(GameObjectPool.PoolObjHolder _1, int _1)
	{
		_1.GetComponent<ServerListAreaItemController>().Select(_1);
	}

	public void UpdateAndShowServerList(bool _1)
	{
		if (mServerInfos.GetAreaInfo(m_currentSelectedAreaId) == null)
		{
			Debug.LogError("Can't Open ServerList UI: Area Id Error" + m_currentSelectedAreaId);
			return;
		}
		if (_1)
		{
			m_serverStateUICtrl.SetToUIStateExtra("Show");
		}
		m_serverPool.ReleaseAll();
		foreach (LoginUIServerInfo.ServerInfo serverInfo2 in mServerInfos.GetServerInfoList(m_currentSelectedAreaId))
		{
			ServerListItemUIController serverListItemUIController = m_serverPool.FetchComponent<ServerListItemUIController>();
			serverListItemUIController.BindFields();
			serverListItemUIController.EventOnToggleSelected = EventOnSelectServer;
			LoginUIServerInfo.ExistCharInfo existCharInfo = null;
			if (mServerInfos.mExistCharaMap.ContainsKey(m_currentSelectedAreaId))
			{
				foreach (LoginUIServerInfo.ExistCharInfo item in mServerInfos.mExistCharaMap.get_Item(m_currentSelectedAreaId))
				{
					if (item.ServerId == serverInfo2.m_bornChannelId)
					{
						existCharInfo = item;
						break;
					}
				}
			}
			serverListItemUIController.UpdateInfo(serverInfo2, existCharInfo, serverInfo2.m_serverId == GetCurSelectServerId().ToString());
		}
		m_charPool.ReleaseAll();
		if (mServerInfos.mExistCharaMap.ContainsKey(m_currentSelectedAreaId))
		{
			List<LoginUIServerInfo.ExistCharInfo> list = mServerInfos.mExistCharaMap.get_Item(m_currentSelectedAreaId);
			if (list.Count > 0)
			{
				list.Sort((LoginUIServerInfo.ExistCharInfo existCharInfo2, LoginUIServerInfo.ExistCharInfo existCharInfo3) =>
				{
					if (existCharInfo2.LastLoginHours != existCharInfo3.LastLoginHours)
					{
						return existCharInfo2.LastLoginHours - existCharInfo3.LastLoginHours;
					}
					return (existCharInfo3.PlayerLevel != existCharInfo2.PlayerLevel) ? (existCharInfo3.PlayerLevel - existCharInfo2.PlayerLevel) : existCharInfo2.Name.CompareTo(existCharInfo3.Name);
				});
				foreach (LoginUIServerInfo.ExistCharInfo item2 in list)
				{
					LoginUIServerInfo.ServerInfo serverInfo = null;
					foreach (LoginUIServerInfo.ServerInfo serverInfo3 in mServerInfos.GetServerInfoList(m_currentSelectedAreaId))
					{
						if (serverInfo3.m_bornChannelId == item2.ServerId)
						{
							serverInfo = serverInfo3;
							break;
						}
					}
					if (serverInfo != null)
					{
						ServerListCharaUIController serverListCharaUIController = m_charPool.FetchComponent<ServerListCharaUIController>();
						serverListCharaUIController.BindFields();
						serverListCharaUIController.EventOnCharaSelected = EventOnSelectChara;
						serverListCharaUIController.UpdateInfo(serverInfo, item2);
					}
				}
				m_charListState.SetToUIStateExtra("Have");
			}
			else
			{
				m_charListState.SetToUIStateExtra("None");
			}
		}
		gameObject.SetActive(value: true);
	}

	public int GetCurSelectServerId()
	{
		return m_currentSelectedServerId;
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		Singleton<SDKProxy>.Instance.Event(24);
		m_serverStateUICtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (EventOnConfirmButtonClick != null && m_currentSelectedServerId != -1)
			{
				EventOnConfirmButtonClick(m_currentSelectedAreaId, m_currentSelectedServerId);
			}
			gameObject.SetActive(value: false);
		});
	}

	private void EventOnSelectChara(int _1)
	{
		m_currentSelectedServerId = _1;
		OnConfirmButtonClick(null);
	}

	private void EventOnSelectServer(int _1)
	{
		m_currentSelectedServerId = _1;
		OnConfirmButtonClick(null);
	}
}
