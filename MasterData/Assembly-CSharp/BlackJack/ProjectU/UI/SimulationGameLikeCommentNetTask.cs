using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameLikeCommentNetTask : NetWorkTaskBase<SimulationGameLikeCommentNetTask>
{
	public int EntryId { get; private set; }

	public int CommentId { get; private set; }

	public SimulationGameLikeCommentNetTask(int _1, int _1)
	{
		EntryId = _1;
		CommentId = _1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameLikeCommentAck += OnLikeComment;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameLikeCommentAck -= OnLikeComment;
	}

	private void OnLikeComment(int _1, int _1, int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendSimulationGameLikeCommentReq(EntryId, CommentId);
	}
}
