using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ComposeCharacterNetTask : NetWorkTaskBase
{
	private int m_charId;

	public ComposeCharacterNetTask(int _1)
		: base(10f, true, false)
	{
		m_charId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnComposeCharacter += OnComposeCharacter;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnComposeCharacter -= OnComposeCharacter;
		}
	}

	private void OnComposeCharacter(int _1, int _1)
	{
		Result = _1;
		m_charId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendComposeCharacter(m_charId);
	}
}
