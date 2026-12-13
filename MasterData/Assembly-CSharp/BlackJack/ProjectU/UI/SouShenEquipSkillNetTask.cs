using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenEquipSkillNetTask : NetWorkTaskBase
{
	private int m_groupId;

	private int m_characterCardId;

	private int m_skillId;

	private bool m_isEquip;

	private bool m_isActive;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public SouShenEquipSkillNetTask(int _1, int _1, int _1, bool _1, bool _1)
	{
		m_groupId = _1;
		m_characterCardId = _1;
		m_skillId = _1;
		m_isActive = _1;
		m_isEquip = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenCharCardEquipSkillReq(m_groupId, m_characterCardId, m_skillId, m_isActive, m_isEquip);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventSouShenCardGroupEquipSkillAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventSouShenCardGroupEquipSkillAck -= OnNetAck;
	}

	private void OnNetAck(int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
