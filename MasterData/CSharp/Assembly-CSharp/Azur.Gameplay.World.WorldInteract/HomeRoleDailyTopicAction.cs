using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeRoleDailyTopicAction : WorldInteractActionBase
{
	private HomeRoleDailyTopicComponent m_homeRoleDailyTopicComponent;

	private bool GetCanTriggerAction()
	{
		if (m_homeRoleDailyTopicComponent == null)
		{
			return false;
		}
		return m_homeRoleDailyTopicComponent.GetCanTriggerHomeRoleDailyTopicAction();
	}

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
			if (worldUnit != null)
			{
				m_homeRoleDailyTopicComponent = worldUnit.GetComponent<HomeRoleDailyTopicComponent>();
			}
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (!GetCanTriggerAction())
		{
			return false;
		}
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			OnPlayStory();
		}
	}

	private void OnPlayStory()
	{
		List<EntityHandle> list = new List<EntityHandle>(2);
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null)
		{
			list.Add(worldEntity.BindHandle);
		}
		StoryCallPlayParam storyCallPlayParam = new StoryCallPlayParam();
		storyCallPlayParam.npcList = list;
		int storyId = m_homeRoleDailyTopicComponent.GetDailyTopicStoryId();
		AzurWorld.StoryMgr.PlayStory(storyId, (bool isRealEnd, StoryRealEndCallbackParam result) =>
		{
			if (isRealEnd)
			{
				StoreManager.GetStore<HomeDormStore>().HomeRoleDailyTopicData.ReqFinishHomeDormRoleDailyTopic(storyId, m_homeRoleDailyTopicComponent.RoleId);
			}
		}, isContinuous: false, null, null, null, storyCallPlayParam);
	}
}
