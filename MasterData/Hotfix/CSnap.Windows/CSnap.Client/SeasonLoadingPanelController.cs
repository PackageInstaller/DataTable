using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SeasonLoadingPanelController : APanelController
{
	private MonoSeasonLoadingPanelController monoData;

	private ModelBattleSeason _modelBattleSeason;

	private GameObject _itemObj;

	private LadderTime _ltCfg;

	private bool _readyToClose;

	public bool ReadyToClose => _readyToClose;

	protected override void OnOpen()
	{
		_modelBattleSeason = ModelFacade4All.GetModel<ModelBattleSeason>();
		_ltCfg = PbConfigManager.GetTables().TbLadderTime.Get(_modelBattleSeason.EndSettleSeasonId);
		if (_ltCfg != null)
		{
			AssetFacadeAdapter.AsyncInstantiateGameObject(_ltCfg.PrefabName, OnLoadSeasonItem, null, monoData.grpContent);
		}
		SetReadyToClose(ready: false);
	}

	protected override void OnClose()
	{
		AssetFacadeAdapter.DestroyGameObject(_itemObj);
		SetReadyToClose(ready: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void SetReadyToClose(bool ready)
	{
		_readyToClose = ready;
	}

	private void OnLoadSeasonItem(GameObject obj, object param)
	{
		if (obj != null)
		{
			_itemObj = obj;
			if (obj.TryGetComponent<SeasonStartItem>(out var component))
			{
				string timeStr = $"{_ltCfg.StartTime} - {_ltCfg.EndTime}";
				component.Init(timeStr);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSeasonLoadingPanelController>();
		}
	}
}
