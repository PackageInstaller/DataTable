using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class ChangeMaterialParamsElement : BaseElement
{
	private ChangeMaterialParamBehaviorData.ESkillChangeMatType m_changeMatType;

	private string m_configPath;

	private float m_lerpTime;

	private AssetOperation m_dissolveHandle;

	private DissolveConfig m_dissolveConfig;

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ConfigTChangeMaterialParamsElementParams param2 = param.ReadAs<ConfigTChangeMaterialParamsElementParams>();
		ParseBase(param2, source, verifyInfo);
		m_changeMatType = param2.changeMatType;
		m_configPath = param2.configPath;
		m_lerpTime = param2.lerpTime;
		isLasting = true;
		totalTime = CheckIsForever(param2.time) / 1000f;
		if (m_changeMatType == ChangeMaterialParamBehaviorData.ESkillChangeMatType.Disslove && !string.IsNullOrEmpty(m_configPath))
		{
			m_dissolveHandle = AssetManager.Instance.LoadAssetSync<DissolveConfig>($"Config/Battle/CharacterControlConfig/ChangeMaterialParam/{m_configPath}.asset", EAssetOperationModule.Battle);
			if (m_dissolveHandle.Success)
			{
				m_dissolveConfig = m_dissolveHandle.GetAsset<DissolveConfig>();
			}
		}
	}

	public override void Execute()
	{
		base.Execute();
		ApplyChangeMaterial();
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		ApplyChangeMaterial();
	}

	private void ApplyChangeMaterial()
	{
		AliveEntity entity = executor.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		if (m_changeMatType == ChangeMaterialParamBehaviorData.ESkillChangeMatType.ChangeColor)
		{
			ChangeMaterialParamData changeMaterialParamData = ClassManager.Get<ChangeMaterialParamData>();
			changeMaterialParamData.isOpen = true;
			changeMaterialParamData.cfgPath = m_configPath;
			changeMaterialParamData.lerpTime = m_lerpTime;
			entity.Transmit(ETransmitType.ChangeMaterialParam, changeMaterialParamData);
			ClassManager.Free(changeMaterialParamData);
			return;
		}
		if (m_changeMatType == ChangeMaterialParamBehaviorData.ESkillChangeMatType.ChangeAlpha)
		{
			using (GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>())
			{
				graduallyFadeArgs.visible = false;
				graduallyFadeArgs.duration = m_lerpTime / 1000f;
				graduallyFadeArgs.resetProgress = false;
				entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
				return;
			}
		}
		if (m_changeMatType != ChangeMaterialParamBehaviorData.ESkillChangeMatType.Disslove)
		{
			return;
		}
		using DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
		dissolveArgs.isShow = false;
		dissolveArgs.dissolveTime = m_lerpTime / 1000f;
		dissolveArgs.delaySolveTime = 0f;
		dissolveArgs.resetProgress = false;
		dissolveArgs.customConfig = m_dissolveConfig;
		entity.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
	}

	private void RevertChangeMaterial()
	{
		if (!p_executed)
		{
			return;
		}
		AliveEntity aliveEntity = executor?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		if (m_changeMatType == ChangeMaterialParamBehaviorData.ESkillChangeMatType.ChangeColor)
		{
			ChangeMaterialParamData changeMaterialParamData = ClassManager.Get<ChangeMaterialParamData>();
			changeMaterialParamData.isOpen = false;
			changeMaterialParamData.cfgPath = m_configPath;
			changeMaterialParamData.lerpTime = m_lerpTime;
			aliveEntity.Transmit(ETransmitType.ChangeMaterialParam, changeMaterialParamData);
			ClassManager.Free(changeMaterialParamData);
			return;
		}
		if (m_changeMatType == ChangeMaterialParamBehaviorData.ESkillChangeMatType.ChangeAlpha)
		{
			using (GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>())
			{
				graduallyFadeArgs.visible = true;
				graduallyFadeArgs.duration = m_lerpTime / 1000f;
				graduallyFadeArgs.resetProgress = false;
				aliveEntity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
				return;
			}
		}
		if (m_changeMatType != ChangeMaterialParamBehaviorData.ESkillChangeMatType.Disslove)
		{
			return;
		}
		using DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
		dissolveArgs.isShow = true;
		dissolveArgs.dissolveTime = m_lerpTime / 1000f;
		dissolveArgs.delaySolveTime = 0f;
		dissolveArgs.resetProgress = false;
		dissolveArgs.customConfig = m_dissolveConfig;
		aliveEntity.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
	}

	protected override void OnReset_Internal()
	{
		base.OnReset_Internal();
		RevertChangeMaterial();
		ResetInternal();
	}

	protected override void OnRemoteReset_Internal()
	{
		base.OnRemoteReset_Internal();
		RevertChangeMaterial();
		ResetInternal();
	}

	private void ResetInternal()
	{
		m_changeMatType = ChangeMaterialParamBehaviorData.ESkillChangeMatType.ChangeColor;
		m_configPath = null;
		m_lerpTime = 0f;
		totalTime = 0f;
		if (m_dissolveHandle.IsValid)
		{
			m_dissolveHandle.Dispose();
			m_dissolveHandle = default;
		}
		m_dissolveConfig = null;
	}
}
