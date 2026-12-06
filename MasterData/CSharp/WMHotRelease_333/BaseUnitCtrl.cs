using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BaseUnitCtrl : HotBehaviour, IUndo
{
	private SkillController _skillCtrl;

	protected SelectGridManager _selectGrids;

	protected BFTipDisplayCtrl _tipCtrl;

	protected UnitStatusTipCtrl _statusTipCtrl;

	private AttackTimelineSelect _attackTimelineSelect;

	protected bool _inited;

	protected BaseAI _currentAI;

	protected BaseAI _originAI;

	private List<GridVector> _path;

	private int _pathGridIndex;

	private List<BaseUnitCtrl> _canAttackRecord = new List<BaseUnitCtrl>();

	private List<int> _litRecord = new List<int>();

	private List<int> _canBeAttacked = new List<int>();

	private List<int> _canBeAttackedRightNow = new List<int>();

	private List<int> _canBeSkillSelectedList = new List<int>();

	private List<int> _lastCanBeSkillSelected = new List<int>();

	private bool _copyCanbeSkillSeleced;

	private int _lineId;

	private bool _dead;

	private List<Dictionary<string, object>> _record = new List<Dictionary<string, object>>();

	public BaseUnitView view { get; protected set; }

	public BaseUnitModel model { get; protected set; }

	public SkillController skillCtrl
	{
		[CompilerGenerated]
		get
		{
			return _skillCtrl;
		}
	}

	public BaseBuffContainer BuffContainer { get; protected set; }

	public BaseAI UnitAI => _currentAI;

	public BaseAI OriginAI => _originAI;

	public BFTipDisplayCtrl tipCtrl
	{
		[CompilerGenerated]
		get
		{
			return _tipCtrl;
		}
	}

	public UnitStatusTipCtrl statusTipCtrl
	{
		[CompilerGenerated]
		get
		{
			return _statusTipCtrl;
		}
	}

	public AttackTimelineSelect attackTimelineSelect
	{
		[CompilerGenerated]
		get
		{
			return _attackTimelineSelect;
		}
	}

	public GridVector CurPathGrid
	{
		get
		{
			if (_path.Count > _pathGridIndex)
			{
				return _path.get_Item(_pathGridIndex);
			}
			return model.OriginPos;
		}
	}

	public GridVector LastPathGrid
	{
		get
		{
			int num = _pathGridIndex - 1;
			if (num >= 0 && _path.Count > num)
			{
				return _path.get_Item(num);
			}
			return model.OriginPos;
		}
	}

	public int lineId
	{
		[CompilerGenerated]
		get
		{
			return _lineId;
		}
	}

	public void Init(Transform parent, BaseUnitModel model)
	{
		UndoCtrl.inst.Add(this, UndoPriority.High);
		if (!_inited)
		{
			_inited = true;
			_selectGrids = MapCtrl.inst.selectGrids;
			Common.Assert(parent != null);
			transform.SetParent(parent);
			this.model = model;
			view = gameObject.RequireHotComponent<BaseUnitView>();
			view.Init(this, model);
			ResetGameObjectName();
			GameAudioManger.Inst.LoadCharBattleSound(this.model);
			_skillCtrl = new SkillController(this);
			BuffContainer = new BaseBuffContainer();
			_currentAI = BaseAI.GetAI(model.aiType, this);
			_originAI = _currentAI;
			if (BattleAutoCtrl.inst.isAutoOnUI)
			{
				ChangeAI(BattleAutoCtrl.GetAutoAI(model));
			}
			if (MapCtrl.inst.mapData.battleMode == BattleMode.EnemyEscape && !UnitForcesManager.Inst.IsPlayerFriend(model.unitForce) && UnitAI is EnemyBaseAI enemyBaseAI)
			{
				enemyBaseAI.EnableEscapeFirst(MapGridLayout.inst.enemyEscapeGrids, MapGridLayout.inst.enemyEscapeParams);
			}
			if (UnitAI is EnemyBaseAI enemyBaseAI2)
			{
				enemyBaseAI2.firstTargetForcesData = model.targetUnitForces;
				enemyBaseAI2.attackTendency = model.attackTendency;
				enemyBaseAI2.delaySwitchToAttack = model.delaySwitchToAttack;
				enemyBaseAI2.isEnableCounter = model.isEnableCounter;
				enemyBaseAI2.counterGroupId = model.counterGroupdId;
			}
			view.ChangeFaceTo(model.faceTo);
			_tipCtrl = gameObject.AddHotComponent<BFTipDisplayCtrl>();
			_tipCtrl.Init(transform, view);
			_attackTimelineSelect = new AttackTimelineSelect(this);
		}
	}

	public void InitStatusTip()
	{
	}

	public void InitOnMapLoadFinished(bool hideBloodBar = true)
	{
		view.InitBloodBar(hideBloodBar);
		InitStatusTip();
	}

	public void InitForBirthInFighting(PerformData performData)
	{
		InitOnMapLoadFinished();
		InitOnStartBattle(performData);
	}

	public virtual void InitOnStartBattle(PerformData performData)
	{
		skillCtrl.OnBattleStart(performData);
		if (model.ActiveSkill != null)
		{
			foreach (SkillInfo item in model.ActiveSkill)
			{
				int iD = item.ID;
				skillCtrl.GetActiveSkill(iD).CDCtrl.OnBattleStart();
			}
		}
		if (model.CommandSkill != null)
		{
			int iD2 = model.CommandSkill.ID;
			skillCtrl.GetActiveSkill(iD2).CDCtrl.OnBattleStart();
		}
	}

	public void OnEnterBattle(CallBackVoid onEnterFinished)
	{
		BattleEventParam.BattleRoleEnterEvtPerformParam.DynamicId = model.dynamicId;
		BattleEventParam.BattleRoleEnterEvtPerformParam.Force = model.unitForce;
		BattleEventParam.BattleRoleEnterEvtPerformParam.CardId = model.cardId;
		BattleEventSystem.Inst.DispatchEvent(118, BattleEventParam.BattleRoleEnterEvtPerformParam);
		model.OnEnterBattle();
		view.OnEnterBattle(onEnterFinished);
	}

	protected void ResetGameObjectName()
	{
		if (WMUtilPlatform.IsEditor)
		{
			GameObject gameObject = base.gameObject;
			string name = gameObject.name;
			gameObject.name = name + "_" + model.ModelName + "_" + model.Name + "_" + model.dynamicId;
		}
	}

	public void OnDead()
	{
		_dead = true;
		view.HideAll();
	}

	public void DestroySelf()
	{
		this.RemoveUndo();
		view.RemoveUndo();
		model.RemoveUndo();
		_dead = true;
		skillCtrl?.OnClear();
		BuffContainer.OnDestroy();
		UnitAI?.DestroyAI();
		if (model.dontClear)
		{
			view.DestroyBloodBar();
			return;
		}
		view.OnViewHide(() =>
		{
			Object.Destroy(gameObject);
		}, destroy: true);
	}

	public void ModifyUnitForces(UnitForcesData unitForcesData)
	{
		if (unitForcesData.CanOperate)
		{
			if (_currentAI.AIType != AIType.BaseAI)
			{
				_currentAI = BaseAI.GetAI(AIType.BaseAI, this);
				_originAI = _currentAI;
			}
		}
		else if (_currentAI.AIType != AIType.BaseAI)
		{
			_currentAI = BaseAI.GetAI(AIType.EnemyAI_Normal, this);
			_originAI = _currentAI;
		}
		model.ModifyUnitForces(unitForcesData);
		view.RefreshOnModifyUnitForces();
	}

	public void RevertUnitForces()
	{
		model.RevertUnitForces();
		view.RefreshOnModifyUnitForces();
	}

	public void ChangeAI(AIType type)
	{
		SelfPropelledArtilleryMode sPGMode = SelfPropelledArtilleryMode.Move;
		bool flag = false;
		if (_currentAI is ISPGMode)
		{
			flag = true;
			ISPGMode iSPGMode = _currentAI as ISPGMode;
			sPGMode = iSPGMode.GetSPGMode();
		}
		AIState state = UnitAI.State;
		bool alreadyActed = _currentAI.AlreadyActed;
		_currentAI = BaseAI.GetAI(type, this, alreadyActed);
		_currentAI.UpdateAlreadyActedSign(alreadyActed);
		_currentAI.SetNextState(AIEventParam.GetSetAIStateParam(state));
		if (flag && _currentAI is ISPGMode iSPGMode2)
		{
			iSPGMode2.SetSPGMode(sPGMode);
		}
	}

	public void RevertAI()
	{
		SelfPropelledArtilleryMode sPGMode = SelfPropelledArtilleryMode.Move;
		bool flag = false;
		if (_currentAI is ISPGMode)
		{
			flag = true;
			ISPGMode iSPGMode = _currentAI as ISPGMode;
			sPGMode = iSPGMode.GetSPGMode();
		}
		bool alreadyActed = _currentAI.AlreadyActed;
		_currentAI = _originAI;
		_currentAI.UpdateAlreadyActedSign(alreadyActed);
		if (flag && _currentAI is ISPGMode iSPGMode2)
		{
			iSPGMode2.SetSPGMode(sPGMode);
		}
	}

	public void ChangeToAICtrl()
	{
		model.unitForcesData.UpdateCtrlType(UnitCtrlType.AI);
	}

	public void RevertCtrlType()
	{
		model.unitForcesData.RevertCtrlType();
	}

	public bool CurGridIsFirstPathGrid()
	{
		return _pathGridIndex == 0;
	}

	public void NextPathGrid()
	{
		_pathGridIndex++;
	}

	public void MoveToPos(GridVector startPos, GridVector endPos, CallbackVoid onCompleted)
	{
		List<GridVector> list = (_path = GridPathHelper.FindPath(this, startPos, endPos, 0));
		_pathGridIndex = 0;
		if (list == null || list.Count == 0)
		{
			onCompleted?.Invoke();
			return;
		}
		view.ShowMoveEffect();
		view.MoveToPos(onCompleted, endPos);
	}

	public GridVector AutoFindWalkablePosToTarget(GridVector targetPos)
	{
		List<GridVector> list = GridPathHelper.FindPath(this, model.pos, targetPos, 0);
		if (list.Count == 0)
		{
			list = GridPathHelper.FindPathIgnoreUnit(this, model.pos, targetPos, 0);
			if (list.Count == 0)
			{
				return model.pos;
			}
		}
		int num = Mathf.Min(model.MoveValue, list.Count);
		if (num == 0)
		{
			return model.pos;
		}
		int num2 = -1;
		for (int i = 0; i < num; i++)
		{
			if (model.curWalkablePos.ContainsGridVector(list.get_Item(i)))
			{
				num2 = i;
			}
		}
		if (num2 >= 0)
		{
			return list.get_Item(num2);
		}
		if (model.curWalkablePos.Count > 0)
		{
			if (model.OriginPos.ManhattanDistanceTo(targetPos) == 1)
			{
				return model.OriginPos;
			}
			return model.curWalkablePos.FindNearestPos(targetPos);
		}
		return model.OriginPos;
	}

	public void VirtualMove(GridVector targetPos)
	{
		List<GridVector> path = GridPathHelper.FindPathInWalkableGrids(model.curWalkablePosBeforFindPath, this, model.pos, targetPos);
		_path = path;
		_pathGridIndex = 0;
		VirtualChangeFaceTo(targetPos);
		view.ShowMoveEffect();
		model.UpdatePosition(targetPos);
		view.MoveToPosVirtual(model.pos, () =>
		{
			UnitAI.SetAIStateEvent(AIStateEventType.VirtualMoveEnd, null);
		});
	}

	public void TeleportToTarget(GridVector targetPos)
	{
		view.UpdatePosition(MapCtrl.ToWorldPosWithHeight(targetPos));
		model.UpdatePosition(targetPos);
		view.PlayAnim(AnimState.start);
		view.ShowBirthEffect();
	}

	public void SetPosTeleportEnd()
	{
		model.UpdateOriginPosition();
		model.UpdateOriginFaceTo();
	}

	public void RevertPosAndFaceToOrigin()
	{
		model.ReevertToOriginFace();
		model.ChangeFaceTo(model.OriginFaceTo);
		view.ChangeFaceTo(model.OriginFaceTo);
		model.RevertToOriginPosition();
		Vector3 targetPos = MapCtrl.ToWorldPosWithHeight(model.OriginPos - model.corePos);
		view.UpdatePosition(targetPos);
	}

	public void Remove(bool needDestroy = false)
	{
		MapLightCtrl.inst.LightOffForRole(quickly: true);
		UnitManager.Inst.Remove(model.dynamicId, needDestroy);
		BattleMask.inst.CancelPrepareDark(view);
	}

	public void OnSyncBeDamaged(int casterId, int damageHp, DamageType damageType, bool isImmune, bool isCombo, DamageValueAnimType damageValueAnimType, DamageFireCtrlType damageFireCtrlType)
	{
		tipCtrl.Show(damageHp * -1, isCombo, damageValueAnimType, damageType, isImmune, damageFireCtrlType);
		BattleStatisticsCtrl.Inst.OnDamage(this, casterId, damageHp, damageType);
		BattleStarManager.Inst?.OnDamage(this, damageHp);
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(casterId);
		view.OnViewBeAttacked(unitCtrl, damageHp);
		GameAudioManger.Inst.PlayBattleSoundEffect(BattleSoundEffectType.BeHit, (int)model.ArmySoldier);
	}

	public void ChangeFaceToByTarget(BaseUnitCtrl target)
	{
		if (!(target == null))
		{
			ChangeFaceToByTargetPos(target.model.pos);
		}
	}

	public void ChangeFaceToByTargetPos(GridVector targetPos)
	{
		if (model.pos.x != targetPos.x)
		{
			ChangeFaceTo((model.pos.x > targetPos.x) ? FaceTo.Left : FaceTo.Right);
		}
	}

	public void ChangeFaceTo(FaceTo faceTo)
	{
		model.ChangeFaceTo(faceTo);
		view.ChangeFaceTo(faceTo);
	}

	private void VirtualChangeFaceTo(GridVector pos)
	{
		if (model.faceTo == FaceTo.Right)
		{
			FaceTo faceTo = ((pos.x < model.pos.x) ? FaceTo.Left : FaceTo.Right);
			model.ChangeFaceTo(faceTo);
			view.ChangeFaceTo(faceTo);
		}
		else
		{
			FaceTo faceTo2 = ((pos.x <= model.pos.x) ? FaceTo.Left : FaceTo.Right);
			model.ChangeFaceTo(faceTo2);
			view.ChangeFaceTo(faceTo2);
		}
	}

	public void EntryToRest()
	{
		view.EntryRest();
	}

	public void EntryNewRound()
	{
		view.EntryNewRound();
	}

	public void OnReady()
	{
		model.isForceMoveByIce = false;
	}

	public void ShowSelectGrids(bool needSearchTarget)
	{
		needSearchTarget = needSearchTarget && !model.AttackDisabled;
		_selectGrids.RecycleAll();
		BattleMask.inst.PrepareDark(MapCtrl.inst);
		if (model.unitForcesData.CanOperate && !UnitAI.AlreadyActed)
		{
			model.UpdateClickState(canClick: false);
		}
		model.RefreshAllWalkAndAttackPos();
		GridOnShowSelectGrids();
		_selectGrids.ShowGrids(model.curWalkablePosForShow, model.OriginPos, MapGridType.Walkable);
		_selectGrids.ShowGrids(model.attackablePosForShow, model.OriginPos, MapGridType.Attackable);
		_selectGrids.ShowBoundary(MapGridType.Walkable);
		if (!model.CanTurn && needSearchTarget)
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchWillAttackTargets(model);
			foreach (KeyValuePair<int, BaseUnitCtrl> item in dictionary)
			{
				item.Value.MarkCanBeAttacked(item.Key);
			}
		}
		if (needSearchTarget)
		{
			Dictionary<int, BaseUnitCtrl> dictionary2 = FindTargetHelper.SearchAttackTargets(model);
			foreach (KeyValuePair<int, BaseUnitCtrl> item2 in dictionary2)
			{
				item2.Value.MarkCanBeAttacked(item2.Key);
				item2.Value.MarkCanBeAttackRightNow(this, item2.Key);
			}
		}
		RefreshSetCannotAttackSign();
	}

	public void RefreshSetCannotAttackSign()
	{
		List<GridVector> curAllMainAttackPos = model.curAllMainAttackPos;
		GridVector pos = model.pos;
		_canAttackRecord.Clear();
		List<GridVector> curWalkablePos = model.curWalkablePos;
		MapGridLayout inst = MapGridLayout.inst;
		int count = curAllMainAttackPos.Count;
		for (int i = 0; i < count; i++)
		{
			GridVector gridVector = curAllMainAttackPos.get_Item(i);
			MapGridItemCtrl byPos = inst.GetByPos(gridVector);
			if (byPos == null || !byPos.hasUnit || byPos.curUnit == model)
			{
				continue;
			}
			BaseUnitModel curUnit = byPos.curUnit;
			if (curUnit.IsDead || !UnitForcesManager.Inst.IsEnemy(model.unitForce, curUnit.unitForce))
			{
				continue;
			}
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(curUnit.dynamicId);
			if (!WeaponSelectAndAttackHelper.IsWeaponTarget(model, curUnit, attackBack: false))
			{
				if (!_canAttackRecord.Contains(unitCtrl))
				{
					unitCtrl.CannotBeAttacked();
				}
			}
			else if (FindTargetHelper.NeedCheckBlock(model, curUnit, useMainWeapon: true))
			{
				if (_canAttackRecord.Contains(unitCtrl))
				{
					continue;
				}
				bool flag = true;
				for (int j = 0; j < curWalkablePos.Count; j++)
				{
					if (!FindTargetHelper.IsAttackBlock(model, curWalkablePos.get_Item(j), gridVector, useMainWeapon: true))
					{
						_canAttackRecord.Add(unitCtrl);
						flag = false;
						break;
					}
				}
				if (flag)
				{
					unitCtrl.CannotBeAttacked();
				}
			}
			else
			{
				_canAttackRecord.Add(unitCtrl);
				unitCtrl.ResetCannotBeAttackedSign();
			}
		}
	}

	private void GridOnShowSelectGrids(List<GridVector> inputLitPos = null)
	{
		UnitManager.Inst.SetAllUnitsHpBarState(show: false, model.dynamicId);
		_litRecord.Clear();
		List<GridVector> list = inputLitPos;
		if (list == null)
		{
			list = new List<GridVector>();
			list.AddRange(model.curWalkablePosForShow);
			list.AddRange(model.attackablePosForShow);
		}
		if (MapCtrl.inst.hasFOW)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (BattleFogOfWarLogic.inst.IsInFOW(list.get_Item(num)))
				{
					list.RemoveAt(num);
				}
			}
		}
		List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(0);
		for (int i = 0; i < gridsByAreaId.Count; i++)
		{
			MapGridItemCtrl mapGridItemCtrl = gridsByAreaId.get_Item(i);
			if (!list.ContainsGridVector(mapGridItemCtrl.gridPos))
			{
				BattleMask.inst.PrepareDark(mapGridItemCtrl);
				if (mapGridItemCtrl.block != null)
				{
					BattleMask.inst.PrepareDark(mapGridItemCtrl.block.view);
				}
			}
			if (!mapGridItemCtrl.hasUnit || mapGridItemCtrl.curUnit.dynamicId == model.dynamicId)
			{
				continue;
			}
			int dynamicId = mapGridItemCtrl.curUnit.dynamicId;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId);
			if (!_litRecord.Contains(dynamicId) && !(unitCtrl == null))
			{
				if (list.ContainsGridVector(mapGridItemCtrl.gridPos) && WeaponSelectAndAttackHelper.IsCanAttackEnemy(model, mapGridItemCtrl.curUnit, attackBack: false))
				{
					unitCtrl.view.ShowSelectLit();
					_litRecord.Add(dynamicId);
					BattleMask.inst.CancelPrepareDark(unitCtrl.view);
				}
				else
				{
					BattleMask.inst.PrepareDark(unitCtrl.view);
				}
			}
		}
		BattleMask.inst.BakeWithActor(view);
	}

	public void ShowWalkableGrids()
	{
		_selectGrids.RecycleAll();
		BattleMask.inst.PrepareDark(MapCtrl.inst);
		if (model.unitForcesData.CanOperate && !UnitAI.AlreadyActed)
		{
			model.UpdateClickState(canClick: false);
		}
		model.RefreshAllWalkAndAttackPos();
		GridOnShowSelectGrids(model.curWalkablePosForShow);
		_selectGrids.ShowGrids(model.curWalkablePosForShow, model.OriginPos, MapGridType.Walkable);
		_selectGrids.ShowBoundary(MapGridType.Walkable);
	}

	public void ShowMainAttackRange()
	{
		ShowAttackRange(main: true);
	}

	public void ShowSecondAttackRange()
	{
		ShowAttackRange(main: false);
	}

	private void ShowAttackRange(bool main)
	{
		_selectGrids.RecycleAll();
		List<GridVector> list = new List<GridVector>();
		if (main)
		{
			list.AddRange(model.mainWeaponAttackPosOffset);
		}
		else
		{
			list.AddRange(model.secondWeaponAttackPosOffset);
		}
		GridVector pos = model.pos;
		list.OffsetPositive(pos);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(list.get_Item(num));
			if (!MapGridItemCtrl.CheckIsAttackablePos(byPos))
			{
				list.RemoveAt(num);
			}
			else if (byPos.hasUnit && UnitForcesManager.Inst.IsEnemy(model.unitForce, byPos.curUnit.unitForce) && !WeaponSelectAndAttackHelper.IsWeaponTarget(model, byPos.curUnit, attackBack: false))
			{
				UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId).CannotBeAttacked();
				list.RemoveAt(num);
			}
			else if (FindTargetHelper.IsAttackBlock(model, pos, list.get_Item(num), main))
			{
				list.RemoveAt(num);
				if (byPos.hasUnit && byPos.curUnit != model)
				{
					UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId).CannotBeAttacked();
				}
			}
		}
		GridOnShowSelectGrids(list);
		_selectGrids.ShowGrids(list, model.pos, MapGridType.Attackable);
		if (model.AttackDisabled)
		{
			return;
		}
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(model, main);
		foreach (KeyValuePair<int, BaseUnitCtrl> item in dictionary)
		{
			item.Value.MarkCanBeAttacked(item.Key);
			item.Value.MarkCanBeAttackRightNow(this, item.Key);
		}
	}

	public void ShowWalkableAndAttackRange(bool main = true)
	{
		_selectGrids.RecycleAll();
		BattleMask.inst.PrepareDark(MapCtrl.inst);
		if (model.unitForcesData.CanOperate && !UnitAI.AlreadyActed)
		{
			model.UpdateClickState(canClick: false);
		}
		model.RefreshAllWalkAndAttackPos();
		List<GridVector> list = new List<GridVector>();
		list.AddRange(model.curWalkablePosForShow);
		_selectGrids.ShowGrids(list, model.OriginPos, MapGridType.Walkable);
		_selectGrids.ShowBoundary(MapGridType.Walkable);
		List<GridVector> list2 = new List<GridVector>();
		if (main)
		{
			list2.AddRange(model.mainWeaponAttackPosOffset);
		}
		else
		{
			list2.AddRange(model.secondWeaponAttackPosOffset);
		}
		GridVector pos = model.pos;
		list2.OffsetPositive(pos);
		for (int num = list2.Count - 1; num >= 0; num--)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(list2.get_Item(num));
			if (!MapGridItemCtrl.CheckIsAttackablePos(byPos))
			{
				list2.RemoveAt(num);
			}
			else if (byPos.hasUnit && !UnitForcesManager.Inst.IsEnemy(model.unitForce, byPos.curUnit.unitForce))
			{
				list2.RemoveAt(num);
			}
			else if (byPos.hasUnit && UnitForcesManager.Inst.IsEnemy(model.unitForce, byPos.curUnit.unitForce) && !WeaponSelectAndAttackHelper.IsWeaponTarget(model, byPos.curUnit, attackBack: false))
			{
				UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId).CannotBeAttacked();
				list2.RemoveAt(num);
			}
			else if (FindTargetHelper.IsAttackBlock(model, pos, list2.get_Item(num), main))
			{
				list2.RemoveAt(num);
				if (byPos.hasUnit && byPos.curUnit != model)
				{
					UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId).CannotBeAttacked();
				}
			}
		}
		list2.Except(list);
		_selectGrids.ShowGrids(list2, model.pos, MapGridType.Attackable);
		if (!model.AttackDisabled)
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(model, main);
			foreach (KeyValuePair<int, BaseUnitCtrl> item in dictionary)
			{
				item.Value.MarkCanBeAttacked(item.Key);
				item.Value.MarkCanBeAttackRightNow(this, item.Key);
			}
		}
		list2.AddUnique(list);
		GridOnShowSelectGrids(list2);
	}

	public void ShowRepairSelectGrids()
	{
		_selectGrids.RecycleAll();
		BattleMask.inst.PrepareDark(MapCtrl.inst);
		if (model.unitForcesData.CanOperate && !UnitAI.AlreadyActed)
		{
			model.UpdateClickState(canClick: false);
		}
		model.RefreshAllWalkAndAttackPos();
		GridOnShowSelectGrids();
		_selectGrids.ShowGrids(model.curWalkablePosForShow, model.OriginPos, MapGridType.Walkable);
		_selectGrids.ShowGrids(model.attackablePosForShow, model.OriginPos, MapGridType.Repair);
		_selectGrids.ShowBoundary(MapGridType.Walkable);
		if (!model.CanTurn)
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchWillRepairTargets(model);
			foreach (KeyValuePair<int, BaseUnitCtrl> item in dictionary)
			{
				item.Value.MarkCanBeAttacked(item.Key);
			}
		}
		Dictionary<int, BaseUnitCtrl> dictionary2 = FindTargetHelper.SearchRepairTargets(model);
		foreach (KeyValuePair<int, BaseUnitCtrl> item2 in dictionary2)
		{
			item2.Value.MarkCanBeAttacked(item2.Key);
			item2.Value.MarkCanBeAttackRightNow(this, item2.Key);
		}
	}

	public void HideSelectGrids()
	{
		_selectGrids.RecycleAll();
	}

	public List<GridVector> ShowSkillRange(SkillInfo skillInfo)
	{
		view.SetDefaultIndicatorDir();
		return SkillIndicator.ShowSkillRange(this, skillInfo, model.curIndicatorDir);
	}

	public List<GridVector> RefreshSkillRange(SkillInfo skillInfo, IndicatorDir dir)
	{
		return SkillIndicator.ShowSkillRange(this, skillInfo, dir);
	}

	public bool CanBeAttacked(GridVector grid)
	{
		return _canBeAttacked.Contains(grid.ToInt());
	}

	public bool CanBeAttackedRightNow(GridVector grid)
	{
		return _canBeAttackedRightNow.Contains(grid.ToInt());
	}

	public bool CanBeSkillSelected(GridVector grid)
	{
		return _canBeSkillSelectedList.Contains(grid.ToInt());
	}

	public void MarkCanBeAttacked(int gridInt)
	{
		UnitSignCtrl.inst.AddCanBeAttackedUnit(this);
		_canBeAttacked.Add(gridInt);
	}

	public void MarkCanBeAttackRightNow(BaseUnitCtrl attacker, int gridInt)
	{
		if (!UnitForcesManager.Inst.IsPlayerCorps(attacker.model.unitForcesData) || attacker.UnitAI.State != AIState.AIStaticSelectState)
		{
			UnitSignCtrl.inst.AddCanBeAttackedUnitRightNow(this);
			view.CanBeAttackedRightNow(attacker.model.ArmySoldier);
			_canBeAttackedRightNow.Add(gridInt);
		}
	}

	public void CannotBeAttacked()
	{
		UnitSignCtrl.inst.AddCannotBeAttackedUnit(this);
		if (MapCtrl.inst.IsGridVisible(model))
		{
			view.CannotBeAttacked();
		}
	}

	public void ResetCannotBeAttackedSign()
	{
		view.CancelCannotBeAttacked();
	}

	public void MarkCanBeSkillSelected(GridVector pos, SkillType skillType)
	{
		_copyCanbeSkillSeleced = false;
		UnitSignCtrl.inst.AddCanBeSkillSelectedUnit(this);
		view.CanBeSkillSelected(skillType);
		_canBeSkillSelectedList.Add(pos.ToInt());
	}

	public void RevertLastCanBeSkillSelected(SkillType skillType)
	{
		_canBeSkillSelectedList.Clear();
		_canBeSkillSelectedList.AddRange(_lastCanBeSkillSelected);
		UnitSignCtrl.inst.AddCanBeSkillSelectedUnit(this);
		view.CanBeSkillSelected(skillType);
	}

	public void ResetAllBeAttackedSign()
	{
		view.CancelCanBeAttaked();
		_canBeAttacked.Clear();
		_canBeAttackedRightNow.Clear();
	}

	public void ResetCanbeAttackedRightNowSign()
	{
		view.CancelCanBeAttackedRightNow();
		_canBeAttackedRightNow.Clear();
	}

	public void ResetCanbeSkillSelected()
	{
		view.CancelCanBeSkillSelected();
		if (!_copyCanbeSkillSeleced)
		{
			_copyCanbeSkillSeleced = true;
			_lastCanBeSkillSelected.Clear();
			_lastCanBeSkillSelected.AddRange(_canBeSkillSelectedList);
			UnitSignCtrl.inst.AddCanBeSkillSelectedUnitCopy(this);
		}
		_canBeSkillSelectedList.Clear();
	}

	public void ResetCanBeSkillSelectedCopy()
	{
		_lastCanBeSkillSelected.Clear();
	}

	public void SetAttackSelectState(bool select, BaseUnitCtrl attacker, bool attackBack, GridVector hitPos)
	{
		if (select)
		{
			_lineId = UnitsIndicatorLine.inst.ShowLineForAttackReady(attacker, this, hitPos);
			view.Select(isSelect: true, isAttack: true, attacker, null, attackBack, hitPos);
			return;
		}
		UnitsIndicatorLine.inst.Recycle(_lineId);
		view.Select(isSelect: false, isAttack: true, attacker, null, attackBack, hitPos);
		BattleEventParam.SelectTargetParam.attacker = attacker;
		BattleEventParam.SelectTargetParam.target = this;
		BattleEventSystem.Inst.DispatchEvent(78, BattleEventParam.SelectTargetParam);
	}

	public void SetSkillSelectState(bool select, BaseUnitCtrl attacker, SkillInfo skillInfo, GridVector hitPos)
	{
		if (select)
		{
			_lineId = UnitsIndicatorLine.inst.ShowLineForSkillReady(attacker, this, skillInfo, hitPos);
			view.Select(isSelect: true, isAttack: false, attacker, skillInfo, attackBack: false, hitPos);
			return;
		}
		UnitsIndicatorLine.inst.Recycle(_lineId);
		view.Select(isSelect: false, isAttack: false, attacker, skillInfo, attackBack: false, GridVector.zero);
		BattleEventParam.SelectTargetParam.attacker = attacker;
		BattleEventParam.SelectTargetParam.target = this;
		BattleEventSystem.Inst.DispatchEvent(79, BattleEventParam.SelectTargetParam);
	}

	public void ResetLineId(int lineId)
	{
		_lineId = lineId;
	}

	public GridVector GetPosCanAttack(GridVector hitPos)
	{
		GridVector walkablePosByMainWeapon = GetWalkablePosByMainWeapon(hitPos);
		if (!walkablePosByMainWeapon.IsInvalid)
		{
			return walkablePosByMainWeapon;
		}
		GridVector walkablePosBySecondWeapon = GetWalkablePosBySecondWeapon(hitPos);
		if (!walkablePosBySecondWeapon.IsInvalid)
		{
			return walkablePosBySecondWeapon;
		}
		return GridVector.INVALID;
	}

	public GridVector GetPosCanAttack(BaseUnitCtrl target)
	{
		GridVector walkablePosByMainWeapon = GetWalkablePosByMainWeapon(target);
		if (!walkablePosByMainWeapon.IsInvalid)
		{
			return walkablePosByMainWeapon;
		}
		GridVector walkablePosBySecondWeapon = GetWalkablePosBySecondWeapon(target);
		if (!walkablePosBySecondWeapon.IsInvalid)
		{
			return walkablePosBySecondWeapon;
		}
		return GridVector.INVALID;
	}

	public bool IsTargetPosInAttack(GridVector targetPos)
	{
		return model.curAllAttackablePosOffset.ContainsGridVector(targetPos - model.OriginPos);
	}

	public bool IsTargetPosInAttackRange(GridVector targetPos)
	{
		return model.mainWeaponAttackPosOffset.ContainsGridVector(targetPos - model.OriginPos);
	}

	public GridVector GetWalkablePosByMainWeapon(BaseUnitCtrl target)
	{
		List<GridVector> occupyGrids = target.model.GetOccupyGrids();
		for (int i = 0; i < occupyGrids.Count; i++)
		{
			List<GridVector> walkablePosByWeapon = GetWalkablePosByWeapon(occupyGrids.get_Item(i), model.mainWeaponAttackPosOffset, useMainWeapon: true);
			if (walkablePosByWeapon.Count > 0)
			{
				return GetNearestAttackPos(walkablePosByWeapon);
			}
		}
		return GridVector.INVALID;
	}

	public GridVector GetWalkablePosByMainWeapon(GridVector gridPos)
	{
		List<GridVector> walkablePosByWeapon = GetWalkablePosByWeapon(gridPos, model.mainWeaponAttackPosOffset, useMainWeapon: true);
		if (walkablePosByWeapon.Count > 0)
		{
			return GetNearestAttackPos(walkablePosByWeapon);
		}
		return GridVector.INVALID;
	}

	private GridVector GetNearestAttackPos(List<GridVector> pos)
	{
		int num = int.MaxValue;
		GridVector originPos = model.OriginPos;
		GridVector result = pos.get_Item(0);
		for (int i = 0; i < pos.Count; i++)
		{
			int num2 = originPos.ManhattanDistanceTo(pos.get_Item(i));
			if (num > num2)
			{
				num = num2;
				result = pos.get_Item(i);
			}
		}
		return result;
	}

	public GridVector GetWalkablePosBySecondWeapon(BaseUnitCtrl target)
	{
		List<GridVector> occupyGrids = target.model.GetOccupyGrids();
		for (int i = 0; i < occupyGrids.Count; i++)
		{
			List<GridVector> walkablePosByWeapon = GetWalkablePosByWeapon(occupyGrids.get_Item(i), model.secondWeaponAttackPosOffset, useMainWeapon: false);
			if (walkablePosByWeapon.Count > 0)
			{
				return GetNearestAttackPos(walkablePosByWeapon);
			}
		}
		return GridVector.INVALID;
	}

	public GridVector GetWalkablePosBySecondWeapon(GridVector gridPos)
	{
		List<GridVector> walkablePosByWeapon = GetWalkablePosByWeapon(gridPos, model.secondWeaponAttackPosOffset, useMainWeapon: false);
		if (walkablePosByWeapon.Count > 0)
		{
			return GetNearestAttackPos(walkablePosByWeapon);
		}
		return GridVector.INVALID;
	}

	private List<GridVector> GetWalkablePosByWeapon(GridVector targetPos, List<GridVector> weaponPos, bool useMainWeapon)
	{
		List<GridVector> list = new List<GridVector>();
		int count = weaponPos.Count;
		for (int i = 0; i < count; i++)
		{
			GridVector gridVector = targetPos - weaponPos.get_Item(i);
			if (model.curWalkablePos.ContainsGridVector(gridVector) && !FindTargetHelper.IsAttackBlock(model, gridVector, targetPos, useMainWeapon) && (!MapCtrl.inst.hasFOW || !UnitForcesManager.Inst.IsPlayerCorps(model.unitForcesData) || !BattleFogOfWarLogic.inst.IsInFOW(gridVector)))
			{
				list.Add(gridVector);
			}
		}
		return list;
	}

	public GridVector GetWalkablePosBySkill(BaseUnitModel target, WeaponShootWay shootWay, SkillBase skBase)
	{
		List<GridVector> occupyGrids = target.GetOccupyGrids();
		ActiveSkillCtrl activeSkill = skillCtrl.GetActiveSkill(skBase.ID);
		List<GridVector> rangeGrids = ((activeSkill != null) ? activeSkill.RangeGrids : skBase.rangeGrids);
		for (int i = 0; i < occupyGrids.Count; i++)
		{
			List<GridVector> skillRange = SkillTargetsHelper.GetSkillRange(model, skBase, occupyGrids.get_Item(i), rangeGrids);
			List<GridVector> walkablePosBySkill = GetWalkablePosBySkill(occupyGrids.get_Item(i), skillRange, shootWay);
			if (walkablePosBySkill.Count > 0)
			{
				return GetNearestAttackPos(walkablePosBySkill);
			}
		}
		return GridVector.INVALID;
	}

	public GridVector GetWalkablePosBySkill(BaseUnitModel target, WeaponShootWay shootWay, SkillBase skBase, List<GridVector> rangeGrids)
	{
		List<GridVector> occupyGrids = target.GetOccupyGrids();
		for (int i = 0; i < occupyGrids.Count; i++)
		{
			List<GridVector> skillRange = SkillTargetsHelper.GetSkillRange(model, skBase, occupyGrids.get_Item(i), rangeGrids);
			List<GridVector> walkablePosBySkill = GetWalkablePosBySkill(occupyGrids.get_Item(i), skillRange, shootWay);
			if (walkablePosBySkill.Count > 0)
			{
				return GetNearestAttackPos(walkablePosBySkill);
			}
		}
		return GridVector.INVALID;
	}

	public GridVector GetWalkablePosBySkill(GridVector targetPos, WeaponShootWay shootWay, SkillBase skBase, List<GridVector> rangeGrids)
	{
		List<GridVector> skillRange = SkillTargetsHelper.GetSkillRange(model, skBase, targetPos, rangeGrids);
		List<GridVector> walkablePosBySkill = GetWalkablePosBySkill(targetPos, skillRange, shootWay);
		if (walkablePosBySkill.Count > 0)
		{
			return GetNearestAttackPos(walkablePosBySkill);
		}
		return GridVector.INVALID;
	}

	private List<GridVector> GetWalkablePosBySkill(GridVector targetPos, List<GridVector> skillPos, WeaponShootWay shootWay)
	{
		List<GridVector> list = new List<GridVector>();
		for (int i = 0; i < skillPos.Count; i++)
		{
			GridVector gridVector = skillPos.get_Item(i);
			if (model.curWalkablePos.ContainsGridVector(gridVector) && !FindTargetHelper.IsAttackBlock(gridVector, targetPos, shootWay, model))
			{
				list.Add(gridVector);
			}
		}
		return list;
	}

	public void MoveIgnoreWall(bool ignore)
	{
		model.isMoveIgnoreWall = ignore;
		model.RefreshWalkablePos();
	}

	public void SetMoveType(bool isJump)
	{
		model.moveTypeIsJump = isJump;
	}

	public void SetCanWalkOnTheSea(bool canWalkOnTheSea)
	{
		if (!model.ArmyTypes.Contains(ArmyType.Sea))
		{
			model.canWalkOnTheSea = canWalkOnTheSea;
			model.RefreshWalkablePos();
		}
	}

	public void SetImmuneSnowfield(bool immune)
	{
		model.isImmuneSnowfield = immune;
		model.RefreshWalkablePos();
	}

	public void SetCanPlayHit(bool canPlayHit)
	{
		model.canPlayHit = canPlayHit;
	}

	public void MoveIgnoreMobilityCost(bool ignore)
	{
		model.isMoveIgnoreMobilityCost = ignore;
	}

	public void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _record.Undo();
		if (dictionary == null)
		{
			skillCtrl?.OnDisable(performData);
			List<BaseSkillStatus> allStatus = BuffContainer.GetAllStatus();
			for (int i = 0; i < allStatus.Count; i++)
			{
				allStatus.get_Item(i).OnDisable(performData);
			}
			UnitManager.Inst.Remove(model.dynamicId, needDestroy: true);
			return;
		}
		if (_dead && dictionary.get_Item("dead").ToString() == "0")
		{
			UndoDead();
		}
		if (!_dead)
		{
			if (dictionary.get_Item("acted").ToString() == "1")
			{
				UnitAI.SetActed();
			}
			else
			{
				UnitAI.SetNotActed();
			}
			ChangeFaceTo((FaceTo)int.Parse(dictionary.get_Item("faceTo").ToString()));
		}
	}

	public void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("acted", (!UnitAI.AlreadyActed) ? "0" : "1");
		dictionary.Add("dead", (!model.IsDead) ? "0" : "1");
		dictionary.Add("faceTo", (int)model.faceTo);
		Dictionary<string, object> data = dictionary;
		_record.Record(data);
	}

	private void UndoDead()
	{
		_dead = false;
		model.UndoDead();
		view.UndoDead();
		UnitManager.Inst.AddUnitModel(model);
		UnitManager.Inst.AddUnitCtrl(this);
	}

	public void MarkDead()
	{
		_dead = true;
	}
}
