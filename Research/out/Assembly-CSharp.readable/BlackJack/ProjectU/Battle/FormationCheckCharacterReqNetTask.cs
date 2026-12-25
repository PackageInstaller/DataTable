using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.Battle;

public class FormationCheckCharacterReqNetTask : BattleNetTaskBase
{
	private int m_battleSceneId;

	private readonly List<PlayerTeamBattleFormationInfo.Item> m_members = new List<PlayerTeamBattleFormationInfo.Item>();

	private readonly List<PlayerTeamBattleFormationInfo.FaBaoItem> m_faBaoItems = new List<PlayerTeamBattleFormationInfo.FaBaoItem>();

	private readonly PlayerTeamBattleFormationInfo.HuanShouItem m_huanShouItem;

	private readonly List<PlayerTeamBattleFormationInfo.ReInforceItem> m_reinforceItems = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();

	public FormationCheckCharacterReqNetTask(int p1, List<PlayerTeamBattleFormationInfo.Item> p2, List<PlayerTeamBattleFormationInfo.FaBaoItem> p3, PlayerTeamBattleFormationInfo.HuanShouItem p4, List<PlayerTeamBattleFormationInfo.ReInforceItem> p5)
	{
		m_battleSceneId = p1;
		if (p2 != null)
		{
			m_members.AddRange(p2);
		}
		if (p3 != null)
		{
			m_faBaoItems.AddRange(p3);
		}
		if (p5 != null)
		{
			m_reinforceItems.AddRange(p5);
		}
		m_huanShouItem = p4;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCheckCharacterClientServerConsistencyAck += OnMessageAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCheckCharacterClientServerConsistencyAck -= OnMessageAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return projectUPlayerContext.SendCheckCharacterClientServerConsistencyReq(m_battleSceneId, m_members, m_faBaoItems, m_huanShouItem, m_reinforceItems);
	}
}
