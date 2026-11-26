using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Gameplay.Core.Pool;
using Lens.Framework.Extension;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering;

namespace Lens.Framework.Avatar;

public class RenderBevAgent : VirtualObject<RenderBevAgent, ERenderId>, IBevAgent, IAvatarAgent, IClass
{
	public const float DEFAULT_FADE = 1f;

	public const float DEFAULT_DISSOLVE = 0f;

	public const float DEFAULT_OUTLINE_FADE = 1f;

	public const float DEFAULT_ICE_FADE = 1f;

	public const int DEFAULT_LAYER_INDEX = 7;

	public const bool DEFAULT_ICE_ON = false;

	public const bool DEFAULT_ENABLE = true;

	public const bool DEFAULT_UPDATE_WHEN_OFFSCREEN = true;

	private ComponentBevAgent m_componentBev;

	private ArgSetter<bool, ERenderLayer, ERenderId> m_enableSetter;

	private RendererHashList m_avatarRendererMap;

	private HashSet<Renderer> m_dynamicRenderers = new HashSet<Renderer>();

	private static readonly List<Renderer> s_EmptyEffectRenderers = new List<Renderer>();

	private List<Renderer> m_effectRenderers;

	private Dictionary<int, List<Renderer>> m_effectRendererMap;

	public IAvatar avatar { get; protected set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	private ArgSetter<bool, ERenderLayer, ERenderId> enableSetter
	{
		get
		{
			if (m_enableSetter == null)
			{
				m_enableSetter = GetAndCreateSetter<bool, ERenderLayer>(ERenderId.Enable, def: true);
				m_enableSetter.isTrigger = false;
			}
			return m_enableSetter;
		}
	}

	public RendererHashList rendererMap => m_avatarRendererMap ?? (m_avatarRendererMap = RefreshRendererMap());

	public ReadOnlyList0GC<SkinnedMeshRenderer> avatarRenderers => rendererMap.Values;

	public ReadOnlyList0GC<Renderer> effectRenderers => m_effectRenderers ?? s_EmptyEffectRenderers;

	public virtual void OnInit(IAvatar avatar)
	{
		this.avatar = avatar;
		m_componentBev = avatar.agentProxy.Get<ComponentBevAgent>();
		PrefillDynamicRenderer();
		ApplyUpdateWhenOffscreen(val: true, EUpdateWhenOffscreenLayer.Editor);
	}

	public virtual void OnReset()
	{
		Clean();
		CleanAllRendererMpb();
		ClearEffectRenderers();
		ClearDynamicRenderers();
		m_avatarRendererMap = null;
		m_effectRendererMap = null;
		m_effectRenderers = null;
		avatar = null;
		m_enableSetter = null;
		m_componentBev = null;
	}

	public float GetDissolveVal()
	{
		return GetCurVal(ERenderId.Dissolve, 0f);
	}

	public float GetDissolveVal(ERenderLayer layer)
	{
		return GetVal(ERenderId.Dissolve, layer, 0f);
	}

	public void ApplyDissolveConfig(EffectUtility.DissolveArgs val, ERenderLayer layer)
	{
		ApplyDissolve(0f, layer);
		foreach (SkinnedMeshRenderer value in rendererMap.Values)
		{
			value.AZSetDissolveConfig(val, layer);
		}
	}

	public void CancelDissolveConfig(ERenderLayer layer)
	{
		CancelDissolve(layer);
		foreach (SkinnedMeshRenderer value in rendererMap.Values)
		{
			value.AZCancelDissolveConfig(layer);
		}
	}

	public ESetterStatus ApplyDissolve(float val, ERenderLayer layer)
	{
		if (Apply(ERenderId.Dissolve, val, layer, out var status, layer.GetPriority(), 0f))
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZSetDissolve(val, layer);
			}
			foreach (Renderer dynamicRenderer in m_dynamicRenderers)
			{
				if ((bool)dynamicRenderer)
				{
					dynamicRenderer.AZSetDissolve(val, layer);
				}
			}
		}
		return status;
	}

	public bool CancelDissolve(ERenderLayer layer)
	{
		bool flag = Cancel(ERenderId.Dissolve, layer);
		if (flag)
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZCancelDissolve(layer);
			}
			foreach (Renderer dynamicRenderer in m_dynamicRenderers)
			{
				if ((bool)dynamicRenderer)
				{
					dynamicRenderer.AZCancelDissolve(layer);
				}
			}
		}
		return flag;
	}

	public bool GetEnable()
	{
		return GetCurVal(ERenderId.Enable, defVal: true);
	}

	public bool GetEnable(ERenderLayer layer)
	{
		return GetVal(ERenderId.Enable, layer, defVal: true);
	}

	public ESetterStatus ApplyEnable(bool val, ERenderLayer layer)
	{
		int priority = layer.GetPriority();
		if (enableSetter.TryApply(val, layer, out var status, priority))
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZSetEnable(val, layer);
			}
			foreach (Renderer dynamicRenderer in m_dynamicRenderers)
			{
				if ((bool)dynamicRenderer)
				{
					dynamicRenderer.AZSetEnable(val, layer);
				}
			}
			if ((bool)m_componentBev.motionRenderElement)
			{
				m_componentBev.motionRenderElement.AZSetEnable(val, layer, priority, def: true);
			}
			enableSetter.isTrigger = true;
			enableSetter.Invoke();
			enableSetter.isTrigger = false;
		}
		return status;
	}

	public bool CancelEnable(ERenderLayer layer)
	{
		bool flag = false;
		if (m_enableSetter != null)
		{
			flag = m_enableSetter.Cancel(layer);
			if (flag)
			{
				foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
				{
					avatarRenderer.AZCancelEnable(layer);
				}
				foreach (Renderer dynamicRenderer in m_dynamicRenderers)
				{
					if ((bool)dynamicRenderer)
					{
						dynamicRenderer.AZCancelEnable(layer);
					}
				}
				if ((bool)m_componentBev.motionRenderElement)
				{
					m_componentBev.motionRenderElement.AZCancelEnable(layer);
				}
			}
			m_enableSetter.isTrigger = true;
			m_enableSetter.Invoke();
			m_enableSetter.isTrigger = false;
		}
		return flag;
	}

	public void AddEnableListener(Action<bool, bool> action)
	{
		GetAndCreateSetter(ERenderId.Enable, out ArgSetter<bool, ERenderLayer, ERenderId> s, true);
		s.onValChanged += action;
	}

	public void RemoveEnableListener(ERenderId id, Action<bool, bool> action)
	{
		if (TryGetSetter(id, out ArgSetter<bool, ERenderLayer, ERenderId> pSetter))
		{
			pSetter.onValChanged -= action;
		}
	}

	public float GetFadeVal()
	{
		return GetCurVal(ERenderId.Fade, 1f);
	}

	public float GetFadeVal(ERenderLayer layer)
	{
		return GetVal(ERenderId.Fade, layer, 1f);
	}

	public ESetterStatus ApplyFade(float val, ERenderLayer layer)
	{
		_ = Macro.FADE_LOG;
		if (GetAndCreateSetter(ERenderId.Fade, out ArgSetter<float, ERenderLayer, ERenderId> s, 1f))
		{
			s.AttachValueComparablePriority(EPriority.HighPriorityAndValueDesc);
		}
		if (s.TryApply(val, layer, out var status, layer.GetPriority()))
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZSetFade(val, layer);
			}
			foreach (Renderer dynamicRenderer in m_dynamicRenderers)
			{
				if ((bool)dynamicRenderer)
				{
					dynamicRenderer.AZSetFade(val, layer);
				}
			}
		}
		return status;
	}

	public bool TryGetFadeSetter(out ArgSetter<float, ERenderLayer, ERenderId> pSetter)
	{
		return TryGetSetter(ERenderId.Fade, out pSetter);
	}

	public bool CancelFade(ERenderLayer layer)
	{
		_ = Macro.FADE_LOG;
		bool flag = Cancel(ERenderId.Fade, layer);
		if (flag)
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZCancelFade(layer);
			}
			foreach (Renderer dynamicRenderer in m_dynamicRenderers)
			{
				if ((bool)dynamicRenderer)
				{
					dynamicRenderer.AZCancelFade(layer);
				}
			}
		}
		return flag;
	}

	public bool GetIceOn()
	{
		return GetCurVal(ERenderId.IceOn, defVal: false);
	}

	public void ApplyIceConfig(BattleConfigData.FrozenControl val, ERenderLayer layer)
	{
		BitmapIceOn(val: true, layer);
		foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
		{
			avatarRenderer.AZSetIceConfig(val, layer);
		}
		foreach (Renderer dynamicRenderer in m_dynamicRenderers)
		{
			dynamicRenderer.AZSetIceConfig(val, layer);
		}
	}

	public void CancelIceConfig(ERenderLayer layer)
	{
		BitmapIceOn(val: false, layer);
		foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
		{
			avatarRenderer.AZCancelIceConfig(layer);
		}
		foreach (Renderer dynamicRenderer in m_dynamicRenderers)
		{
			dynamicRenderer.AZCancelIceConfig(layer);
		}
	}

	public ESetterStatus ApplyIceFade(float val, ERenderLayer layer)
	{
		if (Apply(ERenderId.IceFade, val, layer, out var status, layer.GetPriority(), 0f))
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZSetIceFade(val, layer);
			}
			foreach (Renderer dynamicRenderer in m_dynamicRenderers)
			{
				dynamicRenderer.AZSetIceFade(val, layer);
			}
		}
		return status;
	}

	public bool CancelIceFade(ERenderLayer layer)
	{
		bool flag = Cancel(ERenderId.IceFade, layer);
		if (flag)
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZCancelIceFade(layer);
			}
			foreach (Renderer dynamicRenderer in m_dynamicRenderers)
			{
				dynamicRenderer.AZCancelIceFade(layer);
			}
		}
		return flag;
	}

	public bool BitmapIceOn(bool val, ERenderLayer layer)
	{
		bool flag = Bitmap(ERenderId.IceOn, val, layer, layer.GetPriority());
		if (flag)
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZBitmapIceOn(val, layer);
			}
			foreach (Renderer dynamicRenderer in m_dynamicRenderers)
			{
				dynamicRenderer.AZBitmapIceOn(val, layer);
			}
		}
		return flag;
	}

	public int GetLayerIndex()
	{
		return GetCurVal(ERenderId.LayerIndex, 7);
	}

	public int GetLayerIndex(ERenderLayer layer)
	{
		return GetVal(ERenderId.LayerIndex, layer, 7);
	}

	public bool GetUpdateWhenOffscreen()
	{
		return GetCurVal(ERenderId.UpdateWhenOffscreen, defVal: true);
	}

	public ESetterStatus ApplyLayerIndex(int val, ERenderLayer layer)
	{
		if (Apply(ERenderId.LayerIndex, val, layer, out var status, layer.GetPriority(), 7))
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZSetLayerIndex(val, layer);
			}
			foreach (Renderer dynamicRenderer in m_dynamicRenderers)
			{
				if ((bool)dynamicRenderer)
				{
					dynamicRenderer.AZSetLayerIndex(val, layer);
				}
			}
		}
		return status;
	}

	public bool CancelLayerIndex(ERenderLayer layer)
	{
		bool flag = Cancel(ERenderId.LayerIndex, layer);
		if (flag)
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZCancelLayerIndex(layer);
			}
			foreach (Renderer dynamicRenderer in m_dynamicRenderers)
			{
				if ((bool)dynamicRenderer)
				{
					dynamicRenderer.AZCancelLayerIndex(layer);
				}
			}
		}
		return flag;
	}

	public ESetterStatus ApplyUpdateWhenOffscreen(bool val, EUpdateWhenOffscreenLayer layer)
	{
		if (Apply(ERenderId.UpdateWhenOffscreen, val, layer, out var status, (int)layer, def: false))
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZSetUpdateWhenOffscreen(val, layer);
			}
		}
		return status;
	}

	public bool CancelUpdateWhenOffscreen(EUpdateWhenOffscreenLayer layer)
	{
		bool flag = Cancel(ERenderId.UpdateWhenOffscreen, layer);
		if (flag)
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZCancelUpdateWhenOffscreen(layer);
			}
		}
		return flag;
	}

	public bool GetOutlineFadeOn()
	{
		return GetCurVal(ERenderId.OutlineFadeOn, defVal: false);
	}

	public float GetOutlineFade()
	{
		return GetCurVal(ERenderId.OutlineFade, 1f);
	}

	public float GetOutlineFade(ERenderLayer layer)
	{
		return GetVal(ERenderId.OutlineFade, layer, 1f);
	}

	public void ApplyOutlineOn(bool val)
	{
		foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
		{
			EffectUtility.SetOutlineOn(avatarRenderer, val);
		}
	}

	public ESetterStatus ApplyOutlineFadeOn(bool val, ERenderLayer layer)
	{
		if (Apply(ERenderId.OutlineFadeOn, val, layer, out var status, layer.GetPriority(), def: false))
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZSetOutlineFadeOn(val, layer);
			}
		}
		return status;
	}

	public bool CancelOutlineOn(ERenderLayer layer)
	{
		bool flag = Cancel(ERenderId.OutlineFadeOn, layer);
		if (flag)
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZCancelOutlineFadeOn(layer);
			}
		}
		return flag;
	}

	public ESetterStatus ApplyOutlineFade(float val, ERenderLayer layer)
	{
		if (Apply(ERenderId.OutlineFade, val, layer, out var status, layer.GetPriority(), 0f))
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZSetOutlineFade(val, layer);
			}
		}
		return status;
	}

	public bool CancelOutlineFade(ERenderLayer layer)
	{
		bool flag = Cancel(ERenderId.OutlineFade, layer);
		if (flag)
		{
			foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
			{
				avatarRenderer.AZCancelOutlineFade(layer);
			}
		}
		return flag;
	}

	private RendererHashList RefreshRendererMap()
	{
		BiologyAvatar componentInChildren = avatar.gameObject.GetComponentInChildren<BiologyAvatar>();
		if ((bool)componentInChildren)
		{
			return componentInChildren.skinRenderer.rendererMap;
		}
		List<SkinnedMeshRenderer> list = UnityEngine.Rendering.ListPool<SkinnedMeshRenderer>.Get();
		m_componentBev.Gets(list);
		RendererHashList rendererHashList = new RendererHashList();
		foreach (SkinnedMeshRenderer item in list)
		{
			rendererHashList.Add(item);
		}
		UnityEngine.Rendering.ListPool<SkinnedMeshRenderer>.Release(list);
		return rendererHashList;
	}

	public SkinnedMeshRenderer GetShadowProxyRenderer()
	{
		foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
		{
			if (avatarRenderer.shadowCastingMode == ShadowCastingMode.ShadowsOnly)
			{
				return avatarRenderer;
			}
		}
		return null;
	}

	public SkinnedMeshRenderer GetRendererByName(string name)
	{
		rendererMap.TryGetValue(name, out var value);
		return value;
	}

	public bool GetAndCreateRenderer(string rendererName, Transform root, out SkinnedMeshRenderer renderer)
	{
		bool flag = rendererMap.TryGetValue(rendererName, out renderer);
		if (!flag)
		{
			Transform transform = root.Find(rendererName);
			if (!transform)
			{
				GameObject gameObject = new GameObject(rendererName)
				{
					layer = avatar.gameObject.layer
				};
				transform = gameObject.transform;
				transform.Reset(root, isResetScale: true);
				renderer = gameObject.AddComponent<SkinnedMeshRenderer>();
			}
			else
			{
				renderer = transform.GetOrAddComponent<SkinnedMeshRenderer>();
			}
			SetupRenderer(renderer);
			rendererMap.Add(renderer);
		}
		return !flag;
	}

	private void SetupRenderer(SkinnedMeshRenderer renderer)
	{
		BoneBevAgent boneBevAgent = avatar.agentProxy.Get<BoneBevAgent>();
		renderer.rootBone = boneBevAgent.rootRecordRoot;
		if (TryGetSetter(ERenderId.LayerIndex, out ArgSetter<int, ERenderLayer, ERenderId> pSetter))
		{
			renderer.AZSetLayerIndex(pSetter.value, pSetter.layer);
		}
		else
		{
			renderer.gameObject.layer = 7;
		}
		if (TryGetSetter(ERenderId.UpdateWhenOffscreen, out ArgSetter<bool, EUpdateWhenOffscreenLayer, ERenderId> pSetter2))
		{
			renderer.AZSetUpdateWhenOffscreen(pSetter2.value, pSetter2.layer);
		}
	}

	public void GetRenderersNoAlloc(List<SkinnedMeshRenderer> list)
	{
		list.Clear();
		foreach (SkinnedMeshRenderer value in rendererMap.Values)
		{
			list.Add(value);
		}
	}

	public void GetAllBlendShapeAndRendererNoAlloc(List<AvatarBlendShapeInfo> blendShapeInfos, List<SkinnedMeshRenderer> skinnedMeshRenderers)
	{
		foreach (SkinnedMeshRenderer value in rendererMap.Values)
		{
			if ((bool)value.sharedMesh)
			{
				for (int i = 0; i < value.sharedMesh.blendShapeCount; i++)
				{
					blendShapeInfos.Add(new AvatarBlendShapeInfo
					{
						blendShapeName = "blendShape." + value.sharedMesh.GetBlendShapeName(i),
						blendShapeIndex = i,
						rendererIndex = skinnedMeshRenderers.Count
					});
				}
				skinnedMeshRenderers.Add(value);
			}
		}
	}

	public void CleanAllRendererMpb()
	{
		MaterialPropertyBlock tempBlock = MpbUtility.GetTempBlock();
		foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
		{
			avatarRenderer.AZSetPropertyBlock("RenderBevAgent", tempBlock);
		}
	}

	private void PrefillDynamicRenderer()
	{
		ComponentBevAgent componentBevAgent = avatar.agentProxy.Get<ComponentBevAgent>();
		List<MeshRenderer> list = CollectionPool<List<MeshRenderer>, MeshRenderer>.Get();
		componentBevAgent.Gets(ref list);
		foreach (MeshRenderer item in list)
		{
			m_dynamicRenderers.Add(item);
		}
		CollectionPool<List<MeshRenderer>, MeshRenderer>.Release(list);
	}

	public void AddDynamicRenderer(Renderer r)
	{
		if ((bool)r)
		{
			m_dynamicRenderers.Add(r);
			SyncRendererState(r);
		}
	}

	public void RemoveDynamicRenderer(Renderer r)
	{
		m_dynamicRenderers.Remove(r);
	}

	public void ClearDynamicRenderers()
	{
		m_dynamicRenderers.Clear();
	}

	public void SyncRendererState(Renderer r)
	{
		if ((bool)r)
		{
			if (TryGetSetter(ERenderId.Enable, out ArgSetter<bool, ERenderLayer, ERenderId> pSetter) && pSetter.hasValue)
			{
				r.AZSetEnable(pSetter.value, pSetter.layer);
			}
			if (TryGetSetter(ERenderId.LayerIndex, out ArgSetter<int, ERenderLayer, ERenderId> pSetter2) && pSetter2.hasValue)
			{
				r.AZSetLayerIndex(pSetter2.value, pSetter2.layer);
			}
			if (TryGetSetter(ERenderId.Fade, out ArgSetter<float, ERenderLayer, ERenderId> pSetter3) && pSetter3.hasValue)
			{
				r.AZSetFade(pSetter3.value, pSetter3.layer);
			}
			if (TryGetSetter(ERenderId.IceOn, out ArgSetter<bool, ERenderLayer, ERenderId> pSetter4) && pSetter4.hasValue && pSetter4.value)
			{
				r.AZBitmapIceOn(val: true, pSetter4.layer);
				r.AZSetIceConfig(BattleConfigManager.Data.frozenControl, pSetter4.layer);
			}
			if (TryGetSetter(ERenderId.IceFade, out ArgSetter<float, ERenderLayer, ERenderId> pSetter5) && pSetter5.hasValue)
			{
				r.AZSetIceFade(pSetter5.value, pSetter5.layer);
			}
		}
	}

	public void AddEffectRenderers(int ownerId, GameObject root)
	{
		if (ownerId != 0 && (bool)root)
		{
			if (root.TryGetComponent<EffectControl>(out var component))
			{
				AddEffectRenderers(ownerId, component);
				return;
			}
			RemoveEffectRenderers(ownerId);
			List<Renderer> list = AzurCollectionPool<List<Renderer>, Renderer>.Get();
			root.GetComponentsInChildren(includeInactive: true, list);
			AddEffectRenderers(ownerId, list);
		}
	}

	public void AddEffectRenderers(int ownerId, EffectControl effectControl)
	{
		if (ownerId != 0 && (bool)effectControl)
		{
			RemoveEffectRenderers(ownerId);
			List<Renderer> renderers = AzurCollectionPool<List<Renderer>, Renderer>.Get();
			effectControl.CollectRenderers(renderers);
			AddEffectRenderers(ownerId, renderers);
		}
	}

	private void AddEffectRenderers(int ownerId, List<Renderer> renderers)
	{
		if (renderers.Count == 0)
		{
			AzurCollectionPool<List<Renderer>, Renderer>.Release(renderers);
			return;
		}
		if (m_effectRenderers == null)
		{
			m_effectRenderers = new List<Renderer>();
		}
		if (m_effectRendererMap == null)
		{
			m_effectRendererMap = new Dictionary<int, List<Renderer>>();
		}
		m_effectRendererMap.Add(ownerId, renderers);
		m_effectRenderers.AddRange(renderers);
	}

	public void RemoveEffectRenderers(int ownerId)
	{
		if (m_effectRendererMap != null && m_effectRendererMap.Remove(ownerId, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				m_effectRenderers.Remove(value.get_Item(i));
			}
			AzurCollectionPool<List<Renderer>, Renderer>.Release(value);
			if (m_effectRendererMap.Count == 0)
			{
				m_effectRenderers.Clear();
			}
		}
	}

	public void ClearEffectRenderers()
	{
		if (m_effectRendererMap == null)
		{
			return;
		}
		foreach (System.Collections.Generic.KeyValuePair<int, List<Renderer>> item in m_effectRendererMap)
		{
			AzurCollectionPool<List<Renderer>, Renderer>.Release(item.Value);
		}
		m_effectRendererMap.Clear();
		m_effectRenderers.Clear();
	}

	public void ApplyRenderingLayerMask(uint val)
	{
		foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
		{
			avatarRenderer.renderingLayerMask = val;
		}
	}

	public void InitRimLightIntensity(EffectUtility.RimLightArgs val)
	{
		foreach (SkinnedMeshRenderer avatarRenderer in avatarRenderers)
		{
			EffectUtility.SetRimLightIntensity(avatarRenderer, in val);
		}
	}
}
