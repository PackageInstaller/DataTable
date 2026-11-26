using Azur.Gameplay;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class BigMapAreaUnlockFeature
{
	private const string PRE_AREA_MASK_FX = "pre_AreaMask_FX";

	private const string UNLOCK_FX_TRANS = "unlockFXTrans";

	private const string AREA_MASK_MATERIAL = "areaMask_material";

	private const string BLACK_BG_MATERIAL = "blackBg_material";

	private const string OUTLINE1_MATERIAL = "outline1_material";

	private const string OUTLINE2_MATERIAL = "outline2_material";

	private const string OUTLINE3_MATERIAL = "outline3_material";

	private const string OUTLINE4_MATERIAL = "outline4_material";

	private const string PRE_AREA_MASK_ANIM = "pre_AreaMask_anim";

	private const string TIMER_UNLOCK_AREA_MASK = "unlockAreaMask";

	private const string UNLOCK_FX_PREFAB_PATH = "UI/Pages/Map/BigMap/unlockFX.prefab";

	private readonly PageBigMap.BigMapFeatureContext m_Context;

	private Transform m_PreAreaMaskFx;

	private RectTransform m_UnlockFXTrans;

	private MeshRenderer m_AreaMaskMaterial;

	private MeshRenderer m_BlackBgMaterial;

	private MeshRenderer m_Outline1Material;

	private MeshRenderer m_Outline2Material;

	private MeshRenderer m_Outline3Material;

	private MeshRenderer m_Outline4Material;

	private Animation m_PreAreaMaskAnim;

	private MapNodeBase m_UnlockAreaNode;

	private Material m_MatsAreaMask;

	private Material m_MatsBlackBg;

	private Material m_MatsOutline1;

	private Material m_MatsOutline2;

	private Material m_MatsOutline3;

	private Material m_MatsOutline4;

	private Material m_UnlockAreaOrigAreaMask;

	private Material m_UnlockAreaOrigBlackBg;

	private Material m_UnlockAreaOrigOutline1;

	private Material m_UnlockAreaOrigOutline2;

	private Material m_UnlockAreaOrigOutline3;

	private Material m_UnlockAreaOrigOutline4;

	private Texture m_UnlockTexture;

	private AssetOperation m_UnlockTextureOperation;

	public BigMapAreaUnlockFeature(PageBigMap.BigMapFeatureContext context)
	{
		m_Context = context;
	}

	public void BindComponents()
	{
		m_PreAreaMaskFx = m_Context.GetTransform("pre_AreaMask_FX");
		m_UnlockFXTrans = m_Context.GetRectTransform("unlockFXTrans");
		m_AreaMaskMaterial = m_Context.GetMeshRenderer("areaMask_material");
		m_BlackBgMaterial = m_Context.GetMeshRenderer("blackBg_material");
		m_Outline1Material = m_Context.GetMeshRenderer("outline1_material");
		m_Outline2Material = m_Context.GetMeshRenderer("outline2_material");
		m_Outline3Material = m_Context.GetMeshRenderer("outline3_material");
		m_Outline4Material = m_Context.GetMeshRenderer("outline4_material");
		m_PreAreaMaskAnim = m_Context.GetAnimation("pre_AreaMask_anim");
	}

	public void PlayUnlockAreaOpenEffect()
	{
		if (m_UnlockAreaNode == null)
		{
			return;
		}
		m_Context.SetMapScale(0f);
		GameObject gameObject = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/unlockFX.prefab", m_UnlockFXTrans);
		if (gameObject != null)
		{
			gameObject.name = "unlockFX";
		}
		if (m_PreAreaMaskFx != null)
		{
			m_PreAreaMaskFx.gameObject.SetActive(value: true);
		}
		GameAudioManager.PlaySound("Play_SFX_System_UI_Map_Mist_Dissipate");
		if (m_Context.Timer.FindTimer("unlockAreaMask"))
		{
			m_Context.Timer.RemoveTimer("unlockAreaMask");
		}
		int unlockMaskOrder = (m_UnlockAreaNode as MapAreaMaskNode)?.order ?? 0;
		m_Context.Timer.AddTimer("unlockAreaMask", (float _) =>
		{
			if (TryGetAreaMaskNodeByOrder(unlockMaskOrder, out var maskNode))
			{
				maskNode.SetEffectStatus(show: false);
			}
		}, 1.4f);
	}

	public Vector3? InitMode()
	{
		m_Context.SetGoBottomRightActive(m_Context.SelectedData.openMode != WorldConst.EPagBigMapOpenMode.UnlockHomeArea);
		if (m_Context.SelectedData.openMode == WorldConst.EPagBigMapOpenMode.UnlockAreaMask)
		{
			InitUnlockAreaMaskMode();
			if (m_UnlockAreaNode != null)
			{
				PrepareUnlockAreaMaskMaterials();
				LoadUnlockAreaMaskTexture();
				return m_UnlockAreaNode.configPos;
			}
		}
		return null;
	}

	private void InitUnlockAreaMaskMode()
	{
		if (m_Context.AreaBlockDic == null || !m_Context.AreaBlockDic.ContainsKey("areaMask"))
		{
			return;
		}
		int num = 0;
		if (!string.IsNullOrEmpty(m_Context.SelectedData.param) && int.TryParse(m_Context.SelectedData.param, out var result))
		{
			num = result;
		}
		foreach (MapNodeBase item in m_Context.AreaBlockDic.get_Item("areaMask"))
		{
			if (item is MapAreaMaskNode mapAreaMaskNode && mapAreaMaskNode.order == num)
			{
				mapAreaMaskNode.SetEffectStatus(show: true);
				m_UnlockAreaNode = item;
				break;
			}
		}
	}

	private void PrepareUnlockAreaMaskMaterials()
	{
		CloneMaterial(m_AreaMaskMaterial, ref m_UnlockAreaOrigAreaMask, ref m_MatsAreaMask);
		CloneMaterial(m_BlackBgMaterial, ref m_UnlockAreaOrigBlackBg, ref m_MatsBlackBg);
		CloneMaterial(m_Outline1Material, ref m_UnlockAreaOrigOutline1, ref m_MatsOutline1);
		CloneMaterial(m_Outline2Material, ref m_UnlockAreaOrigOutline2, ref m_MatsOutline2);
		CloneMaterial(m_Outline3Material, ref m_UnlockAreaOrigOutline3, ref m_MatsOutline3);
		CloneMaterial(m_Outline4Material, ref m_UnlockAreaOrigOutline4, ref m_MatsOutline4);
	}

	private static void CloneMaterial(MeshRenderer renderer, ref Material original, ref Material instance)
	{
		if (renderer != null && renderer.sharedMaterial != null)
		{
			original = renderer.sharedMaterial;
			instance = Object.Instantiate(original);
			renderer.material = instance;
		}
	}

	private void LoadUnlockAreaMaskTexture()
	{
		if (!string.IsNullOrEmpty(m_UnlockAreaNode.iconPath))
		{
			if (m_UnlockTextureOperation.IsValid)
			{
				m_UnlockTextureOperation.Dispose();
			}
			m_UnlockTextureOperation = LuaUtility.LoadTexture(m_UnlockAreaNode.iconPath, (Texture unlockTexture) =>
			{
				m_MatsAreaMask?.SetTexture("_MainTex", unlockTexture);
				m_MatsBlackBg?.SetTexture("_MainTex", unlockTexture);
				m_MatsOutline1?.SetTexture("_MaskTex", unlockTexture);
				m_MatsOutline2?.SetTexture("_MainTex", unlockTexture);
				m_MatsOutline3?.SetTexture("_MainTex", unlockTexture);
				m_MatsOutline4?.SetTexture("_MainTex", unlockTexture);
			});
		}
	}

	public void DestroyUnlockAreaMaskInstanceMaterials()
	{
		if (m_Context.Timer.FindTimer("unlockAreaMask"))
		{
			m_Context.Timer.RemoveTimer("unlockAreaMask");
		}
		RestoreMaterial(m_AreaMaskMaterial, ref m_UnlockAreaOrigAreaMask, ref m_MatsAreaMask);
		RestoreMaterial(m_BlackBgMaterial, ref m_UnlockAreaOrigBlackBg, ref m_MatsBlackBg);
		RestoreMaterial(m_Outline1Material, ref m_UnlockAreaOrigOutline1, ref m_MatsOutline1);
		RestoreMaterial(m_Outline2Material, ref m_UnlockAreaOrigOutline2, ref m_MatsOutline2);
		RestoreMaterial(m_Outline3Material, ref m_UnlockAreaOrigOutline3, ref m_MatsOutline3);
		RestoreMaterial(m_Outline4Material, ref m_UnlockAreaOrigOutline4, ref m_MatsOutline4);
		if (m_UnlockTextureOperation.IsValid)
		{
			m_UnlockTextureOperation.Dispose();
		}
		m_UnlockTextureOperation = default;
		m_UnlockTexture = null;
		m_UnlockAreaNode = null;
	}

	private bool TryGetAreaMaskNodeByOrder(int targetOrder, out MapAreaMaskNode maskNode)
	{
		maskNode = null;
		if (m_Context.AreaBlockDic == null || !m_Context.AreaBlockDic.ContainsKey("areaMask"))
		{
			return false;
		}
		foreach (MapNodeBase item in m_Context.AreaBlockDic.get_Item("areaMask"))
		{
			if (item is MapAreaMaskNode mapAreaMaskNode && mapAreaMaskNode.order == targetOrder)
			{
				maskNode = mapAreaMaskNode;
				return true;
			}
		}
		return false;
	}

	private static void RestoreMaterial(MeshRenderer renderer, ref Material original, ref Material instance)
	{
		if (renderer != null && instance != null && original != null)
		{
			renderer.sharedMaterial = original;
			Object.Destroy(instance);
			instance = null;
			original = null;
		}
	}
}
