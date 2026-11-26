using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class DefaultAvatarSystem : ISystem, IClass, ITransmit
{
	private EntityHandle m_playerEntity;

	private bool isUse;

	private int avatarEntityId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "DefaultHeroSystem";

	public bool isUpdateFrameAble { get; }

	public void OnReset()
	{
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_playerEntity = entity;
		isUse = false;
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.UseDefaultHero:
		{
			AliveData aliveData = m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity?.entity.data as AliveData;
			avatarEntityId = EntityManager.CreateDefaultAvatarEntity(new EntityManager.CreateDefaultAvatarData
			{
				position = aliveData.GetPosition(),
				rotation = aliveData.GetRotation(),
				heroConfigId = MyPlayerHelper.GetPlayerDefaultId(AzurWorld.playerMgr.myPlayerData.baseInfoData.sex)
			}, OnCreateDefault);
			break;
		}
		case ETransmitType.CancelDefaultHero:
		{
			EntityManager.RemoveEntityWithEntityId(avatarEntityId);
			for (int i = 0; i < m_playerEntity.GetEntity<PlayerEntity>().data.childEntities.Count; i++)
			{
				(m_playerEntity.GetEntity<PlayerEntity>().data.childEntities.get_Item(i).entity as AliveEntity).ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.DefaultAvatarSystem);
			}
			break;
		}
		}
	}

	private void OnCreateDefault(EntityHandle defaultAvatarEntity)
	{
		isUse = true;
		for (int i = 0; i < m_playerEntity.GetEntity<PlayerEntity>().data.childEntities.Count; i++)
		{
			(m_playerEntity.GetEntity<PlayerEntity>().data.childEntities.get_Item(i).entity as AliveEntity).SetActive(active: false, EntityVisibleData.EEntityVisibleSourceType.DefaultAvatarSystem);
		}
	}
}
