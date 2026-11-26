using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World;
using Lens.Framework.Avatar;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.BigWorld;
using Runtime;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

[Serializable]
public struct HUDContainerRuntimeAdapter
{
	private const float kDefaultHUDDeltaY = 2.05f;

	private const string kDefaultHUDBindNodeName = "TopHud";

	[SerializeReference]
	private object m_Instance;

	[SerializeField]
	private Transform m_Transform;

	[SerializeField]
	private HUDAnchorInfo m_AnchorInfo;

	private object m_AnchorReference;

	[SerializeField]
	private Transform m_AnchorTransform;

	private int m_SpawnerId;

	[field: SerializeField]
	[field: Readonly]
	public bool m_IsValid { get; private set; }

	[field: SerializeField]
	[field: Readonly]
	public Vector3 m_Position { get; private set; }

	[field: SerializeField]
	[field: Readonly]
	public bool m_IsInstanceVisible { get; private set; }

	public object Instance => m_Instance;

	public Transform Transform
	{
		get
		{
			if (!HasInstance)
			{
				return null;
			}
			return m_Transform;
		}
	}

	private bool HasInstance => m_Instance != null;

	public void Tick(AzurUnit unit)
	{
		if (!(unit is WorldUnit worldUnit))
		{
			if (unit is PlayableObject playableObject)
			{
				Tick(playableObject.entity, playableObject.SpawnerID);
			}
			else
			{
				Tick(null);
			}
		}
		else
		{
			Tick(worldUnit.WorldInstance, worldUnit.SpawnerId);
		}
	}

	public void Tick(object instance, int spawnerId = 0)
	{
		if (instance == null)
		{
			if (HasInstance)
			{
				Clear();
				return;
			}
			m_IsValid = false;
			m_IsInstanceVisible = false;
			return;
		}
		object obj = ResolveAnchorReference(instance);
		if (m_Instance == instance && m_AnchorReference == obj && m_SpawnerId == spawnerId)
		{
			m_Position = ((m_IsValid && m_Transform != null) ? m_Transform.position : Vector3.zero);
			m_IsInstanceVisible = m_IsValid && ResolveInstanceVisible(instance);
			return;
		}
		m_Instance = instance;
		m_Transform = ResolveTransform(instance);
		m_IsValid = m_Transform != null;
		m_Position = (m_IsValid ? m_Transform.position : Vector3.zero);
		m_IsInstanceVisible = m_IsValid && ResolveInstanceVisible(instance);
		ClearAnchor();
		m_SpawnerId = spawnerId;
		m_AnchorReference = obj;
		RebuildAnchorCache(instance, spawnerId);
	}

	public float EvaluateVisibility(float3 _cameraPosition)
	{
		if (!m_IsInstanceVisible)
		{
			return 0f;
		}
		float num = math.lengthsq(_cameraPosition - (float3)m_Position);
		float num2;
		if (num > 324f)
		{
			if (num > 400f)
			{
				goto IL_003f;
			}
			num2 = 1f - math.saturate(math.unlerp(324f, 400f, num));
		}
		else
		{
			if (num < 0.5625f)
			{
				goto IL_003f;
			}
			num2 = 1f;
		}
		goto IL_006b;
		IL_003f:
		num2 = 0f;
		goto IL_006b;
		IL_006b:
		float x = num2;
		object instance = m_Instance;
		if (instance is AliveEntity aliveEntity)
		{
			num2 = aliveEntity.model.agentProxy.Get<RenderBevAgent>().GetFadeVal();
		}
		else
		{
			num2 = ((!(instance is VATInstance vATInstance)) ? 1f : vATInstance.GetFadeVal());
		}
		float y = num2;
		return math.min(x, y);
	}

	public void Clear()
	{
		m_Instance = null;
		m_Transform = null;
		m_IsValid = false;
		m_Position = Vector3.zero;
		m_IsInstanceVisible = false;
		m_SpawnerId = 0;
		ClearAnchor();
	}

	private void ClearAnchor()
	{
		m_AnchorInfo = default;
		m_AnchorReference = null;
		m_AnchorTransform = null;
	}

	public Transform GetBone(string bone)
	{
		if (!(bone == m_AnchorInfo.boneName))
		{
			return Transform;
		}
		return m_AnchorTransform;
	}

