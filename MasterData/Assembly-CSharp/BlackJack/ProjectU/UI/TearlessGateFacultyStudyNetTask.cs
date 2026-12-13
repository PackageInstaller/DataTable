using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class TearlessGateFacultyStudyNetTask : NetWorkTaskBase
{
	public int FacultyId { get; private set; }

	public TearlessGateFacultyStudyNetTask(int _1)
	{
		FacultyId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateFacultyStudyAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateFacultyStudyAck -= OnAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateFacultyStudyReq(FacultyId);
	}

	private void OnAck(int _1, int _1)
	{
		Result = _1;
		FacultyId = _1;
		OnTransactionComplete();
	}
}
