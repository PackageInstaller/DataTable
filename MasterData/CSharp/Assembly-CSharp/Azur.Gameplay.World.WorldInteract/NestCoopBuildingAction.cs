using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.WorldInteract;

public class NestCoopBuildingAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		interact.Data.playAnimation = true;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason != WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			return;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		int num = 0;
		if (TDNestcoopSiteTable.TryGetDataByMapAreaID(worldEntity.worldData.worldMapId, out var cfgData))
		{
			num = cfgData.id;
			if (!StoreManager.GetStore<NestCoopStore>().TryGetSiteDataById((uint)num, out var info))
			{
				MJLog.LogError("巢穴点位未开启 {0}", worldEntity.worldData.worldMapId);
			}
			else
			{
				OnBtnClickTriggerInteract((int)info.siteId, (int)info.siteLevel);
			}
		}
		else
		{
			MJLog.LogError("缺少巢穴点位相关配置 {0}", worldEntity.worldData.worldMapId, ELogModule.Entity);
		}
	}

	private void OnBtnClickTriggerInteract(int siteId, int levelId)
	{
		if (!StoreManager.GetStore<MultiTeamStore>().CheckTeamMemberReadyCond())
		{
			return;
		}
		if (AzurWorld.NestCoopMgr.NeedGuide())
		{
			AzurWorld.NestCoopMgr.EnterGuideLevel();
		}
		else if (AzurWorld.MultiTeamMgr.GetCurrentTeamCount(EMultiTeamType.MultiNest) == 0 && AzurWorld.MultiTeamMgr.GetCurrentTeamCount(EMultiTeamType.MultiBattle) == 0)
		{
			AzurWorld.MultiTeamMgr.ReqCreateTeam(levelId, EMultiTeamType.MultiNest, siteId);
		}
		else if (AzurWorld.MultiTeamMgr.GetTeamType() == EMultiTeamType.MultiNest)
		{
			int currentSiteId = StoreManager.GetStore<MultiTeamStore>().GetCurrentSiteId();
			if (currentSiteId == siteId || currentSiteId == 3)
			{
				UIManager.Open("pageNestTeam");
				return;
			}
			string text = TDWordsTable.GetValue("nestcoop_site_inteam_tips");
			if (string.IsNullOrEmpty(text))
			{
				text = TDWordsTable.Get("action_nest_coop_already_in_other_team");
			}
			AzurWorld.FlymsgManager.ShowNormalMsg(text);
		}
		else if (AzurWorld.MultiTeamMgr.GetTeamType() == EMultiTeamType.MultiBattle)
		{
			string value = TDWordsTable.GetValue("multiteamhub_nestcoop_ui_8");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
	}
}
