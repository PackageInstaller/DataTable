using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class SkillComponent : TComponent
{
	private class SkillExecuteData
	{
		public Skill skill;

		public int maxTurnCount;

		public int curTurnCount;

		public int maxSkillCount;

		public int curSkillCount;

		public int maxRoundCount;

		public int curRoundCount;
	}

	private BattleUpdateResultContrller _resultCtrl;

	public List<Skill> skills = new List<Skill>();

	private Dictionary<int, Skill> _skillDict = new Dictionary<int, Skill>();

	private Unit _unit;

	private List<int> _skillOrder = new List<int>();

	private Dictionary<int, SkillExecuteData> _triggerData = new Dictionary<int, SkillExecuteData>();

	protected override void OnDispose()
	{
		DisableAll();
		skills.Clear();
		_skillDict.Clear();
		_skillOrder.Clear();
		_triggerData.Clear();
		_resultCtrl = null;
	}

	public override void OnCreate(TEntity entity)
	{
		_unit = entity as Unit;
	}

	public void Initialize(Dictionary<int, int> skills, bool removePetSkill)
	{
		List<(int, (SkillConfig, int))> list = new List<(int, (SkillConfig, int))>();
		foreach (KeyValuePair<int, int> skill2 in skills)
		{
			int key = skill2.Key;
			SkillConfig config = SkillFactory.GetConfig(key);
			if (config != null)
			{
				list.Add((key, (config, skill2.Value)));
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			(int, (SkillConfig, int)) tuple = list.get_Item(i);
			Skill skill = SkillFactory.CreateSkill(tuple.Item1, tuple.Item2.Item1, tuple.Item2.Item2, _unit);
			if (!removePetSkill || skill.skillType != ESkillType.PetSkill)
			{
				AddSkill(skill, initialing: true);
			}
		}
	}

	public void OnEnable()
	{
		EnableAll();
	}

	public bool AddSkill(Skill skill, bool initialing = false)
	{
		if (skill == null)
		{
			return false;
		}
		if (!_skillDict.TryAdd(skill.skillID, skill))
		{
			return false;
		}
		skill.executor = _unit;
		skills.Add(skill);
		if (skill.config.MaxTurnCount > 0 || skill.config.MaxSkillCount > 0 || skill.config.MaxRoundCount > 0)
		{
			SkillExecuteData value = new SkillExecuteData
			{
				skill = skill,
				maxTurnCount = skill.config.MaxTurnCount,
				maxSkillCount = skill.config.MaxSkillCount,
				maxRoundCount = skill.config.MaxRoundCount,
				curTurnCount = 0,
				curSkillCount = 0,
				curRoundCount = 0
			};
			_triggerData.Add(skill.skillID, value);
		}
		if (!initialing)
		{
			if (_resultCtrl == null)
			{
				_resultCtrl = _unit.battle.playCtrl.resultCtrl;
			}
			BattleUpdatePOD rPOD = BattleUpdateFactory.CreateAddSkill(_unit.guid, add: true, skill.skillID, skill.lv, skill.baseSkill);
			_resultCtrl.Add(rPOD);
			skill.Enable();
		}
		return true;
	}

	public bool TryGetSkill(int skillID, out Skill skill)
	{
		if (skillID == -1)
		{
			skillID = _unit.GetComponent<PetComponent>(ETComponentType.PetComponent).petSkill;
		}
		return _skillDict.TryGetValue(skillID, out skill);
	}

	public void EnableSkill(int nSkillID)
	{
		skills.Find((Skill x) => x.skillID == nSkillID)?.Enable();
	}

	public void DisableSkill(int nSkillID)
	{
		skills.Find((Skill x) => x.skillID == nSkillID)?.Disable();
	}

	public void RemoveSkill(Skill rSkill)
	{
		if (rSkill != null)
		{
			if (_resultCtrl == null)
			{
				_resultCtrl = _unit.battle.playCtrl.resultCtrl;
			}
			if (_skillDict.Remove(rSkill.skillID))
			{
				BattleUpdatePOD rPOD = BattleUpdateFactory.CreateAddSkill(_unit.guid, add: false, rSkill.skillID, rSkill.lv);
				_resultCtrl.Add(rPOD);
				skills.Remove(rSkill);
				_skillOrder.Remove(rSkill.skillID);
				_triggerData.Remove(rSkill.skillID);
				rSkill.Dispose();
			}
		}
	}

	public void SetSkillOrder(IReadOnlyList<int> order)
	{
		_skillOrder.Clear();
		_skillOrder.AddRange(order);
		BattleUpdatePOD rPOD = BattleUpdateFactory.CreateSkillOrder(_unit, _skillOrder);
		_unit.battle.playCtrl.resultCtrl.Add(rPOD);
	}

	public int GetOrderSkill(int roundNum)
	{
		if (roundNum == 0)
		{
			return skills.Find((Skill x) => (x.skillType & ESkillType.NorAtk) > ESkillType.None)?.skillID ?? (-1);
		}
		if (_skillOrder.Count > 0)
		{
			return _skillOrder.get_Item((roundNum - 1) % _skillOrder.Count);
		}
		return -1;
	}

	public bool TryTrigger(int nSkillID)
	{
		if (_triggerData.TryGetValue(nSkillID, out var value))
		{
			value.curTurnCount++;
			value.curSkillCount++;
			value.curRoundCount++;
			if ((value.maxTurnCount <= 0 || value.curTurnCount <= value.maxTurnCount) && (value.maxSkillCount <= 0 || value.curSkillCount <= value.maxSkillCount))
			{
				if (value.maxRoundCount > 0)
				{
					return value.curRoundCount <= value.maxRoundCount;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	public void OnRoundStart()
	{
		foreach (KeyValuePair<int, SkillExecuteData> triggerDatum in _triggerData)
		{
			triggerDatum.Value.curRoundCount = 0;
		}
		for (int i = 0; i < skills.Count; i++)
		{
			skills.get_Item(i).OnRoundStart();
		}
	}

	public void OnTurnStart()
	{
		foreach (KeyValuePair<int, SkillExecuteData> triggerDatum in _triggerData)
		{
			triggerDatum.Value.curTurnCount = 0;
		}
	}

	public void OnTurnSkillStart()
	{
		foreach (KeyValuePair<int, SkillExecuteData> triggerDatum in _triggerData)
		{
			triggerDatum.Value.curSkillCount = 0;
		}
	}

	public void OnRemoved()
	{
		for (int i = 0; i < skills.Count; i++)
		{
			Skill skill = skills.get_Item(i);
			for (int j = 0; j < skill.triggers.Length; j++)
			{
				skill.triggers[j]?.Disable();
			}
		}
	}

	public void OnDead()
	{
		DisableAll();
	}

	public void Relive()
	{
		EnableAll();
	}

	private void EnableAll()
	{
		for (int i = 0; i < skills.Count; i++)
		{
			skills.get_Item(i).Enable();
		}
	}

	private void DisableAll()
	{
		for (int i = 0; i < skills.Count; i++)
		{
			skills.get_Item(i).Disable();
		}
	}
}
