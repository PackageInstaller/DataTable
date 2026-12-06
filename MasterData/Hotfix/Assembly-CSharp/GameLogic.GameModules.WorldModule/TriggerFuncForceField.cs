using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncForceField : TriggerFunc
{
	private List<Character> _incomers = new List<Character>();

	private Dictionary<Character, Collider> _colliders = new Dictionary<Character, Collider>();

	private int ignoreWeight;

	private int p_Field;

	private float a_Field;

	private float radius_outer;

	private float ringWidth;

	private int ringAngle;

	private float radius_inner;

	private int p_Field_inner;

	private float a_field_inner;

	private float CA_fix;

	private float CS_fix;

	private int CW_ref;

	public override void Init(WorldTrigger trigger, WorldTrigger.Param param, Collider col)
	{
		base.Init(trigger, param, col);
		ignoreWeight = _param.GetInt(0);
		p_Field = _param.GetInt(1);
		a_Field = _param.GetFloat(0);
		radius_outer = _param.GetFloat(1);
		ringWidth = _param.GetFloat(2);
		ringAngle = _param.GetInt(2);
		radius_inner = _param.GetFloat(3);
		p_Field_inner = _param.GetInt(3);
		a_field_inner = _param.GetFloat(4);
		CA_fix = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FORCEFIELD_CUSTOMSETTINGS_ATTENUATIONFIX).ToFloat10000();
		CS_fix = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FORCEFIELD_CUSTOMSETTINGS_SPEEDFIX);
		CW_ref = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FORCEFIELD_CUSTOMSETTINGS_WEIGHTFIX);
	}

	public override void Dispose()
	{
		_incomers.Clear();
		_colliders.Clear();
	}

	private float CalcSpeed(int w, float d, float r, int p, float a)
	{
		float num = Mathf.Pow(2.718282f, 0f - d / r * (a * CA_fix)) * (float)p * CS_fix;
		float num2 = Mathf.Pow(Mathf.Max(CW_ref, w), 2f);
		return num / num2;
	}

	public override void Update()
	{
		Vector3 vector = _col.bounds.center;
		DCombatBulletSkill componentInParent = _col.GetComponentInParent<DCombatBulletSkill>();
		string text = "";
		string text2 = "";
		if (componentInParent != null)
		{
			WorldMarker componentInChildren = componentInParent.GetComponentInChildren<WorldMarker>();
			if (componentInChildren != null)
			{
				vector = componentInChildren.transform.position;
			}
			text = componentInParent.targetHasBuff;
			text2 = componentInParent.targetHasElement;
		}
		float deltaTime = Time.deltaTime;
		for (int i = 0; i < _incomers.Count; i++)
		{
			if (_incomers.get_Item(i) == null || _incomers.get_Item(i).ActiveModel == null)
			{
				continue;
			}
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_incomers.get_Item(i));
			if (validCombater == null || validCombater.HasBuffType(7))
			{
				continue;
			}
			if ((!text.IsNullOrEmpty() && !validCombater.HasBuffOfAlias(text)) || (!text2.IsNullOrEmpty() && !text2.Contains(validCombater.elementType.ToString())))
			{
				break;
			}
			Vector3 position = _incomers.get_Item(i).Position;
			vector.y = position.y;
			float num = Vector3.Distance(position, vector);
			float num2 = 0f;
			int weight = validCombater.weight;
			if (ignoreWeight > 0 && weight >= ignoreWeight)
			{
				continue;
			}
			if (radius_inner > 0f && num <= radius_inner)
			{
				num2 = CalcSpeed(weight, num, radius_inner, p_Field_inner, a_field_inner);
			}
			else if (_col is CapsuleCollider capsuleCollider)
			{
				float r = capsuleCollider.radius * _col.transform.lossyScale.x;
				if ((ringWidth > 0f || ringAngle > 0) && _colliders.ContainsKey(_incomers.get_Item(i)) && !CheckInRing(ringWidth, ringAngle, _colliders.get_Item(_incomers.get_Item(i))))
				{
					continue;
				}
				num2 = CalcSpeed(weight, num, r, p_Field, a_Field);
			}
			else
			{
				float r2 = _col.bounds.size.x * _col.transform.lossyScale.x / 2f;
				if (radius_outer > 0f)
				{
					r2 = radius_outer;
				}
				num2 = CalcSpeed(weight, num, r2, p_Field, a_Field);
			}
			if (num > num2 * deltaTime)
			{
				Vector3 vector2 = (vector - position).normalized * num2;
				position += vector2 * deltaTime;
			}
			_incomers.get_Item(i).ActiveModel.Hop(position, keepDir: true, rayCheck: true, _incomers.get_Item(i).ActiveModel.useMonsterBarrier, enableCC: true);
		}
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		if (!_incomers.Contains(character) && character != null && character.ActiveModel != null && character.Trait.Check(TagEnum.Monster, TagEnum.MonsterElite, TagEnum.Player))
		{
			_incomers.Add(character);
			if (!_colliders.ContainsKey(character))
			{
				_colliders.Add(character, other);
			}
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
		_incomers.Remove(character);
		if (_colliders.ContainsKey(character))
		{
			_colliders.Remove(character);
		}
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}
}
