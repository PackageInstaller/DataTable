using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageTextBlock : MonoBehaviour, IBlock, ITransmit
{
	public struct TextUVInfo
	{
		public Dictionary<int, UVInfo> bigTextUV;

		public Dictionary<int, UVInfo> smallTextUV;

		public Texture2D mainTexture;
	}

	private const string DAMAGE_TEXT_PREFAB = "UI/BigWorld/pre_damage_text.prefab";

	private const string DAMAGE_TEXT_UV = "Config/Battle/DamageText/damage_uv_asset.asset";

	private AssetOperation m_DmgTextPrefabHandler;

	private AssetOperation m_DmgTextUVHandler;

	private List<DamageTextInstancingGroupRenderer> m_damageTextGroupRenderers;

	private Mesh m_mesh;

	private Dictionary<EDamageTextMaterialType, Material> m_materials;

	private GameObject m_prefab;

	private bool m_render = true;

	private TextUVInfo m_curTextUvInfo;

	private I18NConst.ELanguage m_curLanguage;

	private Dictionary<EDamageTextLanguage, TextUVInfo> m_textUvInfo = new Dictionary<EDamageTextLanguage, TextUVInfo>();

	private Dictionary<int, UVInfo> m_rampUV = new Dictionary<int, UVInfo>();

	private static readonly int s_MainTex = Shader.PropertyToID("_MainTex");

	void IBlock.Initialize()
	{
		ClassManager.Store<DamageText>(64);
		m_damageTextGroupRenderers = new List<DamageTextInstancingGroupRenderer>();
		for (int i = 0; i < 1; i++)
		{
			DamageTextInstancingGroupRenderer item = new DamageTextInstancingGroupRenderer();
			m_damageTextGroupRenderers.Add(item);
		}
		m_materials = new Dictionary<EDamageTextMaterialType, Material>();
		m_DmgTextPrefabHandler = AssetManager.Instance.LoadAssetSync<Object>("UI/BigWorld/pre_damage_text.prefab", EAssetOperationModule.Battle);
		if (m_DmgTextPrefabHandler.Success)
		{
			m_prefab = m_DmgTextPrefabHandler.GetAsset<GameObject>();
			m_mesh = m_prefab.GetComponent<MeshFilter>().sharedMesh;
			Material sharedMaterial = m_prefab.GetComponent<MeshRenderer>().sharedMaterial;
			m_materials.Add(EDamageTextMaterialType.Normal, sharedMaterial);
			m_damageTextGroupRenderers.get_Item(0).InitInstancing(m_mesh, sharedMaterial, EDamageTextMaterialType.Normal);
			m_curLanguage = I18NManager.CurLanguage;
			SetCurLanguage(m_curLanguage);
		}
		m_textUvInfo.Clear();
		m_rampUV = new Dictionary<int, UVInfo>();
		m_DmgTextUVHandler = AssetManager.Instance.LoadAssetSync<Object>("Config/Battle/DamageText/damage_uv_asset.asset", EAssetOperationModule.Battle);
		if (m_DmgTextUVHandler.Success)
		{
			DamageTextUVInfo asset = m_DmgTextUVHandler.GetAsset<DamageTextUVInfo>();
			if (asset == null)
			{
				Debug.LogError("Config/Battle/DamageText/damage_uv_asset.asset为空！");
			}
			else
			{
				DamageTextUVInfo damageTextUVInfo = asset;
				for (int j = 0; j < damageTextUVInfo.rampUVs.Length; j++)
				{
					m_rampUV.Add(damageTextUVInfo.rampUVs[j].id, damageTextUVInfo.rampUVs[j]);
				}
				for (int k = 0; k < damageTextUVInfo.damageTextUvs.Count; k++)
				{
					DamageTextUV damageTextUV = damageTextUVInfo.damageTextUvs.get_Item(k);
					TextUVInfo value = new TextUVInfo
					{
						bigTextUV = new Dictionary<int, UVInfo>(),
						smallTextUV = new Dictionary<int, UVInfo>(),
						mainTexture = damageTextUV.mainTexture
					};
					for (int l = 0; l < damageTextUV.mainTextUVs.Length; l++)
					{
						value.bigTextUV.Add(damageTextUV.mainTextUVs[l].id, damageTextUV.mainTextUVs[l]);
					}
					for (int m = 0; m < damageTextUV.smallTextUVs.Length; m++)
					{
						value.smallTextUV.Add(damageTextUV.smallTextUVs[m].id, damageTextUV.smallTextUVs[m]);
					}
					m_textUvInfo.Add(damageTextUV.damageTextLanguage, value);
				}
			}
			SetCurLanguage(m_curLanguage);
		}
		I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChangeEvent);
	}

	public bool GetTextUVInfo(EDamageTextLanguage language, out TextUVInfo textUVInfo)
	{
		return m_textUvInfo.TryGetValue(language, out textUVInfo);
	}

	private void OnLanguageChangeEvent(EI18NEvent evt, VarList args)
	{
		if (evt == EI18NEvent.ChangeLanguage && m_curLanguage != I18NManager.CurLanguage)
		{
			SetCurLanguage(I18NManager.CurLanguage);
		}
	}

	private void SetCurLanguage(I18NConst.ELanguage curLanguage)
	{
		if (m_damageTextGroupRenderers == null || m_damageTextGroupRenderers.Count == 0)
		{
			return;
		}
		Material material = m_materials.get_Item(EDamageTextMaterialType.Normal);
		if (material == null)
		{
			return;
		}
		for (int i = 0; i < m_damageTextGroupRenderers.Count; i++)
		{
			m_damageTextGroupRenderers.get_Item(i).Clear();
		}
		TextUVInfo textUVInfo;
		switch (curLanguage)
		{
		case I18NConst.ELanguage.Chs:
			if (GetTextUVInfo(EDamageTextLanguage.Chs, out textUVInfo))
			{
				m_curLanguage = curLanguage;
				m_curTextUvInfo = textUVInfo;
				material.SetTexture(s_MainTex, textUVInfo.mainTexture);
			}
			break;
		case I18NConst.ELanguage.Cht:
			if (GetTextUVInfo(EDamageTextLanguage.Cht, out textUVInfo))
			{
				m_curLanguage = curLanguage;
				m_curTextUvInfo = textUVInfo;
				material.SetTexture(s_MainTex, textUVInfo.mainTexture);
			}
			break;
		case I18NConst.ELanguage.En:
			if (GetTextUVInfo(EDamageTextLanguage.En, out textUVInfo))
			{
				m_curLanguage = curLanguage;
				m_curTextUvInfo = textUVInfo;
				material.SetTexture(s_MainTex, textUVInfo.mainTexture);
			}
			break;
		case I18NConst.ELanguage.Jp:
			if (GetTextUVInfo(EDamageTextLanguage.Jp, out textUVInfo))
			{
				m_curLanguage = curLanguage;
				m_curTextUvInfo = textUVInfo;
				material.SetTexture(s_MainTex, textUVInfo.mainTexture);
			}
			break;
		case I18NConst.ELanguage.Kr:
			if (GetTextUVInfo(EDamageTextLanguage.Kr, out textUVInfo))
			{
				m_curLanguage = curLanguage;
				m_curTextUvInfo = textUVInfo;
				material.SetTexture(s_MainTex, textUVInfo.mainTexture);
			}
			break;
		}
		DamageTextUtil.SetDamageTextUV(m_curTextUvInfo.bigTextUV, m_curTextUvInfo.smallTextUV);
		DamageTextUtil.SetDamageRampUV(m_rampUV);
	}

	void IBlock.OnStart()
	{
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
		if (WorldProxy.IsInitDone() && m_render && m_damageTextGroupRenderers != null && m_damageTextGroupRenderers.Count != 0)
		{
			AddDamageList();
			for (int i = 0; i < m_damageTextGroupRenderers.Count; i++)
			{
				m_damageTextGroupRenderers.get_Item(i).BatchRender();
			}
		}
	}

	public void SetRenderState(bool _stopRender)
	{
		m_render = _stopRender;
	}

	public void OnReset()
	{
		if (m_damageTextGroupRenderers != null && m_damageTextGroupRenderers.Count != 0)
		{
			for (int i = 0; i < m_damageTextGroupRenderers.Count; i++)
			{
				m_damageTextGroupRenderers.get_Item(i).OnReset();
			}
			I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChangeEvent);
		}
	}

	void IBlock.Dispose()
	{
		if (!m_DmgTextPrefabHandler.IsNull() && m_DmgTextPrefabHandler.IsValid)
		{
			m_DmgTextPrefabHandler.Dispose();
		}
		if (!m_DmgTextUVHandler.IsNull() && m_DmgTextUVHandler.IsValid)
		{
			m_DmgTextUVHandler.Dispose();
		}
	}

	private void AddDamageList()
	{
		List<DamageTextData> damageTextDatas = DamageTextManager.damageTextDatas;
		if (!DamageTextManager.enableDamageText || DamageTextManager.gmBlockDamageText || damageTextDatas.Count <= 0 || m_mesh == null || m_damageTextGroupRenderers == null || damageTextDatas.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < damageTextDatas.Count; i++)
		{
			DamageTextData value = damageTextDatas.get_Item(i);
			if (value.animationRuntimeBakedConfig != null)
			{
				damageTextDatas.set_Item(i, value);
			}
		}
		int num = 0;
		if (num < m_damageTextGroupRenderers.Count)
		{
			m_damageTextGroupRenderers.get_Item(num).OnAdd(damageTextDatas);
			damageTextDatas.Clear();
		}
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (m_damageTextGroupRenderers != null && m_damageTextGroupRenderers.Count != 0 && type == ETransmitType.OnSimulatorBackToEditPage)
		{
			for (int i = 0; i < m_damageTextGroupRenderers.Count; i++)
			{
				m_damageTextGroupRenderers.get_Item(i).Clear();
			}
		}
	}
}
