using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;

namespace CSnap.Client;

public class HudDataService : IService, IUpdateableService
{
	private World mWorld;

	private int _sceneID;

	public NavigationDataController navigationController;

	public uint LocalPlayerGroupID;

	public uint LocalPlayerEntityID;

	public uint LocalRoleEntityID;

	public EServiceType ServiceType => World.GetServiceType("HudDataService");

	private bool IsActived { get; set; }

	public PbConfigService PBService => mWorld?.GetService<PbConfigService>(EServiceType.PbConfig);

	public int SceneID
	{
		get
		{
			World world = GetWorld();
			if (world != null)
			{
				int sceneAndModeId = (int)LevelUtils.GetSceneAndModeId(world);
				if (sceneAndModeId > 0)
				{
					_sceneID = LevelUtils.GetSceneIdByIdMS(sceneAndModeId);
				}
				else
				{
					_sceneID = (int)LevelUtils.GetSceneIdByIdMS(DSConnectionBlackBoard.GameMapId);
				}
			}
			else
			{
				_sceneID = (int)LevelUtils.GetSceneIdByIdMS(DSConnectionBlackBoard.GameMapId);
			}
			return _sceneID;
		}
		private set
		{
		}
	}

	public World GetWorld()
	{
		if (mWorld == null || mWorld.WorldState != EWorldState.Running)
		{
			return null;
		}
		return mWorld;
	}

	public void Initialize()
	{
		IsActived = false;
		LocalPlayerGroupID = 0u;
		LocalPlayerEntityID = 0u;
		LocalRoleEntityID = 0u;
	}

	public void PostInitialize()
	{
	}

	public void onInitialize(World world)
	{
		mWorld = world;
		navigationController = new NavigationDataController();
		navigationController.Initialize(world);
		AddMessageListeners();
		ResetLocalPlayerIdentity();
		IsActived = true;
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
		IsActived = false;
		SceneID = 0;
		ResetLocalPlayerIdentity();
		navigationController.Shutdown();
		RemoveMessageListeners();
	}

	public void Reset()
	{
		ResetLocalPlayerIdentity();
	}

	public void Update(float deltaTime)
	{
		World world = GetWorld();
		if (IsActived && world != null)
		{
			UpdateLocalPlayerData();
			navigationController.Update(world, world.GetContexts().GetContext<Game>(), deltaTime);
		}
	}

	private void AddMessageListeners()
	{
		GetWorld()?.GetService<IMessageSystem>("MessageService")?.AddListenerCB<uint>(5000u, SwitchRole);
	}

	private void RemoveMessageListeners()
	{
		GetWorld()?.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<uint>(5000u, SwitchRole);
	}

	public void UpdateLocalPlayerData()
	{
		uint localPlayerEntityId = mWorld.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId;
		if (LocalPlayerEntityID == 0 || LocalPlayerEntityID != localPlayerEntityId)
		{
			Entity entity = mWorld.GetEntity(localPlayerEntityId);
			if (entity == null)
			{
				ResetLocalPlayerIdentity();
				return;
			}
			LocalPlayerEntityID = localPlayerEntityId;
			uint groupId = entity.GetComponent<PlayerPropertyAvartarComponent, Game>().GroupId;
			if (LocalPlayerGroupID == 0 || LocalPlayerGroupID != groupId)
			{
				LocalPlayerGroupID = groupId;
			}
		}
		uint localRoleEntityId = mWorld.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		if (LocalRoleEntityID == 0 || LocalRoleEntityID != localRoleEntityId)
		{
			if (mWorld.GetEntity(localRoleEntityId) == null)
			{
				LocalRoleEntityID = 0u;
			}
			else
			{
				LocalRoleEntityID = localRoleEntityId;
			}
		}
	}

	public void ResetLocalPlayerIdentity()
	{
		LocalPlayerEntityID = 0u;
		LocalPlayerGroupID = 0u;
		LocalRoleEntityID = 0u;
	}

	private void SwitchRole(uint characterId)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!world.IsOBMode && PawnUtil.IsAlive(PawnUtil.LocalRoleEntity(world)))
		{
			SwitchRoleReliableMsg switchRoleReliableMsg = ReliableMsgManager.Alloc(ReliableEventIndex<SwitchRoleReliableMsg>.Index) as SwitchRoleReliableMsg;
			switchRoleReliableMsg.RequestFrame = world.CommandFrame;
			switchRoleReliableMsg.RoleId = characterId;
			ReliableEventUtil.ClientSendReliableEvent(world, switchRoleReliableMsg);
		}
	}
}
