using System.Collections.Generic;
using System.Text;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombaterAnalysis
{
	private string _name;

	private float _standTime;

	private int _bulletCount;

	private int _cure;

	private int _beCure;

	private int _totalHurt;

	private float _hurtTime = -1f;

	private float _notHurtTime;

	private int _dps;

	private float _lastHurt;

	private int _attack;

	private int _maxSkillDamage;

	private int _maxDamage;

	private int _skillDamageCount;

	private int _damageCount;

	private int _minHurt = -1;

	private Dictionary<int, int> _skillUseCounts;

	private Dictionary<int, int> _skillDamages;

	private Dictionary<string, Dictionary<int, int>> _hurtByEnemys;

	private Dictionary<int, int> _reactionDamages;

	private Dictionary<int, int> _buffDamages;

	public string name => _name;

	public float standTime => _standTime;

	public int bulletCount => _bulletCount;

	public int cure => _cure;

	public int beCure => _beCure;

	public int totalHurt => _totalHurt;

	public int dps => _dps;

	public float lastHurt => _lastHurt;

	public int Attack => _attack;

	public int MaxSkillDamage => _maxSkillDamage;

	public int MaxDamage => _maxDamage;

	public int AvgSkillDamage
	{
		get
		{
			if (_skillDamageCount != 0)
			{
				return GetSkillTotalDamage() / _skillDamageCount;
			}
			return 0;
		}
	}

	public int AvgDamage
	{
		get
		{
			if (_damageCount != 0)
			{
				return GetTotalDamage() / _damageCount;
			}
			return 0;
		}
	}

	public int MinHurt => _minHurt;

	public DCombaterAnalysis(DCombater combater)
	{
		_name = combater.BindChar?.Name;
		_skillUseCounts = new Dictionary<int, int>();
		_skillDamages = new Dictionary<int, int>();
		_hurtByEnemys = new Dictionary<string, Dictionary<int, int>>();
		_reactionDamages = new Dictionary<int, int>();
		_buffDamages = new Dictionary<int, int>();
		_attack = combater.GetAttributeValue(CharacterAttribKey.Attack);
	}

	public void AddStandTime(float deltaTime)
	{
		_standTime += deltaTime;
		if (_hurtTime >= 0f)
		{
			_hurtTime += deltaTime;
		}
		if (_notHurtTime >= 0f)
		{
			_notHurtTime += deltaTime;
		}
		if (_notHurtTime >= 6f)
		{
			_notHurtTime = 0f;
			_hurtTime = -1f;
			_totalHurt = 0;
			_lastHurt = 0f;
			_dps = 0;
		}
	}

	public void BulletDodge()
	{
		_bulletCount++;
	}

	public void Cure(int cure)
	{
		_cure += cure;
	}

	public void BeCure(int cure)
	{
		_beCure += cure;
	}

	public void UseSkill(int stype)
	{
		if (_skillUseCounts != null)
		{
			if (_skillUseCounts.ContainsKey(stype))
			{
				_skillUseCounts.get_Item(stype)++;
			}
			else
			{
				_skillUseCounts.Add(stype, 1);
			}
		}
	}

	public void AddSkillDamage(string alias, int damage)
	{
		if (_skillDamages != null)
		{
			int skillType = GetSkillType(alias);
			if (_skillDamages.ContainsKey(skillType))
			{
				_skillDamages.get_Item(skillType) += damage;
			}
			else
			{
				_skillDamages.Add(skillType, damage);
			}
			_skillDamageCount++;
			if (damage > _maxSkillDamage)
			{
				_maxSkillDamage = damage;
			}
			_damageCount++;
			if (damage > _maxDamage)
			{
				_maxDamage = damage;
			}
		}
	}

	public void AddHurt(string enemy, int sid, int hurt)
	{
		if (enemy == null || _hurtByEnemys == null)
		{
			return;
		}
		if (_hurtByEnemys.ContainsKey(enemy))
		{
			Dictionary<int, int> dictionary = _hurtByEnemys.get_Item(enemy);
			if (dictionary.ContainsKey(sid))
			{
				dictionary.get_Item(sid) += hurt;
			}
			else
			{
				dictionary.Add(sid, hurt);
			}
		}
		else
		{
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			dictionary2.Add(sid, hurt);
			_hurtByEnemys.Add(enemy, dictionary2);
		}
		_totalHurt += hurt;
		_lastHurt = hurt;
		if (_hurtTime == -1f)
		{
			_hurtTime = 0f;
		}
		if (_notHurtTime > 0f)
		{
			_notHurtTime = 0f;
		}
		_dps = ((!(_hurtTime <= 0f)) ? Mathf.FloorToInt((float)_totalHurt / _hurtTime) : 0);
		if (_minHurt == -1 || hurt < _minHurt)
		{
			_minHurt = hurt;
		}
	}

	public void AddReactionDamage(int btype, int damage)
	{
		if (_reactionDamages != null)
		{
			if (_reactionDamages.ContainsKey(btype))
			{
				_reactionDamages.get_Item(btype) += damage;
			}
			else
			{
				_reactionDamages.Add(btype, damage);
			}
			_damageCount++;
			if (damage > _maxDamage)
			{
				_maxDamage = damage;
			}
		}
	}

	public void AddBuffDamage(int bid, int damage)
	{
		if (_buffDamages != null)
		{
			if (_buffDamages.ContainsKey(bid))
			{
				_buffDamages.get_Item(bid) += damage;
			}
			else
			{
				_buffDamages.Add(bid, damage);
			}
			_damageCount++;
			if (damage > _maxDamage)
			{
				_maxDamage = damage;
			}
		}
	}

	public int GetTotalDamage()
	{
		int num = 0;
		num += GetSkillTotalDamage();
		num += GetReactionTotalDamage();
		if (_buffDamages != null)
		{
			foreach (int value in _buffDamages.Values)
			{
				num += value;
			}
		}
		return num;
	}

	public int GetSkillTotalDamage()
	{
		int num = 0;
		if (_skillDamages != null)
		{
			foreach (int value in _skillDamages.Values)
			{
				num += value;
			}
		}
		return num;
	}

	public int GetReactionTotalDamage()
	{
		int num = 0;
		if (_reactionDamages != null)
		{
			foreach (int value in _reactionDamages.Values)
			{
				num += value;
			}
		}
		return num;
	}

	public string GetSkillDamageInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = GetSkillTotalDamage() + GetReactionTotalDamage();
		if (_skillDamages != null)
		{
			foreach (int key in _skillDamages.Keys)
			{
				int num2 = _skillDamages.get_Item(key);
				float num3 = (float)num2 / (float)num;
				stringBuilder.Append($"{SkillName(key)}: {num2}({num3:P2}) | ");
			}
		}
		return stringBuilder.ToString();
	}

	public string GetSkillCounts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_skillUseCounts != null)
		{
			foreach (int key in _skillUseCounts.Keys)
			{
				int num = _skillUseCounts.get_Item(key);
				stringBuilder.Append($"{SkillName(key)}: {num} | ");
			}
		}
		return stringBuilder.ToString();
	}

	private string SkillName(int stype)
	{
		return stype switch
		{
			1 => "普攻", 
			10 => "蓄力", 
			0 => "战技", 
			4 => "出场技", 
			5 => "大招", 
			6 => "被动", 
			2 => "闪避", 
			_ => stype.ToString(), 
		};
	}

	private int GetSkillType(string alias)
	{
		SkillType[] array = new SkillType[7]
		{
			SkillType.NormalAttack,
			SkillType.LongPress,
			SkillType.ClassSkill,
			SkillType.SwitchSkill,
			SkillType.Ougi,
			SkillType.Condition,
			SkillType.Dodge
		};
		for (int i = 0; i < array.Length; i++)
		{
			SkillType result = array[i];
			if (alias.LineSpliteContain_and(result.ToString()))
			{
				return (int)result;
			}
		}
		return -1;
	}

	public string GetReactionDamageInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = GetSkillTotalDamage() + GetReactionTotalDamage();
		if (_reactionDamages != null)
		{
			foreach (int key in _reactionDamages.Keys)
			{
				int num2 = _reactionDamages.get_Item(key);
				float num3 = (float)num2 / (float)num;
				stringBuilder.Append($"{ReactionName(key)}: {num2}({num3:P2}) | ");
			}
		}
		return stringBuilder.ToString();
	}

	private string ReactionName(int btype)
	{
		return btype switch
		{
			4 => "共鸣", 
			5 => "火火", 
			7 => "火冰", 
			6 => "火雷", 
			8 => "火风", 
			13 => "冰火", 
			15 => "冰冰", 
			14 => "冰雷", 
			16 => "冰风", 
			9 => "雷火", 
			11 => "雷冰", 
			10 => "雷雷", 
			12 => "雷风", 
			17 => "风火", 
			19 => "风冰", 
			18 => "风雷", 
			20 => "风风", 
			_ => btype.ToString(), 
		};
	}

	public string GetBuffDamageInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_buffDamages != null)
		{
			foreach (int key in _buffDamages.Keys)
			{
				int num = _buffDamages.get_Item(key);
				stringBuilder.Append($"{key}: {num} | ");
			}
		}
		return stringBuilder.ToString();
	}

	public string GetHurtInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_hurtByEnemys != null)
		{
			foreach (string key in _hurtByEnemys.Keys)
			{
				stringBuilder.Append(key + ": ");
				Dictionary<int, int> dictionary = _hurtByEnemys.get_Item(key);
				foreach (int key2 in dictionary.Keys)
				{
					stringBuilder.Append($"{key2}={dictionary.get_Item(key2)} ");
				}
				stringBuilder.Append("|");
			}
		}
		return stringBuilder.ToString();
	}

	public void Destroy()
	{
		_skillUseCounts.Clear();
		_skillDamages.Clear();
		_hurtByEnemys.Clear();
		_reactionDamages.Clear();
		_buffDamages.Clear();
		_skillUseCounts = null;
		_skillDamages = null;
		_hurtByEnemys = null;
		_reactionDamages = null;
		_buffDamages = null;
	}
}
