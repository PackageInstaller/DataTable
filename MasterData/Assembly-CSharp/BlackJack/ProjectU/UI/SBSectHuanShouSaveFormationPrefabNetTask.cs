namespace BlackJack.ProjectU.UI;

public class SBSectHuanShouSaveFormationPrefabNetTask : PeakArenaNetTaskBase<SBSectHuanShouSaveFormationPrefabNetTask>
{
	public int m_selectIndex { get; private set; }

	public SBSectHuanShouSaveFormationPrefabNetTask(int p1)
	{
		m_selectIndex = p1;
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

	private void OnSBSectHuanShouSaveFormationPrefabAck(int p1, int p2)
	{
		if (m_selectIndex == p2)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
