using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.UI;

public class PlayerInfoInitReqNetTask : NetWorkTransactionTask
{
	public enum ResultState
	{
		None,
		CreateCharacter,
		InitEnd
	}

	protected ResultState m_state;

	public ResultState ReqResultState => m_state;

	public PlayerInfoInitReqNetTask()
		: base(100f)
	{
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
			projectUPlayerContext.EventOnPlayerInfoInitAck += OnPlayerInfoInitAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
			projectUPlayerContext.EventOnPlayerInfoInitAck -= OnPlayerInfoInitAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendPlayerInfoInitReq();
		}
		return false;
	}

	private void OnPlayerInfoInitAck(object _1)
	{
		if (_1 is PlayerInfoInitAck { NeedCreateCharacter: not false })
		{
			m_state = ResultState.CreateCharacter;
			OnTransactionComplete();
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		m_state = ResultState.InitEnd;
		OnTransactionComplete();
	}
}
