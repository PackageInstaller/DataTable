using Azur.Gameplay;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public class NpcDialogEnvProcess : NpcDialogProcess
{
	private TagState _storyAbility;

	private bool _isAsm;

	private bool _isEnableAlwaysRefresh0;

	protected override void OnApply(NpcDialogController controller)
	{
		if (_storyAbility == null)
		{
			_storyAbility = TagStateManager.CreateState("Story/story");
		}
		_storyAbility.TryActive();
		AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: false, WorldConst.EAzurWorldNodeHideType.PlayStory);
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
		}
		if (EntityManager.MainPlayer?.entity != null)
		{
			EntityManager.MainPlayer.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.ReSetDefaultListenerTransformation, null);
		}
		BlurBackgroundFeatureStack.SetBlurRadius(0f);
		EntityManager.SetHeroIgnoreHurt(_ignore: true);
		HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
		if (hudBlock != null)
		{
			hudBlock.SetHudLock("Story", state: true);
		}
		AzurWorld.screenHudMgr.SetHudBlock("Story", isBlock: true);
		AzurWorld.InteractMgr?.SetAllWorldInteractUIVisible(visible: false, "Story");
		RealWeather.StorySetUpdateBatch(state: false);
		UniversalRenderPipeline.GamePlayEnterStory(enable: true);
		IsApplyComplete = true;
	}

	protected override void OnRevert(NpcDialogController controller)
	{
		if (_storyAbility != null)
		{
			TagStateManager.ReleaseState(_storyAbility);
			_storyAbility = null;
		}
		AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: true, WorldConst.EAzurWorldNodeHideType.PlayStory);
		if (EntityManager.MainPlayer?.entity != null)
		{
			EntityManager.MainPlayer.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.SetDefaultListenerTransformation, null);
		}
		EntityManager.SetHeroIgnoreHurt(_ignore: false);
		AzurWorld.InteractMgr?.SetAllWorldInteractUIVisible(visible: true, "Story");
		HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
		if (hudBlock != null)
		{
			hudBlock.SetHudLock("Story", state: false);
		}
		AzurWorld.screenHudMgr?.SetHudBlock("Story", isBlock: false);
		RealWeather.StorySetUpdateBatch(state: true);
		UniversalRenderPipeline.GamePlayEnterStory(enable: false);
		_ = controller.stopReason;
		_ = 1;
		IsRevertComplete = true;
	}
}
