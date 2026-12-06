using System.Collections.Generic;
using Game.Render.skill;
using UnityEngine;

public class PerformMoveData : BattlePerformData
{
	public FaceTo FaceTo;

	public BaseUnitCtrl BeMovedUnit;

	public List<string> EffectName = new List<string>();

	public List<GridVector> EffectPos = new List<GridVector>();

	public bool IsTimelineMove = true;

	public GridVector StartPos { get; } = GridVector.zero;

	public GridVector TargetPos { get; } = GridVector.zero;

	public override void OnPerform()
	{
		if (TargetPos.IsInvalid)
		{
			BeMovedUnit.transform.position = new Vector3(-10000f, -10000f);
		}
		else
		{
			Vector3 position = MapCtrl.ToWorldPosWithHeight(TargetPos);
			MapLightCtrl.inst.LightOnForRole(position);
			BeMovedUnit.transform.position = position;
			BeMovedUnit.model.UpdateOriginPosition();
		}
		for (int i = 0; i < EffectName.Count; i++)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(EffectPos.get_Item(i));
			GameObject effect = byPos.CreateEffect(EffectName.get_Item(i));
			WMTimer.Delay(1f, () =>
			{
				Object.Destroy(effect);
			});
		}
	}

	public override void OnPerformByEvent(string param)
	{
		if (TargetPos.IsInvalid)
		{
			BeMovedUnit.transform.position = new Vector3(-10000f, -10000f);
		}
		else
		{
			Vector3 position = MapCtrl.ToWorldPosWithHeight(TargetPos);
			SetMoveEventParam setMoveEventParam = (SetMoveEventParam)int.Parse(param);
			if (setMoveEventParam == SetMoveEventParam.MoveTarget)
			{
				BeMovedUnit.transform.position = position;
			}
			else
			{
				BeMovedUnit.view.transform.position = position;
				BeMovedUnit.model.UpdateOriginPosition();
				if (setMoveEventParam == SetMoveEventParam.BackToOrigin || setMoveEventParam == SetMoveEventParam.TargetFront || setMoveEventParam == SetMoveEventParam.TargetBack)
				{
					SkillRender component = BeMovedUnit.view.skillTL.GetComponent<SkillRender>();
					component.FlipAll(FaceTo == FaceTo.Left);
				}
				if (setMoveEventParam != SetMoveEventParam.HandleBySkill)
				{
				}
			}
			SkillRenderHot.SetTargetOffset(BeMovedUnit.view.skillTL.transform, StartPos, TargetPos);
		}
		for (int i = 0; i < EffectName.Count; i++)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(EffectPos.get_Item(i));
			GameObject effect = byPos.CreateEffect(EffectName.get_Item(i));
			WMTimer.Delay(1f, () =>
			{
				Object.Destroy(effect);
			});
		}
	}

	public override void PreExcute()
	{
		BeMovedUnit.model.UpdatePosition(TargetPos);
	}

	public override void Undo()
	{
		BeMovedUnit.model.UpdatePosition(StartPos);
	}

	public void SetMovePos(GridVector startPos, GridVector targetPos)
	{
		StartPos.x = startPos.x;
		StartPos.y = startPos.y;
		TargetPos.x = targetPos.x;
		TargetPos.y = targetPos.y;
	}

	public void AddEffect(string name, GridVector pos)
	{
		EffectName.Add(name);
		EffectPos.Add(pos);
	}

	public override void Clear()
	{
		base.Clear();
		StartPos.x = 0;
		StartPos.y = 0;
		TargetPos.x = 0;
		TargetPos.y = 0;
		FaceTo = FaceTo.Right;
		BeMovedUnit = null;
		EffectName.Clear();
		EffectPos.Clear();
	}
}
