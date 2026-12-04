using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class SelectServerPanelController : APanelController
{
	private MonoSelectServerPanelController monoData;

	private Dictionary<uint, ServerItemView> dc_ServerItem = new Dictionary<uint, ServerItemView>();

	private uint curServerId;

	private ModelLogin _modelLogin;

	protected override void OnOpen()
	{
		_modelLogin = ModelFacade4All.GetModel<ModelLogin>();
		curServerId = (uint)_modelLogin.localServerId;
		RefreshServerList();
	}

	protected override void OnClose()
	{
		ClearServerList();
	}

	private void ClearServerList()
	{
		foreach (KeyValuePair<uint, ServerItemView> item in dc_ServerItem)
		{
			item.Value.Destroy();
			Object.Destroy(item.Value.gameObject);
		}
		dc_ServerItem.Clear();
	}

	private void RefreshServerList()
	{
		ClearServerList();
		ServerListResponse serverDatas = _modelLogin.GetServerDatas();
		if (serverDatas == null)
		{
			return;
		}
		foreach (ServerInfo item in serverDatas.server_list)
		{
			GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("ServerItem", monoData.contentserver);
			if (gameObject != null)
			{
				ServerItemView component = gameObject.GetComponent<ServerItemView>();
				component.Init(item, this);
				dc_ServerItem.Add(item.server_info.server_id, component);
				if (item.server_info.server_id == _modelLogin.localServerId)
				{
					component.SetToggle();
				}
			}
		}
	}

	public void ChangeServerId(uint serverId)
	{
		if (serverId != curServerId)
		{
			curServerId = serverId;
		}
	}

	public ToggleGroup GetToggleGroup()
	{
		return monoData.contentserver.GetComponent<ToggleGroup>();
	}

	private void OnClickBtnReturn()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SelectServerPanelController");
	}

	private void OnClickBtnConfirm()
	{
		_modelLogin.ChangeServerId((int)curServerId);
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SelectServerPanelController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSelectServerPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnreturn.onClick.AddListener(OnClickBtnReturn);
		monoData.btnconfirm.onClick.AddListener(OnClickBtnConfirm);
	}

	protected override void RemoveListeners()
	{
		monoData.btnreturn.onClick.RemoveListener(OnClickBtnReturn);
		monoData.btnconfirm.onClick.RemoveListener(OnClickBtnConfirm);
	}
}
