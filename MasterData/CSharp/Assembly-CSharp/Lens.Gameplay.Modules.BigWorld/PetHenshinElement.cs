using Azur.Core.MMap;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class PetHenshinElement : BaseElement
{
	public bool isCallback;

	private ConfigTPetHenshinElementParams realConfig;

	public int targetPetConfigID { get; private set; }

	public int endSkillID { get; private set; }

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		if (!(p_executor.entity is PetEntity))
		{
			free = true;
			return false;
		}
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		return true;
	}

	protected override void OnInitTotalTime()
	{
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[1]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		totalTime = CheckIsForever(num);
	}

	public override void Execute()
	{
		base.Execute();
		if (isCallback)
		{
			return;
		}
		using PetHenshinTransmitArgs petHenshinTransmitArgs = ClassManager.Get<PetHenshinTransmitArgs>();
		petHenshinTransmitArgs.isStart = true;
		petHenshinTransmitArgs.elementConfig = realConfig;
		petHenshinTransmitArgs.targetPetConfigID = targetPetConfigID;
		petHenshinTransmitArgs.endSkillID = endSkillID;
		p_executor.entity.Transmit(ETransmitType.PetHenshinStart, petHenshinTransmitArgs);
		free = true;
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		realConfig = param.ReadAs<ConfigTPetHenshinElementParams>();
		ParseBase(realConfig, source, verifyInfo);
		ConfigTPetHenshinElementParams configTPetHenshinElementParams = realConfig;
		isLasting = true;
		targetPetConfigID = configTPetHenshinElementParams.targetPetConfigID;
		endSkillID = configTPetHenshinElementParams.endSkillID;
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		if (element.endTime > endTime)
		{
			totalTime = duration + element.totalTime;
		}
		int num = element.numberLayers;
		numberLayers += num;
		numberLayers = MyMath.Min(combineNumber, numberLayers);
	}

	protected override void OnReset_Internal()
	{
		if (isCallback)
		{
			using PetHenshinTransmitArgs petHenshinTransmitArgs = ClassManager.Get<PetHenshinTransmitArgs>();
			petHenshinTransmitArgs.isStart = false;
			p_source.entity?.Transmit(ETransmitType.PetHenshinEnd, petHenshinTransmitArgs);
		}
		totalTime = 0f;
		targetPetConfigID = 0;
		endSkillID = 0;
		isCallback = false;
		realConfig = default;
	}
}
