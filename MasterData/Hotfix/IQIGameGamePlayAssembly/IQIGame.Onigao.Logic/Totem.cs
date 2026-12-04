using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class Totem : Unit
{
	public int duration;

	public override BattleUnitStatistics statistics => summoner.statistics;

	protected override void OnDispose()
	{
		base.OnDispose();
		summoner = null;
	}

	public override IPOD GeneratePOD()
	{
		return new BattleUnitViewPOD
		{
			guid = guid,
			unitType = 2,
			formationIndex = -1,
			pos = pos.ToPOD()
		};
	}

	public override void OnEnable()
	{
	}

	protected override void SetPosInternal(LVector2 rNewPos, LVector2 rForward, List<LVector2> path, int uniGuid)
	{
		pos = rNewPos;
	}

	public override void OnRoundStart()
	{
		duration--;
		if (duration < 0)
		{
			battle.playCtrl.unitCtrl.RemoveUnit(this);
			return;
		}
		TotemComponent component = GetComponent<TotemComponent>(ETComponentType.TotemComponent);
		TotemResponse totemResponse = ClassPool.Get<TotemResponse>();
		totemResponse.SetUnit(this, summoner);
		if (component.TryActive(SkillEffective_Totem_ConfigData.EActiveType.RoundStart, totemResponse, out var resp))
		{
			summoner.battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateSkillEffectiveResponseEnd(guid, resp, 0));
		}
		else
		{
			ClassPool.Put(totemResponse);
		}
	}

	public override void OnRoundEnd()
	{
		TotemComponent component = GetComponent<TotemComponent>(ETComponentType.TotemComponent);
		TotemResponse totemResponse = ClassPool.Get<TotemResponse>();
		totemResponse.SetUnit(this, summoner);
		if (component.TryActive(SkillEffective_Totem_ConfigData.EActiveType.RoundEnd, totemResponse, out var resp))
		{
			summoner.battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateSkillEffectiveResponseEnd(guid, resp, 0));
		}
		else
		{
			ClassPool.Put(totemResponse);
		}
	}

	public override AttributeProperty GetAttr()
	{
		return summoner?.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).attr;
	}

	public override T GetCustomProperty<T>(ECustomProperty propertyType)
	{
		if (summoner == null)
		{
			return default;
		}
		return summoner.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent).GetProperty<T>(propertyType);
	}
}
