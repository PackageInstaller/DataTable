using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public sealed class TargetSelectIndicatorEntry
{
	private sealed class TargetSelectIndicator
	{
		public TargetSelectConfig select;

		public string indicatorName;

		public BattleSceneEntityView entity;

		public float centerRange;

		public int collisionID;

		public Predicate<UnitView> collisionCondition;

		public HashSet<UnitView> prevHits = new HashSet<UnitView>();

		public HashSet<UnitView> currHits = new HashSet<UnitView>();

		public Transform transform => entity?.transform;

		public UnitView selectedUnit { get; private set; }

		public void SetSelectedUnit(UnitView target, int teamIndex)
		{
			if (selectedUnit != target)
			{
				(selectedUnit?.GetComponent<SelectionViewComponent>(ETComponentType.SelectionViewComponent))?.RemoveSingleSelection(this);
				selectedUnit = target;
			}
			(selectedUnit?.GetComponent<SelectionViewComponent>(ETComponentType.SelectionViewComponent))?.AddSingleSelection(this, teamIndex);
		}

		public void Free(BattleRenderCollisionController collisionCtrl)
		{
			SetSelectedUnit(null, -1);
			SelectionViewComponent.ClearCollisionSelection(collisionID, prevHits, currHits);
			if (collisionID != 0)
			{
				collisionCtrl?.RemoveTempCollision(collisionID);
			}
			collisionID = 0;
			collisionCondition = null;
			if (entity != null)
			{
				BattleSceneEntityView battleSceneEntityView = entity;
				entity = null;
				battleSceneEntityView.Put();
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadIndicator_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public TargetSelectIndicator indicator;

		public TargetSelectIndicatorEntry _003C_003E4__this;

		private BattleSceneEntityView _003Centity_003E5__2;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TargetSelectIndicatorEntry targetSelectIndicatorEntry = _003C_003E4__this;
			EntityLoadState result;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				_003Centity_003E5__2 = indicator.entity;
				if (_003Centity_003E5__2 != null)
				{
					awaiter = _003Centity_003E5__2.Load().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0091;
				}
				result = EntityLoadState.Error;
				goto end_IL_000e;
				IL_0091:
				EntityLoadState result2 = awaiter.GetResult();
				if (indicator.entity != _003Centity_003E5__2)
				{
					result = EntityLoadState.Error;
				}
				else if (result2 == EntityLoadState.Error)
				{
					indicator.entity = null;
					result = EntityLoadState.Error;
				}
				else if (!TargetSelectIndicatorUtility.Configure(_003Centity_003E5__2, indicator.select, targetSelectIndicatorEntry._handler))
				{
					LogGame.LogError($"技能{targetSelectIndicatorEntry._belongSkillId}目标选择与指示器类型不匹配，目标类型:[{(ETargetSelectType)indicator.select.type}]，预设:[{indicator.indicatorName}]");
					result = EntityLoadState.Error;
				}
				else
				{
					targetSelectIndicatorEntry.RefreshIndicator(indicator);
					result = result2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Centity_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Centity_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private BattleRenderCollisionController _collisionCtrl;

	private UnitView _handler;

	private int _belongSkillId;

	private TargetSelectConfig _config;

	private bool _isLoaded;

	private BattleSceneEntityView _rangeEntity;

	private readonly List<TargetSelectIndicator> _entries = new List<TargetSelectIndicator>();

	private bool _preview;

	private UnitView _previewTarget;

	private Vector3 _previewPosition;

	private Vector3 _previewCastPosition;

	private Vector3 _indicatorDir;

	public Transform trans;

	public float maxCenterRange { get; private set; }

	public UnitView selectedUnit
	{
		get
		{
			foreach (TargetSelectIndicator entry in _entries)
			{
				if (entry.selectedUnit != null)
				{
					return entry.selectedUnit;
				}
			}
			return null;
		}
	}

	public void CollectSelectedTargets(List<UnitView> results)
	{
		foreach (TargetSelectIndicator entry in _entries)
		{
			if (entry.selectedUnit != null)
			{
				results.Add(entry.selectedUnit);
			}
			foreach (UnitView prevHit in entry.prevHits)
			{
				results.Add(prevHit);
			}
		}
	}

	public void Initialize(UnitView handler, BattleRenderCollisionController collisionCtrl)
	{
		if (_handler != handler || _collisionCtrl != collisionCtrl)
		{
			Clear();
			_handler = handler;
			_collisionCtrl = collisionCtrl;
		}
	}

	public void Dispose()
	{
		Clear();
		_handler = null;
		_collisionCtrl = null;
	}

	public void Begin(TargetSelectConfig config, int belongSkillId, Vector3 indicatorDir)
	{
		BeginInner(config, null, belongSkillId, indicatorDir);
	}

	public void Begin(TargetSelectConfig config, string indicator, int belongSkillId, Vector3 indicatorDir)
	{
		BeginInner(config, indicator, belongSkillId, indicatorDir);
	}

	public void RefreshPreview(TargetSelectConfig config, int skillId, UnitView target, Vector3 position, Vector3 direction, Vector3 castPosition)
	{
		if (!_preview || _config != config || _belongSkillId != skillId)
		{
			BeginInner(config, null, skillId, direction, preview: true, target, position, castPosition);
			return;
		}
		_previewTarget = target;
		_previewPosition = position;
		_previewCastPosition = castPosition;
		Refresh(direction);
	}

	private void BeginInner(TargetSelectConfig config, string indicator, int belongSkillId, Vector3 indicatorDir, bool preview = false, UnitView previewTarget = null, Vector3 previewPosition = default(Vector3), Vector3 previewCastPosition = default(Vector3))
	{
		Clear();
		_preview = preview;
		_previewTarget = previewTarget;
		_previewPosition = previewPosition;
		_previewCastPosition = previewCastPosition;
		maxCenterRange = 0f;
		_config = config;
		_belongSkillId = belongSkillId;
		_indicatorDir = indicatorDir;
		if (config == null || config.type == 13)
		{
			return;
		}
		if (config.type == 14)
		{
			bool hasInputUnit = false;
			CollectOrChildren(config, ref hasInputUnit);
		}
		else
		{
			if (string.IsNullOrEmpty(indicator))
			{
				indicator = config.indicator;
			}
			if (string.IsNullOrEmpty(indicator) && belongSkillId > 0)
			{
				indicator = TableCenter.skill.Get(belongSkillId).Indicator;
			}
			if (!string.IsNullOrEmpty(indicator))
			{
				Add(config, indicator);
			}
		}
		if (_entries.Count > 0)
		{
			Load().Forget();
		}
	}

	private void CollectOrChildren(TargetSelectConfig select, ref bool hasInputUnit)
	{
		if (select == null)
		{
			return;
		}
		switch ((ETargetSelectType)select.type)
		{
		case ETargetSelectType.And:
			return;
		case ETargetSelectType.Or:
			if (select.customConfig is TargetSelect_Or_ConfigData { children: not null } targetSelect_Or_ConfigData)
			{
				for (int i = 0; i < targetSelect_Or_ConfigData.children.Count; i++)
				{
					CollectOrChildren(targetSelect_Or_ConfigData.children.get_Item(i), ref hasInputUnit);
				}
			}
			return;
		case ETargetSelectType.InputUnit:
			if (hasInputUnit || string.IsNullOrEmpty(select.indicator))
			{
				return;
			}
			hasInputUnit = true;
			break;
		}
		if (!string.IsNullOrEmpty(select.indicator))
		{
			Add(select, select.indicator);
		}
	}

	private void Add(TargetSelectConfig select, string indicatorName)
	{
		if (select == null || string.IsNullOrEmpty(indicatorName))
		{
			return;
		}
		if (_preview)
		{
			if (select.type == 1)
			{
				return;
			}
			if (!indicatorName.EndsWith("_Red", StringComparison.Ordinal))
			{
				indicatorName += "_Red";
			}
			if (select.customConfig is TargetSelect_SelfCircle_ConfigData targetSelect_SelfCircle_ConfigData)
			{
				select = new TargetSelectConfig
				{
					type = 3,
					targetRelation = select.targetRelation,
					guid = select.guid,
					customConfig = new TargetSelect_Circle_ConfigData
					{
						radius = targetSelect_SelfCircle_ConfigData.radius
					}
				};
			}
		}
		TargetSelectIndicator targetSelectIndicator = new TargetSelectIndicator
		{
			select = select,
			indicatorName = indicatorName,
			centerRange = TargetSelectIndicatorUtility.GetCenterRange(select)
		};
		_entries.Add(targetSelectIndicator);
		if (targetSelectIndicator.centerRange > maxCenterRange)
		{
			maxCenterRange = targetSelectIndicator.centerRange;
		}
	}

	public void UpdateSelection()
	{
		if (_collisionCtrl == null || _handler == null)
		{
			return;
		}
		foreach (TargetSelectIndicator entry in _entries)
		{
			SelectionViewComponent.UpdateCollisionSelection(_collisionCtrl, _handler, entry.collisionID, entry.collisionCondition, ref entry.prevHits, ref entry.currHits);
		}
	}

	public bool HasCollisionHit()
	{
		if (_collisionCtrl == null)
		{
			return false;
		}
		foreach (TargetSelectIndicator entry in _entries)
		{
			int collisionID = entry.collisionID;
			if (collisionID != 0 && _collisionCtrl.GetHitUnitNum(collisionID) > 0)
			{
				return true;
			}
		}
		return false;
	}

	public void SetActive(bool active)
	{
		foreach (TargetSelectIndicator entry in _entries)
		{
			if ((bool)entry.entity?.gameObject)
			{
				entry.entity.gameObject.SetActive(active);
			}
		}
		if ((bool)_rangeEntity?.gameObject)
		{
			_rangeEntity.gameObject.SetActive(active);
		}
	}

	public void Clear()
	{
		foreach (TargetSelectIndicator entry in _entries)
		{
			entry.Free(_collisionCtrl);
		}
		if (_rangeEntity != null)
		{
			BattleSceneEntityView rangeEntity = _rangeEntity;
			_rangeEntity = null;
			rangeEntity.Put();
		}
		if (trans != null)
		{
			GameObject gameObject = trans.gameObject;
			trans = null;
			UnityExtension.SafeDestroy(gameObject);
		}
		_entries.Clear();
		_isLoaded = false;
		maxCenterRange = 0f;
		_config = null;
		_belongSkillId = 0;
		_indicatorDir = Vector3.zero;
		_preview = false;
		_previewTarget = null;
		_previewPosition = default;
		_previewCastPosition = default;
	}

	private async UniTask Load()
	{
		if (_isLoaded)
		{
			return;
		}
		if (trans == null)
		{
			GameObject gameObject = new GameObject($"TargetSelect_{(ETargetSelectType)_config.type}_{_config.guid}");
			trans = gameObject.transform;
			trans.SetParent(Singleton<BattleManager>.Instance.ctrl.sceneCtrl.targetSelect);
		}
		Transform loadRoot = trans;
		List<UniTask<EntityLoadState>> rLoadTasks = ListPool<UniTask<EntityLoadState>>.Get();
		List<TargetSelectIndicator> rList = ListPool<TargetSelectIndicator>.Get();
		try
		{
			rList.AddRange(_entries);
			foreach (TargetSelectIndicator entry in _entries)
			{
				entry.entity = ManagerCenter.Entity.Get(PathConstant.GetSkillSelectPath(entry.indicatorName), 5) as BattleSceneEntityView;
				rLoadTasks.Add(LoadIndicator(entry));
			}
			EntityLoadState[] list = await UniTask.WhenAll(rLoadTasks);
			if ((object)trans != loadRoot)
			{
				return;
			}
			if (ListExtensions.IndexOf(list, EntityLoadState.Error) >= 0)
			{
				foreach (TargetSelectIndicator item in rList)
				{
					item.Free(_collisionCtrl);
				}
				return;
			}
		}
		finally
		{
			ListPool<UniTask<EntityLoadState>>.Put(rLoadTasks);
			ListPool<TargetSelectIndicator>.Put(rList);
		}
		if (_rangeEntity != null)
		{
			BattleSceneEntityView rangeEntity = _rangeEntity;
			_rangeEntity = null;
			rangeEntity.Put();
		}
		if (!_preview && maxCenterRange > 0f)
		{
			BattleSceneEntityView rangeEntity2 = (_rangeEntity = ManagerCenter.Entity.Get(PathConstant.GetSkillSelectPath("SkillRange"), 5) as BattleSceneEntityView);
			EntityLoadState entityLoadState = await rangeEntity2.Load();
			if ((object)trans != loadRoot || _rangeEntity != rangeEntity2)
			{
				return;
			}
			if (entityLoadState == EntityLoadState.Error)
			{
				_rangeEntity = null;
				return;
			}
			_rangeEntity.transform.SetParent(Singleton<BattleManager>.Instance.ctrl.sceneCtrl.targetSelect);
			ExCircleRegion component = _rangeEntity.gameObject.GetComponent<ExCircleRegion>();
			if (component != null)
			{
				component.Radius = maxCenterRange;
			}
			UnitViewComponent component2 = _handler.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
			_rangeEntity.transform.localPosition = component2.position;
			_rangeEntity.gameObject.SetActive(value: true);
		}
		Refresh(_indicatorDir);
		_isLoaded = true;
	}

	[AsyncStateMachine(typeof(_003CLoadIndicator_003Ed__34))]
	private UniTask<EntityLoadState> LoadIndicator(TargetSelectIndicator indicator)
	{
		_003CLoadIndicator_003Ed__34 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.indicator = indicator;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Refresh(Vector3 direction)
	{
		_indicatorDir = direction;
		if (_handler == null)
		{
			return;
		}
		UnitViewComponent component = _handler.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		if (component == null)
		{
			return;
		}
		if (trans != null)
		{
			trans.localPosition = component.position + direction * maxCenterRange;
			if (direction != Vector3.zero)
			{
				trans.rotation = Quaternion.LookRotation(direction);
			}
		}
		if (_rangeEntity?.transform != null)
		{
			_rangeEntity.transform.localPosition = component.position;
		}
		foreach (TargetSelectIndicator entry in _entries)
		{
			RefreshIndicator(entry);
		}
	}

	private void RefreshIndicator(TargetSelectIndicator indicator)
	{
		if (indicator?.entity?.gameObject == null || indicator.select == null || _handler == null)
		{
			return;
		}
		UnitViewComponent component = _handler.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		if (component == null)
		{
			return;
		}
		if (_preview)
		{
			RefreshPreviewIndicator(indicator, component);
			return;
		}
		TargetSelectIndicator targetSelectIndicator = indicator;
		if (targetSelectIndicator.collisionCondition == null)
		{
			targetSelectIndicator.collisionCondition = (UnitView comp) => CheckCollisionCondition(comp, indicator.select);
		}
		indicator.entity.transform.SetParent(Singleton<BattleManager>.Instance.ctrl.sceneCtrl.targetSelect);
		TargetSelectConfig targetSelectConfig = indicator.select;
		ETargetRelation targetRelation = (ETargetRelation)targetSelectConfig.targetRelation;
		bool flag = targetSelectConfig.type != 12 && targetRelation == ETargetRelation.Enemy && _handler.GetCustomProperty<int>(ECustomProperty.Jibe) > 0;
		if (flag)
		{
			flag = Singleton<BattleManager>.Instance.ctrl.data.GetUnitByRelation(_handler, ETargetRelation.Enemy).Exists((UnitView unit) =>
			{
				CustomPropertyViewComponent component3 = unit.GetComponent<CustomPropertyViewComponent>(ETComponentType.CustomPropertyViewComponent);
				return unit.unitType != EUnitType.Totem && !unit.IsDead() && component3 != null && component3.GetProperty<int>(ECustomProperty.JibeMaker) > 0;
			});
		}
		Vector3 vector = _indicatorDir;
		Vector3 position = component.position;
		switch ((ETargetSelectType)targetSelectConfig.type)
		{
		case ETargetSelectType.Circle:
		case ETargetSelectType.Fan:
		case ETargetSelectType.Cub:
		case ETargetSelectType.SelfCircle:
		case ETargetSelectType.FanRing:
		{
			Vector3 vector4 = component.position + vector * indicator.centerRange;
			if (flag)
			{
				float num4;
				if (indicator.centerRange > 0f)
				{
					num4 = indicator.centerRange;
				}
				else if (targetSelectConfig.customConfig is TargetSelect_Cub_ConfigData targetSelect_Cub_ConfigData)
				{
					num4 = new LFloat(isUseRawVal: true, targetSelect_Cub_ConfigData.length).ToFloat();
				}
				else if (targetSelectConfig.customConfig is TargetSelect_Circle_ConfigData targetSelect_Circle_ConfigData)
				{
					num4 = new LFloat(isUseRawVal: true, targetSelect_Circle_ConfigData.radius).ToFloat();
				}
				else if (targetSelectConfig.customConfig is TargetSelect_Fan_ConfigData targetSelect_Fan_ConfigData)
				{
					num4 = new LFloat(isUseRawVal: true, targetSelect_Fan_ConfigData.radius).ToFloat();
				}
				else
				{
					num4 = ((targetSelectConfig.customConfig is TargetSelect_FanRing_ConfigData targetSelect_FanRing_ConfigData) ? new LFloat(isUseRawVal: true, targetSelect_FanRing_ConfigData.outerRadius).ToFloat() : 0f);
				}
				UnitView unitView3 = null;
				float num5 = -1f;
				List<UnitView> unitByRelation2 = Singleton<BattleManager>.Instance.ctrl.data.GetUnitByRelation(_handler, targetRelation);
				for (int num6 = 0; num6 < unitByRelation2.Count; num6++)
				{
					UnitView unitView4 = unitByRelation2.get_Item(num6);
					if (unitView4.IsDead() || unitView4.unitType == EUnitType.Totem || unitView4.GetCustomProperty<int>(ECustomProperty.ForbidSelect) > 0 || unitView4.GetCustomProperty<int>(ECustomProperty.JibeMaker) <= 0)
					{
						continue;
					}
					Vector3 vector5 = ((unitView4 == _handler) ? component.position : unitView4.pos.ToVector3XZ());
					float num7 = num4 + unitView4.radius;
					if (!((vector5 - component.position).sqrMagnitude > num7 * num7))
					{
						float sqrMagnitude2 = (vector5 - vector4).sqrMagnitude;
						if (num5 <= 0f || sqrMagnitude2 < num5)
						{
							num5 = sqrMagnitude2;
							unitView3 = unitView4;
						}
					}
				}
				bool flag2 = unitView3 != null;
				if (flag2 && num4 > 0f)
				{
					vector = (unitView3.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).position - component.position) / num4;
				}
				if (indicator.entity.comp is ExRegionBase exRegionBase)
				{
					exRegionBase.ShowTargetPoint(isShow: true);
					exRegionBase.ShowIndicator(flag2);
					exRegionBase.inputTarget = vector4;
				}
				flag = !flag2;
			}
			if (vector != Vector3.zero)
			{
				if (targetSelectConfig.customConfig is TargetSelect_Cub_ConfigData { back: not false })
				{
					vector = -vector;
				}
				position += vector * indicator.centerRange;
				indicator.transform.rotation = Quaternion.LookRotation(vector);
			}
			indicator.transform.localPosition = position;
			if (flag)
			{
				SelectionViewComponent.ClearCollisionSelection(indicator.collisionID, indicator.prevHits, indicator.currHits);
				if (indicator.collisionID != 0 && _collisionCtrl != null)
				{
					_collisionCtrl.RemoveTempCollision(indicator.collisionID);
					indicator.collisionID = 0;
				}
			}
			else
			{
				int collisionID = indicator.collisionID;
				_collisionCtrl?.RefreshIndicatorCollision(_handler, targetSelectConfig, indicator.transform.localPosition, indicator.transform.forward, indicator.entity, indicator.collisionCondition, ref indicator.collisionID);
				if (collisionID != indicator.collisionID)
				{
					SelectionViewComponent.ClearCollisionSelection(collisionID, indicator.prevHits, indicator.currHits);
				}
			}
			break;
		}
		case ETargetSelectType.InputUnit:
		{
			if (vector != Vector3.zero)
			{
				indicator.transform.rotation = Quaternion.LookRotation(vector);
			}
			indicator.transform.localPosition = position;
			if (!(indicator.entity.comp is ExLineToUnitRegion exLineToUnitRegion))
			{
				break;
			}
			Vector3 vector2 = exLineToUnitRegion.maxLength * vector + exLineToUnitRegion.transform.position;
			UnitView unitView = null;
			float num = -1f;
			List<UnitView> unitByRelation = Singleton<BattleManager>.Instance.ctrl.data.GetUnitByRelation(_handler, targetRelation);
			for (int num2 = 0; num2 < unitByRelation.Count; num2++)
			{
				UnitView unitView2 = unitByRelation.get_Item(num2);
				if (unitView2.IsDead() || unitView2.unitType == EUnitType.Totem || unitView2.GetCustomProperty<int>(ECustomProperty.ForbidSelect) > 0 || (flag && unitView2.GetCustomProperty<int>(ECustomProperty.JibeMaker) <= 0))
				{
					continue;
				}
				Vector3 vector3 = ((unitView2 == _handler) ? component.position : unitView2.pos.ToVector3XZ());
				float num3 = exLineToUnitRegion.maxLength + unitView2.radius;
				if (!((vector3 - component.position).sqrMagnitude > num3 * num3))
				{
					float sqrMagnitude = (vector3 - vector2).sqrMagnitude;
					if (num <= 0f || sqrMagnitude < num)
					{
						num = sqrMagnitude;
						unitView = unitView2;
					}
				}
			}
			if (unitView != null)
			{
				BattleViewBindPointComponent component2 = unitView.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
				exLineToUnitRegion.LockTarget(component2.GetBindPoint(4));
			}
			else
			{
				exLineToUnitRegion.LockTarget(null);
			}
			exLineToUnitRegion.LineTarget(vector);
			indicator.SetSelectedUnit(unitView, _handler.teamIndex);
			break;
		}
		}
	}

	private void RefreshPreviewIndicator(TargetSelectIndicator indicator, UnitViewComponent view)
	{
		TargetSelectConfig select = indicator.select;
		indicator.entity.transform.SetParent(Singleton<BattleManager>.Instance.ctrl.sceneCtrl.targetSelect);
		TargetSelectIndicatorUtility.GetPreviewPose(select, _previewCastPosition, _previewPosition, _indicatorDir, out var position, out var forward);
		indicator.transform.position = position;
		indicator.transform.rotation = Quaternion.LookRotation(forward);
		if (select.type == 1)
		{
			if (indicator.entity.comp is ExLineToUnitRegion exLineToUnitRegion)
			{
				exLineToUnitRegion.LockTarget((_previewTarget?.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent))?.GetBindPoint(4));
				exLineToUnitRegion.LineTarget(_indicatorDir);
				indicator.SetSelectedUnit(_previewTarget, _handler.teamIndex);
			}
			return;
		}
		if (indicator.entity.comp is ExRegionBase exRegionBase)
		{
			exRegionBase.ShowTargetPoint(isShow: false);
			exRegionBase.ShowIndicator(isShow: true);
		}
		if (indicator.collisionCondition == null)
		{
			indicator.collisionCondition = (UnitView unit) => !unit.disposed && unit.unitType != EUnitType.Totem && CheckCollisionCondition(unit, select) && (unit.GetComponent<CustomPropertyViewComponent>(ETComponentType.CustomPropertyViewComponent)?.GetProperty<int>(ECustomProperty.ForbidSelect) ?? 0) <= 0 && (!(select.customConfig is TargetSelect_Circle_ConfigData { excludeInputUnit: not false }) || unit != _previewTarget);
		}
		int collisionID = indicator.collisionID;
		_collisionCtrl?.RefreshIndicatorCollision(_handler, select, position, forward, indicator.entity, indicator.collisionCondition, ref indicator.collisionID);
		if (collisionID != indicator.collisionID)
		{
			SelectionViewComponent.ClearCollisionSelection(collisionID, indicator.prevHits, indicator.currHits);
		}
	}

	private bool CheckCollisionCondition(UnitView unit, TargetSelectConfig select)
	{
		if (unit.GetComponent<DeadViewComponent>(ETComponentType.DeadViewComponent) != null || select == null)
		{
			return false;
		}
		ETargetRelation targetRelation = (ETargetRelation)select.targetRelation;
		if (targetRelation == ETargetRelation.None)
		{
			return true;
		}
		if (_handler != unit)
		{
			ETargetRelation eTargetRelation = BattleUtil.CheckTeamRelation(_handler.teamIndex, unit.teamIndex);
			return (targetRelation & eTargetRelation) > ETargetRelation.None;
		}
		return (targetRelation & ETargetRelation.Self) > ETargetRelation.None;
	}
}
