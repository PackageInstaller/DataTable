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

	public StartSecretsDailyCopyNetTask(SecretsCopyType p1, int p2, int p3)
	{
		m_copyType = p1;
		m_sectionId = p2;
		m_entrustId = p3;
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

	private void OnSecretsDailyCopyStartAck(int p1, SecretsCopyType p2, int p3)
	{
		m_result = p1;
		m_copyType = p2;
		m_id = p3;
		OnTransactionComplete();
	}
}
