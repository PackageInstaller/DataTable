namespace BlackJack.ProjectU.UI;

public class SBSectCharUnEquipSkillReqNetTask : PeakArenaNetTaskBase<SBSectCharUnEquipSkillReqNetTask>
{
	public int charId { get; private set; }

	public int skillId { get; private set; }

	public bool isActiveSkill { get; private set; }

	public bool fromBattle { get; private set; }

	public SBSectCharUnEquipSkillReqNetTask(int _1, int _1, bool _1, bool _1)
	{
		charId = _1;
		skillId = _1;
		isActiveSkill = _1;
		fromBattle = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectCharUnEquipSkillReq(charId, skillId, isActiveSkill, fromBattle);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectCharUnEquipSkillAck += OnReqSBSectCharUnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectCharUnEquipSkillAck -= OnReqSBSectCharUnEquipSkillAck;
	}

	private void OnReqSBSectCharUnEquipSkillAck(int _1, int _1, int _1, bool _1, bool _1)
	{
		if (_1 == charId && _1 == skillId && _1 == isActiveSkill && _1 == fromBattle)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
