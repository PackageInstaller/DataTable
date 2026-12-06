using System.Collections.Generic;
using UnityEngine;

public class GridBombPerformData : BattlePerformData
{
	private BaseUnitCtrl _actor;

	private List<MapGridItemCtrl> _bombGrids;

	private List<float> _delays;

	private const float INTERVAL = 0.05f;

	private const int NO_NEED_RANDOM_INTERVAL = 2;

	private string _effectName = string.Empty;

	public GridBombPerformData()
	{
		HadDuration = true;
	}

	public void CreateLinePathBomb(BaseUnitCtrl actor, GridVector startPath, GridVector endPath)
	{
		_actor = actor;
		List<GridVector> linePath = GridVectorHelper.GetLinePath(startPath, endPath, exceptStart: true, exceptEnd: false);
		_bombGrids = new List<MapGridItemCtrl>();
		for (int i = 0; i < linePath.Count; i++)
		{
			_bombGrids.Add(MapGridLayout.inst.GetByPos(linePath.get_Item(i)));
		}
		_delays = new List<float>();
		for (int j = 0; j < _bombGrids.Count; j++)
		{
			_delays.Add((float)(2 * j) * 0.05f);
		}
	}

	public void CreateDiffuseBomb(BaseUnitCtrl actor, List<GridVector> grids, GridVector center)
	{
		_actor = actor;
		GetValidBombGrids(grids);
		_delays = new List<float>();
		for (int i = 0; i < _bombGrids.Count; i++)
		{
			_delays.Add((float)_bombGrids.get_Item(i).gridPos.ManhattanDistanceTo(center) * 0.05f * 2f);
		}
	}

	public void CreateRandomBomb(BaseUnitCtrl actor, List<GridVector> grids, string effectName = "")
	{
		_actor = actor;
		_effectName = effectName;
		GetValidBombGrids(grids);
		_delays = new List<float>();
		for (int i = 0; i < _bombGrids.Count; i++)
		{
			_delays.Add((float)Random.Range(1, 10) * 0.05f);
		}
	}

	private void GetValidBombGrids(List<GridVector> grids)
	{
		_bombGrids = new List<MapGridItemCtrl>();
		for (int num = grids.Count - 1; num >= 0; num--)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(grids.get_Item(num));
			if (MapGridItemCtrl.CheckIsAttackablePos(byPos))
			{
				_bombGrids.Add(byPos);
			}
		}
	}

	public override void OnPerformByEvent(string param)
	{
		for (int i = 0; i < _bombGrids.Count; i++)
		{
			MapGridItemCtrl tempGird = _bombGrids.get_Item(i);
			if (tempGird != null)
			{
				WMTimer.Delay(_delays.get_Item(i), () =>
				{
					OneBombing(param, tempGird);
				});
			}
		}
	}

	public override void OnPerform()
	{
		if (string.IsNullOrEmpty(_effectName))
		{
			HadDuration = false;
			return;
		}
		for (int i = 0; i < _bombGrids.Count; i++)
		{
			MapGridItemCtrl tempGird = _bombGrids.get_Item(i);
			if (tempGird == null)
			{
				continue;
			}
			if (i == _bombGrids.Count - 1)
			{
				WMTimer.Delay(_delays.get_Item(i), () =>
				{
					LastBombing(_effectName, tempGird);
				});
			}
			else
			{
				WMTimer.Delay(_delays.get_Item(i), () =>
				{
					OneBombing(_effectName, tempGird);
				});
			}
		}
	}

	private void OneBombing(string param, MapGridItemCtrl tempGird)
	{
		GameObject gameObject = tempGird.CreateEffect(param, 5f);
		if ((bool)gameObject)
		{
			EffectAudioHot effectAudioHot = gameObject.RequireHotComponent<EffectAudioHot>();
			string cardId = ((!(_actor == null)) ? _actor.model.cardId.ToString() : "0");
			effectAudioHot.SetKeyForAudio(param, cardId);
		}
		GridBombingParam gridBombingParam = new GridBombingParam();
		gridBombingParam.attacker = _actor;
		gridBombingParam.gridItemCtrl = tempGird;
		BattleEventSystem.Inst.DispatchEvent(101, gridBombingParam);
	}

	private void LastBombing(string param, MapGridItemCtrl tempGird)
	{
		OneBombing(_effectName, tempGird);
		HadDuration = false;
	}

	public override void Clear()
	{
		base.Clear();
		_bombGrids = null;
		_delays = null;
		_actor = null;
		HadDuration = true;
	}
}
