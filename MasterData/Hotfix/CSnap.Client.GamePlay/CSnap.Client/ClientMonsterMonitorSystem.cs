using CSnap.Core;
using Entitas;

namespace CSnap.Client;

public class ClientMonsterMonitorSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem, ICleanupSystem
{
	protected IMatcher m_MovementMatcher;

	protected IMatcher m_InteractMatcher;

	protected IMatcher m_RolePawnMatcher;

	public static int MovementCount;

	public static int InteractCount;

	public static int MonsterCount;

	public static int RolePawnCount;

	public ClientMonsterMonitorSystem()
		: base((IMatcher)Matcher.AllOfTags(1003))
	{
	}

	protected override void Execute(Entity entity)
	{
	}

	public void Initialize()
	{
	}

	private static void ResetMonitorCount()
	{
	}

	public void Cleanup()
	{
	}
}
