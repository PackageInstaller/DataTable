using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

public class UI_RogueTeamSetting : UIBase
{
	public UICtrl_Teammate[] arrCtrl_teamMate = new UICtrl_Teammate[TeamSystem.TEAM_COUNT_MAX];

	private Ctrl_Rogue _ctrl_rogue;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueTeamSetting_RefreshTeam>(CallBack_RefreshTeam);
		_ctrl_rogue = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueTeamSetting_RefreshTeam>(CallBack_RefreshTeam);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_rogue.RP_InitTeamSetting();
	}

	private void CallBack_RefreshTeam(Buddy[] buddys)
	{
		if (buddys == null)
		{
			return;
		}
		for (int i = 0; i < arrCtrl_teamMate.Length; i++)
		{
			if (i < buddys.Length)
			{
				arrCtrl_teamMate[i].RefreshBuddy(new CompTeammateData(buddys[i], isLeader: false, TeammateState.Common));
			}
			else
			{
				arrCtrl_teamMate[i].RefreshBuddy(new CompTeammateData(null, isLeader: false, TeammateState.Common));
			}
		}
	}

	public void Btn_setTeam()
	{
		_ctrl_rogue.RP_AdjustTeam();
	}

	public void CB_EnterRogue()
	{
		_ctrl_rogue.RP_EnterRogue();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
