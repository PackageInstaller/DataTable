using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class TreasureBoxGainedProcessClip : ActionProcessClip
{
	private ConfigDataBattleTreasureBoxInfo m_battleTreasureBoxInfo;

	protected override void OnStartClip()
	{
		ActionProcessBattleTreasureBoxGained actionProcessBattleTreasureBoxGained = m_actionProcess as ActionProcessBattleTreasureBoxGained;
		m_battleTreasureBoxInfo = actionProcessBattleTreasureBoxGained.m_battleTreasureBoxInfo;
		if (isInstant)
		{
			End();
			return;
		}
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(m_battleTreasureBoxInfo.DropId);
		if (configDataDropGroupInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataDropGroupInfo.ID, out var p);
			ShowRewardUITask.StartUITask(p, p2: false, OnUIClosed);
			Singleton<EventManager>.Instance._0024bOb(EventID.BattleTreasureBoxGained);
		}
		else
		{
			End();
		}
	}

	private void OnUIClosed()
	{
		End();
	}

	protected override void OnEndClip()
	{
		base.OnEndClip();
		Singleton<BattleSceneManager>.Instance.DestroyTreasureBox(m_battleTreasureBoxInfo.ID);
	}
}
