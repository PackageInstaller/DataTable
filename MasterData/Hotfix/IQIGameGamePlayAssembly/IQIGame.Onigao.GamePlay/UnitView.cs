using System;
using System.Collections.Generic;
using System.Linq;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class UnitView : TEntity, IUnit, IFormulaObject
{
	public EUnitType unitType;

	public int configID;

	public int teamIndex;

	public int formationIndex = -1;

	public int lv = 10;

	public int skinID;

	public Dictionary<int, long> equips;

	public List<int> accessories;

	public int summoner;

	public UnitViewProperty property;

	public EDamageType weaknessType;

	public int weaknessPoint;

	public int maxWeaknessPoint;

	public LFloat[] backstabRange = new LFloat[4];

	private LVector2 mPos;

	private LVector2 mForward;

	public bool disposed;

	public int guid { get; set; }

	public string roleName => property.roleName;

	public string resPath => property.resPath;

	public int entityType => property.entityType;

	public float radius => property.radius;

	public string name => property.name;

	public string widgetPath => property.widgetPath;

	public IReadOnlyList<int> weaknessTypeList => property.weaknessTypeList;

	public string actionBarHead => property.actionBarHead;

	public string inActiveIconPath => property.inActiveIconPath;

	public LVector2 pos
	{
		get
		{
			return mPos;
		}
		set
		{
			mPos = value;
			GetComponent<CollisionViewComponent>(ETComponentType.CollisionViewComponent)?.SetPos(mPos);
		}
	}

	public LVector2 forward
	{
		get
		{
			if (!(mForward == LVector2.zero))
			{
				return mForward;
			}
			return LVector2.up;
		}
		set
		{
			mForward = value;
		}
	}

	LVector2 IUnit.pos => GetPos();

	LFloat IUnit.radius => (property?.radius ?? 0f).ToLFloat();

	int IUnit.teamIndex => teamIndex;

	EUnitType IUnit.unitType => unitType;

	IUnit IUnit.summoner => Singleton<BattleManager>.Instance.ctrl.data.GetUnit(summoner);

	public bool IsDead()
	{
		return Exists<DeadViewComponent>(ETComponentType.DeadViewComponent);
	}

	public bool IsDead(bool waitDead, bool realDead = true)
	{
		if (!disposed)
		{
			if (waitDead | realDead)
			{
				return IsDead();
			}
			return false;
		}
		return true;
	}

	public ISkill GetSkill(int nSkillID)
	{
		SkillViewComponent component = GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		if (component == null || !component.TryGetSkill(nSkillID, out var skill))
		{
			return null;
		}
		return skill;
	}

	public virtual bool ContainsBuffTag(int tag)
	{
		List<BuffView> list = GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent)?.buffs;
		if (list == null)
		{
			return false;
		}
		foreach (BuffView item in list)
		{
			if (item.visible && TableCenter.buff.Get(item.buffID).Tag.Contains(tag))
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnDispose()
	{
		guid = 0;
		disposed = true;
	}

	public virtual async UniTask InitializeView()
	{
		if (await GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).Initialize())
		{
			GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent).Initialize();
			GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).Initialize();
			GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent).OnEnable();
			GetComponent<UnitAccessoryViewComponent>(ETComponentType.UnitAccessoryViewComponent).Initialize();
		}
		disposed = false;
	}

	public void OnPause(bool pause)
	{
		BattleTimelineComponent component = GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent);
		if (component != null)
		{
			if (pause)
			{
				component.Pause();
			}
			else
			{
				component.Resume();
			}
		}
		GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent)?.Pause(pause);
		if (pause)
		{
			GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent)?.SetAnimeSpeed(0f);
		}
	}

	public bool IsBoss()
	{
		if (unitType == EUnitType.Monster)
		{
			return TableCenter.monster.Get(configID).IsBoss;
		}
		return false;
	}

	public bool IsBossHpBar()
	{
		if (unitType == EUnitType.Monster)
		{
			CfgMonster cfgMonster = TableCenter.monster.Get(configID);
			if (cfgMonster.IsBoss)
			{
				return !string.IsNullOrEmpty(cfgMonster.HpUI);
			}
			return false;
		}
		return false;
	}

	public virtual AttributeProperty GetAttr()
	{
		return GetComponent<AttributeViewComponent>(ETComponentType.AttributeViewComponent).attr;
	}

	public LFloatMath.Math.Random GetBattleRandom()
	{
		throw new NotImplementedException();
	}

	public int GetBattleRound()
	{
		return (Singleton<BattleManager>.Instance?.ctrl?.data?.realRound).GetValueOrDefault();
	}

	public EBackstabType CheckBackstab(LVector2 aspect)
	{
		return BattleUtil.CheckBackstab(mForward, aspect, backstabRange);
	}

	public int GetSkillLevel(int skillId, ESkillType skillType = ESkillType.None)
	{
		SkillViewComponent component = GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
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
		for (int i = 0; i < component.allSkills.Count; i++)
		{
			SkillViewComponent.SkillView skillView = component.allSkills.get_Item(i);
			if ((skillView.skillType & skillType) != 0)
			{
				return skillView.lv;
			}
		}
		return 0;
	}

	public IFormulaObject GetUnitByCid(int configId)
	{
		List<UnitView> list = Singleton<BattleManager>.Instance?.ctrl?.data?.units;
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

	public virtual IEnumerable<IFormulaObject> GetUnits(int nTeamIndex)
	{
		if (nTeamIndex < 0)
		{
			return Singleton<BattleManager>.Instance.ctrl.data.units;
		}
		if (Singleton<BattleManager>.Instance.ctrl.data.teams.TryGetValue(nTeamIndex, out var value))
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
		BuffViewComponent component = GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (buffID > 0)
		{
			for (int i = 0; i < component.buffs.Count; i++)
			{
				BuffView buffView = component.buffs.get_Item(i);
				if (buffView.visible && buffView.buffID == buffID)
				{
					num += buffView.stack;
				}
			}
		}
		else if (tag > 0)
		{
			for (int j = 0; j < component.buffs.Count; j++)
			{
				BuffView buffView2 = component.buffs.get_Item(j);
				if (buffView2.visible)
				{
					CfgBuff cfgBuff = TableCenter.buff.Get(buffView2.buffID);
					if (cfgBuff != null && cfgBuff.Tag.Contains(tag))
					{
						num += buffView2.stack;
					}
				}
			}
		}
		return num;
	}

	public virtual int GetBuffGroupStack(int group)
	{
		int num = 0;
		BuffViewComponent component = GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (group > 0)
		{
			for (int i = 0; i < component.buffs.Count; i++)
			{
				BuffView buffView = component.buffs.get_Item(i);
				if (buffView.visible)
				{
					CfgBuff cfgBuff = TableCenter.buff.Get(buffView.buffID);
					if (cfgBuff != null && cfgBuff.Group == group)
					{
						num += buffView.stack;
					}
				}
			}
		}
		return num;
	}

	public virtual int GetShield()
	{
		return GetComponent<BuffViewComponent>(ETComponentType.BuffComponent).shield;
	}

	public virtual T GetCustomProperty<T>(ECustomProperty propertyType)
	{
		CustomPropertyViewComponent component = GetComponent<CustomPropertyViewComponent>(ETComponentType.CustomPropertyViewComponent);
		if (component == null)
		{
			return default;
		}
		return component.GetProperty<T>(propertyType);
	}

	public int GetCustomProperty(string propertyKey)
	{
		return 0;
	}

	public virtual LVector2 GetPos()
	{
		UnitViewComponent component = GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		if (!(component?.transform != null))
		{
			return pos;
		}
		return component.position.ToLVector2XZ();
	}

	public EUnitType GetUnitType()
	{
		return unitType;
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
