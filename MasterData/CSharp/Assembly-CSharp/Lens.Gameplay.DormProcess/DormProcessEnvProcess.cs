using Azur.Gameplay;
using Azur.Gameplay.Core;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.WorldScene.Plant;
using Lens.Gameplay.Managers.WorldScene.Streaming;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Internal;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.DormProcess;

public class DormProcessEnvProcess : DormProcessProcess
{
	private TagState m_StoryAbility;

	private Transform m_WorldSceneSoundTrigger;

	private bool m_isAsm;

	private bool m_isEnableAlwaysRefresh0;

	public override void OnReset()
	{
		base.OnReset();
		m_StoryAbility = null;
		m_WorldSceneSoundTrigger = null;
		m_isAsm = false;
		m_isEnableAlwaysRefresh0 = false;
	}

	protected override void OnStart(VarList args = null)
	{
		InternalSetEnv();
		state = EDormProcessProcessState.Ready;
	}

	public void OnSectionLoaded()
	{
		InternalSetEnv_OnSectionLoaded();
	}

	public void Revert()
	{
		InternalUnsetEnv();
		state = EDormProcessProcessState.Complete;
	}

	private void InternalSetEnv()
	{
		ActiveAbility();
		SetSpecialWorldEntityActive(isActive: false);
		if (EntityManager.ControllingEntity != null)
		{
			SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
			EntityManager.ControllingEntity.entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
			EntityManager.ControllingEntity.entity.Transmit(ETransmitType.StopSkillEffect, null);
			skillStopTransmitArgs.Free();
			TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
			transmitTriggerParams.entityID = EntityManager.ControllingEntity.entity.data.entityId;
			SmartTriggerManager.Trigger(ETriggerType.HideWeapon, transmitTriggerParams);
			ClassManager.Free(transmitTriggerParams);
			StopPetSkill();
		}
		if (EntityManager.MainPlayer?.entity != null)
		{
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.ReSetDefaultListenerTransformation, null);
		}
		BlurBackgroundFeatureStack.SetBlurRadius(0f);
		if (controller.storyType != EDormProcessType.FreedomDialog)
		{
			EntityManager.SetHeroIgnoreHurt(_ignore: true);
		}
		_ = controller.storyType;
		_ = 2;
		PlantStreaming.SetUseSmooth(smooth: false);
		RealWeather.StorySetUpdateBatch(state: false);
		UniversalRenderPipeline.GamePlayEnterStory(enable: true);
		if (AppConfigManager.IsMobilePlatform)
		{
			DisableAsm();
			OpenCSMRefresh();
		}
	}

	private void InternalSetEnv_OnSectionLoaded()
	{
		AzurWorld.breakableItemMgr.SetUseBatch(useBatch: false);
		AddWorldSceneSound();
	}

	private void InternalUnsetEnv()
	{
		DeactiveAbility();
		RemoveWorldSceneSound();
		SetSpecialWorldEntityActive(isActive: true);
		if (EntityManager.MainPlayer?.entity != null)
		{
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.SetDefaultListenerTransformation, null);
		}
		if (controller.storyType != EDormProcessType.FreedomDialog)
		{
			EntityManager.SetHeroIgnoreHurt(_ignore: false);
		}
		if (!controller.isForceDispose)
		{
			_ = controller.storyType;
			_ = 2;
			AzurWorld.breakableItemMgr.SetUseBatch(useBatch: true);
			PlantStreaming.SetUseSmooth(smooth: true);
			RealWeather.StorySetUpdateBatch(state: true);
			UniversalRenderPipeline.GamePlayEnterStory(enable: false);
			if (AppConfigManager.IsMobilePlatform)
			{
				RestoreAsm();
				RestoreCSMRefresh();
			}
		}
	}

	private void ActiveAbility()
	{
		if (m_StoryAbility == null)
		{
			m_StoryAbility = TagStateManager.CreateState("Story/story");
		}
		m_StoryAbility.TryActive();
	}

	private void DeactiveAbility()
	{
		if (m_StoryAbility != null)
		{
			TagStateManager.ReleaseState(m_StoryAbility);
			m_StoryAbility = null;
		}
	}

	private void AddWorldSceneSound()
	{
		if (controller != null && controller.section != null && controller.section.transform != null)
		{
			m_WorldSceneSoundTrigger = controller.section.transform.Find("[AudioTrigger]");
			if (m_WorldSceneSoundTrigger != null)
			{
				WorldSceneSoundManager.AddCheckTransform(m_WorldSceneSoundTrigger);
			}
		}
	}

	private void RemoveWorldSceneSound()
	{
		if (m_WorldSceneSoundTrigger != null)
		{
			WorldSceneSoundManager.RemoveCheckTransform(m_WorldSceneSoundTrigger);
			m_WorldSceneSoundTrigger = null;
		}
	}

	private void StopPetSkill()
	{
		if (EntityManager.ControllingEntity.entity is HeroEntity heroEntity)
		{
			PetEntity petEntity = heroEntity.data.petEntity?.GetEntity<PetEntity>();
			if (petEntity != null)
			{
				SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				petEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
				petEntity.Transmit(ETransmitType.StopSkillEffect, null);
				skillStopTransmitArgs.Free();
			}
		}
	}

	private void DisableAsm()
	{
		QualityAgent<AzurShadowASMSettings> aSM = AzurPipelineQualityIDs.ASM;
		if (aSM != null)
		{
			m_isAsm = aSM.GetBoolValue("AsmEnable");
			if (m_isAsm)
			{
				aSM.OverrideValue("AsmEnable", newValue: false);
			}
		}
	}

	private void RestoreAsm()
	{
		QualityAgent<AzurShadowASMSettings> aSM = AzurPipelineQualityIDs.ASM;
		if (aSM != null && m_isAsm)
		{
			aSM.OverrideValue("AsmEnable", newValue: true);
		}
	}

	private void OpenCSMRefresh()
	{
		QualityAgent<AzurShadowCasterSettings> shadowCasterSetting = AzurPipelineQualityIDs.ShadowCasterSetting;
		if (shadowCasterSetting != null)
		{
			m_isEnableAlwaysRefresh0 = shadowCasterSetting.GetBoolValue("shadowCacheAlwaysRefresh0");
			if (!m_isEnableAlwaysRefresh0)
			{
				shadowCasterSetting.OverrideValue("shadowCacheAlwaysRefresh0", newValue: true);
			}
		}
	}

	private void RestoreCSMRefresh()
	{
		QualityAgent<AzurShadowCasterSettings> shadowCasterSetting = AzurPipelineQualityIDs.ShadowCasterSetting;
		if (shadowCasterSetting != null && !m_isEnableAlwaysRefresh0)
		{
			shadowCasterSetting.OverrideValue("shadowCacheAlwaysRefresh0", newValue: false);
		}
	}

	private void SetSpecialWorldEntityActive(bool isActive)
	{
		AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", isActive, WorldConst.EAzurWorldNodeHideType.PlayStory);
	}
}
