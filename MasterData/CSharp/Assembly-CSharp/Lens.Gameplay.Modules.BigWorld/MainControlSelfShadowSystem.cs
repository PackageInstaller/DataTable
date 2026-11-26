using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class MainControlSelfShadowSystem : ISystem, IClass
{
	private EntityHandle m_playerEntity;

	private int m_SelfShadowHeroEntityId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "MainControlSelfShadowSystem";

	public bool isUpdateFrameAble { get; }

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_playerEntity = entity;
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		m_playerEntity.GetEntity<PlayerEntity>().handler.onControllingEntitySwitch.Add(OnControllingEntitySwitch);
	}

	public void OnReset()
	{
		if (m_SelfShadowHeroEntityId != 0)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_SelfShadowHeroEntityId);
			ApplySelfShadow(aliveEntity, enable: false);
		}
		m_SelfShadowHeroEntityId = 0;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		m_playerEntity?.GetEntity<PlayerEntity>()?.handler?.onControllingEntitySwitch.Remove(OnControllingEntitySwitch);
		m_playerEntity = null;
	}

	private void OnSetMainControl(EPlayerEvent id, VarList args)
	{
		RefreshMainControlSelfShadow();
	}

	private void OnControllingEntitySwitch(EntityHandle last, EntityHandle next)
	{
		RefreshMainControlSelfShadow();
	}

	private EntityHandle GetMainControlHero()
	{
		EntityHandle controllingEntity = m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return null;
		}
		return controllingEntity.entity.data.entityType switch
		{
			EEntityType.Hero => controllingEntity, 
			EEntityType.Mount => controllingEntity.GetEntity<MountEntity>()?.data.rider, 
			_ => null, 
		};
	}

	private void RefreshMainControlSelfShadow()
	{
		EntityHandle mainControlHero = GetMainControlHero();
		int num = 0;
		if (mainControlHero != null && mainControlHero.IsValid())
		{
			num = mainControlHero.entity.data.entityId;
		}
		if (num == 0 || num != m_SelfShadowHeroEntityId || !IsSelfShadowActive(mainControlHero))
		{
			if (m_SelfShadowHeroEntityId != 0 && m_SelfShadowHeroEntityId != num)
			{
				EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_SelfShadowHeroEntityId);
				ApplySelfShadow(aliveEntity, enable: false);
			}
			if (num != 0)
			{
				ApplySelfShadow(mainControlHero, enable: true);
			}
			m_SelfShadowHeroEntityId = num;
		}
	}

	private bool IsSelfShadowActive(EntityHandle heroHandle)
	{
		BiologyAvatar heroAvatar = GetHeroAvatar(heroHandle);
		if (heroAvatar != null)
		{
			return heroAvatar.enableSelfShadow;
		}
		return false;
	}

	private void ApplySelfShadow(EntityHandle heroHandle, bool enable)
	{
		BiologyAvatar heroAvatar = GetHeroAvatar(heroHandle);
		if (heroAvatar != null)
		{
			heroAvatar.enableSelfShadow = enable;
		}
	}

	private BiologyAvatar GetHeroAvatar(EntityHandle heroHandle)
	{
		if (heroHandle == null || !heroHandle.IsValid())
		{
			return null;
		}
		BiologyAvatar biologyAvatar = heroHandle.GetEntity<AliveEntity>()?.biologyAvatar;
		if (biologyAvatar == null)
		{
			return null;
		}
		return biologyAvatar;
	}
}
