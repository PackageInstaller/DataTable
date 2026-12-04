using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public sealed class LockPreviewComponent : TComponent
{
	private const int PreviewRefreshFrameInterval = 3;

	private UnitView _unit;

	private BattleRenderContrller _ctrl;

	private SkillViewComponent.SkillView _skill;

	private TargetSelectConfig _select;

	private bool _dirty;

	private int _lastResolveFrame = -1;

	private bool _hasResolvedTarget;

	private uint _lastUnitVersion;

	private readonly TargetSelectIndicatorEntry _indicatorEntry = new TargetSelectIndicatorEntry();

	private UnitView _target;

	private Vector3 _targetPosition;

	private Vector3 _castPosition;

	private Vector3 _direction;

	private BattleSceneEntityView _entity;

	private LockLineRegion _lineRegion;

	private Vector3 _movePosition;

	private BattleSceneEntityView _moveEntity;

	private ExCircleRegion _moveRegion;

	private BattleSceneEntityView _moveLineEntity;

	private LockLineRegion _moveLineRegion;

	public bool enable { get; private set; }

	public override void OnCreate(TEntity entity)
	{
		_unit = (UnitView)entity;
		_ctrl = Singleton<BattleManager>.Instance.ctrl;
		MsgDispatcher.AddListener<UnitView, bool>(MsgEventType.BattleView_UnitActive, OnUnitActive);
		MsgDispatcher.AddListener<UnitView, EAttributeType>(MsgEventType.BattleView_AttrChnage, OnAttributeChanged);
		MsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_Buff, OnBuffChanged);
	}

	public void Open()
	{
		enable = true;
		RefreshPreviewState();
	}

	public void Close()
	{
		enable = false;
		ClearPreview();
	}

	public void RefreshPreviewState()
	{
		ClearPreview();
		if (!enable || _ctrl == null || !_ctrl.lockPreviewEnabled || _unit == null || _unit.disposed || _unit.IsDead() || IsCharging())
		{
			return;
		}
		SkillViewComponent component = _unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		if (component == null)
		{
			return;
		}
		int orderSkill = component.GetOrderSkill(component.GetOrderPreviewRound());
		if (orderSkill <= 0 || !component.TryGetSkill(orderSkill, out var skill))
		{
			return;
		}
		SkillPartConfig skillPartConfig = SkillFactory.GetConfig(orderSkill)?.parts.FindLast((SkillPartConfig value) => value.partType == 1);
		if (skillPartConfig != null && skillPartConfig.effectives.Count != 0)
		{
			TargetSelectConfig target = skillPartConfig.effectives.get_Item(0).target;
			if (!TargetSelectIndicatorUtility.SupportsPreview(target))
			{
				LogGame.LogWarning($"技能轴预览暂不支持技能[{orderSkill}]的目标选择[{target?.type}]，本次不显示");
				return;
			}
			_select = target;
			_skill = skill;
			_indicatorEntry.Initialize(_unit, _ctrl.collisionCtrl);
			_lastUnitVersion = _ctrl.collisionCtrl.unitVersion;
			_dirty = true;
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		if (_skill == null)
		{
			return;
		}
		if (IsCharging())
		{
			ClearPreview();
			return;
		}
		if (_unit.disposed || _unit.IsDead())
		{
			ClearPreview();
			return;
		}
		UnitViewComponent component = _unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		if (component == null || !component.active)
		{
			return;
		}
		uint unitVersion = _ctrl.collisionCtrl.unitVersion;
		if (unitVersion != _lastUnitVersion)
		{
			_lastUnitVersion = unitVersion;
			_dirty = true;
		}
		if (_target != null && (_target.disposed || _target.IsDead()))
		{
			_dirty = true;
		}
		if (_dirty)
		{
			int frameCount = Time.frameCount;
			if (_lastResolveFrame < 0 || frameCount - _lastResolveFrame >= 3)
			{
				_dirty = false;
				_lastResolveFrame = frameCount;
				_hasResolvedTarget = TryResolveTarget();
			}
			Vector3 vector = _movePosition - _unit.GetPos().ToVector3XZ();
			vector.y = 0f;
			if (vector.sqrMagnitude > 1E-06f)
			{
				LoadMovePreview().Forget();
				LoadMoveLine().Forget();
			}
			else
			{
				ReleaseMovePreview();
				ReleaseMoveLine();
			}
			if (_hasResolvedTarget)
			{
				_indicatorEntry.RefreshPreview(_select, _skill.skillID, _target, _targetPosition, _direction, _castPosition);
			}
			else
			{
				_indicatorEntry.Clear();
			}
			if (_hasResolvedTarget && _target != null && _target != _unit)
			{
				LoadLine().Forget();
			}
			else
			{
				ReleaseLine();
			}
		}
		RefreshLine();
		RefreshMovePreview();
		RefreshMoveLine();
		_indicatorEntry.UpdateSelection();
	}

	private bool IsCharging()
	{
		return (_unit?.GetComponent<ChargeViewComponent>(ETComponentType.ChargeViewComponent))?.inCharge ?? false;
	}

	private bool TryResolveTarget()
	{
		_target = null;
		_targetPosition = (_castPosition = (_movePosition = _unit.GetPos().ToVector3XZ()));
		_direction = GetForward(_unit);
		if (!_unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent).SkillCanCast(_skill, out var _))
		{
			return false;
		}
		List<int> list = ListPool<int>.Get();
		List<LVector2Int> list2 = ListPool<LVector2Int>.Get();
		try
		{
			list.Add(_skill.skillID);
			BattleRenderMapController renderMapCtrl = _ctrl.renderMapCtrl;
			renderMapCtrl.RefreshUnitObstacles();
			LFloat maxMove = _unit.GetAttr().Get(EAttributeType.MoveRange) / LFloat.thousand;
			bool flag = BattleAIUtil.CheckAI(_unit, _unit.GetPos(), list, maxMove, renderMapCtrl.Map, renderMapCtrl.startPos, list2, out var result, _ctrl.collisionCtrl.FilterTargets);
			_movePosition = result.moveTarget.ToVector3XZ();
			if (!flag)
			{
				return false;
			}
			_target = _ctrl.data.GetUnit(result.targetId);
			if (_target == null)
			{
				return false;
			}
			_castPosition = result.castPosition.ToVector3XZ();
			_targetPosition = result.targetPosition.ToVector3XZ();
			Vector3 vector = _target.GetPos().ToVector3XZ() - _castPosition;
			vector.y = 0f;
			_direction = ((vector.sqrMagnitude > 1E-06f) ? vector.normalized : GetForward(_unit));
			return true;
		}
		finally
		{
			ListPool<int>.Put(list);
			ListPool<LVector2Int>.Put(list2);
		}
	}

	private static Vector3 GetForward(UnitView unit)
	{
		UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		Vector3 vector = ((component?.transform != null) ? component.forward : unit.forward.ToVector3XZ());
		vector.y = 0f;
		if (!(vector.sqrMagnitude > 1E-06f))
		{
			return Vector3.forward;
		}
		return vector.normalized;
	}

	private async UniTask LoadLine()
	{
		if (_entity != null)
		{
			return;
		}
		BattleSceneEntityView entity = (_entity = ManagerCenter.Entity.Get(PathConstant.GetBattleCommonPrefabPath("LockLine"), 5) as BattleSceneEntityView);
		if (entity == null)
		{
			return;
		}
		EntityLoadState entityLoadState = await entity.Load();
		if (_entity != entity)
		{
			return;
		}
		if (entityLoadState == EntityLoadState.Error)
		{
			_entity = null;
			_lineRegion = null;
			return;
		}
		_lineRegion = entity.gameObject.GetComponent<LockLineRegion>();
		if (_lineRegion == null || _lineRegion.startPoint == null || _lineRegion.endPoint == null)
		{
			LogGame.LogError("LockLine预设缺少LockLineRegion或起终点绑定");
			ReleaseLine();
		}
		else
		{
			entity.transform.SetParent(_ctrl.sceneCtrl.targetSelect, worldPositionStays: false);
			RefreshLine();
		}
	}

	private void RefreshLine()
	{
		if (!(_lineRegion == null) && _target != null && _target != _unit)
		{
			_lineRegion.startPoint.position = GetAnchor(_unit);
			_lineRegion.endPoint.position = GetAnchor(_target);
		}
	}

	private static Vector3 GetAnchor(UnitView unit)
	{
		Transform transform = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent)?.GetBindPoint(EntityBindPointCommonType.Top);
		if (!(transform != null))
		{
			return unit.GetPos().ToVector3XZ();
		}
		return transform.position;
	}

	private void ReleaseLine()
	{
		_lineRegion = null;
		BattleSceneEntityView entity = _entity;
		_entity = null;
		entity?.Put();
	}

	private async UniTask LoadMovePreview()
	{
		if (_moveEntity != null)
		{
			return;
		}
		BattleSceneEntityView rEntity = (_moveEntity = ManagerCenter.Entity.Get(PathConstant.GetBattleCommonPrefabPath("PreviewMove"), 5) as BattleSceneEntityView);
		if (rEntity == null)
		{
			return;
		}
		EntityLoadState entityLoadState = await rEntity.Load();
		if (_moveEntity != rEntity)
		{
			return;
		}
		if (entityLoadState == EntityLoadState.Error)
		{
			_moveEntity = null;
			_moveRegion = null;
			return;
		}
		_moveRegion = rEntity.gameObject.GetComponent<ExCircleRegion>();
		if (_moveRegion == null)
		{
			LogGame.LogError("PreviewMove预设缺少ExCircleRegion");
			ReleaseMovePreview();
		}
		else
		{
			rEntity.transform.SetParent(_ctrl.sceneCtrl.targetSelect, worldPositionStays: false);
			RefreshMovePreview();
		}
	}

	private void RefreshMovePreview()
	{
		if (!(_moveRegion == null))
		{
			_moveRegion.transform.position = _movePosition;
			_moveRegion.Radius = _unit.radius;
		}
	}

	private void ReleaseMovePreview()
	{
		_moveRegion = null;
		BattleSceneEntityView moveEntity = _moveEntity;
		_moveEntity = null;
		moveEntity?.Put();
	}

	private async UniTask LoadMoveLine()
	{
		if (_moveLineEntity != null)
		{
			return;
		}
		BattleSceneEntityView rEntity = (_moveLineEntity = ManagerCenter.Entity.Get(PathConstant.GetBattleCommonPrefabPath("PreviewMoveLine"), 5) as BattleSceneEntityView);
		if (rEntity == null)
		{
			return;
		}
		EntityLoadState entityLoadState = await rEntity.Load();
		if (_moveLineEntity != rEntity)
		{
			return;
		}
		if (entityLoadState == EntityLoadState.Error)
		{
			_moveLineEntity = null;
			_moveLineRegion = null;
			return;
		}
		_moveLineRegion = rEntity.gameObject.GetComponent<LockLineRegion>();
		if (_moveLineRegion == null || _moveLineRegion.startPoint == null || _moveLineRegion.endPoint == null)
		{
			LogGame.LogError("PreviewMoveLine预设缺少LockLineRegion或起终点绑定");
			ReleaseMoveLine();
		}
		else
		{
			rEntity.transform.SetParent(_ctrl.sceneCtrl.targetSelect, worldPositionStays: false);
			RefreshMoveLine();
		}
	}

	private void RefreshMoveLine()
	{
		if (!(_moveLineRegion == null))
		{
			Vector3 position = _unit.GetPos().ToVector3XZ();
			Vector3 movePosition = _movePosition;
			position.y = 0f;
			movePosition.y = 0f;
			_moveLineRegion.startPoint.position = position;
			_moveLineRegion.endPoint.position = movePosition;
		}
	}

	private void ReleaseMoveLine()
	{
		_moveLineRegion = null;
		BattleSceneEntityView moveLineEntity = _moveLineEntity;
		_moveLineEntity = null;
		moveLineEntity?.Put();
	}

	private void ClearVisuals()
	{
		_hasResolvedTarget = false;
		ReleaseLine();
		ReleaseMovePreview();
		ReleaseMoveLine();
		_movePosition = default;
		_indicatorEntry.Clear();
		_target = null;
		_targetPosition = default;
		_castPosition = default;
		_direction = default;
	}

	private void ClearPreview()
	{
		_skill = null;
		_select = null;
		_dirty = false;
		_lastResolveFrame = -1;
		ClearVisuals();
	}

	private void OnUnitActive(UnitView unit, bool active)
	{
		if (_skill != null)
		{
			_dirty = true;
			if (unit == _unit && !active)
			{
				ClearVisuals();
			}
		}
	}

	private void OnAttributeChanged(UnitView unit, EAttributeType type)
	{
		if (_skill != null)
		{
			_dirty = true;
		}
	}

	private void OnBuffChanged(UnitView unit)
	{
		if (_skill != null)
		{
			_dirty = true;
		}
	}

	protected override void OnDispose()
	{
		MsgDispatcher.RemoveListener<UnitView, bool>(MsgEventType.BattleView_UnitActive, OnUnitActive);
		MsgDispatcher.RemoveListener<UnitView, EAttributeType>(MsgEventType.BattleView_AttrChnage, OnAttributeChanged);
		MsgDispatcher.RemoveListener<UnitView>(MsgEventType.BattleView_Buff, OnBuffChanged);
		Close();
		_indicatorEntry.Dispose();
		_unit = null;
		_ctrl = null;
	}
}
