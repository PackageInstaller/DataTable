using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffAttrChange : DCombatBuff
{
	private class FinalValue
	{
		public int value;

		public DCombatBuffAttrChange represent;
	}

	private int _changeValue;

	private int _finalKey;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		string text = _buffData.stringParam[0];
		_finalKey = _buffData.intParam[0];
		if (text == DCombatDefine.TempAttributeSign.ReactionDamageBonus.ToString())
		{
			_changeValue = _buffData.intParam[1].Multi(GetCountBonus);
			_core.Self.AddReactionDamageBonus(_finalKey, _changeValue);
			return;
		}
		if (text == DCombatDefine.TempAttributeSign.TempAttribute.ToString())
		{
			_changeValue = _buffData.intParam[1].Multi(GetCountBonus);
			_core.Self.AddTempAttribute(_finalKey, _changeValue);
			return;
		}
		if (text == DCombatDefine.TempAttributeSign.WeakElementBonus.ToString())
		{
			_changeValue = _buffData.intParam[1].Multi(GetCountBonus);
			_core.Self.AddWeakElementBonus(_finalKey, _changeValue);
			return;
		}
		CharacterAttribKey characterAttribKey = (CharacterAttribKey)_finalKey;
		int num = _core.Self.BaseAttributes.Get(characterAttribKey);
		if (text.IsNullOrEmpty())
		{
			_changeValue = _buffData.intParam[1] + num * (int)_buffData.floatParam[0] / 10000;
		}
		else if (text == DCombatDefine.OtherAttributeSign.ElementDamageBonus.ToString())
		{
			int result = 0;
			int.TryParse(_core.BindChar.Data.element_type, out result);
			if (result > 0)
			{
				_finalKey = 15 + result;
				characterAttribKey = (CharacterAttribKey)_finalKey;
				_changeValue = _buffData.intParam[1];
			}
		}
		else if (text == DCombatDefine.OtherAttributeSign.ElementResist.ToString())
		{
			int result2 = 0;
			int.TryParse(_core.BindChar.Data.element_type, out result2);
			if (result2 > 0)
			{
				characterAttribKey = (CharacterAttribKey)(_finalKey = (int)DCombatDefine.resistTypes[result2]);
				_changeValue = _buffData.intParam[1];
			}
		}
		float hpRatio = _core.Self.HpRatio;
		_changeValue = _changeValue.Multi(GetCountBonus);
		int value = _core.attributes.Get(characterAttribKey) + _changeValue;
		_core.attributes.Set(characterAttribKey, value);
		_core.Self.CheckSkillAux(43, null, _core.Self, new long[1] { (long)characterAttribKey });
		if (characterAttribKey == CharacterAttribKey.HP)
		{
			_core.ResetHp(hpRatio);
		}
		_core.attrChangeBuffs.Add(this);
		CheckEffect(_core);
	}

	public override void Cancel()
	{
		string text = _buffData.stringParam[0];
		if (text == DCombatDefine.TempAttributeSign.ReactionDamageBonus.ToString())
		{
			_core.Self.AddReactionDamageBonus(_finalKey, -_changeValue);
			return;
		}
		if (text == DCombatDefine.TempAttributeSign.TempAttribute.ToString())
		{
			_core.Self.AddTempAttribute(_finalKey, -_changeValue);
			return;
		}
		if (text == DCombatDefine.TempAttributeSign.WeakElementBonus.ToString())
		{
			_core.Self.AddWeakElementBonus(_finalKey, 0);
			return;
		}
		CharacterAttribKey finalKey = (CharacterAttribKey)_finalKey;
		int num = _core.attributes.Get(finalKey);
		float hpRatio = _core.Self.HpRatio;
		_core.attributes.Set(finalKey, num - _changeValue);
		_core.Self.CheckSkillAux(43, null, _core.Self, new long[1] { (long)finalKey });
		if (finalKey == CharacterAttribKey.HP)
		{
			_core.ResetHp(hpRatio);
		}
		_core.attrChangeBuffs.Remove(this);
		CheckEffect(_core);
	}

	private static void CheckEffect(DCombatCore core)
	{
		if (core.attrChangeBuffs.Count <= 0)
		{
			return;
		}
		Dictionary<int, FinalValue> dictionary = new Dictionary<int, FinalValue>();
		for (int i = 0; i < core.attrChangeBuffs.Count; i++)
		{
			bool visible = false;
			DCombatBuffAttrChange dCombatBuffAttrChange = core.attrChangeBuffs.get_Item(i);
			int finalKey = dCombatBuffAttrChange._finalKey;
			if (!dictionary.TryGetValue(finalKey, out var value))
			{
				value = new FinalValue
				{
					value = dCombatBuffAttrChange._changeValue,
					represent = dCombatBuffAttrChange
				};
				dictionary.set_Item(finalKey, value);
				visible = true;
			}
			else
			{
				int value2 = value.value;
				value.value += dCombatBuffAttrChange._changeValue;
				if ((value2 >= 0 && value.value < 0) || (value2 < 0 && value.value >= 0))
				{
					ShowEffect(value.represent, visible: false);
					value.represent = dCombatBuffAttrChange;
					visible = true;
				}
			}
			ShowEffect(dCombatBuffAttrChange, visible);
		}
	}

	private static void ShowEffect(DCombatBuffAttrChange buff, bool visible)
	{
		if (buff != null && buff.Data != null)
		{
			for (int i = 0; i < buff.Data.effectName.Length; i++)
			{
				buff._core.Self.SetBuffEffectShow(buff.Data.effectName[i], visible);
			}
		}
	}
}
