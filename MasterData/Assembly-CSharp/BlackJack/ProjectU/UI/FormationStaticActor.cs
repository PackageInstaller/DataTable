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
				return m_staticActor._0024QeC();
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
				return m_staticActor._0024GfC();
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
				return m_staticActor._0024gbC();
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
			return m_staticActor._0024PGD();
		}
	}

	public bool IsSameActor(FormationStaticActor _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.CharacterId == CharacterId && _1.m_userId == m_userId)
		{
			return _1.m_staticActor._0024PGD() == m_staticActor._0024PGD();
		}
		return false;
	}

	public void SetState(State _1, bool _1)
	{
		if (_1 < (State)64)
		{
			if (_1)
			{
				m_stateBit |= (ulong)(1L << (int)_1);
			}
			else
			{
				m_stateBit &= (ulong)(~(1 << (int)_1));
			}
		}
	}

	public bool CheckByState(State _1)
	{
		if (_1 < (State)64)
		{
			return (m_stateBit & (ulong)(1L << (int)_1)) != 0;
		}
		return false;
	}
}
