using System;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class GameAtmosphereManager : MonoSingleton<GameAtmosphereManager>
{
	public static int LevelAtmosphereId = -1;

	public GameObject heightFogGlobalGo;

	public FogController fogController;

	private LevelAtmosphereConfig currentData;

	private World mWorld;

	public void SetLevelAtmosphereId(World world, int levelAtmosphereId = -1, bool isChange = false)
	{
		if (world == null)
		{
			return;
		}
		mWorld = world;
		if (levelAtmosphereId == -1)
		{
			levelAtmosphereId = mWorld.GetSingletonComponent<GameStateComponent>().levelAtmosphereId;
		}
		if (LevelAtmosphereId == levelAtmosphereId)
		{
			return;
		}
		currentData = PbConfigManager.GetTables().TbLevelAtmosphereConfig.Get(levelAtmosphereId);
		if (currentData == null)
		{
			return;
		}
		LevelAtmosphereId = levelAtmosphereId;
		if (heightFogGlobalGo == null)
		{
			GameObject gameObject = GameObject.Find("Height Fog Global");
			if (gameObject == null)
			{
				return;
			}
			heightFogGlobalGo = gameObject;
		}
		fogController = heightFogGlobalGo?.GetComponent<FogController>();
		if (!(fogController == null))
		{
			if (currentData.Tip.Count > 0)
			{
				mWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(31010u, currentData.Tip.get_Item(0));
			}
			fogController.StartSwitchEffect(currentData.FogRate, isChange ? currentData.LerpTime : 0f, (currentData.Tip.Count > 1) ? new Action(CallTips) : null);
		}
	}

	private void Update()
	{
		if (fogController != null)
		{
			fogController.UpdateSwitch(Time.deltaTime);
		}
	}

	protected override void Dispose()
	{
		fogController = null;
		heightFogGlobalGo = null;
		LevelAtmosphereId = 0;
	}

	private void CallTips()
	{
		if (currentData.Tip.Count > 1)
		{
			mWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(31010u, currentData.Tip.get_Item(0));
		}
	}
}
