using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepSecretsDailyCopyNetTask : ProjectUNetWorkTansactionTask
{
	private SecretsDailyCopyFinishedInterfaceInfo m_info;

	private SecretsCopyType m_copyType;

	private int m_id;

	private bool m_useSweepItem;

	protected override bool needHandleErrorCode => false;

	public SecretsDailyCopyFinishedInterfaceInfo info => m_info;

	public SweepSecretsDailyCopyNetTask(SecretsCopyType p1, int p2, bool p3)
	{
		m_copyType = p1;
		m_id = p2;
		m_useSweepItem = p3;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnSecretsDailyCopySweepAck += OnSecretsDailyCopySweepAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnSecretsDailyCopySweepAck -= OnSecretsDailyCopySweepAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendSecretsDailyCopySweepReq(m_copyType, m_id, m_useSweepItem);
		}
		return result;
	}

	private void OnSecretsDailyCopySweepAck(int p1, SecretsDailyCopyFinishedInterfaceInfo p2)
	{
		m_result = p1;
		m_info = p2;
		OnTransactionComplete();
	}
}
