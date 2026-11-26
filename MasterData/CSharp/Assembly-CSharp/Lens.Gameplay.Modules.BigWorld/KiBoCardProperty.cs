using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoCardProperty : BaseProperty
{
	public enum State
	{
		None,
		Card,
		Battle
	}

	private List<ulong> m_disableEnterBattleElementUIDs = new List<ulong>();

	private List<ulong> m_disableBackCardElementUIDs = new List<ulong>();

	public State state { get; private set; }

	public bool canEnterBattle => m_disableEnterBattleElementUIDs.Count == 0;

	public bool canBackCard => m_disableBackCardElementUIDs.Count == 0;

	public void SetState(State state)
	{
		this.state = state;
	}

	public override void OnReset()
	{
		base.OnReset();
		state = State.None;
		m_disableEnterBattleElementUIDs.Clear();
		m_disableBackCardElementUIDs.Clear();
	}

	public void DisableEnterBattle(bool disable, ulong uid)
	{
		if (disable && !m_disableEnterBattleElementUIDs.Contains(uid))
		{
			m_disableEnterBattleElementUIDs.Add(uid);
		}
		else if (!disable && m_disableEnterBattleElementUIDs.Contains(uid))
		{
			m_disableEnterBattleElementUIDs.Remove(uid);
		}
	}

	public void DisableBackCard(bool disable, ulong uid)
	{
		if (disable && !m_disableBackCardElementUIDs.Contains(uid))
		{
			m_disableBackCardElementUIDs.Add(uid);
		}
		else if (!disable && m_disableBackCardElementUIDs.Contains(uid))
		{
			m_disableBackCardElementUIDs.Remove(uid);
		}
		entityHandle?.GetEntity<KiBoEntity>()?.handler.elementEventHandler.BroadCastDisableBackToCardEvent(canBackCard);
	}
}
