using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Pathfinding;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class ItemRenderSystem : ISystem, IClass, IUpdate, ITransmit
{
	private List<Renderer> m_skinedMeshRenderList = new List<Renderer>(10);

	private List<MotionRenderElement> m_MotionRenderElements = new List<MotionRenderElement>(5);

	private List<AzurClippingRTInstance> m_AzurClippingRTInstances = new List<AzurClippingRTInstance>(5);

	private List<NavmeshCut> m_navmeshCutList = new List<NavmeshCut>(1);

	private List<SunyaVolume> m_sunyaVolumeList = new List<SunyaVolume>(1);

	private EntityHandle m_entity;

	protected int m_defaultLayer;

	protected Dictionary<GameObject, int> m_childrenLayers = new Dictionary<GameObject, int>();

	protected BiologyAvatar m_biologyData;

	private bool isDying;

	protected bool isShow;

	private float m_dyingTime;

	private float m_delaySolveTime;

	private float m_dissolveTime;

	private Action m_dissolveStart;

	private Action m_dissolveEnd;

	private int dissolveTexID = Shader.PropertyToID("_DissolveTex");

	private int dissolveColorID = Shader.PropertyToID("_DissolveColor");

	private int texDissolveRangeID = Shader.PropertyToID("_TexDissolveRange");

	private int texDissolveValueID = Shader.PropertyToID("_TexDissolveValue");

	private int uvDissolveRangeID = Shader.PropertyToID("_UvDissolveRange");

	private int uvDissolveValueID = Shader.PropertyToID("_UvDissolveValue");

	private int uvDissolveNoiseIntensityID = Shader.PropertyToID("_UvDissolveNoiseIntensity");

	public string className { get; set; } = "ItemRenderSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_entity.GetEntity<AliveEntity>().model.Gets(ref m_skinedMeshRenderList);
		for (int i = 0; i < m_skinedMeshRenderList.Count; i++)
		{
			MotionRenderElement component = m_skinedMeshRenderList.get_Item(i).GetComponent<MotionRenderElement>();
			if ((bool)component)
			{
				m_MotionRenderElements.Add(component);
			}
		}
		m_AzurClippingRTInstances.AddRange(m_entity.GetEntity<AliveEntity>().model.gameObject.GetComponentsInChildren<AzurClippingRTInstance>());
		m_biologyData = m_entity.GetEntity<AliveEntity>().model.Get<BiologyAvatar>();
		if ((bool)m_biologyData)
		{
			m_biologyData.AddPartUpdateListener(UpdateLodAction);
		}
		m_navmeshCutList.Clear();
		m_entity.GetEntity<AliveEntity>().model.Gets(ref m_navmeshCutList);
		m_sunyaVolumeList.Clear();
		m_entity.GetEntity<AliveEntity>().model.Gets(ref m_sunyaVolumeList);
		RecordLayers();
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		float num = deltaTime * m_entity.GetEntity<AliveEntity>().timeScale;
		if (!isDying || !(m_dissolveTime > 0f))
		{
			return;
		}
		m_delaySolveTime -= num;
		if (m_delaySolveTime <= 0f)
		{
			if (m_dissolveStart != null)
			{
				m_dissolveStart();
				m_dissolveStart = null;
			}
			m_dyingTime += num;
			UpdateDissolveValue(Mathf.Clamp01(m_dyingTime / m_dissolveTime));
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.ChangeModelActiveState:
			if (m_entity.GetEntity<AliveEntity>().data.controlProperty.show)
			{
				RestoreLayers();
			}
			else
			{
				HideRenderers();
			}
			break;
		case ETransmitType.DyingDissolve:
		{
			DissolveArgs args2 = args as DissolveArgs;
			StartDissolve(args2);
			break;
		}
		}
	}

	public void OnReset()
	{
		ResetDissolveValue();
		RestoreLayers();
		m_sunyaVolumeList.Clear();
		m_skinedMeshRenderList.Clear();
		m_MotionRenderElements.Clear();
		m_AzurClippingRTInstances.Clear();
		m_childrenLayers.Clear();
		m_defaultLayer = 0;
		if ((bool)m_biologyData)
		{
			m_biologyData.RemovePartUpdateListener(UpdateLodAction);
		}
		m_biologyData = null;
		isDying = false;
		isShow = false;
		m_entity.GetEntity<AliveEntity>().data.isFading = false;
		m_dyingTime = 0f;
		m_delaySolveTime = 0f;
		m_dissolveStart = null;
		m_dissolveEnd = null;
	}

	private void UpdateLodAction(PartAsset.PartType partType, PartAsset.LodLv lodLv)
	{
		if (isDying && m_dissolveTime > 0f)
		{
			InitDissolveConfig();
			if (m_delaySolveTime <= 0f)
			{
				UpdateDissolveValue(Mathf.Clamp01(m_dyingTime / m_dissolveTime));
			}
		}
		else
		{
			SetDissolveValue(0f);
		}
	}

	private void RecordLayers()
	{
		m_defaultLayer = m_entity.GetEntity<AliveEntity>().model.gameObject.layer;
		m_childrenLayers.Clear();
		for (int i = 0; i < m_skinedMeshRenderList.Count; i++)
		{
			GameObject gameObject = m_skinedMeshRenderList.get_Item(i).gameObject;
			if (gameObject.layer != m_defaultLayer)
			{
				m_childrenLayers.set_Item(gameObject, gameObject.layer);
			}
		}
	}

	private void HideRenderers()
	{
		m_entity.GetEntity<AliveEntity>().avatarBehaviour.renderBev.ApplyLayerIndex(13, ERenderLayer.ItemRenderSystem);
		for (int i = 0; i < m_skinedMeshRenderList.Count; i++)
		{
			m_skinedMeshRenderList.get_Item(i).gameObject.layer = 13;
		}
		for (int j = 0; j < m_MotionRenderElements.Count; j++)
		{
			m_MotionRenderElements.get_Item(j).gameObject.SetActive(value: false);
		}
		for (int k = 0; k < m_AzurClippingRTInstances.Count; k++)
		{
			m_AzurClippingRTInstances.get_Item(k).enabled = false;
		}
		for (int l = 0; l < m_navmeshCutList.Count; l++)
		{
			((Behaviour)(object)m_navmeshCutList.get_Item(l)).enabled = false;
		}
		for (int m = 0; m < m_sunyaVolumeList.Count; m++)
		{
			for (int n = 0; n < m_sunyaVolumeList.get_Item(m).effects.Length; n++)
			{
				m_sunyaVolumeList.get_Item(m).effects[n].gameObject.SetActive(value: false);
			}
		}
	}

	private void RestoreLayers()
	{
		m_entity.GetEntity<AliveEntity>().avatarBehaviour.renderBev.CancelLayerIndex(ERenderLayer.ItemRenderSystem);
		for (int i = 0; i < m_skinedMeshRenderList.Count; i++)
		{
			GameObject gameObject = m_skinedMeshRenderList.get_Item(i).gameObject;
			if (m_childrenLayers.TryGetValue(gameObject, out var value))
			{
				gameObject.layer = value;
			}
			else
			{
				gameObject.layer = m_defaultLayer;
			}
		}
		for (int j = 0; j < m_MotionRenderElements.Count; j++)
		{
			m_MotionRenderElements.get_Item(j).gameObject.SetActive(value: true);
		}
		for (int k = 0; k < m_AzurClippingRTInstances.Count; k++)
		{
			m_AzurClippingRTInstances.get_Item(k).enabled = true;
		}
		for (int l = 0; l < m_navmeshCutList.Count; l++)
		{
			((Behaviour)(object)m_navmeshCutList.get_Item(l)).enabled = true;
		}
		for (int m = 0; m < m_sunyaVolumeList.Count; m++)
		{
			for (int n = 0; n < m_sunyaVolumeList.get_Item(m).effects.Length; n++)
			{
				m_sunyaVolumeList.get_Item(m).effects[n].gameObject.SetActive(value: true);
			}
		}
	}

	private void StartDissolve(DissolveArgs args)
	{
		isShow = args.isShow;
		m_dissolveTime = args.dissolveTime;
		m_delaySolveTime = args.delaySolveTime;
		m_dissolveStart = args.startCallback;
		m_dissolveEnd = args.endCallback;
		isDying = m_dissolveTime > 0f;
		m_dyingTime = 0f;
		InitDissolveConfig();
		UpdateDissolveValue((!(m_dissolveTime > 0f)) ? 1 : 0);
	}

	public void ResetDissolveValue()
	{
		foreach (Renderer skinedMeshRender in m_skinedMeshRenderList)
		{
			EffectUtility.SetDissolveValue(skinedMeshRender, 0f, EffectUtility.DissolveValueMode.ValueOnly);
		}
	}

	public void InitDissolveConfig()
	{
		DissolveConfig dissolveConfig = BattleConfigManager.GetDissolveConfig();
		EffectUtility.DissolveArgs args = new EffectUtility.DissolveArgs
		{
			tex = dissolveConfig.dissolveTex,
			color = dissolveConfig.dissolveColor,
			texDissolveRange = dissolveConfig.texDissolveRange,
			uvDissolveRange = dissolveConfig.uvDissolveRange,
			uvDissolveNoiseIntensity = dissolveConfig.uvDissolveNoiseIntensity
		};
		foreach (Renderer skinedMeshRender in m_skinedMeshRenderList)
		{
			EffectUtility.InitDissolveConfig(skinedMeshRender, in args, EffectUtility.DissolveValueMode.ValueOnly);
		}
	}

	protected virtual void UpdateDissolveValue(float dissolveValue)
	{
		if (dissolveValue >= 1f)
		{
			if (m_dissolveEnd != null)
			{
				m_dissolveEnd();
				m_dissolveEnd = null;
			}
			isDying = false;
		}
		if (isShow)
		{
			dissolveValue = 1f - dissolveValue;
		}
		SetDissolveValue(dissolveValue);
	}

	private void SetDissolveValue(float dissolveValue)
	{
		foreach (Renderer skinedMeshRender in m_skinedMeshRenderList)
		{
			EffectUtility.SetDissolveValue(skinedMeshRender, dissolveValue, EffectUtility.DissolveValueMode.ValueOnly);
		}
	}
}
