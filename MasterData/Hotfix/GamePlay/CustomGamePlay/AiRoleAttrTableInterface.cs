using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public class AiRoleAttrTableInterface : IConfig
{
	private World _world;

	private IPbConfigService PbConfigService;

	private TbAiAttr _aiRoleAttrXlsl;

	public void Init(World world)
	{
		_world = world;
		PbConfigService = _world.GetService<IPbConfigService>(EServiceType.PbConfig);
		_aiRoleAttrXlsl = PbConfigService.GetTables().TbAiAttr;
	}

	public void Reset()
	{
	}

	public void Clear()
	{
		_world = null;
		PbConfigService = null;
	}

	public AiAttr GetAIRoleAttrConfig(int attrId)
	{
		return _aiRoleAttrXlsl.Get(attrId);
	}

	public AiAttr GetAIRoleAttrConfigWithAiID(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		return GetAIRoleAttrConfig(aIRoleAttrId);
	}

	public float GetAIRoleViewAngeAttr(int attrId)
	{
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(attrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.ViewAngle * 0.001f;
		}
		return 0f;
	}

	public float GetAIRoleEmergencyThresholdAttr(int attrId)
	{
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(attrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.EmergencyThreshold * 0.001f;
		}
		return 0f;
	}

	public float GetAIRoleViewAngeAttrByAiId(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		return GetAIRoleViewAngeAttr(aIRoleAttrId);
	}

	public float GetAIRoleEmergencyThresholdAttrByAiId(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		return GetAIRoleEmergencyThresholdAttr(aIRoleAttrId);
	}

	public float GetAIRoleSkillRateAttrByAiId(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		return GetAISkillRateAttr(aIRoleAttrId);
	}

	public float GetAISkillRateAttr(int attrId)
	{
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(attrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.SkillRate * 0.001f;
		}
		return 0f;
	}

	public float GetAIHpProbability(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(aIRoleAttrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.HpProbability * 0.001f;
		}
		return 1f;
	}

	public (float, float, float) GetLineFactor(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(aIRoleAttrId);
		if (aIRoleAttrConfig != null)
		{
			int gameMode = (int)_world.GetSingletonComponent<GameStateComponent>().GameMode;
			return ((float)((aIRoleAttrConfig.InitMainLineModeMap != null && aIRoleAttrConfig.InitMainLineModeMap.ContainsKey(gameMode)) ? aIRoleAttrConfig.InitMainLineModeMap[gameMode] : aIRoleAttrConfig.InitMainLine) * 0.001f, (float)((aIRoleAttrConfig.OccupiedLineModeMap != null && aIRoleAttrConfig.OccupiedLineModeMap.ContainsKey(gameMode)) ? aIRoleAttrConfig.OccupiedLineModeMap[gameMode] : aIRoleAttrConfig.OccupiedLine) * 0.001f, (float)((aIRoleAttrConfig.HighPlatformRouteRateModeMap != null && aIRoleAttrConfig.HighPlatformRouteRateModeMap.ContainsKey(gameMode)) ? aIRoleAttrConfig.HighPlatformRouteRateModeMap[gameMode] : aIRoleAttrConfig.HighPlatformRouteRate) * 0.001f);
		}
		return (1f, 1f, 1f);
	}

	public float GetAIHpCooldown(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(aIRoleAttrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.HpCooldown * 0.001f;
		}
		return 0f;
	}

	public int GetAIAcrossTurretMinHp(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		return GetAIRoleAttrConfig(aIRoleAttrId)?.AcrossTurretMinHp ?? 1;
	}

	public int GetAIAcrossTurretAddDis(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		return GetAIRoleAttrConfig(aIRoleAttrId)?.AcrossTurretAddDis ?? 1;
	}

	public float GetAIRoleSkillDelayAttrByAiId(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		return GetAISkillDelayAttr(aIRoleAttrId);
	}

	public float GetAISkillDelayAttr(int attrId)
	{
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(attrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.SkillDelay * 0.001f;
		}
		return 0f;
	}

	public float GetAIStepSenseRange(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(aIRoleAttrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.StepSenseRange * 0.001f;
		}
		return 0f;
	}

	public float GetAIFireSenseRange(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(aIRoleAttrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.FireSenseRange * 0.001f;
		}
		return 0f;
	}

	public float GetAIShopSpBDRate(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(aIRoleAttrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.SpecialPriorityRate * 0.001f;
		}
		return 1f;
	}

	public float GetAIBlindShopBDRate(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(aIRoleAttrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.BlindShopRate * 0.001f;
		}
		return 1f;
	}

	public float GetAIGallopRate(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(aIRoleAttrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.GallopProbability * 0.001f;
		}
		return 1f;
	}

	public float GetAIColdShopTimeMin(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(aIRoleAttrId);
		if (aIRoleAttrConfig != null && aIRoleAttrConfig.ColdShopTimeRange.Count == 2)
		{
			return (float)aIRoleAttrConfig.ColdShopTimeRange[0] * 0.001f;
		}
		return 1f;
	}

	public float GetAIColdShopTimeMax(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(aIRoleAttrId);
		if (aIRoleAttrConfig != null && aIRoleAttrConfig.ColdShopTimeRange.Count == 2)
		{
			return (float)aIRoleAttrConfig.ColdShopTimeRange[1] * 0.001f;
		}
		return 5f;
	}

	public float GetAIDragonProbability(int aiId)
	{
		int aIRoleAttrId = GameConfigManager.GetIConfigData<AiRoleTableInterface>(_world).GetAIRoleAttrId(aiId);
		AiAttr aIRoleAttrConfig = GetAIRoleAttrConfig(aIRoleAttrId);
		if (aIRoleAttrConfig != null)
		{
			return (float)aIRoleAttrConfig.DragonProbability * 0.001f;
		}
		return 1f;
	}
}
