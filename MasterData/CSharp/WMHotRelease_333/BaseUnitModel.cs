using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BaseUnitModel : ArmyStatusBaseModel, IUndo
{
	private bool _isBigUnit;

	private bool _isSupBigUnit;

	private List<GridVector> _coreOccupyOffset = new List<GridVector>();

	private UnitWeakness _weaknessCtrl;

	public bool blockForceDead;

	protected bool _canBeDestroy;

	public DeadFinishType deadFinishType;

	public IndicatorDir SelectedWarningFieldDir = IndicatorDir.None;

	public bool needHideWhenStart = true;

	public bool isVisibleInFOW;

	public bool IgnoreAirAttakerRole;

	public bool isForceMoveByIce;

	public bool isMoveIgnoreWall;

	public bool canWalkOnTheSea;

	public bool isImmuneSnowfield;

	public bool isMoveIgnoreMobilityCost;

	public bool canPlayHit = true;

	public bool moveTypeIsJump;

	public bool isMapConfigCard;

	public bool isShowHead = true;

	private List<GridVector> _curWalkablePos = new List<GridVector>();

	private List<GridVector> _curWalkablePosForShow = new List<GridVector>();

	private int _attackRange;

	private List<GridVector> _mainWeaponAttackPosOffset;

	private List<GridVector> _mainWeaponAttackPosOffsetWithOccupy;

	private List<GridVector> _secondWeaponAttackPosOffset;

	private List<GridVector> _secondWeaponAttackPosOffsetWithOccupy;

	private int _disableAttackCount;

	private string _mainAttackRangeConfigStr;

	private string _secondAttackRangeConfigStr;

	private int _addRange;

	private int _addRangeOfCannotRevert;

	private List<GridVector> _curMainAttackPosOffset = new List<GridVector>();

	private List<GridVector> _curMainAttackPosForShow = new List<GridVector>();

	private List<GridVector> _curAllMainAttackPos = new List<GridVector>();

	public bool dontClear;

	public List<SkillInfo> ActiveSkill;

	public SkillInfo CommandSkill;

	public SkillInfo PassiveSkill;

	public List<SkillInfo> TacticsSkill;

	private GridVector _initPos;

	private List<GridVector> _tempOccupy = new List<GridVector>();

	public UnitForcesData targetUnitForces;

	private List<SkillInfo> _originActiveSkill;

	private bool _ignoreUnitBlock;

	private Dictionary<int, bool> _curMainAttackPosForShowIntCache = new Dictionary<int, bool>();

	private bool _ignoreUnitOnGrid;

	private List<GridVector> _walkablePosForAttackTargetGrids = new List<GridVector>();

	private List<Dictionary<string, object>> _record = new List<Dictionary<string, object>>();

	public List<GridVector> unitOccupyGridsOffsetOrigin
	{
		[CompilerGenerated]
		get
		{
			return _coreOccupyOffset;
		}
	}

	public bool isBigUnit
	{
		[CompilerGenerated]
		get
		{
			return _isBigUnit;
		}
	}

	public bool isSupBigUnit
	{
		[CompilerGenerated]
		get
		{
			return _isSupBigUnit;
		}
	}

	public GridVector corePos { get; protected set; } = GridVector.INVALID;

	public bool attackRangeCenterIsCore { get; private set; }

	public float weaknessDamageRate { get; protected set; }

	public List<GridVector> curOccupyGrids { get; private set; } = new List<GridVector>();

	public UnitForces unitForce { get; protected set; }

	public UnitForcesData unitForcesData { get; protected set; }

	public UnitForcesData originUnitForcesData { get; protected set; }

	public bool isOriginNeutral { get; protected set; }

	public int dynamicId { get; protected set; }

	public AIType aiType { get; protected set; }

	public GridVector OriginPos { get; protected set; } = GridVector.zero;

	public GridVector lastPos { get; protected set; } = GridVector.zero;

	public GridVector pos { get; protected set; } = GridVector.INVALID;

	public int moveOrder { get; protected set; }

	public int winPoint { get; protected set; }

	public bool isBoss { get; protected set; }

	public UnitInfo Info { get; protected set; }

	public int cardId { get; protected set; }

	public int skinId { get; protected set; }

	public int level { get; protected set; }

	public List<ArmyFamily> ArmyFamilys { get; protected set; } = new List<ArmyFamily>();

	public List<ArmyType> ArmyTypes { get; protected set; } = new List<ArmyType>();

	public ArmySpecify ArmySpecify { get; protected set; }

	public ArmySoldier ArmySoldier { get; protected set; }

	public SpecialArmy SpecialArmy { get; protected set; }

	public bool IsSummoned { get; protected set; }

	public bool isBlock
	{
		[CompilerGenerated]
		get
		{
			return ArmySoldier == ArmySoldier.BlockUnit;
		}
	}

	public bool isCannotBeDestroyBlock
	{
		[CompilerGenerated]
		get
		{
			return isBlock && !_canBeDestroy;
		}
	}

	public bool isAttackableDecoration
	{
		[CompilerGenerated]
		get
		{
			return ArmySoldier == ArmySoldier.AttackableDecoration;
		}
	}

	public bool IsPerDamageOne
	{
		[CompilerGenerated]
		get
		{
			return isBlock || isTerrainVehicle;
		}
	}

	public DefenceArea DefenceArea { get; protected set; }

	public BattleGroup BattleGroup { get; protected set; }

	public string Name { get; protected set; }

	public string NumberBasic { get; protected set; }

	public string ResPath { get; protected set; }

	public string ModelName { get; set; }

	public string Desc { get; protected set; }

	public WeaponShootWay MainWeaponShootWay { get; protected set; }

	public WeaponShootWay SecondWeaponShootWay { get; protected set; }

	public string selectHeadPath { get; protected set; }

	public string smallHeadPath { get; protected set; }

	public EnemyBaseAI.AttackTendency attackTendency { get; protected set; }

	public int delaySwitchToAttack { get; protected set; }

	public bool isEnableCounter { get; protected set; }

	public int counterGroupdId { get; protected set; }

	public int markId { get; protected set; }

	public bool isFromMap { get; private set; }

	public bool isEntryBattle { get; protected set; }

	public Dictionary<string, int> KitPos { get; protected set; }

	public bool isTerrainVehicle
	{
		[CompilerGenerated]
		get
		{
			return ArmySoldier == ArmySoldier.TerrainVehicle;
		}
	}

	public bool InHide { get; set; }

	public bool AttackDisabled { get; set; }

	public List<GridVector> curWalkablePos
	{
		[CompilerGenerated]
		get
		{
			return _curWalkablePos;
		}
	}

	public List<GridVector> curWalkablePosForShow
	{
		[CompilerGenerated]
		get
		{
			return _curWalkablePosForShow;
		}
	}

	public int attackRangeWithMove
	{
		[CompilerGenerated]
		get
		{
			return _attackRange + (int)MoveValue;
		}
	}

	public int attackRangeWithoutMove
	{
		[CompilerGenerated]
		get
		{
			return _attackRange;
		}
	}

	public List<GridVector> mainWeaponAttackPosOffset
	{
		[CompilerGenerated]
		get
		{
			return _mainWeaponAttackPosOffsetWithOccupy;
		}
	}

	public List<GridVector> secondWeaponAttackPosOffset
	{
		[CompilerGenerated]
		get
		{
			return _secondWeaponAttackPosOffsetWithOccupy;
		}
	}

	public Vector2 paintingBattlePosJl { get; protected set; }

	public Vector2 paintingBattleScaleJl { get; protected set; }

	public Vector2 paintingBattlePosXx { get; protected set; }

	public Vector2 paintingBattleScaleXx { get; protected set; }

	public List<GridVector> curAllAttackablePosOffset
	{
		[CompilerGenerated]
		get
		{
			return _curMainAttackPosOffset;
		}
	}

	public List<GridVector> attackablePosForShow
	{
		[CompilerGenerated]
		get
		{
			return _curMainAttackPosForShow;
		}
	}

	public List<GridVector> curAllMainAttackPos
	{
		[CompilerGenerated]
		get
		{
			return _curAllMainAttackPos;
		}
	}

	public FaceTo OriginFaceTo { get; protected set; }

	public FaceTo faceTo { get; protected set; }

	public IndicatorDir curIndicatorDir { get; protected set; }

	public bool CanTurn { get; protected set; }

	public bool CanMove { get; protected set; }

	public bool CanClick { get; protected set; } = true;

	public WMInt Hp => GetDynamic(AttributeType.Hp);

	public WMInt MaxHp => GetDynamic(AttributeType.MaxHp);

	public WMInt OriginMaxHp => GetOrigin(AttributeType.MaxHp);

	public bool IsDead => GetDynamic(AttributeType.IsDead) >= 1;

	public WMInt fieldOfView => GetDynamic(AttributeType.FieldOfView);

	public bool IsSharedFieldOfView => GetDynamic(AttributeType.IsSharedFieldOfView) >= 1;

	public WMInt Armor => GetDynamic(AttributeType.Armor);

	public WMInt MaxArmor => GetDynamic(AttributeType.MaxArmor);

	public WMInt ExtraArmor => GetDynamic(AttributeType.ExtraArmor);

	public WMInt MoveValue => GetMoveValue();

	public WMInt MotorValue => GetDynamic(AttributeType.MotorValue);

	public WMInt Causal => GetDynamic(AttributeType.Causal);

	public WMInt FireCtrl => GetDynamic(AttributeType.FireCtrl);

	public WMInt SecondFireCtrl => GetDynamic(AttributeType.SecondFireCtrl);

	public WMInt WeaponForce => GetDynamic(AttributeType.WeaponForce);

	public WMInt SecondWeaponForce => GetDynamic(AttributeType.SecondWeaponForce);

	public WMInt MainWeaponForcePercent => GetDynamic(AttributeType.MainWeaponForcePercent);

	public WMInt SecondWeaponForcePercent => GetDynamic(AttributeType.SecondWeaponForcePercent);

	public WMInt Defense => GetDynamic(AttributeType.Defense);

	public WMFloat Crit => (float)GetDynamic(AttributeType.Crit) + (float)(int)MotorValue * 0.0005f;

	public WMInt Destroy => GetDynamic(AttributeType.Destroy);

	public WMInt SecondDestroy => GetDynamic(AttributeType.SecondDestroy);

	public AttackWeaponType attackToAirType { get; protected set; }

	public AttackWeaponType attackBackToAirType { get; protected set; }

	public AttackWeaponType attackToLandType { get; protected set; }

	public AttackWeaponType attackBackToLandType { get; protected set; }

	public AttackWeaponType attackToSeaType { get; protected set; }

	public AttackWeaponType attackBackToSeaType { get; protected set; }

	public string attackToAirTimeline { get; protected set; }

	public string attackBackToAirTimeline { get; protected set; }

	public string attackToLandTimeline { get; protected set; }

	public string attackBackToLandTimeline { get; protected set; }

	public WMInt weapon1TargetCount { get; protected set; }

	public WMInt weapon2TargetCount { get; set; }

	public WMInt mainWeaponCombo { get; protected set; }

	public WMInt mainWeaponComboMax { get; protected set; }

	public bool canMainTriggerMaxHit { get; protected set; }

	public WMInt secondWeaponCombo { get; protected set; }

	public WMInt secondWeaponComboMax { get; protected set; }

	public bool canSecondTriggerMaxHit { get; protected set; }

	public List<GridVector> curWalkablePosBeforFindPath { get; set; } = new List<GridVector>();

	private event CallbackVoid _posChangeCallBack;

	public BaseUnitModel(UnitForcesData unitForce, int unitDynamicId, UnitInfo info)
	{
		UndoCtrl.inst.Add(this, UndoPriority.Low);
		Common.Assert(unitDynamicId != 0);
		unitForcesData = unitForce;
		originUnitForcesData = unitForce;
		this.unitForce = unitForce.forces;
		if (this.unitForce == UnitForces.ForcesNeutral)
		{
			isOriginNeutral = true;
		}
		dynamicId = unitDynamicId;
		Info = info;
		CanTurn = info.CanTurn;
		CanMove = info.CanMove;
		cardId = info.cardId;
		skinId = info.SkinId;
		level = info.level;
		ArmyTypes.AddRange(info.ArmyTypes);
		ArmyFamilys.AddRange(info.ArmyFamilys);
		ArmySpecify = info.ArmySpecify;
		ArmySoldier = info.ArmySoldier;
		SpecialArmy = info.SpecialArmy;
		DefenceArea = info.DefenceArea;
		BattleGroup = info.BattleGroup;
		IsSummoned = info.IsSummoned;
		aiType = info.AIType;
		Name = info.Name;
		NumberBasic = info.NumberBasic;
		ResPath = info.ResPath;
		ModelName = ResPath.Substring(Define.ModelPathRoot.Length);
		Desc = info.Desc;
		InitAttribute(AttributeType.FieldOfView, info.FieldOfView);
		InitAttribute(AttributeType.IsSharedFieldOfView, 0f);
		needHideWhenStart = info.needHideWhenStart;
		isVisibleInFOW = info.isVisibleInFOW;
		selectHeadPath = info.BattleHeadPath;
		smallHeadPath = info.BattleSmallHeadPath;
		_weaknessCtrl = new UnitWeakness(this, info.weaknessPoints);
		attackRangeCenterIsCore = info.attackRangeCenterIsCore;
		weaknessDamageRate = info.weaknessDamageRate;
		corePos = info.corePos;
		isBoss = info.isBoss;
		KitPos = info.KitPos;
		if (!isBlock)
		{
			MainWeaponShootWay = info.mainWeaponModel.WeaponShootWay;
			SecondWeaponShootWay = info.secondWeaponModel.WeaponShootWay;
			InitAttribute(AttributeType.WeaponForce, info.WeaponForce);
			InitAttribute(AttributeType.SecondWeaponForce, info.SecondWeaponForce);
			InitAttribute(AttributeType.MainWeaponForcePercent, info.MainWeaponForcePercent);
			InitAttribute(AttributeType.SecondWeaponForcePercent, info.SecondWeaponForcePercent);
			mainWeaponCombo = info.mainWeaponModel.WeaponCombo;
			mainWeaponComboMax = info.mainWeaponModel.WeaponComboMax;
			canMainTriggerMaxHit = info.mainWeaponModel.canTriggerMaxHit;
			InitAttribute(AttributeType.Crit, info.Crit + (float)info.MotorValue * 0.0005f);
			SetDynamic(AttributeType.Crit, Mathf.FloorToInt(info.Crit));
			InitAttribute(AttributeType.Destroy, info.Destroy);
			InitAttribute(AttributeType.SecondDestroy, info.SecondDestroy);
			secondWeaponCombo = info.secondWeaponModel.WeaponCombo;
			secondWeaponComboMax = info.secondWeaponModel.WeaponComboMax;
			canSecondTriggerMaxHit = info.secondWeaponModel.canTriggerMaxHit;
			InitAttribute(AttributeType.BackForceChange, 0f);
		}
		else
		{
			MainWeaponShootWay = WeaponShootWay.Line;
			SecondWeaponShootWay = WeaponShootWay.Line;
			mainWeaponCombo = 0;
			mainWeaponComboMax = 0;
			secondWeaponCombo = 0;
			secondWeaponComboMax = 0;
			InitAttribute(AttributeType.WeaponForce, 0f);
			InitAttribute(AttributeType.SecondWeaponForce, 0f);
			InitAttribute(AttributeType.MainWeaponForcePercent, 0f);
			InitAttribute(AttributeType.SecondWeaponForcePercent, 0f);
			InitAttribute(AttributeType.Crit, 0f);
			InitAttribute(AttributeType.Destroy, 0f);
			InitAttribute(AttributeType.SecondDestroy, 0f);
			InitAttribute(AttributeType.BackForceChange, 0f);
		}
		_mainAttackRangeConfigStr = info.mainWeaponAttackPosConfigStr;
		_secondAttackRangeConfigStr = info.secondWeaponAttackPosConfigStr;
		_attackRange = MapGridRange.GetAttackConfigRange(_mainAttackRangeConfigStr);
		_mainWeaponAttackPosOffset = info.mainWeaponAttackPosOffset;
		_secondWeaponAttackPosOffset = info.secondWeaponAttackPosOffset;
		paintingBattlePosJl = info.PaintingBattlePosJl;
		paintingBattleScaleJl = info.PaintingBattleScaleJl;
		paintingBattlePosXx = info.PaintingBattlePosXx;
		paintingBattleScaleXx = info.PaintingBattleScaleXx;
		if (MapCtrl.inst.mapData.battleMode == BattleMode.AdvancedWars)
		{
			int value = 0;
			if (info.SkillActiveLvDic != null && info.SkillActiveLvDic.Count > 0)
			{
				value = info.SkillActiveLvDic.Values.Max();
			}
			info.ActiveSkillList.Clear();
			info.SkillActiveLvDic.Clear();
			info.ChangeAppendSkillId(-1);
			if (LogicCache.DicAdvancedWarsSkillConfig.ContainsKey(cardId.ToString()))
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicAdvancedWarsSkillConfig.get_Item(cardId.ToString());
				int num = int.Parse(readOnlyDictionary.get_Item("active_skill"));
				if (num != -1)
				{
					info.ActiveSkillList.Add(num);
					info.SkillActiveLvDic.set_Item(num.ToString(), value);
				}
			}
		}
		if (info.ActiveSkillList != null)
		{
			ActiveSkill = new List<SkillInfo>();
			foreach (int activeSkill in info.ActiveSkillList)
			{
				SkillInfo skillInfo = new SkillInfo();
				if (activeSkill != -1)
				{
					skillInfo = ((!info.SkillActiveLvDic.ContainsKey(activeSkill.ToString())) ? SkillInfoManager.inst.GetSkillInfo(SkillMode.Active, activeSkill, 0) : SkillInfoManager.inst.GetSkillInfo(SkillMode.Active, activeSkill, info.SkillActiveLvDic.get_Item(activeSkill.ToString())));
					if (skillInfo != null)
					{
						ActiveSkill.Add(skillInfo.Clone());
						_originActiveSkill = ActiveSkill;
					}
				}
			}
		}
		if (info.AppendSkillId != -1)
		{
			SkillInfo skillInfo2 = SkillInfoManager.inst.GetSkillInfo(SkillMode.Command, info.AppendSkillId, info.AppendSkillLv);
			if (skillInfo2 != null)
			{
				CommandSkill = skillInfo2.Clone();
			}
		}
		if (info.PassiveSkillId != -1)
		{
			SkillInfo skillInfo3 = SkillInfoManager.inst.GetSkillInfo(SkillMode.Passive, info.PassiveSkillId, info.PassiveSkillLv);
			if (skillInfo3 != null)
			{
				PassiveSkill = skillInfo3.Clone();
			}
		}
		if (info.SpecialitySkillId.Count > 0)
		{
			TacticsSkill = new List<SkillInfo>();
			for (int i = 0; i < info.SpecialitySkillId.Count; i++)
			{
				int skLv = ((info.SpecialitySkillLv.Count > i) ? info.SpecialitySkillLv.get_Item(i) : 0);
				SkillInfo skillInfo4 = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, int.Parse(info.SpecialitySkillId.get_Item(i)), skLv);
				if (skillInfo4 != null)
				{
					TacticsSkill.Add(skillInfo4.Clone());
				}
			}
		}
		InitAttribute(AttributeType.Hp, info.Hp);
		InitAttribute(AttributeType.ArmorAndHp, info.Armor);
		InitAttribute(AttributeType.MaxHp, info.Hp);
		InitAttribute(AttributeType.IsDead, 0f);
		InitAttribute(AttributeType.MotorValue, info.MotorValue);
		InitAttribute(AttributeType.Causal, info.Causal);
		InitAttribute(AttributeType.FireCtrl, info.FireCtrl);
		InitAttribute(AttributeType.SecondFireCtrl, info.SecondFireCtrl);
		InitAttribute(AttributeType.Defense, info.Defense);
		InitAttribute(AttributeType.Armor, info.Armor);
		InitAttribute(AttributeType.MaxArmor, info.Armor);
		InitAttribute(AttributeType.ExtraArmor, 0f);
		InitAttribute(AttributeType.MoveValue, info.MoveValue);
		InitAttribute(AttributeType.WeaponCritRateSet, 0f);
		attackToAirType = info.attackToAirType;
		attackBackToAirType = info.attackBackToAirType;
		attackToLandType = info.attackToLandType;
		attackBackToLandType = info.attackBackToLandType;
		attackToAirTimeline = info.attackToAirTimeline;
		attackBackToAirTimeline = info.attackBackToAirTimeline;
		attackToLandTimeline = info.attackToLandTimeline;
		attackBackToLandTimeline = info.attackBackToLandTimeline;
		attackToSeaType = info.attackToSeaType;
		attackBackToSeaType = info.attackBackToSeaType;
		weapon1TargetCount = info.weapon1TargetCount;
		weapon2TargetCount = info.weapon2TargetCount;
		_initPos = info.InitPos;
		if (BigCrabAnimGroup.BACK.Contains(cardId))
		{
			SetDynamic(AttributeType.IsDead, 1);
		}
	}

	public void DisableAttack()
	{
		_disableAttackCount++;
		if (_disableAttackCount != 1)
		{
			return;
		}
		_mainWeaponAttackPosOffset.Clear();
		_secondWeaponAttackPosOffset.Clear();
		AttackDisabled = true;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId);
		for (int i = 0; i < ActiveSkill.Count; i++)
		{
			SkillInfo skillInfo = ActiveSkill.get_Item(i);
			if (skillInfo.skBase.SkillType == SkillType.Attack)
			{
				unitCtrl.skillCtrl.GetActiveSkill(skillInfo.ID).InActive();
			}
		}
	}

	public void EnableAttack()
	{
		if (_disableAttackCount <= 0)
		{
			return;
		}
		_disableAttackCount--;
		if (_disableAttackCount == 0)
		{
			RefreshAttackRangeOffset();
			AttackDisabled = false;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId);
		for (int i = 0; i < ActiveSkill.Count; i++)
		{
			SkillInfo skillInfo = ActiveSkill.get_Item(i);
			if (skillInfo.skBase.SkillType == SkillType.Attack)
			{
				unitCtrl.skillCtrl.GetActiveSkill(skillInfo.ID).Active();
			}
		}
	}

	public void AttackRangeChange(int changeValue)
	{
		if (changeValue != 0)
		{
			_addRange += changeValue;
			if (!AttackDisabled)
			{
				RefreshAttackRangeOffset();
			}
		}
	}

	public void AttackRangeRevert()
	{
		_addRange = 0;
		if (!AttackDisabled)
		{
			_addRange = _addRangeOfCannotRevert;
			RefreshAttackRangeOffset();
		}
	}

	private void RefreshAttackRangeOffset()
	{
		_mainWeaponAttackPosOffset = MapGridRange.CalcRange(_mainAttackRangeConfigStr, _addRange);
		_mainWeaponAttackPosOffsetWithOccupy = MapGridRange.CalcRange(_mainAttackRangeConfigStr, _addRange, this);
		_secondWeaponAttackPosOffset = MapGridRange.CalcRange(_secondAttackRangeConfigStr, _addRange);
		_secondWeaponAttackPosOffsetWithOccupy = MapGridRange.CalcRange(_secondAttackRangeConfigStr, _addRange, this);
	}

	private List<GridVector> InternalCalcAttackOffset(List<GridVector> configOffset)
	{
		List<GridVector> list = new List<GridVector>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < configOffset.Count; i++)
		{
			for (int j = 0; j < _coreOccupyOffset.Count; j++)
			{
				GridVector gridVector = configOffset.get_Item(i) + _coreOccupyOffset.get_Item(j);
				int num = gridVector.ToInt();
				if (!dictionary.ContainsKey(num))
				{
					dictionary.Add(num, num);
					list.Add(gridVector);
				}
			}
		}
		return list;
	}

	public void SignCannotRevertAttackRange(int addRange)
	{
		_addRangeOfCannotRevert += addRange;
	}

	public void FieldOfViewChange(int changeValue)
	{
		SetDynamic(AttributeType.FieldOfView, (int)fieldOfView + changeValue);
	}

	public void SharedFieldOfView(bool shared, int range)
	{
		SetDynamic(AttributeType.FieldOfView, range);
		SetDynamic(AttributeType.IsSharedFieldOfView, shared ? 1 : 0);
	}

	public List<GridVector> GetCurrentRangeOffset(List<GridVector> configOffset)
	{
		return InternalCalcAttackOffset(configOffset);
	}

	public void DestroyModel()
	{
		if (!dontClear)
		{
			RemovePosRecordOnMap();
		}
	}

	public void ChangeFaceTo(FaceTo faceTo)
	{
		if (this.faceTo != faceTo)
		{
			this.faceTo = faceTo;
		}
	}

	public void UpdateOriginFaceTo()
	{
		OriginFaceTo = faceTo;
	}

	public void ReevertToOriginFace()
	{
		faceTo = OriginFaceTo;
	}

	public void ChangeIndicatorDir(IndicatorDir dir)
	{
		curIndicatorDir = dir;
	}

	private int GetMoveValue()
	{
		int num = GetDynamic(AttributeType.MoveValue);
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	protected virtual void InitCorePos(Vector2Int size)
	{
		if (corePos.IsInvalid)
		{
			corePos = new GridVector(size.x / 2, size.y / -2);
		}
	}

	public virtual void InitOccupyGrids(Vector2Int size)
	{
		InitCorePos(size);
		for (int i = 0; i < size.x; i++)
		{
			for (int num = 0; num > -size.y; num--)
			{
				_coreOccupyOffset.Add(new GridVector(i, num) - corePos);
			}
		}
		_isBigUnit = _coreOccupyOffset.Count > 1;
		if (_isBigUnit)
		{
			_weaknessCtrl.RefreshWeaknessPoints();
			if (_weaknessCtrl.curWeaknessOffset != null)
			{
				_isSupBigUnit = true;
			}
		}
		OriginPos = _initPos + corePos;
		UpdatePosition(OriginPos);
		RefreshGridsOffsetCache();
	}

	private void RefreshGridsOffsetCache()
	{
		_mainWeaponAttackPosOffsetWithOccupy = MapGridRange.CalcRange(_mainAttackRangeConfigStr, _addRange, this);
		_secondWeaponAttackPosOffsetWithOccupy = MapGridRange.CalcRange(_secondAttackRangeConfigStr, _addRange, this);
	}

	public List<GridVector> GetOccupyGrids()
	{
		return GetOccupyGrids(pos);
	}

	public List<GridVector> GetCurViewOccupyGrids(GridVector pos)
	{
		return GetOccupyGrids(pos);
	}

	private List<GridVector> GetOccupyGrids(GridVector pos)
	{
		_tempOccupy.Clear();
		if (isBigUnit)
		{
			_tempOccupy.AddRange(_coreOccupyOffset);
			_tempOccupy.OffsetPositive(pos);
		}
		else
		{
			_tempOccupy.Add(pos);
		}
		return _tempOccupy;
	}

	public void RemovePosRecordOnMap()
	{
		List<GridVector> occupyGrids = GetOccupyGrids();
		for (int i = 0; i < occupyGrids.Count; i++)
		{
			MapGridLayout.inst.GetByPos(occupyGrids.get_Item(i))?.UnregisterUnit(this);
		}
	}

	public void SetDeadFlag()
	{
		SetDynamic(AttributeType.IsDead, 1);
	}

	public void UpdatePosition(GridVector newPos)
	{
		newPos = new GridVector(newPos);
		try
		{
			curOccupyGrids.Clear();
			if (isBigUnit)
			{
				for (int i = 0; i < _coreOccupyOffset.Count; i++)
				{
					MapGridLayout.inst.GetByPos(_coreOccupyOffset.get_Item(i) + pos)?.UnregisterUnit(this);
					if (!newPos.IsInvalid)
					{
						GridVector item = _coreOccupyOffset.get_Item(i) + newPos;
						MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(item);
						byPos.RegisterUnit(this);
						curOccupyGrids.Add(item);
					}
				}
			}
			else
			{
				MapGridLayout.inst.GetByPos(pos)?.UnregisterUnit(this);
				if (!newPos.IsInvalid)
				{
					MapGridItemCtrl byPos2 = MapGridLayout.inst.GetByPos(newPos);
					byPos2.RegisterUnit(this);
					curOccupyGrids.Add(newPos);
				}
			}
			lastPos = OriginPos;
			if (GameCtrl.inst.isInFighting)
			{
				pos = newPos;
			}
			else
			{
				OriginPos = newPos;
				pos = newPos;
			}
			if (_posChangeCallBack != null)
			{
				_posChangeCallBack();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("UpdatePosition出错, 错误信息: " + ex.ToString());
			pos = newPos;
			if (_posChangeCallBack != null)
			{
				_posChangeCallBack();
			}
		}
	}

	public void SetPosChangeCallBack(CallbackVoid changePos)
	{
		_posChangeCallBack += changePos;
	}

	public void RemovePosChangeCallBack(CallbackVoid changePos)
	{
		_posChangeCallBack -= changePos;
	}

	public void UpdateOriginPosition()
	{
		OriginPos = pos;
		if (_posChangeCallBack != null)
		{
			_posChangeCallBack();
		}
	}

	public void RevertToOriginPosition()
	{
		UpdatePosition(OriginPos);
	}

	public bool IsChangePos()
	{
		return pos != OriginPos;
	}

	public void UpdateClickState(bool canClick)
	{
		CanClick = canClick;
	}

	public bool IsEnemyForce(BaseUnitModel target)
	{
		return IsEnemyForce(target.unitForce);
	}

	public bool IsEnemyForce(UnitForces force)
	{
		return UnitForcesManager.Inst.IsEnemy(unitForce, force);
	}

	public bool CheckUnitMoveBlock(BaseUnitModel target)
	{
		if (_ignoreUnitBlock)
		{
			return false;
		}
		if (ArmyTypes.Contains(ArmyType.Air) && !target.ArmyTypes.Contains(ArmyType.Air))
		{
			return false;
		}
		if (IsEnemyForce(target))
		{
			bool result = false;
			for (int i = 0; i < ArmyTypes.Count; i++)
			{
				if (target.ArmyTypes.Contains(ArmyTypes.get_Item(i)))
				{
					result = true;
					break;
				}
			}
			return result;
		}
		return false;
	}

	public bool IsOnQuicksandGrid()
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
		return byPos.block != null && BlockDefine.IsQuicksand(byPos.block.model.cardId);
	}

	public void SetAIType(AIType type)
	{
		aiType = type;
	}

	public void SetFirstTargetForces(int firstTargetCorpsIndex)
	{
		targetUnitForces = UnitForcesManager.Inst.GetForcesDataByCorpsIndex(firstTargetCorpsIndex);
	}

	public void SetAttackTendency(EnemyBaseAI.AttackTendency attackTendency)
	{
		this.attackTendency = attackTendency;
	}

	public void SetDelaySwitchToAttack(int round)
	{
		delaySwitchToAttack = round;
	}

	public void SetCounterInfo(int groupId, bool isEnableCounter)
	{
		counterGroupdId = groupId;
		this.isEnableCounter = isEnableCounter;
	}

	public void SetMarkId(int markId)
	{
		this.markId = markId;
	}

	public void SetMoveOrder(int moveOrder)
	{
		this.moveOrder = moveOrder;
	}

	public void SetWinPoint(int winPoint)
	{
		this.winPoint = winPoint;
	}

	public void SetDeadFinishType(DeadFinishType deadFinishType)
	{
		this.deadFinishType = deadFinishType;
	}

	public void SetActiveSkill(SkillTimelinePerformType type)
	{
		if (type == SkillTimelinePerformType.None)
		{
			ActiveSkill = _originActiveSkill;
			return;
		}
		int skId = 0;
		switch (type)
		{
		case SkillTimelinePerformType.AttackOne:
			skId = 10001;
			break;
		case SkillTimelinePerformType.AttackOneOrTwo:
			skId = 10004;
			break;
		case SkillTimelinePerformType.Teleport:
			skId = 10012;
			break;
		case SkillTimelinePerformType.TeleportAndBack:
			skId = 10014;
			break;
		default:
			Debug.LogError("Err Type:" + type);
			break;
		}
		SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Active, skId, 0);
		if (skillInfo != null)
		{
			ActiveSkill.set_Item(0, skillInfo.Clone());
		}
	}

	public void SetAttackToLandTimeline(string timelineName)
	{
		attackToLandTimeline = timelineName;
		attackBackToLandTimeline = timelineName;
	}

	public void SetFromMapSign(bool isFromMap)
	{
		this.isFromMap = isFromMap;
	}

	public void OnEnterBattle()
	{
		isEntryBattle = true;
	}

	public void RegisterGrid()
	{
		UpdatePosition(OriginPos);
	}

	public void UnregisterGrid()
	{
		for (int i = 0; i < _coreOccupyOffset.Count; i++)
		{
			MapGridLayout.inst.GetByPos(_coreOccupyOffset.get_Item(i) + pos)?.UnregisterUnit(this);
		}
	}

	public void SetMapEditAddVal(int hpAdd, int armorAdd, int forceAdd, int destroyAdd, int defenseAdd, int fireCtrlAdd, int motorAdd, int causalAdd)
	{
		SetDynamic(AttributeType.Hp, (int)Hp + hpAdd);
		SetDynamic(AttributeType.MaxHp, Hp);
		SetOrigin(AttributeType.MaxHp, Hp);
		SetDynamic(AttributeType.Armor, (int)Armor + armorAdd);
		SetDynamic(AttributeType.MaxArmor, Armor);
		SetOrigin(AttributeType.MaxArmor, Armor);
		SetDynamic(AttributeType.WeaponForce, (int)WeaponForce + forceAdd);
		SetOrigin(AttributeType.WeaponForce, WeaponForce);
		SetDynamic(AttributeType.Destroy, (int)Destroy + destroyAdd);
		SetOrigin(AttributeType.Destroy, Destroy);
		SetDynamic(AttributeType.Defense, (int)Defense + defenseAdd);
		SetOrigin(AttributeType.Defense, Defense);
		SetDynamic(AttributeType.FireCtrl, (int)FireCtrl + fireCtrlAdd);
		SetOrigin(AttributeType.FireCtrl, FireCtrl);
		SetDynamic(AttributeType.MotorValue, (int)MotorValue + motorAdd);
		SetOrigin(AttributeType.MotorValue, MotorValue);
		SetDynamic(AttributeType.Causal, (int)Causal + causalAdd);
		SetOrigin(AttributeType.Causal, Causal);
	}

	public void SetInitHpAndArmor(float hpPercent, float armorPercent)
	{
		SetDynamic(AttributeType.Hp, Mathf.FloorToInt(hpPercent / 100f * (float)(int)MaxHp));
		SetDynamic(AttributeType.Armor, Mathf.FloorToInt(armorPercent / 100f * (float)(int)MaxArmor));
	}

	public void SetAttributeModifyByMapConfig(MapData mapData)
	{
		if (mapData.hpAndArmorRate != 100 && mapData.hpAndArmorRate != 0)
		{
			int value = Mathf.FloorToInt((float)mapData.hpAndArmorRate / 100f * (float)(int)MaxHp);
			SetDynamic(AttributeType.Hp, value);
			SetDynamic(AttributeType.MaxHp, value);
			SetOrigin(AttributeType.MaxHp, value);
			int value2 = Mathf.FloorToInt((float)mapData.hpAndArmorRate / 100f * (float)(int)MaxArmor);
			SetDynamic(AttributeType.Armor, value2);
			SetDynamic(AttributeType.MaxArmor, value2);
			SetOrigin(AttributeType.MaxArmor, value2);
		}
		if (mapData.forceRate != 100 && mapData.forceRate != 0)
		{
			int value3 = Mathf.FloorToInt((float)mapData.forceRate / 100f * (float)(int)WeaponForce);
			SetDynamic(AttributeType.WeaponForce, value3);
			SetOrigin(AttributeType.WeaponForce, value3);
			int value4 = Mathf.FloorToInt((float)mapData.forceRate / 100f * (float)(int)SecondWeaponForce);
			SetDynamic(AttributeType.SecondWeaponForce, value4);
			SetOrigin(AttributeType.SecondWeaponForce, value4);
		}
	}

	public string GetAttributeStr(AttributeType type, out AttributeUpState state)
	{
		float num = GetOrigin(type);
		float num2 = GetDynamic(type);
		string text;
		if (type == AttributeType.Crit)
		{
			num2 = Crit;
			text = num2.ToString("P2");
		}
		else
		{
			text = ((int)num2/*cast due to constrained. prefix*/).ToString();
		}
		if (num > num2)
		{
			state = AttributeUpState.Down;
			return "<color=#D24D51>" + text + "</color>";
		}
		if (num < num2)
		{
			state = AttributeUpState.Up;
			return "<color=#009051>" + text + "</color>";
		}
		state = AttributeUpState.None;
		return "<color=#373632>" + text + "</color>";
	}

	public void ModifyUnitForces(UnitForcesData unitForcesData)
	{
		unitForce = unitForcesData.forces;
		this.unitForcesData = unitForcesData;
	}

	public void RevertUnitForces()
	{
		unitForce = originUnitForcesData.forces;
		unitForcesData = originUnitForcesData;
	}

	public bool IsWeaknessPoint(GridVector pos)
	{
		if (!_isSupBigUnit)
		{
			Debug.LogError("注意：此接口只针对超大型单位有效，非超大型单位不应该调用");
			return true;
		}
		return _weaknessCtrl.IsWeaknessPoint(pos);
	}

	public void RefreshWeaknessPoints()
	{
		if (!_isSupBigUnit)
		{
			Debug.LogError("注意：此接口只针对超大型单位有效，非超大型单位不应该调用");
		}
		else
		{
			_weaknessCtrl.RefreshWeaknessPoints();
		}
	}

	public void IgnoreUnitBlock(bool ignoreUnitBlock)
	{
		_ignoreUnitBlock = ignoreUnitBlock;
	}

	public void RefreshWalkablePos()
	{
		_curWalkablePos.Clear();
		_curWalkablePosForShow.Clear();
		if (!CanMove)
		{
			List<GridVector> occupyGrids = GetOccupyGrids(OriginPos);
			_curWalkablePosForShow.AddRange(occupyGrids);
			_curWalkablePos.AddRange(occupyGrids);
			return;
		}
		UpdateOriginWalkablePosOffset();
		RemoveWalkInvalidGrid();
		GridPathHelper.inst.ProcessMoveableGrid(dynamicId, _curWalkablePos, GetOccupyGrids(OriginPos), OriginPos, MoveValue, this);
		curWalkablePosBeforFindPath.Clear();
		curWalkablePosBeforFindPath.AddRange(_curWalkablePos);
		_curWalkablePosForShow.AddRange(_curWalkablePos);
		RemoveCannotStayGrid();
	}

	public void RefreshAllWalkAndAttackPos()
	{
		RefreshWalkablePos();
		_curMainAttackPosForShow.Clear();
		_curMainAttackPosOffset.Clear();
		_curMainAttackPosForShowIntCache.Clear();
		if (CanTurn)
		{
			_curMainAttackPosForShow.AddRange(_mainWeaponAttackPosOffsetWithOccupy);
			_curMainAttackPosForShow.OffsetPositive(OriginPos);
		}
		else if (_isBigUnit)
		{
			_curMainAttackPosForShow.AddRange(_mainWeaponAttackPosOffsetWithOccupy);
			_curMainAttackPosForShow.OffsetPositive(OriginPos);
		}
		else
		{
			int count = _mainWeaponAttackPosOffset.Count;
			int count2 = _curWalkablePos.Count;
			for (int i = 0; i < count; i++)
			{
				for (int j = 0; j < count2; j++)
				{
					int num = GridVector.ToIntForAdd(_mainWeaponAttackPosOffset.get_Item(i), _curWalkablePos.get_Item(j));
					if (!_curMainAttackPosForShowIntCache.ContainsKey(num))
					{
						_curMainAttackPosForShowIntCache.Add(num, value: true);
						_curMainAttackPosForShow.Add(GridVector.FromInt(num));
					}
				}
			}
		}
		_curAllMainAttackPos.Clear();
		_curAllMainAttackPos.AddRange(_curMainAttackPosForShow);
		RemoveAttackInvalidGrid(_curMainAttackPosForShow);
		_curMainAttackPosOffset.AddRange(_curMainAttackPosForShow);
		_curMainAttackPosOffset.OffsetNegative(OriginPos);
		_curMainAttackPosForShow.Except(_curWalkablePos);
	}

	private void UpdateOriginWalkablePosOffset()
	{
		BeforeUpdateWalkablePosParam beforeUpdateWalkablePosParam = new BeforeUpdateWalkablePosParam();
		beforeUpdateWalkablePosParam.DynamicId = dynamicId;
		BattleEventSystem.Inst.DispatchEvent(13, beforeUpdateWalkablePosParam);
		if (beforeUpdateWalkablePosParam.DisableMove)
		{
			return;
		}
		int num = Mathf.Min((int)MoveValue + 5, beforeUpdateWalkablePosParam.maxMoveValue);
		GridVector originPos = OriginPos;
		int num2 = num * num;
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				if (i * i + 2 * i * j + j * j > num2)
				{
					continue;
				}
				if (_isBigUnit)
				{
					for (int k = 0; k < curOccupyGrids.Count; k++)
					{
						GridVector gridVector = new GridVector(i, j);
						gridVector.Addition(curOccupyGrids.get_Item(k));
						_curWalkablePos.AddUnique(gridVector);
					}
				}
				else
				{
					GridVector gridVector2 = new GridVector(i, j);
					gridVector2.Addition(originPos);
					_curWalkablePos.Add(gridVector2);
				}
			}
		}
	}

	private void RemoveAttackInvalidGrid(List<GridVector> grids)
	{
		Dictionary<int, GridVector> dictionary = new Dictionary<int, GridVector>();
		for (int i = 0; i < _curWalkablePos.Count; i++)
		{
			GridVector gridVector = _curWalkablePos.get_Item(i);
			dictionary.Add(gridVector.ToInt(), gridVector);
		}
		List<GridVector> weaponPosOffset = mainWeaponAttackPosOffset;
		MapGridLayout gridCtrl = MapCtrl.inst.gridCtrl;
		for (int num = grids.Count - 1; num >= 0; num--)
		{
			GridVector targetPos = grids.get_Item(num);
			MapGridItemCtrl byPos = gridCtrl.GetByPos(targetPos);
			if (byPos == null || !byPos.data.isAttackRange)
			{
				grids.RemoveAt(num);
				continue;
			}
			if (byPos.hasUnit && byPos.curUnit != this)
			{
				if (!WeaponSelectAndAttackHelper.IsCanAttackEnemy(this, byPos.curUnit, attackBack: false) && ArmySoldier != ArmySoldier.RepairVehicle && ArmySoldier != ArmySoldier.AirTransport)
				{
					grids.RemoveAt(num);
					continue;
				}
				if ((ArmySoldier == ArmySoldier.RepairVehicle || ArmySoldier == ArmySoldier.AirTransport) && !RepairCheck.CanRepairByAttack(this, byPos.curUnit))
				{
					grids.RemoveAt(num);
					continue;
				}
			}
			WeaponShootWay mainWeaponShootWay = MainWeaponShootWay;
			bool flag = true;
			List<GridVector> walkablePosForAttackTarget = GetWalkablePosForAttackTarget(targetPos, weaponPosOffset, dictionary);
			int count = walkablePosForAttackTarget.Count;
			for (int j = 0; j < count; j++)
			{
				if (!AttackableGridHelper.IsAttackBlocked(walkablePosForAttackTarget.get_Item(j), targetPos, mainWeaponShootWay, this, byPos.curUnit))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				grids.RemoveAt(num);
			}
		}
	}

	private void RemoveWalkInvalidGrid()
	{
		for (int num = _curWalkablePos.Count - 1; num >= 0; num--)
		{
			GridVector grid = _curWalkablePos.get_Item(num);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(grid);
			if (byPos == null || byPos.hasDeadUnit || (byPos.hasUnit && byPos.curUnit != this && !byPos.hasDeadUnit && CheckUnitMoveBlock(byPos.curUnit) && !isMoveIgnoreWall) || (!IsWalkableForArmyType(byPos.data) && !isMoveIgnoreWall) || !MapCtrl.inst.IsGridVisibleInRoguelike(grid))
			{
				_curWalkablePos.RemoveAt(num);
			}
		}
	}

	public void IgnoreUnitOnGrid(bool ignoreUnitOnGrid)
	{
		_ignoreUnitOnGrid = ignoreUnitOnGrid;
	}

	private void RemoveCannotStayGrid()
	{
		for (int num = _curWalkablePos.Count - 1; num >= 0; num--)
		{
			GridVector item = _curWalkablePos.get_Item(num);
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(item);
			MapGridItemData data = byPos.data;
			if (data.IsCannotStay(this))
			{
				_curWalkablePosForShow.Remove(item);
				_curWalkablePos.RemoveAt(num);
			}
			else if (!_ignoreUnitOnGrid && byPos.hasUnit && byPos.curUnit != this)
			{
				if (byPos.curUnit.isBigUnit)
				{
					_curWalkablePosForShow.Remove(item);
				}
				_curWalkablePos.RemoveAt(num);
			}
		}
		if (_curWalkablePos.Count == 0)
		{
			_curWalkablePos.Add(OriginPos);
		}
		if (_curWalkablePosForShow.Count == 0)
		{
			_curWalkablePosForShow.Add(OriginPos);
		}
	}

	public bool IsWalkableForArmyType(MapGridItemData mapGridData)
	{
		if (mapGridData.IsKeptOut(unitForce))
		{
			return false;
		}
		return (ArmyTypes.Contains(ArmyType.Land) && mapGridData.HasEffect(GridEffect.DX01)) || ((ArmyTypes.Contains(ArmyType.Sea) || canWalkOnTheSea) && mapGridData.HasEffect(GridEffect.DX02)) || (ArmyTypes.Contains(ArmyType.Air) && (mapGridData.HasEffect(GridEffect.DX03) || mapGridData.HasEffect(GridEffect.DX30)));
	}

	private List<GridVector> GetWalkablePosForAttackTarget(GridVector targetPos, List<GridVector> weaponPosOffset, Dictionary<int, GridVector> curWalkablePosDic)
	{
		_walkablePosForAttackTargetGrids.Clear();
		int count = weaponPosOffset.Count;
		for (int i = 0; i < count; i++)
		{
			int key = GridVector.ToIntForSub(targetPos, weaponPosOffset.get_Item(i));
			if (curWalkablePosDic.ContainsKey(key))
			{
				_walkablePosForAttackTargetGrids.Add(curWalkablePosDic.get_Item(key));
			}
		}
		return _walkablePosForAttackTargetGrids;
	}

	public void ChangeArmySoldier(ArmySoldier soldierType)
	{
		ArmySoldier = soldierType;
	}

	public void ChangeAttackPos(string mainRange, string secondRange)
	{
		_mainAttackRangeConfigStr = mainRange;
		_secondAttackRangeConfigStr = secondRange;
		RefreshAttackRangeOffset();
	}

	public virtual void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _record.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			return;
		}
		Dictionary<int, float> dictionary2 = dictionary.get_Item("dynamic") as Dictionary<int, float>;
		foreach (KeyValuePair<int, float> item in dictionary2)
		{
			SetDynamic((AttributeType)item.Key, Mathf.RoundToInt(item.Value));
		}
		if (IsDead)
		{
			return;
		}
		GridVector newPos = GridVector.FromInt(int.Parse(dictionary.get_Item("pos").ToString()));
		UpdatePosition(newPos);
		UpdateOriginPosition();
		Dictionary<SkillMode, List<int>> skillDic = dictionary.get_Item("skill") as Dictionary<SkillMode, List<int>>;
		UndoSkill(skillDic);
		InHide = dictionary.get_Item("InHide").ToString() == "1";
		IgnoreAirAttakerRole = dictionary.get_Item("IgnoreAirAttakerRole").ToString() == "1";
		AttackDisabled = dictionary.get_Item("AttackDisabled").ToString() == "1";
		isForceMoveByIce = dictionary.get_Item("isForceMoveByIce").ToString() == "1";
		isMoveIgnoreWall = dictionary.get_Item("isMoveIgnoreWall").ToString() == "1";
		canWalkOnTheSea = dictionary.get_Item("canWalkOnTheSea").ToString() == "1";
		isImmuneSnowfield = dictionary.get_Item("isImmuneSnowfield").ToString() == "1";
		isMoveIgnoreMobilityCost = dictionary.get_Item("isMoveIgnoreMobilityCost").ToString() == "1";
		int num = int.Parse(dictionary.get_Item("_addRange").ToString());
		if (_addRange != num)
		{
			_addRange = num;
			if (!AttackDisabled)
			{
				RefreshAttackRangeOffset();
			}
		}
	}

	public virtual void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("origin", CopyOriginValue());
		dictionary.Add("dynamic", CopyDynamicValue());
		dictionary.Add("pos", pos.ToInt());
		dictionary.Add("skill", RecordSkill());
		dictionary.Add("InHide", InHide ? 1 : 0);
		dictionary.Add("IgnoreAirAttakerRole", IgnoreAirAttakerRole ? 1 : 0);
		dictionary.Add("AttackDisabled", AttackDisabled ? 1 : 0);
		dictionary.Add("isForceMoveByIce", isForceMoveByIce ? 1 : 0);
		dictionary.Add("isMoveIgnoreWall", isMoveIgnoreWall ? 1 : 0);
		dictionary.Add("canWalkOnTheSea", canWalkOnTheSea ? 1 : 0);
		dictionary.Add("isImmuneSnowfield", isImmuneSnowfield ? 1 : 0);
		dictionary.Add("isMoveIgnoreMobilityCost", isMoveIgnoreMobilityCost ? 1 : 0);
		dictionary.Add("_addRange", _addRange);
		Dictionary<string, object> data = dictionary;
		_record.Record(data);
	}

	private Dictionary<SkillMode, List<int>> RecordSkill()
	{
		Dictionary<SkillMode, List<int>> dictionary = new Dictionary<SkillMode, List<int>>();
		if (ActiveSkill != null)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < ActiveSkill.Count; i++)
			{
				list.Add(ActiveSkill.get_Item(i).ID);
				list.Add(ActiveSkill.get_Item(i).Lv);
			}
			dictionary.Add(SkillMode.Active, list);
		}
		if (CommandSkill != null)
		{
			List<int> list2 = new List<int>();
			list2.Add(CommandSkill.ID);
			list2.Add(CommandSkill.Lv);
			dictionary.Add(SkillMode.Command, list2);
		}
		if (TacticsSkill != null)
		{
			List<int> list3 = new List<int>();
			for (int j = 0; j < TacticsSkill.Count; j++)
			{
				list3.Add(TacticsSkill.get_Item(j).ID);
				list3.Add(TacticsSkill.get_Item(j).Lv);
			}
			dictionary.Add(SkillMode.Tactics, list3);
		}
		return dictionary;
	}

	private void UndoSkill(Dictionary<SkillMode, List<int>> skillDic)
	{
		if (skillDic.ContainsKey(SkillMode.Active))
		{
			ActiveSkill = new List<SkillInfo>();
			List<int> list = skillDic.get_Item(SkillMode.Active);
			for (int i = 0; i < list.Count; i += 2)
			{
				int skId = list.get_Item(i);
				int skLv = list.get_Item(i + 1);
				ActiveSkill.Add(SkillInfoManager.inst.GetSkillInfo(SkillMode.Active, skId, skLv).Clone());
			}
		}
		else
		{
			ActiveSkill = null;
		}
		if (skillDic.ContainsKey(SkillMode.Command))
		{
			List<int> list2 = skillDic.get_Item(SkillMode.Command);
			int skId2 = list2.get_Item(0);
			int skLv2 = list2.get_Item(1);
			CommandSkill = SkillInfoManager.inst.GetSkillInfo(SkillMode.Command, skId2, skLv2).Clone();
		}
		else
		{
			CommandSkill = null;
		}
		if (skillDic.ContainsKey(SkillMode.Tactics))
		{
			TacticsSkill = new List<SkillInfo>();
			List<int> list3 = skillDic.get_Item(SkillMode.Tactics);
			for (int j = 0; j < list3.Count; j += 2)
			{
				int skId3 = list3.get_Item(j);
				int skLv3 = list3.get_Item(j + 1);
				TacticsSkill.Add(SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, skId3, skLv3).Clone());
			}
		}
		else
		{
			TacticsSkill = null;
		}
	}

	public void UndoDead()
	{
		SetDynamic(AttributeType.IsDead, 0);
	}
}
