using System;
using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class Unit : TEntity, IUnit, IFormulaObject, IPODFactory
{
	public LFloat[] backstabRange = new LFloat[4];

	public Battle battle;

	public LVector2 bornPos;

	public LVector2 bornForward;

	public bool removed;

	public int configID;

	public int lv = 10;

	private List<LVector2Int> _mapHold = new List<LVector2Int>();

	public int maxWeaknessPoint;

	private LVector2 _forward = LVector2.zero;

	private int _weaknessPoint;

	public LFloat radius;

	public int skinID;

	private bool _obstruct = true;

	private readonly BattleUnitStatistics _statistics = new BattleUnitStatistics();

	public List<Unit> summon = new List<Unit>();

	public Unit summoner;

	public bool deadWithSummoner;

	public int teamIndex;

	public BattleUnitPOD unitPOD;

	public EUnitType unitType;

	public int weaknessBreakRound = -1;

	private readonly Dictionary<int, int> _skillExecuteInRound = new Dictionary<int, int>(8);

	private readonly Dictionary<int, int> _skillExecuteInBattle = new Dictionary<int, int>(8);

	public EDamageType weaknessType;

	public int guid { get; set; }

	public LVector2 pos { get; protected set; }

	public virtual BattleUnitStatistics statistics => _statistics;

	public int weaknessPoint
	{
		get
		{
			return _weaknessPoint;
		}
		set
		{
			_weaknessPoint = Math.Clamp(value, 0, maxWeaknessPoint);
			(battle?.playCtrl?.resultCtrl)?.Add(BattleUpdateFactory.CreateUnitWeaknessPoint(guid, _weaknessPoint));
		}
	}

	public LVector2 forward => _forward;

	LFloat IUnit.radius => radius;

	int IUnit.teamIndex => teamIndex;

	EUnitType IUnit.unitType => unitType;

	IUnit IUnit.summoner => summoner;

	public virtual IPOD GeneratePOD()
	{
		BattleUnitViewPOD battleUnitViewPOD = new BattleUnitViewPOD
		{
			guid = guid,
			configID = configID,
			unitType = (int)unitType,
			level = lv,
			pos = pos.ToPOD(),
			forward = _forward.ToPOD(),
			weaknessPoint = maxWeaknessPoint,
			weaknessType = (int)weaknessType,
			unsafe_flankAngle = new List<int>
			{
				(int)(backstabRange[0] / LMath.Deg2Rad).Round(),
				(int)(backstabRange[1] / LMath.Deg2Rad).Round()
			},
			unsafe_backAngle = new List<int>
			{
				(int)(backstabRange[2] / LMath.Deg2Rad).Round(),
				(int)(backstabRange[3] / LMath.Deg2Rad).Round()
			},
			skinID = skinID,
			leader = (unitPOD?.leader ?? false),
			formationIndex = (unitPOD?.formationIndex ?? (-1))
		};
		if (unitPOD != null)
		{
			battleUnitViewPOD.unsafe_equip = new Dictionary<int, long>(unitPOD.equip);
			battleUnitViewPOD.unsafe_accessory = new List<int>(unitPOD.accessory);
		}
		List<int> list = new List<int>();
		AttributeComponent component = GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
		for (int i = 0; i < 46; i++)
		{
			EAttributeType eAttributeType = (EAttributeType)i;
			if (eAttributeType == EAttributeType.Hp || eAttributeType == EAttributeType.SP)
			{
				list.Add(component.Get(eAttributeType));
			}
			else
			{
				list.Add(component.GetPanel(eAttributeType));
			}
		}
		battleUnitViewPOD.unsafe_attr = list;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		SkillComponent component2 = GetComponent<SkillComponent>(ETComponentType.SkillComponent);
		for (int j = 0; j < component2.skills.Count; j++)
		{
			dictionary.Add(component2.skills.get_Item(j).skillID, component2.skills.get_Item(j).lv);
		}
		battleUnitViewPOD.unsafe_skills = dictionary;
		PetComponent component3 = GetComponent<PetComponent>(ETComponentType.PetComponent);
		battleUnitViewPOD.pet = component3.petID;
		return battleUnitViewPOD;
	}

	public virtual void OnEnable()
	{
		GetComponent<SkillComponent>(ETComponentType.SkillComponent).OnEnable();
	}

	public void SetPos(LVector2 rNewPos, LVector2 rForward, List<LVector2> path = null)
	{
		LVector2 lVector = pos;
		BattleMapController battleMapController = battle?.playCtrl?.mapCtrl;
		LFloat maxLength = GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).Get(EAttributeType.MoveRange) / LFloat.thousand;
		LVector2 vector = rNewPos - lVector;
		vector = LVector2.ClampMagnitude(vector, maxLength);
		rNewPos = lVector + vector;
		if (battleMapController != null)
		{
			rNewPos = LVector2.ClampMagnitude(rNewPos, battleMapController.radius);
			if (_obstruct && !battleMapController.MapCanUse(guid, rNewPos, radius))
			{
				rNewPos = ((!battleMapController.GetMapCanUse(guid, rNewPos, radius, out var lVector2)) ? lVector : lVector2);
			}
		}
		SetPosInternal(rNewPos, rForward, path, 0);
	}

	public void SetPosWithoutCheck(LVector2 rNewPos, LVector2 rForward, List<LVector2> path = null)
	{
		SetPosInternal(rNewPos, rForward, path, 0);
	}

	public void SetPosWithUniMove(LVector2 rNewPos, LVector2 rForward, List<LVector2> path, int uniGuid)
	{
		SetPosInternal(rNewPos, rForward, path, uniGuid);
	}

	protected virtual void SetPosInternal(LVector2 rNewPos, LVector2 rForward, List<LVector2> path, int uniGuid)
	{
		bool flag = false;
		LVector2 lVector = pos;
		if (rForward != LVector2.zero)
		{
			flag = _forward != rForward;
			_forward = rForward.normalized;
		}
		else if (path != null && path.Count > 0)
		{
			int index = path.Count - 1;
			LVector2 lVector2 = path.get_Item(index);
			LVector2 lVector3;
			if (path.Count <= 1)
			{
				lVector3 = lVector;
			}
			else
			{
				index = path.Count - 2;
				lVector3 = path.get_Item(index);
			}
			LVector2 lVector4 = lVector3;
			LVector2 normalized = (lVector2 - lVector4).normalized;
			if (normalized != LVector2.zero)
			{
				flag = _forward != normalized;
				_forward = normalized;
			}
		}
		if (pos == LVector2.zero || pos != rNewPos)
		{
			flag = true;
			BattleMapController battleMapController = battle?.playCtrl?.mapCtrl;
			pos = rNewPos;
			GetComponent<CollisionComponent>(ETComponentType.CollisionComponent)?.SetPos(pos);
			if (battleMapController != null && _obstruct)
			{
				ClearHoldMap();
				battleMapController.SetObstruct(pos, radius, _mapHold, guid);
			}
		}
		if (flag)
		{
			battle?.playCtrl?.haloCtrl.SetDirty();
			(battle?.playCtrl?.resultCtrl)?.Add(BattleUpdateFactory.CreateUnitPosChange(guid, pos, forward, path, uniGuid));
		}
	}

	public void ClearHoldMap()
	{
		BattleMapController battleMapController = battle?.playCtrl?.mapCtrl;
		List<Unit> list = battle?.playCtrl?.unitCtrl.units;
		if (battleMapController == null || list == null)
		{
			return;
		}
		for (int i = 0; i < _mapHold.Count; i++)
		{
			LVector2Int item = _mapHold.get_Item(i);
			bool flag = false;
			for (int j = 0; j < list.Count; j++)
			{
				Unit unit = list.get_Item(j);
				if (unit != this && !unit.IsDead() && unit._mapHold.Contains(item))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				battleMapController.SetMapNodeObstruct(item, EBattleMapObstructType.Role, obstruct: false, guid);
			}
		}
		_mapHold.Clear();
	}

	public void SetObstructEnabled(bool enabled)
	{
		_obstruct = enabled;
		CollisionComponent component = GetComponent<CollisionComponent>(ETComponentType.CollisionComponent);
		if (_obstruct)
		{
			component.Enable();
		}
		else
		{
			component.Disable();
		}
		BattleMapController battleMapController = battle?.playCtrl?.mapCtrl;
		if (battleMapController != null)
		{
			ClearHoldMap();
			if (enabled)
			{
				battleMapController.SetObstruct(pos, radius, _mapHold, guid);
			}
		}
		battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateObstructEnable(this, _obstruct));
	}

	protected override void OnDispose()
	{
		ClearHoldMap();
		battle = null;
		unitPOD = null;
		guid = 0;
		if (summoner != null)
		{
			summoner.summon.Remove(this);
			summoner = null;
		}
		for (int i = 0; i < summon.Count; i++)
		{
			summon.get_Item(i).summoner = null;
		}
		summon.Clear();
	}

	public void OnRemoved()
	{
		if (!removed)
		{
			removed = true;
			GetComponent<SkillComponent>(ETComponentType.SkillComponent)?.OnRemoved();
			GetComponent<CollisionComponent>(ETComponentType.CollisionComponent)?.Disable();
			DeleteComponent(ETComponentType.HaloComponent);
			ClearHoldMap();
			summoner?.summon.Remove(this);
			BattlePlayController battlePlayController = battle?.playCtrl;
			battlePlayController?.condCtrl.OnUnitRemoved(this);
			battlePlayController?.teamCtrl.OnUnitRemoved(this);
		}
	}

	public bool IsDead(bool waitDead, bool realDead = true)
	{
		DeadComponent component = GetComponent<DeadComponent>(ETComponentType.DeadComponent);
		if (component == null)
		{
			return false;
		}
		if (!waitDead || (!realDead && component.realDead))
		{
			if (!waitDead & realDead)
			{
				return component.realDead;
			}
			return false;
		}
		return true;
	}

	public bool CheckDead()
	{
		AttributeComponent component = GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
		if (component != null)
		{
			return component.Get(EAttributeType.Hp) <= 0;
		}
		return false;
	}

	public bool IsTotem()
	{
		return unitType == EUnitType.Totem;
	}

	public ISkill GetSkill(int nSkillID)
	{
		SkillComponent component = GetComponent<SkillComponent>(ETComponentType.SkillComponent);
		if (component == null || !component.TryGetSkill(nSkillID, out var skill))
		{
			return null;
		}
		return skill;
	}

	public bool ContainsBuffTag(int tag)
	{
		return GetComponent<BuffComponent>(ETComponentType.BuffComponent).ContainsTag(tag);
	}

	public EUnitType GetUnitType()
	{
		return unitType;
	}

	public bool IsDead()
	{
		return IsDead(waitDead: true);
	}

	public EBackstabType CheckBackstab(LVector2 aspect)
	{
		return BattleUtil.CheckBackstab(forward, aspect, backstabRange);
	}

	public virtual void OnRoundStart()
	{
		GetComponent<SkillComponent>(ETComponentType.SkillComponent).OnRoundStart();
		_skillExecuteInRound.Clear();
		GetComponent<BuffComponent>(ETComponentType.BuffComponent).OnDot(EBuffDotTriggerType.RoundStart);
		if (maxWeaknessPoint > 0 && weaknessPoint <= 0 && !InWeaknessBreak())
		{
			weaknessPoint = maxWeaknessPoint;
		}
		GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).RecoverSP(BattleConst.RoundStartSpRecover);
	}

	public virtual void OnRoundEnd()
	{
		BuffComponent component = GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		component.OnDot(EBuffDotTriggerType.RoundEnd);
		component.OnRoundEnd();
	}

	public bool InWeaknessBreak()
	{
		if (weaknessBreakRound >= 0)
		{
			return battle.playCtrl.realRound - weaknessBreakRound < 2;
		}
		return false;
	}

	public void WeaknessBreak(Unit attacker, EDamageType damageType)
	{
		weaknessBreakRound = battle.playCtrl.realRound;
		battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_WeaknessBreak, this);
		if (battle.playCtrl.teamCtrl.teams.TryGetValue(attacker.teamIndex, out var value))
		{
			for (int i = 0; i < value.units.Count; i++)
			{
				value.units.get_Item(i).GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).RecoverSP(BattleConst.WeaknessBreakSpRecover * maxWeaknessPoint);
			}
		}
	}

	public void AddStatDamage(int damage)
	{
		statistics.damage += damage;
	}

	public void AddStatCure(int cure)
	{
		statistics.cure += cure;
	}

	public void AddStatHurt(int hurt)
	{
		statistics.hurt += hurt;
	}

	public void OnExecuteSkill(int skillId)
	{
		if (!_skillExecuteInRound.TryAdd(skillId, 1))
		{
			_skillExecuteInRound.get_Item(skillId)++;
		}
		if (!_skillExecuteInBattle.TryAdd(skillId, 1))
		{
			_skillExecuteInBattle.get_Item(skillId)++;
		}
	}

	public bool CheckSkillExecuteLimit(int skillId)
	{
		if (_skillExecuteInBattle.TryGetValue(skillId, out var value) && value > 100)
		{
			LogicLog.LogError($"尝试释放技能[{skillId}]在全场战斗内执行次数超限");
			return false;
		}
		if (_skillExecuteInRound.TryGetValue(skillId, out var value2) && value2 > 10)
		{
			LogicLog.LogError($"尝试释放技能[{skillId}]在回合内执行次数超限");
			return false;
		}
		return true;
	}

	public BattleUnitPOD ToUnitPod()
	{
		if (unitPOD != null)
		{
			AttributeComponent component = GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
			for (int i = 0; i < unitPOD.attrs.Length; i++)
			{
				EAttributeType eAttributeType = (EAttributeType)i;
				if (eAttributeType == EAttributeType.Hp || eAttributeType == EAttributeType.SP)
				{
					unitPOD.attrs[i] = component.Get(eAttributeType).ToInt();
				}
				else
				{
					unitPOD.attrs[i] = 0;
				}
			}
		}
		return unitPOD;
	}

	public virtual AttributeProperty GetAttr()
	{
		return GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).attr;
	}

	public LFloatMath.Math.Random GetBattleRandom()
	{
		return battle.random;
	}

	public int GetBattleRound()
	{
		return (battle?.playCtrl?.realRound).GetValueOrDefault();
	}

	public int GetSkillLevel(int skillId, ESkillType skillType = ESkillType.None)
	{
		SkillComponent component = GetComponent<SkillComponent>(ETComponentType.SkillComponent);
		if (component == null)
		{
			return 0;
		}
		if (skillId > 0)
		{
			if (!component.TryGetSkill(skillId, out var skill))
			{
				return 0;
			}
			return skill.lv;
		}
		for (int i = 0; i < component.skills.Count; i++)
		{
			Skill skill2 = component.skills.get_Item(i);
			if ((skill2.skillType & skillType) != 0)
			{
				return skill2.lv;
			}
		}
		return 0;
	}

	public IFormulaObject GetUnitByCid(int configId)
	{
		List<Unit> list = battle?.playCtrl?.unitCtrl?.units;
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).configID == configId)
				{
					return list.get_Item(i);
				}
			}
		}
		return null;
	}

	public IEnumerable<IFormulaObject> GetUnits(int nTeamIndex)
	{
		if (nTeamIndex < 0)
		{
			return battle.playCtrl.unitCtrl.units;
		}
		if (battle.playCtrl.teamCtrl.teams.TryGetValue(nTeamIndex, out var value))
		{
			return value.units;
		}
		return null;
	}

	public int GetTeamIndex()
	{
		return teamIndex;
	}

	public virtual int GetBuffStack(int buffID, int tag)
	{
		int num = 0;
		BuffComponent component = GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		if (buffID > 0)
		{
			for (int i = 0; i < component.buffList.Count; i++)
			{
				BuffHandler buffHandler = component.buffList.get_Item(i);
				if (buffHandler.buffID == buffID)
				{
					num += buffHandler.stack;
				}
			}
		}
		else if (tag > 0)
		{
			for (int j = 0; j < component.buffList.Count; j++)
			{
				BuffHandler buffHandler2 = component.buffList.get_Item(j);
				if (buffHandler2.config.Tag.Contains(tag))
				{
					num += buffHandler2.stack;
				}
			}
		}
		return num;
	}

	public virtual int GetBuffGroupStack(int group)
	{
		int num = 0;
		BuffComponent component = GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		if (group > 0)
		{
			for (int i = 0; i < component.buffList.Count; i++)
			{
				BuffHandler buffHandler = component.buffList.get_Item(i);
				if (buffHandler.config.Group == group)
				{
					num += buffHandler.stack;
				}
			}
		}
		return num;
	}

	public virtual int GetShield()
	{
		return GetComponent<BuffComponent>(ETComponentType.BuffComponent).shield.curShield;
	}

	public virtual T GetCustomProperty<T>(ECustomProperty propertyType)
	{
		CustomPropertyComponent component = GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		if (component == null)
		{
			return default;
		}
		return component.GetProperty<T>(propertyType);
	}

	public int GetCustomProperty(string propertyKey)
	{
		return GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent).GetProperty(propertyKey);
	}

	public LVector2 GetPos()
	{
		return pos;
	}

	public int GetWeaknessPoint(EWeaknessType weaknessType)
	{
		if (weaknessType == EWeaknessType.Min || (int)((uint)this.weaknessType & (uint)(1 << (int)weaknessType)) > 0)
		{
			return weaknessPoint;
		}
		return 0;
	}
}
