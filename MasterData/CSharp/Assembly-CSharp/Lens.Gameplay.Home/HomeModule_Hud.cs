using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_Hud : BaseHomeModule
{
	private Dictionary<int, HudComponent> m_hudUuidList;

	private Dictionary<EntityHandle, HudComponent> m_hudRecycleList;

	private Dictionary<ulong, int> m_PetGuid2PetEatUuid = new Dictionary<ulong, int>();

	protected override string MODULE_NAME => "Hud";

	protected override void OnInitialize()
	{
	}

	protected override void OnInitHomeScene()
	{
	}

	protected override void OnEnterHomeScene()
	{
	}

	protected override void OnExitHomeScene()
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
		_ = InHomeScene;
	}

	protected override void OnDispose()
	{
	}

	protected override void OnRegisterSceneEvents()
	{
	}

	protected override void OnUnregisterSceneEvents()
	{
	}

	private void OnEventMessagePetSatiety(EPetStoreEvent id, VarList args)
	{
		foreach (ulong item in args.GetObject(0) as List<ulong>)
		{
			HomePet homePet = AzurWorld.HomeMgr.PetModule.GetHomePet(item);
			if (homePet != null)
			{
				uint satietyVal = homePet.storeData.GetSatietyVal();
				OnRegisterPetSatietyHud(item, satietyVal);
			}
		}
	}

	public void OnHomeBuildingUpgradeConditionComplete(int buildingId)
	{
		AzurWorld.HomeMgr.DispatchEvent(EHomeEvents.HomeBuildingUpgradeConditionComplete, VarList.Get() < buildingId);
	}

	public void ShowOrHideAllHomeBuildingHud(bool isShow)
	{
		AzurWorld.HomeMgr.DispatchEvent(EHomeEvents.ShowOrHideAllHomeBuildingHud, VarList.Get() < isShow);
	}

	private HudComponent OnGetHudComponent(EntityHandle handle, bool isDisableAlphaHide = true)
	{
		if (m_hudRecycleList == null)
		{
			m_hudRecycleList = new Dictionary<EntityHandle, HudComponent>(10);
		}
		if (m_hudRecycleList.TryGetValue(handle, out var value))
		{
			return value;
		}
		HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
		if (!hudBlock)
		{
			return null;
		}
		HudComponent hudComponent = hudBlock.RegisterHudComponent(handle);
		hudComponent.IsDisableAlphaHide = isDisableAlphaHide;
		hudComponent.SetVisible(visble: true, WorldHudDefine.EHudHideReason.HudSysHideAll, immediately: true);
		m_hudRecycleList.Add(handle, hudComponent);
		return hudComponent;
	}

	public int OnRegisterHud(AttachInfo attachInfo, WorldHudDefine.EWorldHudType worldHudType, CommonToken userToken, bool isDisableAlphaHide = true)
	{
		int num = AzurWorld.HUDMgr.RegisterHud(worldHudType, attachInfo, userToken);
		if (num == -1)
		{
			return 0;
		}
		HudComponent hudComponent = OnGetHudComponent(userToken.owner, isDisableAlphaHide);
		AzurWorld.HUDMgr.AttachToHudComponent(num, hudComponent);
		if (m_hudUuidList == null)
		{
			m_hudUuidList = new Dictionary<int, HudComponent>();
		}
		m_hudUuidList.Add(num, hudComponent);
		return num;
	}

	public void OnRegisterPetCaressFavorUpHud(ulong petGuid, uint favorUp)
	{
		HomePet homePet = AzurWorld.HomeMgr.PetModule.GetHomePet(petGuid);
		if (homePet == null || homePet.handle == null)
		{
			MJLog.LogError("petGuid = {0}, RegisterPetHud failed", petGuid, ELogModule.Home);
			return;
		}
		HomePetEntity entity = homePet.handle.GetEntity<HomePetEntity>();
		Transform transform = entity.transform.GetRawTransform().FindInChildren("kiboCaressAttachGo", includeHidden: false);
		if ((object)transform == null)
		{
			transform = entity.transform.GetRawTransform();
		}
		AttachInfo attachInfo = new AttachInfo
		{
			Target = transform,
			PosOffset = Vector3.zero
		};
		PetCaressFavorUpToken userToken = new PetCaressFavorUpToken
		{
			owner = homePet.handle,
			favorUp = favorUp
		};
		OnRegisterHud(attachInfo, WorldHudDefine.EWorldHudType.KiboCaressFavorUp, userToken);
	}

	public void RefreshPetEatHud(ulong petGuid, string icon, string text)
	{
		if (m_PetGuid2PetEatUuid.TryGetValue(petGuid, out var value))
		{
			AzurWorld.HUDMgr.SetTokenAndRefresh(value, new PetEatToken
			{
				owner = AzurWorld.HomeMgr.PetModule.GetHomePet(petGuid).handle,
				icon = icon,
				text = text
			});
			return;
		}
		HomePet homePet = AzurWorld.HomeMgr.PetModule.GetHomePet(petGuid);
		if (homePet?.handle == null)
		{
			MJLog.LogError("petGuid = {0}, RegisterPetHud failed", petGuid, ELogModule.Home);
			return;
		}
		HomePetEntity entity = homePet.handle.GetEntity<HomePetEntity>();
		Transform transform = entity.transform.GetRawTransform().FindInChildren("kiboCaressAttachGo", includeHidden: false);
		if ((object)transform == null)
		{
			transform = entity.transform.GetRawTransform();
		}
		AttachInfo attachInfo = new AttachInfo
		{
			Target = transform,
			PosOffset = Vector3.zero
		};
		PetEatToken userToken = new PetEatToken
		{
			owner = homePet.handle,
			icon = icon,
			text = text
		};
		value = OnRegisterHud(attachInfo, WorldHudDefine.EWorldHudType.HomePetEat, userToken, isDisableAlphaHide: false);
		if (value >= 0)
		{
			m_PetGuid2PetEatUuid.TryAdd(petGuid, value);
		}
		AzurWorld.HUDMgr.SetTokenAndRefresh(value, new PetEatToken
		{
			owner = AzurWorld.HomeMgr.PetModule.GetHomePet(petGuid).handle,
			icon = icon,
			text = text
		});
	}

	public void RemoveHomePetEat(ulong petGuid)
	{
		if (m_PetGuid2PetEatUuid.Remove(petGuid, out var value))
		{
			OnUnRegisterHud(value);
		}
	}

	public void SetHomePetEatVisible(ulong petGuid, bool visible)
	{
		if (m_PetGuid2PetEatUuid.TryGetValue(petGuid, out var value))
		{
			AzurWorld.HUDMgr.SetVisible(value, visible);
		}
	}

	public void OnRegisterPetSatietyHud(ulong petGuid, uint satiety)
	{
		HomePet homePet = AzurWorld.HomeMgr.PetModule.GetHomePet(petGuid);
		if (homePet == null || homePet.handle == null)
		{
			MJLog.LogError("petGuid = {0}, RegisterPetHud failed", petGuid, ELogModule.Home);
			return;
		}
		HomePetEntity entity = homePet.handle.GetEntity<HomePetEntity>();
		Transform transform = entity.transform.GetRawTransform().FindInChildren("kiboCaressAttachGo", includeHidden: false);
		if ((object)transform == null)
		{
			transform = entity.transform.GetRawTransform();
		}
		AttachInfo attachInfo = new AttachInfo
		{
			Target = transform,
			PosOffset = Vector3.zero
		};
		PetSatietyToken userToken = new PetSatietyToken
		{
			owner = homePet.handle,
			satiety = satiety
		};
		OnRegisterHud(attachInfo, WorldHudDefine.EWorldHudType.Satiety, userToken);
	}

	public void OnUnRegisterHud(int uuid, bool usePool = true)
	{
		if (m_hudUuidList == null || !m_hudUuidList.Remove(uuid, out var value))
		{
			return;
		}
		value.OnAddRemoveSubHud(uuid, add: false);
		AzurWorld.HUDMgr.UnregisterHud(uuid, usePool);
		if (m_hudUuidList.Count != 0 || m_hudRecycleList.Count <= 5)
		{
			return;
		}
		HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
		if (hudBlock == null)
		{
			return;
		}
		List<HudComponent> list = AzurCollectionPool<List<HudComponent>, HudComponent>.Get();
		list.AddRange(m_hudRecycleList.Values);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			HudComponent hudComponent = list.get_Item(num);
			if ((object)hudComponent != null)
			{
				hudBlock.UnregisterHudComponent(hudComponent);
			}
		}
		AzurCollectionPool<List<HudComponent>, HudComponent>.Release(list);
		m_hudRecycleList.Clear();
	}

	public bool OnHadHudUuid(int uuid)
	{
		if (m_hudUuidList != null)
		{
			return m_hudUuidList.ContainsKey(uuid);
		}
		return false;
	}
}
