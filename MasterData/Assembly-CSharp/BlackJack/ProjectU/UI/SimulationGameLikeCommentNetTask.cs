using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameLikeCommentNetTask : NetWorkTaskBase<SimulationGameLikeCommentNetTask>
{
	public int EntryId { get; private set; }

	public int CommentId { get; private set; }

	public SimulationGameLikeCommentNetTask(int p1, int p2)
	{
		EntryId = p1;
		CommentId = p2;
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

	private void OnLikeComment(int p1, int p2, int p3)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendSimulationGameLikeCommentReq(EntryId, CommentId);
	}
}
