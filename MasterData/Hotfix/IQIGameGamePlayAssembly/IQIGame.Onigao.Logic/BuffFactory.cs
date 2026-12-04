using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public static class BuffFactory
{
	private static BuffEffective[] _effectiveMap;

	private static int _nextGuid = 1;

	public static BuffHandler CreateBuff(BuffComponent rMaker, BuffComponent rTarget, int nBuffID)
	{
		CfgBuff cfgBuff = TableCenter.buff.Get(nBuffID);
		if (cfgBuff == null)
		{
			return null;
		}
		BuffHandler buffHandler = ClassPool.Get<BuffHandler>();
		buffHandler.guid = _nextGuid++;
		buffHandler.maker = rMaker;
		buffHandler.target = rTarget;
		buffHandler.buffID = nBuffID;
		buffHandler.config = cfgBuff;
		buffHandler.maxStack = cfgBuff.MaxNum;
		buffHandler.addType = (EBuffAddType)cfgBuff.AddType;
		buffHandler.timeDuration = cfgBuff.Duration;
		buffHandler.triggerType = (EBuffDotTriggerType)cfgBuff.DotExecute;
		IReadOnlyList<int> effect = buffHandler.config.Effect;
		for (int i = 0; i < effect.Count; i++)
		{
			buffHandler.effectives.Add(CreateEffective(effect.get_Item(i), rTarget));
		}
		if (cfgBuff.Dot.Count > 0)
		{
			buffHandler.dotFormula = cfgBuff.Dot.get_Item(0);
			buffHandler.dotType = cfgBuff.DotType;
			if (buffHandler.dotType == 0 && cfgBuff.Dot.Count > 1)
			{
				buffHandler.dotDamageType = (EDamageType)(1 << cfgBuff.Dot.get_Item(1));
			}
		}
		return buffHandler;
	}

	private static BuffEffectData CreateEffective(int nEffectiveID, BuffComponent rTarget)
	{
		BuffEffectData buffEffectData = ClassPool.Get<BuffEffectData>();
		buffEffectData.id = nEffectiveID;
		CfgBuffEffect cfgBuffEffect = TableCenter.buffeffect.Get(nEffectiveID);
		buffEffectData.param.AddRange(cfgBuffEffect.EffectParam);
		buffEffectData.paramStr.AddRange(cfgBuffEffect.EffectStringParam);
		buffEffectData.effective = GetEffective((EBuffEffectiveType)cfgBuffEffect.Type);
		buffEffectData.effective.InitProperty(buffEffectData, rTarget);
		return buffEffectData;
	}

	private static BuffEffective GetEffective(EBuffEffectiveType rType)
	{
		if (_effectiveMap == null || _effectiveMap.Length == 0)
		{
			_effectiveMap = new BuffEffective[17];
			_effectiveMap[1] = new BuffEffective_AttrChange();
			_effectiveMap[3] = new BuffEffective_Burnout();
			_effectiveMap[4] = new BuffEffective_Shield();
			_effectiveMap[5] = new BuffEffective_AddSkill();
			_effectiveMap[8] = new BuffEffective_CustomState();
			_effectiveMap[9] = new BuffEffective_ReplaceSkill();
			_effectiveMap[10] = new BuffEffective_Morph();
			_effectiveMap[11] = new BuffEffective_Dispel();
			_effectiveMap[12] = new BuffEffective_IgnoreBuff();
			_effectiveMap[13] = new BuffEffective_SkillAsType();
			_effectiveMap[14] = new BuffEffective_WorldDirection();
			_effectiveMap[15] = new BuffEffective_Halo();
			_effectiveMap[16] = new BuffEffective_ChildHalo();
		}
		return _effectiveMap[(int)rType];
	}
}
