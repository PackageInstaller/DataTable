using CSnap.Core;
using CSnap.Gameplay;
using Main.Client;
using Model;
using cfg.client;

namespace CSnap.Client;

public class CommandPlayGuide : CommandBase
{
	protected int guideGroupId;

	protected int stepId;

	protected Guide guideCfg;

	public override CommandType GetCommandType()
	{
		return CommandType.CommandPlayGuide;
	}

	public CommandPlayGuide Init(int id, int step = 1)
	{
		guideGroupId = id;
		stepId = step;
		return this;
	}

	public override void OnStart()
	{
		bool flag = Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6;
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (!flag && model != null && model.IsSingleBattleTeam() && model.GetBattleTeam().teamState < E_Battle_Team_State.MatchedBattleWaitingStart)
		{
			Signals.Get<LeaveMatchTeamSignal>().AddListener(OnLeaveMatchTeamSignal);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("GuideTutorialPanelController");
		}
		else
		{
			_TryStartGuide();
		}
	}

	private void OnLeaveMatchTeamSignal()
	{
		Signals.Get<LeaveMatchTeamSignal>().RemoveListener(OnLeaveMatchTeamSignal);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("GuideTutorialPanelController");
		_TryStartGuide();
	}

	private void _TryStartGuide()
	{
		int typeId = (int)((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6) ? DSConnectionBlackBoard.GameMapId : 0);
		Signals.Get<FlowGuideCompleteSignal>().AddListener(OnGuideComplete);
		guideCfg = PbConfigManager.GetTables().TbGuide.Get(guideGroupId, typeId);
		if (!CSnap.Core.MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(guideGroupId) && CSnap.Core.MonoSingleton<GuideManager>.Instance.TryBeginGuide(guideGroupId, stepId))
		{
			if (guideCfg != null && guideCfg.Instantly)
			{
				OnGuideComplete(guideGroupId, force: false);
			}
		}
		else
		{
			Signals.Get<FlowGuideCompleteSignal>().RemoveListener(OnGuideComplete);
			DoFinish();
		}
	}

	protected virtual void OnGuideComplete(int groupId, bool force)
	{
		if (groupId == guideGroupId)
		{
			ModelFacade4All.GetModel<ModelCommand>().RemoveSingleCommand(CommandConst.CommandPriority.Guide, groupId);
			Signals.Get<FlowGuideCompleteSignal>().RemoveListener(OnGuideComplete);
			if (guideCfg != null && guideCfg.IsBranch)
			{
				CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding = true;
			}
			DoFinish();
		}
	}
}
