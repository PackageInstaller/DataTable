using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class SeasonRewardPanelController : APanelController
{
	private MonoSeasonRewardPanelController monoData;

	private ModelBattleSeason _modelBattleSeason;

	private List<LadderTier> _listTbLTier;

	protected override void OnOpen()
	{
		_listTbLTier = CollectionPool<List<LadderTier>, LadderTier>.Get();
		_modelBattleSeason = ModelFacade4All.GetModel<ModelBattleSeason>();
		Refresh();
	}

	protected override void OnClose()
	{
		if (_listTbLTier != null)
		{
			CollectionPool<List<LadderTier>, LadderTier>.Release(_listTbLTier);
			_listTbLTier = null;
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		if (_listTbLTier.Count == 0)
		{
			foreach (LadderTier data in PbConfigManager.GetTables().TbLadderTier.DataList)
			{
				if (data.SeasonID == _modelBattleSeason.CurSeasonId && data.ReachingReward.Count > 0)
				{
					_listTbLTier.Add(data);
				}
			}
		}
		monoData.scrollTaskList.Clear();
		monoData.scrollTaskList.UpdateScrollView(_listTbLTier);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSeasonRewardPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
