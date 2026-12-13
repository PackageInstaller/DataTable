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

	public FormationCheckCharacterReqNetTask(int _1, List<PlayerTeamBattleFormationInfo.Item> _1, List<PlayerTeamBattleFormationInfo.FaBaoItem> _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		m_battleSceneId = _1;
		if (_1 != null)
		{
			m_members.AddRange(_1);
		}
		if (_1 != null)
		{
			m_faBaoItems.AddRange(_1);
		}
		if (_1 != null)
		{
			m_reinforceItems.AddRange(_1);
		}
		m_huanShouItem = _1;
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
