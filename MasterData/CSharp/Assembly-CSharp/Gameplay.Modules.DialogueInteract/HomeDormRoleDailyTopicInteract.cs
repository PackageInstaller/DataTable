using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Gameplay.Modules.DialogueInteract;

public class HomeDormRoleDailyTopicInteract : BaseDialogueInteract
{
	private HomeRoleDailyTopicComponent m_homeRoleDailyTopicComponent;

	public override bool IsCanTrigger()
	{
		if (!AzurWorld.HomeDormMgr.IsInDorm)
		{
			return false;
		}
		m_homeRoleDailyTopicComponent = AzurWorld.HomeDormMgr.OnGetDormRole().GetComponent<HomeRoleDailyTopicComponent>();
		if (m_homeRoleDailyTopicComponent == null)
		{
			return false;
		}
		return m_homeRoleDailyTopicComponent.GetCanTriggerHomeRoleDailyTopicAction();
	}

	public override void OnExecute()
	{
		WorldAdapter.ShowBlackMaskPro(0.1f, 1.5f, 0.3f);
		int storyId = m_homeRoleDailyTopicComponent.GetDailyTopicStoryId();
		AzurWorld.StoryMgr.PlayStory(storyId, (bool isRealEnd, StoryRealEndCallbackParam param) =>
		{
			if (isRealEnd)
			{
				StoreManager.GetStore<HomeDormStore>().HomeRoleDailyTopicData.ReqFinishHomeDormRoleDailyTopic(storyId, m_homeRoleDailyTopicComponent.RoleId);
				if (!m_homeRoleDailyTopicComponent.IsHomeDormDailyTopicAchievementCompleteCache)
				{
					if (AchievementStore.GetStore().GetIsAchievementCompleted(2030004))
					{
						m_homeRoleDailyTopicComponent.IsHomeDormDailyTopicAchievementCompleteCache = true;
					}
					else
					{
						AchievementStore.GetStore().Req_clientBehaviourRecord(13098, new int[2] { m_homeRoleDailyTopicComponent.RoleId, 1 }, null);
						AzurWorld.AnniversaryManager.Req_AnnivReportDormInteract(AzurWorld.HomeDormMgr.OnGetCurRoleId());
					}
				}
			}
		});
		AzurWorld.NpcDialogMgr.PlayNextDialog();
	}

	public override string GetContentDesc()
	{
		return TDWordsTable.GetValue("dialogueInteract_homeDormRoleDailyTopic");
	}
}
