using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CreateCharacterReqNetTask : NetWorkTransactionTask
{
	private readonly string m_playerName;

	public int Result { get; protected set; }

	public CreateCharacterReqNetTask(string p1)
	{
		m_playerName = p1;
		Result = -99;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCreateCharacterAck += OnCreateCharacterAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCreateCharacterAck -= OnCreateCharacterAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendCreateCharacterReq(m_playerName);
		}
		return false;
	}

	private void OnCreateCharacterAck(int p1)
	{
		Result = p1;
		Stop();
	}
}
