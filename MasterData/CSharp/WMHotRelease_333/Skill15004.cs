using UnityEngine;

public class Skill15004 : Skill15002
{
	protected override void ShowChargeEffect(SkillStatus382 buff)
	{
		if (_chargeEffs.Count == 0)
		{
			GameObject item = CreateChargeEff("VFX_ju9", "bone41");
			GameObject item2 = CreateChargeEff("VFX_ju9", "bone43");
			_chargeEffs.Add(item);
			_chargeEffs.Add(item2);
		}
		for (int i = 0; i < _chargeEffs.Count; i++)
		{
			buff.SetChargeEffects(_chargeEffs.get_Item(i));
		}
	}
}
