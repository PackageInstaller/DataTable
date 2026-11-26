using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class LodSerializeData
{
	public PartAsset.LodLv theoryLodLv;

	public int theoryShadowLodLv;

	[Tooltip("当lod锁定时，运行中无法动态修改")]
	public bool lockLod;

	[Obsolete("废弃，使用LodIndexer动态获取")]
	public List<float> lodSections = new List<float> { 0.5f, 0.25f, 0.1f, 0f };

	public List<PartAsset.LodLv> lodLvs = new List<PartAsset.LodLv>
	{
		PartAsset.LodLv.lod0,
		PartAsset.LodLv.lod1,
		PartAsset.LodLv.lod2,
		PartAsset.LodLv.lod3
	};

	public List<float> shadowLodSections = new List<float> { 0.8f, 0.5f, 0.05f, 0f };

	private EnumSetter<PartAsset.LodLv, ELodLayer> m_lodSetter;

	private EnumSetter<int, ELodLayer> m_shadowLodSetter;

	public LodConfig config { get; set; }

	public EnumSetter<PartAsset.LodLv, ELodLayer> lodSetter
	{
		get
		{
			if (m_lodSetter == null)
			{
				m_lodSetter = SetterStorage.GetEnumSetter<PartAsset.LodLv, ELodLayer>(PartAsset.LodLv.lod0);
				if (AvatarLodUtility.LOCK_LOD2)
				{
					theoryLodLv = AvatarLodUtility.LodMapping(PartAsset.LodLv.lod2, isOffset: true);
					m_lodSetter.TryApply(theoryLodLv, ELodLayer.Editor);
				}
				else
				{
					theoryLodLv = AvatarLodUtility.LodMapping(theoryLodLv, isOffset: true);
					SetTheoryLodLv(theoryLodLv, ELodLayer.Default);
				}
			}
			return m_lodSetter;
		}
	}

	public EnumSetter<int, ELodLayer> shadowLodSetter
	{
		get
		{
			if (m_shadowLodSetter == null)
			{
				m_shadowLodSetter = SetterStorage.GetEnumSetter<int, ELodLayer>(0);
				if (lockLod)
				{
					m_shadowLodSetter.TryApply(theoryShadowLodLv, ELodLayer.Editor);
				}
				else
				{
					m_shadowLodSetter.TryApply(theoryShadowLodLv, ELodLayer.Default);
				}
			}
			return m_shadowLodSetter;
		}
	}

	public void SetTheoryLodLv(PartAsset.LodLv lod, ELodLayer layer, bool isOffset = true)
	{
		lod = AvatarLodUtility.LodMapping(lod, isOffset);
		lodSetter.TryApply(lod, layer);
	}

	public void UsePreviewLevel(PartAsset.LodLv lv = PartAsset.LodLv.extra, bool isOffset = true)
	{
		SetTheoryLodLv(lv, ELodLayer.Preview, isOffset);
		SetTheoryShadowLodLv(0, ELodLayer.Preview);
	}

	public void CancelPreviewLevel()
	{
		CancelLod(ELodLayer.Preview);
		CancelShadowLod(ELodLayer.Preview);
	}

	public void UsePreviewLodLevelByInt(int val = -1, bool isOffset = true)
	{
		UsePreviewLevel((PartAsset.LodLv)val, isOffset);
	}

	public void UseEditorLodLevelByInt(int level, bool setShadow = true, bool isOffset = true)
	{
		SetTheoryLodLv((PartAsset.LodLv)level, ELodLayer.Editor, isOffset);
		if (setShadow)
		{
			SetTheoryShadowLodLv(level, ELodLayer.Editor);
		}
	}

	public void CancelLod(ELodLayer layer)
	{
		lodSetter.Cancel(layer);
	}

	public void CancelShadowLod(ELodLayer layer)
	{
		shadowLodSetter.Cancel(layer);
	}

	public void SetTheoryShadowLodLv(int shadowLodLevel, ELodLayer layer = ELodLayer.Default)
	{
		if (theoryShadowLodLv != shadowLodLevel)
		{
			shadowLodSetter.TryApply(shadowLodLevel, layer);
		}
	}

	public void Reset()
	{
		SetterStorage.ReleaseSetter(m_lodSetter);
		SetterStorage.ReleaseSetter(m_shadowLodSetter);
		config = default;
	}
}
