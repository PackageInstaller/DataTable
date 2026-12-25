using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class OPATGuildCallUIController : OPATPanelBaseUIController
{
	public GuildCallUIController mCtrl;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	private new void Awake()
	{
		base.Awake();
		mCtrl = GameObjectUtility.AddControllerToGameObject<GuildCallUIController>(gameObject);
	}

	public override void CloseInfo()
	{
		base.CloseInfo();
		UnRegisterEvent();
	}

	protected override void OnInit()
	{
		base.OnInit();
	}

	private void RegisterEvent()
	{
		UnRegisterEvent();
		PlayerContext.EventOnMissionCompletedConfirmAck += OnMissionCompletedConfirmAck;
		PlayerContext.EventOnGuildConveneReceiveContributionRewardAck += OnAccRewardGetAck;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
	}

	private void UnRegisterEvent()
	{
		PlayerContext.EventOnMissionCompletedConfirmAck -= OnMissionCompletedConfirmAck;
		PlayerContext.EventOnGuildConveneReceiveContributionRewardAck -= OnAccRewardGetAck;
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
	}

	private void OnMissionCompletedConfirmAck(int p1, ILBGamePlayerProcessingMissionBase p2, List<BagItem> p3, List<BagItem> p4, int p5)
	{
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
			return;
		}
		if (p3.Count > 0)
		{
			ShowRewardUITask.StartUITask(p3);
		}
		if (mCtrl != null)
		{
			mCtrl.UpdateGuildInfo(ActivityInstanceId);
			mCtrl.UpdateMissionState(p2);
		}
		OperateActivityUITask.UpdateTask(ActivityInstanceId);
	}

	private void OnAccRewardGetAck(int p1, int p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
			return;
		}
		if (p3 != null && p3.Count > 0)
		{
			ShowRewardUITask.StartUITask(p3);
		}
		if (mCtrl != null)
		{
			mCtrl.UpdateAccReward(ActivityInfo);
		}
		OperateActivityUITask.UpdateTask(ActivityInstanceId);
	}

	private void PlayerContext_OnPlayerInfoInitEnd()
	{
		mCtrl.UpdateView(ActivityInfo);
	}

	public override void OpenInfo(ILBOperationalActivityBase p1)
	{
		RegisterEvent();
		base.OpenInfo(p1);
	}

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		mCtrl.UpdateView(p1);
		GuildGetGuildInfoNetTask guildGetGuildInfoNetTask = new GuildGetGuildInfoNetTask(GuildDataSectionId.OperationalActivityDS);
		guildGetGuildInfoNetTask.EventOnStop += (Task task) =>
		{
			GuildGetGuildInfoNetTask guildGetGuildInfoNetTask2 = task as GuildGetGuildInfoNetTask;
			if (guildGetGuildInfoNetTask2.Result == 0)
			{
				mCtrl.UpdateGuildInfo(ActivityInstanceId);
				mCtrl.UpdateAccReward(ActivityInfo);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildGetGuildInfoNetTask2.Result);
			}
		};
		guildGetGuildInfoNetTask.Start();
	}

	private void LateUpdate()
	{
		if (mCtrl != null)
		{
			mCtrl.UpdateTimer(ActivityInfo);
		}
	}
}
