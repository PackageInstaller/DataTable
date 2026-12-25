using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultGuildBattlePve : BattleResultLocal
{
	private int m_libraryId;

	private int m_teamIndex;

	protected override int sectionId => m_libraryId;

	protected override bool canRetry => false;

	protected override bool needSendNetTaskOnLose => true;

	protected override bool needSendNetTaskOnFormation => false;

	protected override void OnInit()
	{
		m_libraryId = GameStaticVar.gamePlayer._0024KKd(0);
		m_teamIndex = GameStaticVar.gamePlayer._0024KKd(1);
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new GuildBattlePveFinishNetTask(m_libraryId, m_teamIndex, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		GuildBattlePveStartNetTask guildBattlePveStartNetTask = new GuildBattlePveStartNetTask(m_libraryId, m_teamIndex);
		guildBattlePveStartNetTask.EventOnStop += OnNetTaskEnd;
		guildBattlePveStartNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task p1)
	{
		GuildBattlePveStartNetTask guildBattlePveStartNetTask = p1 as GuildBattlePveStartNetTask;
		HandleRestartBattleNetTask(guildBattlePveStartNetTask.IsNetworkError, guildBattlePveStartNetTask.Result);
	}
}
