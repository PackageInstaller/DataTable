using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class BattleHideBehaviour : PlayableBehaviour
{
	public BattleHideClip.EBattleHideType exceptType;

	public int effectiveIndex;

	public bool onlyWidget;

	public EntityDriver entityDriver;

	public List<UnitView> hides = new List<UnitView>();

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		if (hides.Count > 0)
		{
			Reset();
		}
		Hide();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		Reset();
	}

	private void Hide()
	{
		if (!entityDriver)
		{
			return;
		}
		List<UnitView> units = Singleton<BattleManager>.Instance.ctrl.data.units;
		Singleton<BattleManager>.Instance.ctrl.data.TryGetUnitByDriver(entityDriver, out var unit);
		if (unit == null)
		{
			return;
		}
		for (int i = 0; i < units.Count; i++)
		{
			UnitView unitView = units.get_Item(i);
			if (unit == unitView && (exceptType & BattleHideClip.EBattleHideType.Self) > (BattleHideClip.EBattleHideType)0)
			{
				continue;
			}
			ETargetRelation eTargetRelation = BattleUtil.CheckTeamRelation(unit.teamIndex, unitView.teamIndex);
			if (unit != unitView && (((exceptType & BattleHideClip.EBattleHideType.Enemy) > (BattleHideClip.EBattleHideType)0 && eTargetRelation == ETargetRelation.Enemy) || ((exceptType & BattleHideClip.EBattleHideType.Friend) > (BattleHideClip.EBattleHideType)0 && eTargetRelation == ETargetRelation.Friend)))
			{
				continue;
			}
			if ((exceptType & BattleHideClip.EBattleHideType.Target) > (BattleHideClip.EBattleHideType)0)
			{
				List<int> curTarget = unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).GetCurTarget(effectiveIndex - 1);
				if (curTarget != null && curTarget.Contains(unitView.guid))
				{
					continue;
				}
			}
			hides.Add(unitView);
		}
		Singleton<BattleManager>.Instance.ctrl.hideCtrl.AddUnit(hides, onlyWidget);
		if ((exceptType & BattleHideClip.EBattleHideType.Scene) == 0)
		{
			Singleton<BattleManager>.Instance.ctrl.hideCtrl.Add(0);
		}
		if ((exceptType & BattleHideClip.EBattleHideType.UI) == 0)
		{
			Singleton<BattleManager>.Instance.ctrl.hideCtrl.Add(1);
		}
	}

	private void Reset()
	{
		if (Singleton<BattleManager>.Instance.ctrl != null)
		{
			Singleton<BattleManager>.Instance.ctrl.hideCtrl.RemoveUnit(hides, onlyWidget);
			hides.Clear();
			if ((exceptType & BattleHideClip.EBattleHideType.Scene) == 0)
			{
				Singleton<BattleManager>.Instance.ctrl.hideCtrl.Remove(0);
			}
			if ((exceptType & BattleHideClip.EBattleHideType.UI) == 0)
			{
				Singleton<BattleManager>.Instance.ctrl.hideCtrl.Remove(1);
			}
		}
	}
}
