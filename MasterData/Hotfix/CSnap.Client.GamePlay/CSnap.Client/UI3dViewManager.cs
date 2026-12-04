using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CustomGamePlay.MessageService;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UI3dViewManager : MonoSingleton<UI3dViewManager>
{
	private World _world;

	protected Dictionary<uint, UI3dScreenController> registeredScreens = new Dictionary<uint, UI3dScreenController>();

	protected uint lastToken;

	protected Dictionary<uint, UI3dScreenController> registeredScreens_token = new Dictionary<uint, UI3dScreenController>();

	protected PoolService PoolService => _world?.GetService<IService>("NewPoolService") as PoolService;

	protected override void Init()
	{
		lastToken = 0u;
	}

	protected override void Dispose()
	{
		ShutDown();
	}

	public void SetWorld(World world)
	{
		_world = world;
		IMessageSystem service = _world.GetService<IMessageSystem>("MessageService");
		service.AddListenerCB<uint, int, Transform>(31008u, Open3dUIBySignal);
		service.AddListenerCB<uint>(31009u, OnClose3DUI);
	}

	public void ShutDown()
	{
		IMessageSystem messageSystem = _world?.GetService<IMessageSystem>("MessageService");
		messageSystem?.RemoveListenerCB<uint, int, Transform>(31008u, Open3dUIBySignal);
		messageSystem?.RemoveListenerCB<uint>(31009u, OnClose3DUI);
		Clear();
	}

	private void OnClose3DUI(uint entityId)
	{
		Close3dUI(entityId);
	}

	public void Open3dUIBySignal(int uiId)
	{
		OpenNoEntity3dUI(uiId, null);
	}

	public void Open3dUIBySignal(uint entityId, int uiId, Transform parent)
	{
		Open3dUI(entityId, uiId, parent);
	}

	public UI3dScreenController Open3dUI(uint entityId, e3dUIScreenId uiId, Transform parent)
	{
		return Open3dUI(entityId, (int)uiId, parent);
	}

	public UI3dScreenController Open3dUI(uint entityId, int uiId, Transform parent)
	{
		if (entityId == 0 || uiId == 0)
		{
			return null;
		}
		if (registeredScreens == null)
		{
			return null;
		}
		if (registeredScreens.ContainsKey(entityId))
		{
			return null;
		}
		UI3dCommonConfig uI3dCommonConfig = PbConfigManager.GetTables().TbUI3dCommonConfig.Get(uiId);
		if (uI3dCommonConfig == null)
		{
			return null;
		}
		GameObject gameObject = PoolService.GetDefault().Spawn(uI3dCommonConfig.PrefabPath, null).GetGameObject();
		if (gameObject == null)
		{
			return null;
		}
		UI3dScreenController component = gameObject.GetComponent<UI3dScreenController>();
		if (component == null)
		{
			return null;
		}
		registeredScreens.Add(entityId, component);
		gameObject.transform.SetParent(parent);
		component.Open(entityId);
		return component;
	}

	public void Close3dUI(uint entityId, bool immediately = false)
	{
		if (registeredScreens.ContainsKey(entityId))
		{
			UI3dScreenController uI3dScreenController = registeredScreens.get_Item(entityId);
			if (uI3dScreenController != null && uI3dScreenController.gameObject != null)
			{
				uI3dScreenController.Close(On3dUIClosed, immediately);
			}
			registeredScreens.Remove(entityId);
		}
	}

	public UI3dScreenController OpenNoEntity3dUI(int uiId, Transform parent)
	{
		UI3dCommonConfig uI3dCommonConfig = PbConfigManager.GetTables().TbUI3dCommonConfig.Get(uiId);
		if (uI3dCommonConfig == null)
		{
			return null;
		}
		GameObject gameObject = PoolService.GetDefault().Spawn(uI3dCommonConfig.PrefabPath, null).GetGameObject();
		if (gameObject == null)
		{
			return null;
		}
		UI3dScreenController component = gameObject.GetComponent<UI3dScreenController>();
		if (component == null)
		{
			return null;
		}
		uint newTokenId = GetNewTokenId();
		if (newTokenId == 0)
		{
			return null;
		}
		registeredScreens_token.Add(newTokenId, component);
		if (parent != null)
		{
			gameObject.transform.SetParent(parent);
		}
		component.TokenId = newTokenId;
		component.Open(0u);
		return component;
	}

	public void CloseNoEntity3dUI(uint tokenId)
	{
		if (registeredScreens_token.ContainsKey(tokenId))
		{
			registeredScreens_token.get_Item(tokenId).Close(On3dUIClosed);
			registeredScreens_token.Remove(tokenId);
		}
	}

	private void On3dUIClosed(GameObject screen)
	{
		PoolService?.GetDefault().Release(screen.gameObject);
	}

	private void Clear()
	{
		foreach (KeyValuePair<uint, UI3dScreenController> registeredScreen in registeredScreens)
		{
			UI3dScreenController value = registeredScreen.Value;
			if (value != null)
			{
				value.Close();
				On3dUIClosed(value.gameObject);
			}
		}
		registeredScreens.Clear();
		foreach (KeyValuePair<uint, UI3dScreenController> item in registeredScreens_token)
		{
			UI3dScreenController value2 = item.Value;
			if (value2 != null)
			{
				value2.Close();
				On3dUIClosed(value2.gameObject);
			}
		}
		registeredScreens_token.Clear();
	}

	private uint GetNewTokenId()
	{
		if (!registeredScreens_token.ContainsKey(++lastToken))
		{
			return lastToken;
		}
		for (uint num = 0u; num < 10000; num++)
		{
			lastToken++;
			if (lastToken != 0 && !registeredScreens_token.ContainsKey(lastToken))
			{
				return lastToken;
			}
		}
		return 0u;
	}
}
