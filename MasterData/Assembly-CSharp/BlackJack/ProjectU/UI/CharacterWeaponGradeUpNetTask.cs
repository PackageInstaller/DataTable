using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterWeaponGradeUpNetTask : NetWorkTaskBase
{
	private int m_charId;

	public int CharId => m_charId;

	public CharacterWeaponGradeUpNetTask(int p1)
	{
		m_charId = p1;
	}

	public new void SetBlockUI(bool p1)
	{
		m_blockedUI = p1;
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

	private void OnWeaponGradeU(int p1, int p2)
	{
		Result = p1;
		m_charId = p2;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendWeaponGradeUp(m_charId);
	}
}
