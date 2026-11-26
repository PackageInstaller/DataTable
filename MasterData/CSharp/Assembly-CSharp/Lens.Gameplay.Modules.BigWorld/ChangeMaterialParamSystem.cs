using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ChangeMaterialParamSystem : ISystem, IClass, IUpdate, ITransmit
{
	public const string m_cfgPath = "Config/Battle/CharacterControlConfig/ChangeMaterialParam/{0}.asset";

	private EntityHandle m_entity;

	private CustomMatParamAsset m_paramCfg;

	private string m_lastCfgPath;

	private AssetOperation m_lastHandler;

	private Color m_originalColorR;

	private Color m_targetColorR;

	private Color m_toColorR;

	private Color m_fromeColorR;

	private Color m_curColorR = Color.white;

	private Color m_originalColorG;

	private Color m_targetColorG;

	private Color m_toColorG;

	private Color m_fromeColorG;

	private Color m_curColorG = Color.white;

	private Color m_originalColorB;

	private Color m_targetColorB;

	private Color m_toColorB;

	private Color m_fromeColorB;

	private Color m_curColorB = Color.white;

	private Color m_originalColorA;

	private Color m_targetColorA;

	private Color m_toColorA;

	private Color m_fromeColorA;

	private Color m_curColorA = Color.white;

	private float m_lerpTime;

	private bool m_isOpen;

	private float m_coolDownTime;

	private List<SkinnedMeshRenderer> m_skinedMeshRenderList = new List<SkinnedMeshRenderer>(10);

	private List<Renderer> m_needSetPropertyBlockRenderList = new List<Renderer>(10);

	private BiologyAvatar m_BiologyData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "ChangeMaterialParamSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public void OnReset()
	{
		m_coolDownTime = 0f;
		m_curColorR = Color.white;
		m_curColorG = Color.white;
		m_curColorB = Color.white;
		m_curColorA = Color.white;
		m_isOpen = false;
		if (m_paramCfg != null)
		{
			m_lastHandler.Dispose();
			m_lastHandler = default;
		}
		m_lastCfgPath = string.Empty;
		m_skinedMeshRenderList.Clear();
		m_needSetPropertyBlockRenderList.Clear();
		m_BiologyData.RemovePartUpdateListener(UpdateLodAction);
		m_BiologyData = null;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_BiologyData = m_entity.GetEntity<AliveEntity>().model?.Get<BiologyAvatar>();
		m_BiologyData.AddPartUpdateListener(UpdateLodAction);
	}

	private void UpdateLodAction(PartAsset.PartType partType, PartAsset.LodLv lodLv)
	{
		if (!m_isOpen)
		{
			return;
		}
		m_needSetPropertyBlockRenderList.Clear();
		m_skinedMeshRenderList.Clear();
		m_BiologyData.GetRenderers(m_skinedMeshRenderList);
		foreach (string rendererName in m_paramCfg.data.get_Item(0).rendererNames)
		{
			foreach (SkinnedMeshRenderer skinedMeshRender in m_skinedMeshRenderList)
			{
				if (skinedMeshRender.transform.name == rendererName)
				{
					m_needSetPropertyBlockRenderList.Add(skinedMeshRender);
				}
			}
		}
		_ = (m_lerpTime - m_coolDownTime) / m_lerpTime;
		m_curColorR = m_targetColorR;
		m_curColorG = m_targetColorG;
		m_curColorB = m_targetColorB;
		m_curColorA = m_targetColorA;
		foreach (Renderer needSetPropertyBlockRender in m_needSetPropertyBlockRenderList)
		{
			int index = 0;
			for (int i = 0; i < 4; i++)
			{
				CustomColor customColor = m_paramCfg.data.get_Item(index).customColors[i];
				switch (i)
				{
				case 0:
					m_BiologyData?.ChangeColor(needSetPropertyBlockRender, customColor.key, m_curColorR);
					break;
				case 1:
					m_BiologyData?.ChangeColor(needSetPropertyBlockRender, customColor.key, m_curColorG);
					break;
				case 2:
					m_BiologyData?.ChangeColor(needSetPropertyBlockRender, customColor.key, m_curColorB);
					break;
				case 3:
					m_BiologyData?.ChangeColor(needSetPropertyBlockRender, customColor.key, m_curColorA);
					break;
				}
			}
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (!(m_coolDownTime > 0f))
		{
			return;
		}
		m_coolDownTime -= deltaTime;
		float t = (m_lerpTime - m_coolDownTime) / m_lerpTime;
		m_curColorR = Color.Lerp(m_fromeColorR, m_toColorR, t);
		m_curColorG = Color.Lerp(m_fromeColorG, m_toColorG, t);
		m_curColorB = Color.Lerp(m_fromeColorB, m_toColorB, t);
		m_curColorA = Color.Lerp(m_fromeColorA, m_toColorA, t);
		foreach (Renderer needSetPropertyBlockRender in m_needSetPropertyBlockRenderList)
		{
			int index = ((!m_isOpen) ? 1 : 0);
			for (int i = 0; i < 4; i++)
			{
				CustomColor customColor = m_paramCfg.data.get_Item(index).customColors[i];
				switch (i)
				{
				case 0:
					m_BiologyData?.ChangeColor(needSetPropertyBlockRender, customColor.key, m_curColorR);
					break;
				case 1:
					m_BiologyData?.ChangeColor(needSetPropertyBlockRender, customColor.key, m_curColorG);
					break;
				case 2:
					m_BiologyData?.ChangeColor(needSetPropertyBlockRender, customColor.key, m_curColorB);
					break;
				case 3:
					m_BiologyData?.ChangeColor(needSetPropertyBlockRender, customColor.key, m_curColorA);
					break;
				}
			}
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type != ETransmitType.ChangeMaterialParam)
		{
			return;
		}
		ChangeMaterialParamData changeMaterialParamData = args as ChangeMaterialParamData;
		string text = $"Config/Battle/CharacterControlConfig/ChangeMaterialParam/{changeMaterialParamData.cfgPath}.asset";
		if (m_lastCfgPath != text)
		{
			AssetOperation lastHandler = AssetManager.Instance.LoadAssetSync<CustomMatParamAsset>(text, EAssetOperationModule.Battle);
			if (!lastHandler.Success)
			{
				return;
			}
			if (m_paramCfg != null)
			{
				m_lastHandler.Dispose();
			}
			m_lastCfgPath = text;
			m_paramCfg = lastHandler.GetAsset<CustomMatParamAsset>();
			m_lastHandler = lastHandler;
			m_originalColorR = m_paramCfg.data.get_Item(1).customColors[0].value;
			m_targetColorR = m_paramCfg.data.get_Item(0).customColors[0].value;
			m_originalColorG = m_paramCfg.data.get_Item(1).customColors[1].value;
			m_targetColorG = m_paramCfg.data.get_Item(0).customColors[1].value;
			m_originalColorB = m_paramCfg.data.get_Item(1).customColors[2].value;
			m_targetColorB = m_paramCfg.data.get_Item(0).customColors[2].value;
			m_originalColorA = m_paramCfg.data.get_Item(1).customColors[3].value;
			m_targetColorA = m_paramCfg.data.get_Item(0).customColors[3].value;
		}
		m_isOpen = changeMaterialParamData.isOpen;
		int index = ((!m_isOpen) ? 1 : 0);
		m_needSetPropertyBlockRenderList.Clear();
		m_skinedMeshRenderList.Clear();
		m_BiologyData.GetRenderers(m_skinedMeshRenderList);
		foreach (string rendererName in m_paramCfg.data.get_Item(index).rendererNames)
		{
			foreach (SkinnedMeshRenderer skinedMeshRender in m_skinedMeshRenderList)
			{
				if (skinedMeshRender.transform.name == rendererName)
				{
					m_needSetPropertyBlockRenderList.Add(skinedMeshRender);
				}
			}
		}
		m_lerpTime = changeMaterialParamData.lerpTime / 1000f;
		m_coolDownTime = changeMaterialParamData.lerpTime / 1000f;
		m_toColorR = (m_isOpen ? m_targetColorR : m_originalColorR);
		m_toColorG = (m_isOpen ? m_targetColorG : m_originalColorG);
		m_toColorB = (m_isOpen ? m_targetColorB : m_originalColorB);
		m_toColorA = (m_isOpen ? m_targetColorA : m_originalColorA);
		if (m_curColorR != Color.white && m_curColorR != m_targetColorR && m_curColorR != m_originalColorR)
		{
			m_fromeColorR = m_curColorR;
		}
		else if (m_curColorR == m_toColorR)
		{
			m_fromeColorR = m_toColorR;
		}
		else
		{
			m_fromeColorR = (m_isOpen ? m_originalColorR : m_targetColorR);
		}
		if (m_curColorG != Color.white && m_curColorG != m_targetColorG && m_curColorG != m_originalColorG)
		{
			m_fromeColorG = m_curColorG;
		}
		else if (m_curColorG == m_toColorG)
		{
			m_fromeColorG = m_toColorG;
		}
		else
		{
			m_fromeColorG = (m_isOpen ? m_originalColorG : m_targetColorG);
		}
		if (m_curColorB != Color.white && m_curColorB != m_targetColorB && m_curColorB != m_originalColorB)
		{
			m_fromeColorB = m_curColorB;
		}
		else if (m_curColorB == m_toColorB)
		{
			m_fromeColorB = m_toColorB;
		}
		else
		{
			m_fromeColorB = (m_isOpen ? m_originalColorB : m_targetColorB);
		}
		if (m_curColorA != Color.white && m_curColorA != m_targetColorA && m_curColorA != m_originalColorA)
		{
			m_fromeColorA = m_curColorA;
		}
		else if (m_curColorA == m_toColorA)
		{
			m_fromeColorA = m_toColorA;
		}
		else
		{
			m_fromeColorA = (m_isOpen ? m_originalColorA : m_targetColorA);
		}
	}
}
