using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace Lens.Framework.Avatar;

public class ShadowBevAgent : IBevAgent, IAvatarAgent, IClass
{
	public enum ELayer
	{
		Default,
		Skill,
		Timeline,
		ChildMerge
	}

	private RenderBevAgent m_renderBev;

	private readonly List<Material> m_selfShadowMaterialTempList = new List<Material>();

	private readonly HashSet<List<CharacterShadowFeature.RenderUnit>> m_otherPartRenderUnitLists = new HashSet<List<CharacterShadowFeature.RenderUnit>>();

	public IAvatar avatar { get; protected set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public CharacterShadowFeature.ShadowParam param { get; protected set; }

	public CharacterShadowFeature.ShadowParam selfParam { get; protected set; }

	public ShadowBevAgent childShadow { get; private set; }

	public bool inFrustum => param.shadowInFrusturm;

	public bool hasRenderUnit => param.renderUnits.Count > 0;

	public EnumSetter<bool, ELayer> register { get; private set; }

	public bool isRegister => register.value;

	public bool isSelfRegister { get; private set; }

	public int rendererShadowMask { get; set; }

	public void OnInit(IAvatar avatar)
	{
		this.avatar = avatar;
		param = new CharacterShadowFeature.ShadowParam();
		param.renderUnits = new List<CharacterShadowFeature.RenderUnit>();
		param.selfShadowReceiverMaterials = new List<Material>();
		selfParam = new CharacterShadowFeature.ShadowParam();
		selfParam.renderUnits = param.renderUnits;
		selfParam.selfShadowReceiverMaterials = param.selfShadowReceiverMaterials;
		param.priority = 0;
		param.isSelfShadow = false;
		selfParam.priority = 100;
		selfParam.isSelfShadow = true;
		register = SetterStorage.GetEnumSetter<bool, ELayer>(defVal: false);
		register.onValChanged += OnValueChanged_ShadowEnable;
		m_renderBev = avatar.agentProxy.Get<RenderBevAgent>();
		m_renderBev.AddEnableListener(OnValueChanged_RendererEnable);
	}

	public void OnReset()
	{
		ClearSetter();
		SetterStorage.ReleaseSetter(register);
		register = null;
		m_otherPartRenderUnitLists.Clear();
		param = null;
		selfParam = null;
		childShadow = null;
		rendererShadowMask = 0;
		m_renderBev = null;
		avatar = null;
	}

	public void ClearSetter()
	{
		register.CancelAll();
		if (isSelfRegister)
		{
			EnableSelfShadow(enable: false);
		}
	}

	public void EnableShadow(bool enable, ELayer layer)
	{
		register.TryApply(enable, layer);
	}

	public void CancelShadow(ELayer layer)
	{
		register.Cancel(layer);
	}

	public void EnableSelfShadow(bool enable)
	{
		if (isSelfRegister != enable && !AppConfigManager.IsMobilePlatform)
		{
			isSelfRegister = enable;
			RegisterShadowParam(enable, selfParam);
			if (!enable)
			{
				RefreshReceiveSelfShadow(selfParam, enable: false);
			}
		}
	}

	private void OnValueChanged_ShadowEnable(bool curVal, bool preVal)
	{
		RegisterShadowParam(curVal, param);
	}

	private void OnValueChanged_RendererEnable(bool curVal, bool preVal)
	{
		RefreshRenderUnits();
	}

	public bool IsForceShadowWhenDisabled(int rendererIndex)
	{
		return (rendererShadowMask & (1 << rendererIndex)) != 0;
	}

	public void SetForceShadowWhenDisabled(int rendererIndex, bool forceWhenDisabled)
	{
		if (forceWhenDisabled)
		{
			rendererShadowMask |= 1 << rendererIndex;
		}
		else
		{
			rendererShadowMask &= ~(1 << rendererIndex);
		}
	}

	public void SetAllForceShadowWhenDisabled(bool forceWhenDisabled)
	{
		if (forceWhenDisabled)
		{
			rendererShadowMask |= -1;
		}
		else
		{
			rendererShadowMask &= 0;
		}
	}

	private void RegisterShadowParam(bool register, CharacterShadowFeature.ShadowParam p)
	{
		if (register)
		{
			RefreshRenderUnits();
			RenderDataHub.Instance.CharacterShadowData.RegisterCharacter(p);
		}
		else
		{
			RenderDataHub.Instance.CharacterShadowData.UnregisterCharacter(p);
		}
	}

	public void RefreshReceiveSelfShadow(CharacterShadowFeature.ShadowParam param, bool enable)
	{
		if (param.selfShadowReceiverMaterials != null)
		{
			foreach (Material selfShadowReceiverMaterial in param.selfShadowReceiverMaterials)
			{
				if (selfShadowReceiverMaterial != null)
				{
					EffectUtility.SetReceiveSelfShadow(selfShadowReceiverMaterial, enable);
				}
			}
			return;
		}
		for (int i = 0; i < param.renderUnits.Count; i++)
		{
			Material material = param.renderUnits.get_Item(i).material;
			if ((bool)material)
			{
				EffectUtility.SetReceiveSelfShadow(material, enable);
			}
		}
	}

	public void RefreshRenderUnits(List<CharacterShadowFeature.RenderUnit> otherPartRenderUnits)
	{
		if (otherPartRenderUnits != null)
		{
			m_otherPartRenderUnitLists.Add(otherPartRenderUnits);
			RefreshRenderUnits(param);
		}
	}

	public void RemoveRenderUnits(List<CharacterShadowFeature.RenderUnit> otherPartRenderUnits)
	{
		if (otherPartRenderUnits != null && m_otherPartRenderUnitLists.Remove(otherPartRenderUnits))
		{
			RefreshRenderUnits(param);
		}
	}

	public void RefreshRenderUnits()
	{
		RefreshRenderUnits(param);
	}

	private void RefreshRenderUnits(CharacterShadowFeature.ShadowParam param)
	{
		param.renderUnits.Clear();
		foreach (List<CharacterShadowFeature.RenderUnit> otherPartRenderUnitList in m_otherPartRenderUnitLists)
		{
			if (otherPartRenderUnitList != null && otherPartRenderUnitList.Count > 0)
			{
				param.renderUnits.AddRange(otherPartRenderUnitList);
			}
		}
		SkinnedMeshRenderer shadowProxyRenderer = m_renderBev.GetShadowProxyRenderer();
		if ((bool)shadowProxyRenderer)
		{
			IngestRenderUnit(shadowProxyRenderer, param.renderUnits);
		}
		else
		{
			IngestRenderUnits(m_renderBev.avatarRenderers, param.renderUnits);
		}
		if (childShadow != null)
		{
			IngestRenderUnits(childShadow.m_renderBev.avatarRenderers, param.renderUnits);
		}
		RefreshSelfShadowReceiverMaterials(param);
	}

	private void RefreshSelfShadowReceiverMaterials(CharacterShadowFeature.ShadowParam param)
	{
		RefreshReceiveSelfShadow(param, enable: false);
		List<Material> selfShadowReceiverMaterials = param.selfShadowReceiverMaterials;
		selfShadowReceiverMaterials.Clear();
		foreach (SkinnedMeshRenderer avatarRenderer in m_renderBev.avatarRenderers)
		{
			IngestSelfShadowReceiverMaterials(avatarRenderer, selfShadowReceiverMaterials);
		}
		foreach (CharacterShadowFeature.RenderUnit renderUnit in param.renderUnits)
		{
			IngestSelfShadowReceiverMaterials(renderUnit.renderer, selfShadowReceiverMaterials);
		}
		if (childShadow != null)
		{
			foreach (SkinnedMeshRenderer avatarRenderer2 in childShadow.m_renderBev.avatarRenderers)
			{
				IngestSelfShadowReceiverMaterials(avatarRenderer2, selfShadowReceiverMaterials);
			}
		}
		RefreshReceiveSelfShadow(param, isSelfRegister);
	}

	private void IngestSelfShadowReceiverMaterials(Renderer renderer, List<Material> materials)
	{
		if (!renderer || renderer.shadowCastingMode == ShadowCastingMode.ShadowsOnly)
		{
			return;
		}
		renderer.GetSharedMaterials(m_selfShadowMaterialTempList);
		foreach (Material selfShadowMaterialTemp in m_selfShadowMaterialTempList)
		{
			if ((bool)selfShadowMaterialTemp && (bool)selfShadowMaterialTemp.shader && selfShadowMaterialTemp.shader.keywordSpace.FindKeyword("_RECEIVE_SELF_SHADOW").isValid && !materials.Contains(selfShadowMaterialTemp))
			{
				materials.Add(selfShadowMaterialTemp);
			}
		}
		m_selfShadowMaterialTempList.Clear();
	}

	public void IngestRenderUnits(IEnumerable<Renderer> renderers, List<CharacterShadowFeature.RenderUnit> list)
	{
		int num = -1;
		foreach (Renderer renderer in renderers)
		{
			num++;
			bool isForce = IsForceShadowWhenDisabled(num);
			IngestRenderUnit(renderer, list, isForce);
		}
	}

	public static bool IngestRenderUnit(Renderer renderer, List<CharacterShadowFeature.RenderUnit> list, bool isForce = false)
	{
		if (!isForce && (!renderer.enabled || !renderer.sharedMaterial))
		{
			return false;
		}
		int num = renderer.sharedMaterial.FindPass("ShadowCaster");
		if (num < 0)
		{
			return false;
		}
		list.Add(new CharacterShadowFeature.RenderUnit
		{
			renderer = renderer,
			material = renderer.sharedMaterial,
			passIdx = num
		});
		return true;
	}

	public void BindChild(ShadowBevAgent childShadowBevAgent)
	{
	}

	public void UnBindChild(ShadowBevAgent childShadowBevAgent)
	{
	}

	public ShadowBevAgent SetOffset(Vector3 value)
	{
		param.offset = value;
		selfParam.offset = value;
		return this;
	}

	public ShadowBevAgent SetHalfLength(float value)
	{
		param.halfLength = value;
		selfParam.halfLength = value;
		return this;
	}

	public ShadowBevAgent SetCharacterBounds(Bounds value)
	{
		param.characterbounds = value;
		selfParam.characterbounds = value;
		return this;
	}

	public ShadowBevAgent SetLodLevel(int value)
	{
		param.lodLevel = value;
		selfParam.lodLevel = value;
		return this;
	}

	public ShadowBevAgent SetTarget(Transform value)
	{
		param.transform = value;
		selfParam.transform = value;
		return this;
	}

	public ShadowBevAgent SetCanFrustumCull(bool value)
	{
		param.canFrusturmCull = value;
		selfParam.canFrusturmCull = value;
		return this;
	}

	public ShadowBevAgent SetCircleShadowEnable(bool value)
	{
		param.enableCircleShadow = value;
		return this;
	}
}
