using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class YiJianLuSelectChapterNetTask : NetWorkTaskBase
{
	public int ChapterId { get; private set; }

	public YiJianLuSelectChapterNetTask(int _1)
	{
		ChapterId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnSwordCompetitionSelectChapterAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSwordCompetitionSelectChapterAck -= OnAck;
		}
	}

	protected void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSwordCompetitionSelectChapterReq(ChapterId);
	}
}
