using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class ChargeViewComponent : TComponent
{
	public UnitView unit;

	private readonly TargetSelectIndicatorEntry _indicatorEntry = new TargetSelectIndicatorEntry();

	public bool inCharge;

	private BattleRenderCollisionController collisionCtrl => Singleton<BattleManager>.Instance.ctrl.collisionCtrl;

	protected override void OnDispose()
	{
		MsgDispatcher.RemoveListener<UnitView, bool>(MsgEventType.BattleView_UnitActive, OnUnitActive);
		_indicatorEntry.Dispose();
		unit = null;
	}

	public override void OnCreate(TEntity entity)
	{
		unit = (UnitView)entity;
		_indicatorEntry.Initialize(unit, collisionCtrl);
		MsgDispatcher.AddListener<UnitView, bool>(MsgEventType.BattleView_UnitActive, OnUnitActive);
	}

	public void StartCharge(string indicatorName, TargetSelectConfig targetConfig, int belongSkillId, Vector3 position, Vector3 aspect)
	{
		inCharge = true;
		unit.GetComponent<LockPreviewComponent>(ETComponentType.LockPreviewComponent)?.RefreshPreviewState();
		if (string.IsNullOrEmpty(indicatorName))
		{
			_indicatorEntry.Clear();
		}
		else
		{
			_indicatorEntry.Begin(targetConfig, indicatorName, belongSkillId, aspect);
			UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
			if (component != null && _indicatorEntry.maxCenterRange > 0f)
			{
				Vector3 direction = (position - component.position) / _indicatorEntry.maxCenterRange;
				_indicatorEntry.Refresh(direction);
			}
		}
		unit.GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent).SetCharge(bInCharge: true);
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (inCharge)
		{
			_indicatorEntry.UpdateSelection();
		}
	}

	public void ChargeStop()
	{
		inCharge = false;
		unit.GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent).SetCharge(bInCharge: false);
		_indicatorEntry.Clear();
		unit.GetComponent<LockPreviewComponent>(ETComponentType.LockPreviewComponent)?.RefreshPreviewState();
	}

	private void OnUnitActive(UnitView unit, bool active)
	{
		if (this.unit == unit)
		{
			if (inCharge)
			{
				this.unit.GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent).SetCharge(bInCharge: true);
			}
			_indicatorEntry.SetActive(active);
		}
	}
}
