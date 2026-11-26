using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.Azur.CommonUnitState;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemAssetLoad : MonoBehaviour
{
	public WorldItemController m_WorldItemController;

	public int m_worldItemClientStateIndex;

	private EffectPool.EffectHandleRef m_Effect;

	private uint m_ModeliInstanceId;

	private void OnEnable()
	{
		if (!(m_WorldItemController == null))
		{
			DynamicCreate();
		}
	}

	public void DynamicCreate()
	{
		WorldItemStepStateInfo worldItemStepStateInfo = GetWorldItemStepStateInfo();
		if (worldItemStepStateInfo == null)
		{
			return;
		}
		switch (worldItemStepStateInfo.type)
		{
		case WorldItemLoadAssetType.EffectPrefab:
			RemoveEffect();
			if (gameObject.activeSelf)
			{
				m_Effect = EffectManager.GetEffectHandleRef(worldItemStepStateInfo.assetPath, Macro.EFFECT_ASYNC_INSTANTIATE, null, Macro.EffectIgnoreFlag.IgnoreEffectBlockWorldItem);
			}
			break;
		case WorldItemLoadAssetType.ModelPrefab:
			RemoveModelPrefab();
			if (gameObject.activeSelf)
			{
				m_ModeliInstanceId = PrefabManager.Instance.InstantiateAsync(worldItemStepStateInfo.assetPath, EAssetOperationModule.Battle, OnInstantiateComplete, worldItemStepStateInfo.contactPointTrans);
			}
			break;
		}
	}

	public void Reset()
	{
		RemoveEffect();
		RemoveModelPrefab();
	}

	private void RemoveEffect()
	{
		if (m_Effect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_Effect, -1);
			m_Effect = default;
		}
	}

	private void RemoveModelPrefab()
	{
		if (m_ModeliInstanceId != 0)
		{
			PrefabManager.Instance.Destroy(m_ModeliInstanceId);
			m_ModeliInstanceId = 0u;
		}
	}

	private void OnInstantiateComplete(uint instanceId, GameObject obj)
	{
	}

	private WorldItemStepStateInfo GetWorldItemStepStateInfo()
	{
		if (m_WorldItemController == null || !m_WorldItemController.HasWorldItemStepStateController)
		{
			return null;
		}
		return m_WorldItemController.m_WorldItemStepStateControllerList.get_Item(m_worldItemClientStateIndex);
	}
}
