using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class OtherPlayerEntityComponent : OtherPlayerComponent
{
	protected override void OnCreate()
	{
		base.OnCreate();
		isReadyForPlay = false;
	}

	protected override void OnDispose()
	{
		EntityManager.RemoveEntityWithEntityId(m_PlayerData.playerEntityId);
		base.OnDispose();
	}

	protected override void OnStart()
	{
		base.OnStart();
		CreatePlayerEntity();
	}

	private void CreatePlayerEntity()
	{
		PlayerData playerData = new PlayerData();
		playerData.UUID = m_PlayerData.playerId;
		playerData.SetEntityType(EEntityType.Player);
		int num = EntityManager.GenerateRandomEntityId();
		m_PlayerData.playerEntityId = num;
		playerData.SetEntityId(num);
		playerData.SetPlayerNetworkState(EPlayerNetworkState.RemoteControlled);
		EntityManager.CreatePlayer(playerData, OnPlayerEntityCreated);
	}

	private void OnPlayerEntityCreated(EntityHandle playerEntityHandle)
	{
		if (m_PlayerUnit != null)
		{
			PlayerEntity entity = playerEntityHandle.GetEntity<PlayerEntity>();
			m_PlayerData.playerEntityId = entity.data.entityId;
			AzurWorld.Instance.SetEntityAttachToNode(playerEntityHandle, "[Node-PlayerBeta]");
			isReadyForPlay = true;
			m_PlayerUnit.PlayerEntityCreated();
		}
	}
}
