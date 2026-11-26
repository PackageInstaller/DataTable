using Azur.Gameplay.Flows;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public sealed class PlayerAdapterController : BasePlayerController
{
	private PlayerUnitAdapter m_UnitAdapter;

	public PlayerUnitAdapter adapter => m_UnitAdapter;

	protected override void OnCreate()
	{
	}

	protected override void OnDestroy()
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	public void CreatePlayerAdapter(EWorldType worldType)
	{
		switch (worldType)
		{
		case EWorldType.World:
		case EWorldType.Dungeon:
		case EWorldType.MultipleWorld:
		case EWorldType.Rogue:
		case EWorldType.Interim:
		case EWorldType.MultiDungeon:
		case EWorldType.Photo:
		case EWorldType.Abyss:
		case EWorldType.CulTrial:
		case EWorldType.CulMain:
		case EWorldType.WhiteBox:
		case EWorldType.Prologue:
			if (!Macro.IsBattleSimulator)
			{
				m_UnitAdapter = new MyPlayerUnitAdapter();
				m_UnitAdapter.Create(m_PlayerMgr.myPlayerId);
			}
			break;
		case EWorldType.Home:
		case EWorldType.HomeDorm:
		case EWorldType.HomeStory:
			if (!Macro.IsBattleSimulator)
			{
				m_UnitAdapter = new HomePlayerUnitAdapter();
				m_UnitAdapter.Create(m_PlayerMgr.myPlayerId);
			}
			break;
		case EWorldType.KiboDuel:
		case EWorldType.KiboDuelArena:
			if (!Macro.IsBattleSimulator)
			{
				m_UnitAdapter = new KiBoDuelPlayerUnitAdapter();
				m_UnitAdapter.Create(m_PlayerMgr.myPlayerId);
			}
			break;
		case EWorldType.NestCoop:
			if (!Macro.IsBattleSimulator)
			{
				m_UnitAdapter = new NestCoopPlayerUnitAdapter();
				m_UnitAdapter.Create(m_PlayerMgr.myPlayerId);
			}
			break;
		case EWorldType.PopperParty:
			if (!Macro.IsBattleSimulator)
			{
				m_UnitAdapter = new PopperPartyPlayerUnitAdapter();
				m_UnitAdapter.Create(m_PlayerMgr.myPlayerId);
			}
			break;
		}
	}

	public void RemovePlayerAdapter()
	{
		if (m_UnitAdapter != null)
		{
			m_UnitAdapter.DisposePlayerUnit();
			m_UnitAdapter.Dispose();
			m_UnitAdapter = null;
		}
	}

	public void CreatePlayerAdapter(ESimulateType worldType)
	{
		switch (worldType)
		{
		case ESimulateType.BattleSimulate:
			if (m_UnitAdapter == null)
			{
				m_UnitAdapter = new SimulatorPlayerUnitAdapter();
				m_UnitAdapter.Create(0L);
			}
			break;
		case ESimulateType.StorySimulate:
			if (m_UnitAdapter == null)
			{
				m_UnitAdapter = new StorySimulatorPlayerUnitAdapter();
				m_UnitAdapter.Create(0L);
			}
			break;
		case ESimulateType.KiboDuelSimulate:
			if (m_UnitAdapter == null)
			{
				m_UnitAdapter = new KiBoDuelPlayerUnitAdapter();
				m_UnitAdapter.Create(0L);
			}
			break;
		}
	}
}
