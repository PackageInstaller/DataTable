using Azur.Core.MMap;
using Azur.Gameplay.Core.Net;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class ReviveElement : BaseElement
{
	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInf)
	{
		ConfigTReviveElementParams param2 = param.TryReadAs<ConfigTReviveElementParams>();
		ParseBase(param2, source, verifyInf);
	}

	public override void Execute()
	{
		base.Execute();
		AliveData aliveData = p_executeData;
		if (aliveData != null)
		{
			float f = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[1]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
			if (!Macro.IsBattleSimulator)
			{
				CSReviveHero cSReviveHero = ProtoFactory.Get<CSReviveHero>();
				cSReviveHero.heroUuid = aliveData.UUID;
				cSReviveHero.reviveVal = (uint)Mathf.FloorToInt(f);
				NetManager.SendMessage(CSProtoIDType.CSProtoReviveHero, cSReviveHero);
			}
		}
	}
}
