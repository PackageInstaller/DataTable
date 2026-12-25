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

	public SouShenEquipSkillNetTask(int p1, int p2, int p3, bool p4, bool p5)
	{
		m_groupId = p1;
		m_characterCardId = p2;
		m_skillId = p3;
		m_isActive = p4;
		m_isEquip = p5;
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

	private void OnNetAck(int p1)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
