using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleStageProcessItemUIController : UIControllerBase
{
	private enum GuildBattleClientStageProcessState
	{
		Prepare,
		BattleState1,
		BattleState2,
		BattleState3,
		BattleState4,
		Finish
	}

	private GuildBattleClientStageProcessState m_stage;

	private DateTime m_stageStartTime;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dayText;

	public void Init(int _1)
	{
		m_stage = (GuildBattleClientStageProcessState)_1;
	}

	public void UpdateItem()
	{
		GuildBattleClientStageProcessState curClientState = GetCurClientState();
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (m_stage == curClientState)
		{
			text = "Now";
		}
		else
		{
			text = ((m_stage > curClientState) ? "Empty" : "Passed");
		}
		stateCtrl.SetToUIStateExtra(text);
		if (m_stage == curClientState)
		{
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			DateTime dateTime = currServerTime;
			switch (curClientState)
			{
			case GuildBattleClientStageProcessState.Prepare:
				dateTime = GuildBattleUtil.GetStageStartTime(GuildBattleStage.Start);
				break;
			case GuildBattleClientStageProcessState.BattleState1:
				dateTime = GuildBattleUtil.GetStageStartTime(GuildBattleStage.Battle_1);
				break;
			case GuildBattleClientStageProcessState.BattleState2:
				dateTime = GuildBattleUtil.GetStageStartTime(GuildBattleStage.Battle_2);
				break;
			case GuildBattleClientStageProcessState.BattleState3:
				dateTime = GuildBattleUtil.GetStageStartTime(GuildBattleStage.Battle_3);
				break;
			case GuildBattleClientStageProcessState.BattleState4:
				dateTime = GuildBattleUtil.GetStageStartTime(GuildBattleStage.Battle_4);
				break;
			}
			m_dayText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TheDayth), (currServerTime - dateTime).Days + 1);
		}
	}

	private GuildBattleClientStageProcessState GetCurClientState()
	{
		return GuildBattleMainUIUtil.GetStage() switch
		{
			GuildBattleStage.Start => GuildBattleClientStageProcessState.Prepare, 
			GuildBattleStage.Match => GuildBattleClientStageProcessState.Prepare, 
			GuildBattleStage.Deploy => GuildBattleClientStageProcessState.Prepare, 
			GuildBattleStage.DeployFinish => GuildBattleClientStageProcessState.Prepare, 
			GuildBattleStage.Battle_1 => GuildBattleClientStageProcessState.BattleState1, 
			GuildBattleStage.Battle_2 => GuildBattleClientStageProcessState.BattleState2, 
			GuildBattleStage.Battle_3 => GuildBattleClientStageProcessState.BattleState3, 
			GuildBattleStage.Battle_4 => GuildBattleClientStageProcessState.BattleState4, 
			GuildBattleStage.Balance => GuildBattleClientStageProcessState.Finish, 
			_ => GuildBattleClientStageProcessState.Finish, 
		};
	}
}
