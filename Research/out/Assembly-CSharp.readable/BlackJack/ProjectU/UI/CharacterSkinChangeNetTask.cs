using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSkinChangeNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_skinId;

	public int CharId => m_charId;

	public CharacterSkinChangeNetTask(int p1, int p2)
	{
		m_charId = p1;
		m_skinId = p2;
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

	private void OnCharSkinChange(int p1, int p2, int p3)
	{
		Result = p1;
		m_charId = p2;
		m_skinId = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharSkinChange(m_charId, m_skinId);
	}
}
