using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultArrestWarrant : BattleResultSecret
{
	protected override SecretsCopyType secretsType => SecretsCopyType.SecretsCopyType_ArrestWarrant;

	protected override void OnHandleWin()
	{
		m_uiTask = ArrestWarrantResultUITask.StartTask(m_collection, OnHandleReturn);
	}
}
