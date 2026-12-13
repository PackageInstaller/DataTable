using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterWeaponGradeUpNetTask : NetWorkTaskBase
{
	private int m_charId;

	public int CharId => m_charId;

	public CharacterWeaponGradeUpNetTask(int _1)
	{
		m_charId = _1;
	}

	public new void SetBlockUI(bool _1)
	{
		m_blockedUI = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWeaponGradeUp += OnWeaponGradeU;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWeaponGradeUp -= OnWeaponGradeU;
		}
	}

	private void OnWeaponGradeU(int _1, int _1)
	{
		Result = _1;
		m_charId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendWeaponGradeUp(m_charId);
	}
}
