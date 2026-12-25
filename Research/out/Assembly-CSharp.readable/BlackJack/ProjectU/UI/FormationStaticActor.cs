using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class FormationStaticActor
{
	public enum State
	{
		FormationState,
		ReinforceState,
		LearnedReinforceState,
		IsUpState,
		LockState,
		FetterBuffActiveState,
		IsCurChar,
		IsLeiZhu
	}

	public StaticActor m_staticActor;

	public string m_userId = string.Empty;

	public bool m_fetterBuffActive;

	public int m_skinId;

	public int m_star;

	private ulong m_stateBit;

	public int CharacterId
	{
		get
		{
			if (m_staticActor != null)
			{
				return m_staticActor._0024IJC();
			}
			return 0;
		}
	}

	public int BattlePower
	{
		get
		{
			if (m_staticActor != null)
			{
				return m_staticActor._0024AKC();
			}
			return 0;
		}
	}

	public ActorSign ActorSign
	{
		get
		{
			if (m_staticActor != null)
			{
				return m_staticActor._0024XgC();
			}
			return ActorSign.ActorSign_Unknow;
		}
	}

	public StaticActorSourceFromType SourceFrom
	{
		get
		{
			if (m_staticActor == null)
			{
				return StaticActorSourceFromType.Character;
			}
			return m_staticActor._0024qMD();
		}
	}

	public bool IsSameActor(FormationStaticActor p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.CharacterId == CharacterId && p1.m_userId == m_userId)
		{
			return p1.m_staticActor._0024qMD() == m_staticActor._0024qMD();
		}
		return false;
	}

	public void SetState(State p1, bool p2)
	{
		if (p1 < (State)64)
		{
			if (p2)
			{
				m_stateBit |= (ulong)(1L << (int)p1);
			}
			else
			{
				m_stateBit &= (ulong)(~(1 << (int)p1));
			}
		}
	}

	public bool CheckByState(State p1)
	{
		if (p1 < (State)64)
		{
			return (m_stateBit & (ulong)(1L << (int)p1)) != 0;
		}
		return false;
	}
}
