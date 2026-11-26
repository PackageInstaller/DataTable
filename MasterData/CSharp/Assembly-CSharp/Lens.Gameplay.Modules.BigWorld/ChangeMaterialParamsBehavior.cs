using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class ChangeMaterialParamsBehavior : SkillBehaviorBase
{
	private AliveEntity m_aliveEntity;

	private ConfigChangeMaterialParamBehaviorData m_behaviorData;

	private AssetOperation dissolveHandle;

	private DissolveConfig m_dissolveConfig;

	public override string behaviorName { get; set; } = "ChangeMaterialParamsBehavior";

	public override void Start()
	{
		base.Start();
		if (m_behaviorData._changeMatType == ChangeMaterialParamBehaviorData.ESkillChangeMatType.ChangeColor)
		{
			ChangeMaterialParamData changeMaterialParamData = ClassManager.Get<ChangeMaterialParamData>();
			changeMaterialParamData.isOpen = m_behaviorData._isOpen;
			changeMaterialParamData.cfgPath = m_behaviorData._configPath;
			changeMaterialParamData.lerpTime = m_behaviorData._lerpTime;
			m_aliveEntity.Transmit(ETransmitType.ChangeMaterialParam, changeMaterialParamData);
			ClassManager.Free(changeMaterialParamData);
			return;
		}
		if (m_behaviorData._changeMatType == ChangeMaterialParamBehaviorData.ESkillChangeMatType.ChangeAlpha)
		{
			using (GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>())
			{
				graduallyFadeArgs.visible = !m_behaviorData._isOpen;
				graduallyFadeArgs.duration = m_behaviorData._lerpTime / 1000f;
				graduallyFadeArgs.resetProgress = false;
				m_aliveEntity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
				return;
			}
		}
		if (m_behaviorData._changeMatType != ChangeMaterialParamBehaviorData.ESkillChangeMatType.Disslove)
		{
			return;
		}
		using DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
		dissolveArgs.isShow = !m_behaviorData._isOpen;
		dissolveArgs.dissolveTime = m_behaviorData._lerpTime / 1000f;
		dissolveArgs.delaySolveTime = 0f;
		dissolveArgs.resetProgress = false;
		dissolveArgs.customConfig = m_dissolveConfig;
		m_aliveEntity.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
	}

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_aliveEntity = entity.entity as AliveEntity;
		m_behaviorData = data.ReadAs<ConfigChangeMaterialParamBehaviorData>();
		if (m_behaviorData._changeMatType == ChangeMaterialParamBehaviorData.ESkillChangeMatType.Disslove && !string.IsNullOrEmpty(m_behaviorData._configPath))
		{
			dissolveHandle = AssetManager.Instance.LoadAssetSync<DissolveConfig>($"Config/Battle/CharacterControlConfig/ChangeMaterialParam/{m_behaviorData._configPath}.asset", EAssetOperationModule.Battle);
			if (dissolveHandle.Success)
			{
				m_dissolveConfig = dissolveHandle.GetAsset<DissolveConfig>();
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_aliveEntity = null;
		m_behaviorData = default;
		if (dissolveHandle.IsValid)
		{
			dissolveHandle.Dispose();
			dissolveHandle = default;
		}
		m_dissolveConfig = null;
	}
}
