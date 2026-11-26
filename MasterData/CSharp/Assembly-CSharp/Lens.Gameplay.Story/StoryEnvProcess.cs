using Azur.Gameplay;
using Azur.Gameplay.Core;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.WorldScene.Plant;
using Lens.Gameplay.Managers.WorldScene.Streaming;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Internal;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.Story;

public class StoryEnvProcess : StoryProcess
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
		state = EStoryProcessState.Ready;
	}

	public void OnSectionLoaded()
	{
		InternalSetEnv_OnSectionLoaded();
	}

	public void Revert()
	{
		InternalUnsetEnv();
		state = EStoryProcessState.Complete;
	}

	private void InternalSetEnv()
	{
		_ = StoryAnimManager.instance;
		ActiveAbility();
		if (EntityManager.ControllingEntity != null)
		{
			SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
			EntityManager.ControllingEntity.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.SkillStop, skillStopTransmitArgs);
			EntityManager.ControllingEntity.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.StopSkillEffect, null);
			skillStopTransmitArgs.Free();
			TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
			transmitTriggerParams.entityID = EntityManager.ControllingEntity.entity.data.entityId;
			SmartTriggerManager.Trigger(ETriggerType.HideWeapon, transmitTriggerParams);
			ClassManager.Free(transmitTriggerParams);
			StopPetSkill();
		}
		if (EntityManager.MainPlayer?.entity != null)
		{
			EntityManager.MainPlayer.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.ReSetDefaultListenerTransformation, null);
		}
		BlurBackgroundFeatureStack.SetBlurRadius(0f);
		if (controller.storyType != StoryType.FreedomDialog)
		{
			EntityManager.SetHeroIgnoreHurt(_ignore: true);
		}
		if (controller.storyType != StoryType.FreedomDialog)
		{
			HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
			if (hudBlock != null)
			{
				hudBlock.SetHudLock("Story", state: true);
			}
			AzurWorld.screenHudMgr.SetHudBlock("Story", isBlock: true);
		}
		AzurWorld.InteractMgr?.SetAllWorldInteractUIVisible(visible: false, "Story");
		PlantStreaming.SetUseSmooth(smooth: false);
		RealWeather.StorySetUpdateBatch(state: false);
		UniversalRenderPipeline.GamePlayEnterStory(enable: true);
		SingletonMono<FrameRateManager>.Instance.SetDynamicFrameRateEnable(EDynamicFrameRateType.Story, enable: true);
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
		if (EntityManager.MainPlayer?.entity != null)
		{
			EntityManager.MainPlayer.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.SetDefaultListenerTransformation, null);
		}
		if (controller.storyType != StoryType.FreedomDialog)
		{
			EntityManager.SetHeroIgnoreHurt(_ignore: false);
		}
		AzurWorld.InteractMgr?.SetAllWorldInteractUIVisible(visible: true, "Story");
		if (controller.isForceDispose)
		{
			return;
		}
		if (controller.storyType != StoryType.FreedomDialog)
		{
			HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
			if (hudBlock != null)
			{
				hudBlock.SetHudLock("Story", state: false);
			}
			AzurWorld.screenHudMgr.SetHudBlock("Story", isBlock: false);
		}
		AzurWorld.breakableItemMgr.SetUseBatch(useBatch: true);
		StoryCommonAsset storyCommonAsset = controller?.dataConfig?.GetConfig<StoryCommonAsset>();
		if ((bool)storyCommonAsset && storyCommonAsset.HideScene)
		{
			AzurWorld.visbleMgr?.SetArtSceneVisible(storyCommonAsset.HideScene, VisibleConst.EArtSceneHideReason.Story);
		}
		PlantStreaming.SetUseSmooth(smooth: true);
		RealWeather.StorySetUpdateBatch(state: true);
		UniversalRenderPipeline.GamePlayEnterStory(enable: false);
		SingletonMono<FrameRateManager>.Instance.SetDynamicFrameRateEnable(EDynamicFrameRateType.Story, enable: false);
		if (AppConfigManager.IsMobilePlatform)
		{
			RestoreAsm();
			RestoreCSMRefresh();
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
		StoryCommonAsset storyCommonAsset = controller?.dataConfig?.GetConfig<StoryCommonAsset>();
		if ((bool)storyCommonAsset && storyCommonAsset.HideScene)
		{
			AzurWorld.visbleMgr?.SetArtSceneVisible(!storyCommonAsset.HideScene, VisibleConst.EArtSceneHideReason.Story);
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
				petEntity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.SkillStop, skillStopTransmitArgs);
				petEntity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.StopSkillEffect, null);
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
		UniversalRenderPipeline.RequestCsmFullRefresh();
		QualityAgent<AzurShadowCasterSettings> shadowCasterSetting = AzurPipelineQualityIDs.ShadowCasterSetting;
		if (shadowCasterSetting != null && !m_isEnableAlwaysRefresh0)
		{
			shadowCasterSetting.OverrideValue("shadowCacheAlwaysRefresh0", newValue: false);
		}
	}
}
