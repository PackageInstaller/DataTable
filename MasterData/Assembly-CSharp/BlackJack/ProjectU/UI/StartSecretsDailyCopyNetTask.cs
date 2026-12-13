using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class StartSecretsDailyCopyNetTask : ProjectUNetWorkTansactionTask
{
	private SecretsCopyType m_copyType;

	private int m_id;

	private int m_sectionId;

	private int m_entrustId;

	protected override bool needHandleErrorCode => false;

	public SecretsCopyType copyType => m_copyType;

	public int id => m_id;

	public StartSecretsDailyCopyNetTask(SecretsCopyType _1, int _1, int _1)
	{
		m_copyType = _1;
		m_sectionId = _1;
		m_entrustId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnSecretsDailyCopyStartAck += OnSecretsDailyCopyStartAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnSecretsDailyCopyStartAck -= OnSecretsDailyCopyStartAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendSecretsDailyCopyStartReq(m_copyType, m_sectionId, m_entrustId);
		}
		return result;
	}

	private void OnSecretsDailyCopyStartAck(int _1, SecretsCopyType _1, int _1)
	{
		m_result = _1;
		m_copyType = _1;
		m_id = _1;
		OnTransactionComplete();
	}
}
