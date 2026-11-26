using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class PetCatchLeftAndRightHud : PetCatchHudBase
{
	public string greenIcon;

	public string redIcon;

	public string yellowIcon;

	public LImage ring;

	public LImage head;

	public GameObject switchAD;

	public GameObject special;

	public GameObject newObj;

	private EntityHandle m_catchMaster;

	protected void RegisterEvents()
	{
		AzurWorld.PetCatchManagerMgr.RegisterPetCatchEventHandler(OnPetCatchEventHandler);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPetCatchHistoryInfos, OnPetCatchHistoryInfoUpdate);
		LuaShitManager.GetTable("L_PetStore")?.DoStoreListenCallFunc("refreshPetCatchFoodBuff", OnFoodInfoUpdate);
	}

	protected void UnRegisterEvents()
	{
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPetCatchHistoryInfos, OnPetCatchHistoryInfoUpdate);
		AzurWorld.PetCatchManagerMgr.RemovePetCatchEventHandler(OnPetCatchEventHandler);
		LuaShitManager.GetTable("L_PetStore")?.DoStoreUnListenCallFunc("refreshPetCatchFoodBuff", OnFoodInfoUpdate);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			if (controllingEntity.entity is HeroEntity)
			{
				m_catchMaster = controllingEntity;
			}
			RegisterEvents();
		}
	}

	private void OnPetCatchEventHandler(EntityHandle entity, EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent)
	{
		if (catchEventType == EPetCatchEventType.Catch_SelectBallChange)
		{
			SetInfoAndShowSuccess(m_monsterEntity);
		}
	}

	private void OnPetCatchHistoryInfoUpdate(EPetStoreEvent eventId, VarList args)
	{
		if (m_monsterEntity != null)
		{
			SetInfoAndShowSuccess(m_monsterEntity);
		}
	}

	private void OnFoodInfoUpdate()
	{
		if (m_monsterEntity != null)
		{
			SetInfoAndShowSuccess(m_monsterEntity);
		}
	}

	protected override void OnDisable()
	{
		UnRegisterEvents();
		base.OnDisable();
	}

	protected override void OnSelctMonster()
	{
		AzurWorld.PetCatchManagerMgr.SelectMonster(m_monsterEntity);
	}

	protected override void OnShowSuccess(float successValue)
	{
		BattleConfigData data = BattleConfigManager.Data;
		if (successValue < (float)data.catchYellowColor)
		{
			ring.LoadSprite(redIcon);
		}
		else if (successValue >= (float)data.catchYellowColor && successValue < (float)data.catchGreenColor)
		{
			ring.LoadSprite(yellowIcon);
		}
		else if (successValue >= (float)data.catchGreenColor)
		{
			ring.LoadSprite(greenIcon);
		}
	}

	public void SetTargetMonster(EntityHandle _monsterEntity)
	{
		m_monsterEntity = _monsterEntity;
		if (_monsterEntity != null && _monsterEntity.IsValid())
		{
			SetInfoAndShowSuccess(m_monsterEntity);
			ShowIcon();
			switchAD.gameObject.SetActive(value: false);
			bool flag = m_monsterEntity.GetEntity<MonsterEntity>().data.SpecialTypeParam != EMonsterSpecialType.Normal;
			special.SetActive(flag);
			if (!flag)
			{
				CheckNewTag();
			}
			else
			{
				newObj.SetActive(value: false);
			}
		}
	}

	private void CheckNewTag()
	{
		int basePetId = m_monsterEntity.GetEntity<MonsterEntity>().data.config.GetBasePetId();
		if (basePetId != 0)
		{
			bool flag = LuaShitManager.L_CatalogStore.DoFunc<int, bool>("isGetPet", basePetId);
			newObj.SetActive(!flag);
		}
	}

	private void ShowIcon()
	{
		if (m_monsterEntity == null || !m_monsterEntity.IsValid())
		{
			return;
		}
		MonsterEntity entity = m_monsterEntity.GetEntity<MonsterEntity>();
		if (entity?.data == null)
		{
			return;
		}
		MonsterCatchProperty catchProperty = entity.data.catchProperty;
		if (catchProperty != null && !(catchProperty.catchPet == null))
		{
			if (catchProperty.monsterData.SpecialParam > 0)
			{
				head.LoadSprite(catchProperty.catchPet.GetPetIconSp().get_Item(catchProperty.monsterData.SpecialParam - 1));
			}
			else
			{
				head.LoadSprite(catchProperty.catchPet.petIcon.SafeGetDataSlient(0));
			}
		}
	}
}
