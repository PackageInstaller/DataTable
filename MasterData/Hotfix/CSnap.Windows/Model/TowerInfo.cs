using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.UIFramework;
using Google.Protobuf.Collections;
using ProtoObject;
using cfg.common;

namespace Model;

public class TowerInfo : IParameterData, IDisposable
{
	public int _towerId;

	public TowerMain _towerCfg;

	public Dictionary<int, TowerLayerInfo> _towerLayerDic;

	public TowerInfo(int towerId, Dictionary<int, UserTowerLayerInfo> serverDicData)
	{
		_towerId = towerId;
		_towerCfg = PbConfigManager.GetTables().TbTowerMain.Get(towerId);
		CreateTowerLayerInfo(serverDicData);
		Signals.Get<TowerWorldInfoUpdated>().AddListener(UpdateWorldTowerInfo);
	}

	public void Dispose()
	{
		Signals.Get<TowerWorldInfoUpdated>().RemoveListener(UpdateWorldTowerInfo);
		CollectionPool<Dictionary<int, TowerLayerInfo>, KeyValuePair<int, TowerLayerInfo>>.Release(_towerLayerDic);
	}

	public void CreateTowerLayerInfo(Dictionary<int, UserTowerLayerInfo> serverDataDic)
	{
		if (_towerLayerDic == null)
		{
			_towerLayerDic = CollectionPool<Dictionary<int, TowerLayerInfo>, KeyValuePair<int, TowerLayerInfo>>.Get();
		}
		else
		{
			_towerLayerDic.Clear();
		}
		foreach (TowerFloor data in PbConfigManager.GetTables().TbTowerFloor.DataList)
		{
			if (data.Tower == _towerId)
			{
				TowerLayerInfo towerLayerInfo = new TowerLayerInfo(_towerId, data.Id, serverDataDic.ContainsKey(data.Id) ? serverDataDic.get_Item(data.Id) : null);
				if ((towerLayerInfo.HasCfg() && !towerLayerInfo.IsChallengeOnce()) || !towerLayerInfo.IsPassed())
				{
					_towerLayerDic.set_Item(data.Id, towerLayerInfo);
				}
			}
		}
	}

	public List<TowerLayerInfo> GetLayerList()
	{
		if (_towerLayerDic == null)
		{
			return null;
		}
		List<TowerLayerInfo> list = CollectionPool<List<TowerLayerInfo>, TowerLayerInfo>.Get();
		foreach (KeyValuePair<int, TowerLayerInfo> item in _towerLayerDic)
		{
			list.Add(item.Value);
		}
		ModelTower model = ModelFacade4Lobby.GetModel<ModelTower>();
		list.Sort(model.SortLayer);
		return list;
	}

	public bool HasCfg()
	{
		return _towerCfg != null;
	}

	public TowerMain GetTowerCfg()
	{
		return null;
	}

	public bool IsShow()
	{
		return _towerCfg.FunSwitch != 0;
	}

	public void UpdateWorldTowerInfo(RepeatedField<WorldTowerLayerInfo> serverDataList)
	{
		if (_towerLayerDic == null)
		{
			return;
		}
		foreach (WorldTowerLayerInfo serverData in serverDataList)
		{
			if (_towerLayerDic.ContainsKey(serverData.LayerCfgId))
			{
				_towerLayerDic.get_Item(serverData.LayerCfgId).SetWorldLayerInfo(serverData);
			}
		}
	}

	public int GetDefaultLayer()
	{
		return ModelFacade4Lobby.GetModel<ModelTower>().GetTowerDefaultLayer(_towerId);
	}
}
