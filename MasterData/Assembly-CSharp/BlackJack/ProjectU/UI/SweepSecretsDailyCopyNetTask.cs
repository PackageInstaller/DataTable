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

	public SweepSecretsDailyCopyNetTask(SecretsCopyType _1, int _1, bool _1)
	{
		m_copyType = _1;
		m_id = _1;
		m_useSweepItem = _1;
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

	private void OnSecretsDailyCopySweepAck(int _1, SecretsDailyCopyFinishedInterfaceInfo _1)
	{
		m_result = _1;
		m_info = _1;
		OnTransactionComplete();
	}
}