	public bool TryGetAnchorInfo(out HUDAnchorInfo anchorInfo)
	{
		anchorInfo = default;
		if (!m_IsValid)
		{
			return false;
		}
		anchorInfo = m_AnchorInfo;
		return true;
	}

	private void RebuildAnchorCache(object instance, int spawnerId)
	{
		if (instance is HomeObjectEntity { homeObjectData: var homeObjectData })
		{
			TDHomeObject? tDHomeObject = homeObjectData?.homeObjectConfig;
			if (tDHomeObject.HasValue)
			{
				m_AnchorTransform = m_Transform;
				m_AnchorInfo = new HUDAnchorInfo
				{
					offset = ToHUD2Offset(tDHomeObject.Value.nameHudPos)
				};
				return;
			}
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId, showErrorTips: false);
		if (instance is WorldItemEntity || (data != null && data.BasicType == EWorldBasicType.Item))
		{
			SetRootAnchor(data);
			return;
		}
		TDUnit tDUnit = default;
		if (instance is AliveEntity aliveEntity)
		{
			int unitId = IdUtility.GetUnitId(aliveEntity.data);
			if (unitId != 0)
			{
				tDUnit = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId);
			}
		}
		if (tDUnit.id == 0 && data != null)
		{
			tDUnit = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.resourceId);
		}
		List<float> offset = ((tDUnit.id != 0) ? tDUnit.GetBloodBarPos() : null);
		float bloodBarValue = GetBloodBarValue(offset, 1);
		string boneName = ((tDUnit.id != 0 && !string.IsNullOrEmpty(tDUnit.bloodBarNode)) ? tDUnit.bloodBarNode : "TopHud");
		Transform transform = ResolveModelBone(instance, boneName);
		if (transform != null)
		{
			m_AnchorTransform = transform;
			m_AnchorInfo = new HUDAnchorInfo
			{
				boneName = boneName,
				offset = Vector2.up * bloodBarValue
			};
		}
		else
		{
			float bloodBarValue2 = GetBloodBarValue(offset, 4);
			SetRootAnchor(data, bloodBarValue2, bloodBarValue);
		}
	}

	private void SetRootAnchor(TDWorldSpawner spawnerConfig, float configuredFallback = 0f, float fineOffsetY = 0f)
	{
		float num = ((spawnerConfig != null && spawnerConfig.objHeight > 0f) ? spawnerConfig.objHeight : (((configuredFallback > 0f) ? configuredFallback : 2.05f) + fineOffsetY));
		m_AnchorTransform = m_Transform;
		m_AnchorInfo = new HUDAnchorInfo
		{
			offset = Vector2.up * num
		};
	}

	private static Transform ResolveModelBone(object instance, string boneName)
	{
		if (!(instance is AliveEntity { model: var model }))
		{
			return null;
		}
		return model?.GetTransform(boneName);
	}

	private static object ResolveAnchorReference(object instance)
	{
		if (!(instance is WorldItemEntity worldItemEntity))
		{
			if (instance is AliveEntity aliveEntity)
			{
				return ((object)aliveEntity.model) ?? ((object)aliveEntity);
			}
			return instance;
		}
		return ((object)worldItemEntity.model) ?? ((object)worldItemEntity);
	}

	private static bool ResolveInstanceVisible(object instance)
	{
		if (!(instance is WorldItemEntity { data: var data }))
		{
			if (!(instance is AliveEntity { data: var data2 }))
			{
				if (!(instance is WorldInstance { ViewActive: var viewActive }))
				{
					return true;
				}
				return viewActive;
			}
			return (data2?.controlProperty)?.show ?? false;
		}
		return (data?.controlProperty)?.show ?? false;
	}

	private static Transform ResolveTransform(object instance)
	{
		if (!(instance is WorldInstance worldInstance))
		{
			if (!(instance is WorldItemEntity { transform: var transform }))
			{
				if (instance is AliveEntity { transform: var transform2 })
				{
					return transform2?.GetRawTransform();
				}
				return null;
			}
			return transform?.GetRawTransform();
		}
		return (worldInstance != null) ? worldInstance.transform : null;
	}

	private static float GetBloodBarValue(IReadOnlyList<float> offset, int index)
	{
		if (offset == null || offset.Count <= index)
		{
			return 0f;
		}
		return offset.get_Item(index);
	}

	private static Vector2 ToHUD2Offset(Vector4 offset)
	{
		return new Vector2(offset.x, offset.y);
	}
}
