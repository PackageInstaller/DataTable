using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSkinChangeNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_skinId;

	public int CharId => m_charId;

	public CharacterSkinChangeNetTask(int _1, int _1)
	{
		m_charId = _1;
		m_skinId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharSkinChange += OnCharSkinChange;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharSkinChange -= OnCharSkinChange;
		}
	}

	private void OnCharSkinChange(int _1, int _1, int _1)
	{
		Result = _1;
		m_charId = _1;
		m_skinId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharSkinChange(m_charId, m_skinId);
	}
}
