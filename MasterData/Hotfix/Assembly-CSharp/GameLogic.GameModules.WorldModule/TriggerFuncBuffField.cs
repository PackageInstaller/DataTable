using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncBuffField : TriggerFunc
{
	private struct ZoneBuffIncomer(DCombater c)
	{
		public DCombater combater = c;

		public List<int> listBuffId = new List<int>();
	}

	private Dictionary<Character, ZoneBuffIncomer> _incomers = new Dictionary<Character, ZoneBuffIncomer>();

	private List<DCombater> _combaters = new List<DCombater>();

	private List<bool> _valids = new List<bool>();

	public override void Init(WorldTrigger trigger, WorldTrigger.Param param, Collider col)
	{
		base.Init(trigger, param, col);
		List<Member> list = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target)?.Team?.Members;
		if (list == null)
		{
			return;
		}
		foreach (Member item in list)
		{
			if (item.combater != null)
			{
				_combaters.Add(item.combater);
				_valids.Add(item: false);
			}
		}
	}

	public override void Dispose()
	{
		_combaters.Clear();
		_valids.Clear();
		foreach (KeyValuePair<Character, ZoneBuffIncomer> incomer in _incomers)
		{
			for (int i = 0; i < incomer.Value.listBuffId.Count; i++)
			{
				incomer.Value.combater.DestroyBuffByBuffId(incomer.Value.listBuffId.get_Item(i));
			}
			incomer.Value.listBuffId.Clear();
		}
		_incomers.Clear();
	}

	public override void Update()
	{
		if (_combaters == null)
		{
			return;
		}
		for (int i = 0; i < _combaters.Count; i++)
		{
			if (_combaters.get_Item(i) == null || !(_combaters.get_Item(i).BindChar != null) || _valids.get_Item(i) == _combaters.get_Item(i).Valid || !_trigger.triggerTag.Check(_combaters.get_Item(i).BindChar.Trait))
			{
				continue;
			}
			_valids.set_Item(i, _combaters.get_Item(i).Valid);
			if (_valids.get_Item(i))
			{
				Collider bodyCollider = _combaters.get_Item(i).BindChar.ActiveModel.BodyCollider;
				Collider col = _trigger.Col;
				if (bodyCollider.bounds.Intersects(col.bounds))
				{
					CharacterEnter(_combaters.get_Item(i).BindChar, bodyCollider);
				}
			}
			else
			{
				CharacterExit(_combaters.get_Item(i).BindChar, null);
			}
		}
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		DCombatBulletSkill dCombatBulletSkill = _param.GetObject<DCombatBulletSkill>(0) ?? _col.GetComponentInParent<DCombatBulletSkill>();
		float num = _param.GetFloat(0);
		int effectAngle = _param.GetInt(3);
		if (num > 0f && !CheckInRing(num, effectAngle, other))
		{
			return false;
		}
		int num2 = _param.GetInt(0);
		bool flag = _param.GetInt(1) == 1;
		bool flag2 = _param.GetInt(2) == 1;
		if (!_incomers.TryGetValue(character, out var _))
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(character);
			if (validCombater != null)
			{
				if (dCombatBulletSkill != null && dCombatBulletSkill.BulletData != null)
				{
					if (validCombater.Camp != dCombatBulletSkill.Instigator?.combater?.Camp)
					{
						if (validCombater.GhostInvincible > dCombatBulletSkill.BulletData.supressInvincibleLevel)
						{
							return false;
						}
						if (validCombater.Core.GetInvincibleLevel(dCombatBulletSkill.transform.position) > dCombatBulletSkill.BulletData.supressInvincibleLevel)
						{
							return false;
						}
					}
					if (!dCombatBulletSkill.TargetFilter(dCombatBulletSkill.BulletData.target, validCombater))
					{
						return false;
					}
					dCombatBulletSkill.HitCounter++;
				}
				_incomers.set_Item(character, new ZoneBuffIncomer(validCombater));
				if (flag)
				{
					if (flag2 && dCombatBulletSkill != null && dCombatBulletSkill.Skill != null)
					{
						num2 += dCombatBulletSkill.Skill.RawLevelWithAwake;
					}
					DCombatDefine.CombatContext in_instigator = _param.GetObject<DCombatDefine.CombatContext>(1);
					List<int> list = validCombater.CreateBuffGroup(num2, float.PositiveInfinity, in_instigator, in_allowNegativeGroup: false, in_allowNegativeBuff: false);
					for (int i = 0; i < list.Count; i++)
					{
						_incomers.get_Item(character).listBuffId.Add(list.get_Item(i));
					}
				}
				else
				{
					if (flag2 && dCombatBulletSkill != null && dCombatBulletSkill.Skill != null)
					{
						num2 += dCombatBulletSkill.Skill.RawLevelWithAwake;
					}
					DCombatDefine.CombatContext instigator = _param.GetObject<DCombatDefine.CombatContext>(1);
					DCombatBuff dCombatBuff = validCombater.CreateBuff(num2, float.PositiveInfinity, instigator);
					if (dCombatBuff != null)
					{
						_incomers.get_Item(character).listBuffId.Add(dCombatBuff.ID);
					}
				}
			}
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
		if (_incomers.TryGetValue(character, out var value))
		{
			for (int i = 0; i < value.listBuffId.Count; i++)
			{
				value.combater.DestroyBuffByBuffId(value.listBuffId.get_Item(i));
			}
			_incomers.Remove(character);
		}
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}
}
