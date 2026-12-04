using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientOutlineUpdateSystem : ExecuteSystemBase<Game>
{
	private ClientOutlineUpdateSystemsImpl m_Impl;

	private IMatcher m_CarMatcher;

	public ClientOutlineUpdateSystem()
		: base(CommonMatcher.RoleMatcher)
	{
		m_Impl = new ClientOutlineUpdateSystemsImpl();
		m_CarMatcher = Matcher.AllOfTags(1025);
	}

	public override void Execute()
	{
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		m_Impl.Process(GetWorld(), entities);
		entities = m_Context.GetEntities(m_CarMatcher);
		m_Impl.Process(GetWorld(), entities);
	}
}
