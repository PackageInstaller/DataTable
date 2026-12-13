namespace BlackJack.ProjectU.UI;

public class SBSectHuanShouSaveFormationPrefabNetTask : PeakArenaNetTaskBase<SBSectHuanShouSaveFormationPrefabNetTask>
{
	public int m_selectIndex { get; private set; }

	public SBSectHuanShouSaveFormationPrefabNetTask(int _1)
	{
		m_selectIndex = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectHuanShouSaveFormationPrefabReq(m_selectIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouSaveFormationPrefabAck += OnSBSectHuanShouSaveFormationPrefabAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouSaveFormationPrefabAck -= OnSBSectHuanShouSaveFormationPrefabAck;
	}

	private void OnSBSectHuanShouSaveFormationPrefabAck(int _1, int _1)
	{
		if (m_selectIndex == _1)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
