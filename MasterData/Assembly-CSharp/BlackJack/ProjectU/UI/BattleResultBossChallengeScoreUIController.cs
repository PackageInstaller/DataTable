using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultBossChallengeScoreUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./PowerValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_powerValueText;

	[AutoBind("./RoundsValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_roundsValueText;

	private bool m_canStart;

	private BattleResultDataCollection m_collection;

	public override bool canStart => m_canStart;

	protected override void OnStartProcess()
	{
		End();
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_canStart = true;
		m_collection = _1;
		m_powerValueText.text = GetBattlePower().ToString();
		m_roundsValueText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MoziEndTurn), BattleHelper._0024HUb());
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	private int GetBattlePower()
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle == null || mainBattle._0024mwA() == null)
		{
			return 0;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = null;
		foreach (PlayerTeamBattleFormationInfo playerFormation in mainBattle._0024mwA().m_playerFormationList)
		{
			if (playerFormation.m_playerCtxKey == BattleStaticVar.hostUserId)
			{
				playerTeamBattleFormationInfo = playerFormation;
			}
		}
		int num = 0;
		if (playerTeamBattleFormationInfo != null)
		{
			foreach (PlayerTeamBattleFormationInfo.Item member in playerTeamBattleFormationInfo.m_members)
			{
				if (member.m_charIntanceInfo != null)
				{
					IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(member.m_charIntanceInfo.m_charId);
					if (staticActor != null)
					{
						num += staticActor._0024GfC();
					}
				}
			}
		}
		return num;
	}
}
