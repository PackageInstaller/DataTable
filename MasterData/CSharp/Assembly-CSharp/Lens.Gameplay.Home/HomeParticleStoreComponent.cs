using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Gameplay.Modules.Home;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.Home;

public class HomeParticleStoreComponent : BaseHomeObjectEntityComponent
{
	private ParticleStoreMaterialControl m_materialControl;

	private int m_cacheShowLevel;

	private static bool bPerCfgInited;

	private static float lowPerValue;

	private static float midPerValue;

	private static float highPerValue;

	public override void InitComponent(EntityHandle homeObjectEntity)
	{
		base.InitComponent(homeObjectEntity);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.ParticleStoreInfoUpdate, OnParticleStoreInfoUpdate);
		m_materialControl = m_EntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().GetComponentInChildren<ParticleStoreMaterialControl>();
		RefreshInfo(immediately: true);
	}

	public override void OnReset()
	{
		m_materialControl = null;
		m_cacheShowLevel = 0;
		UpdateEffects();
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.ParticleStoreInfoUpdate, OnParticleStoreInfoUpdate);
		base.OnReset();
	}

	private void OnParticleStoreInfoUpdate(EHomeStoreEvent id, VarList args)
	{
		RefreshInfo();
	}

	private void RefreshInfo(bool immediately = false)
	{
		HomeObjectEntity homeObjectEntity = m_EntityHandle?.GetEntity<HomeObjectEntity>();
		if (homeObjectEntity == null)
		{
			return;
		}
		uint buildGuid = homeObjectEntity.homeObjectData.buildGuid;
		if (buildGuid != 0)
		{
			HomeStore store = StoreManager.GetStore<HomeStore>();
			int particleStoreCurStoreNum = store.ParticleStoreModule.GetParticleStoreCurStoreNum(buildGuid);
			int particleStoreMaxStoreNum = store.ParticleStoreModule.GetParticleStoreMaxStoreNum(buildGuid);
			float num = ((particleStoreMaxStoreNum == 0) ? 0f : ((float)particleStoreCurStoreNum / (float)particleStoreMaxStoreNum));
			m_materialControl?.SetShowPercent(num, immediately);
			CheckPerCfgInit();
			int num2 = 0;
			if (num >= highPerValue)
			{
				num2 = 3;
			}
			else if (num >= midPerValue)
			{
				num2 = 2;
			}
			else if (num >= lowPerValue)
			{
				num2 = 1;
			}
			if (m_EntityHandle?.GetEntity<HomeObjectEntity>()?.GetComponent<HomeObjectEntityEffectComponent>() != null && num2 != m_cacheShowLevel)
			{
				m_cacheShowLevel = num2;
				UpdateEffects();
			}
		}
	}

	private void UpdateEffects()
	{
		HomeObjectEntityEffectComponent homeObjectEntityEffectComponent = m_EntityHandle?.GetEntity<HomeObjectEntity>()?.GetComponent<HomeObjectEntityEffectComponent>();
		if (homeObjectEntityEffectComponent != null)
		{
			if (m_cacheShowLevel >= 1 && TDMediaPackTable.TryGetVfxPrefab("pre_elemntstore_yellow", out var vfxPrefab))
			{
				homeObjectEntityEffectComponent.OnRegisterDynamicEffect("showLevel_1", vfxPrefab, EHomeEffectModel.Low | EHomeEffectModel.Medium | EHomeEffectModel.High);
			}
			else
			{
				homeObjectEntityEffectComponent.OnUnregisterDynamicEffect("showLevel_1");
			}
			if (m_cacheShowLevel >= 2 && TDMediaPackTable.TryGetVfxPrefab("pre_elemntstore_blue", out var vfxPrefab2))
			{
				homeObjectEntityEffectComponent.OnRegisterDynamicEffect("showLevel_2", vfxPrefab2, EHomeEffectModel.Medium | EHomeEffectModel.High);
			}
			else
			{
				homeObjectEntityEffectComponent.OnUnregisterDynamicEffect("showLevel_2");
			}
			if (m_cacheShowLevel >= 3 && TDMediaPackTable.TryGetVfxPrefab("pre_elemntstore_pink", out var vfxPrefab3))
			{
				homeObjectEntityEffectComponent.OnRegisterDynamicEffect("showLevel_3", vfxPrefab3, EHomeEffectModel.Medium | EHomeEffectModel.High);
			}
			else
			{
				homeObjectEntityEffectComponent.OnUnregisterDynamicEffect("showLevel_3");
			}
		}
	}

	private void CheckPerCfgInit()
	{
		if (!bPerCfgInited)
		{
			lowPerValue = (float)TDGameTable.GetData("ELEMENTSTOREHOUSE_EFFECT_LOW").intVal / 10000f;
			midPerValue = (float)TDGameTable.GetData("ELEMENTSTOREHOUSE_EFFECT_MID").intVal / 10000f;
			highPerValue = (float)TDGameTable.GetData("ELEMENTSTOREHOUSE_EFFECT_HIGH").intVal / 10000f;
			bPerCfgInited = true;
		}
	}
}
