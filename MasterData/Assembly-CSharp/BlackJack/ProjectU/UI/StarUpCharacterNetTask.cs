using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StarUpCharacterNetTask : NetWorkTaskBase
{
	private int m_charId;

	public StarUpCharacterNetTask(int p1)
		: base(10f, p2: true, p3: false)
	{
		m_charId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnStarUpCharacter += OnStarUpCharacter;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnStarUpCharacter -= OnStarUpCharacter;
		}
	}

	private void OnStarUpCharacter(int p1, int p2)
	{
		Result = p1;
		m_charId = p2;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendStarUpCharacter(m_charId);
	}
}
