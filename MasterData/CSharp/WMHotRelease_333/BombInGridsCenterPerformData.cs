using System.Collections.Generic;
using UnityEngine;

public class BombInGridsCenterPerformData : BattlePerformData
{
	private List<MapGridItemCtrl> _center = new List<MapGridItemCtrl>();

	private BaseUnitCtrl _actor;

	public void Init(BaseUnitCtrl actor, MapGridItemCtrl center)
	{
		_center.Add(center);
		_actor = actor;
	}

	public void Init(BaseUnitCtrl actor, List<GridVector> centerPos)
	{
		for (int i = 0; i < centerPos.Count; i++)
		{
			_center.Add(MapGridLayout.inst.GetByPos(centerPos.get_Item(i)));
		}
		_actor = actor;
	}

	public override void OnPerformByEvent(string param)
	{
		for (int i = 0; i < _center.Count; i++)
		{
			OneBombing(param, _center.get_Item(i));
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

	public override void Clear()
	{
		base.Clear();
		_center.Clear();
	}
}
