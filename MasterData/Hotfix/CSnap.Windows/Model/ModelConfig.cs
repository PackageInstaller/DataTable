using System.Collections.Generic;
using CSnap.Client;
using UnityEngine;
using cfg;
using cfg.common;

namespace Model;

public class ModelConfig : ModelBase
{
	private uint _userId;

	private int _lobbyRankModeId;

	private float _startGameTipTime;

	public const int KUSER_TABINDEX_INFO = 0;

	public const int KUSER_TABINDEX_BH = 1;

	public const int KUSER_TABINDEX_LEVELREWARD = 2;

	public const int KUSER_TABINDEX_DECORATION = 3;

	public const int KUSER_TABINDEX_CREDIT = 4;

	public int selectGameMode
	{
		get
		{
			uint num = (ModelFacade4All.GetModel<ModelPlayer>()?.UserData.userId).Value;
			if (num == 0)
			{
				num = _userId;
			}
			_userId = num;
			int num2 = PlayerPrefs.GetInt($"GameModeLobby{num}");
			Tables tables = PbConfigManager.GetTables();
			if (num2 == 0)
			{
				num2 = tables.TbGameConst.Get(10037)?.IntData ?? 0;
			}
			else
			{
				GameModeLobby gameModeLobby = tables.TbGameModeLobby.Get(num2);
				if (gameModeLobby == null || !gameModeLobby.IsGameModeOpen() || !gameModeLobby.IsOpen)
				{
					num2 = tables.TbGameConst.Get(10037)?.IntData ?? 0;
				}
			}
			return num2;
		}
		set
		{
			uint value2 = (ModelFacade4All.GetModel<ModelPlayer>()?.UserData.userId).Value;
			PlayerPrefs.SetInt($"GameModeLobby{value2}", value);
		}
	}

	public int LobbyRankModeId
	{
		get
		{
			if (_lobbyRankModeId == 0)
			{
				foreach (GameModeLobby data in PbConfigManager.GetTables().TbGameModeLobby.DataList)
				{
					if (data.ModeLabel.Contains(3))
					{
						_lobbyRankModeId = data.Id;
						break;
					}
				}
			}
			return _lobbyRankModeId;
		}
	}

	public float StartGameTipTime
	{
		get
		{
			if (_startGameTipTime == 0f)
			{
				GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(30102);
				if (gameConst != null)
				{
					_startGameTipTime = gameConst.IntData;
				}
			}
			return _startGameTipTime;
		}
	}

	protected override void OnReset()
	{
	}

	public void DownloadGameModePackage(int lobbyGameModeId)
	{
		SubpackageDownloadUnitManager.Instance.CheckModeMapDownload(lobbyGameModeId, null);
	}

	public void GetGameModeDownLoadTag(int lobbyGameModeId, ref List<string> listTag)
	{
		GameModeLobby tbGML = PbConfigManager.GetTables().TbGameModeLobby.Get(lobbyGameModeId);
		GetGameModeDownLoadTag(tbGML, ref listTag);
	}

	public void GetGameModeDownLoadTag(GameModeLobby tbGML, ref List<string> listTag)
	{
		if (SubpackageDownloadUnitManager.Instance.IsModeDownloadMinMaps())
		{
			GetGameModeMinDownloadTag(tbGML, ref listTag);
		}
		else
		{
			GetGameModeAllDownLoadTag(tbGML, ref listTag);
		}
	}

	public void GetGameModeMinDownloadTag(GameModeLobby tbGML, ref List<string> listTag)
	{
		if (tbGML == null)
		{
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		foreach (int item in tbGML.MinMap)
		{
			BaseSceneConfig baseSceneConfig = tables.TbGameModesConfig.Get(item).GetBaseSceneConfig();
			if (baseSceneConfig != null)
			{
				string tag = SubpackageDownloadUnitManager.Instance.GetTag(baseSceneConfig);
				if (!string.IsNullOrEmpty(tag))
				{
					listTag.Add(tag);
				}
			}
		}
	}

	public void GetGameModeAllDownLoadTag(GameModeLobby tbGML, ref List<string> listTag)
	{
		if (tbGML == null)
		{
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		foreach (KeyValuePair<int, int> item in tbGML.MapPool)
		{
			int key = item.Key;
			BaseSceneConfig baseSceneConfig = tables.TbGameModesConfig.Get(key).GetBaseSceneConfig();
			if (baseSceneConfig != null)
			{
				string tag = SubpackageDownloadUnitManager.Instance.GetTag(baseSceneConfig);
				if (!string.IsNullOrEmpty(tag))
				{
					listTag.Add(tag);
				}
			}
		}
	}
}
