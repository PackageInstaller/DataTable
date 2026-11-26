using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;

namespace Azur.Gameplay.Timeline;

public class ClothesOutlineHelper
{
	private static readonly Color s_colorA = new Color(2.5f, 2.2f, 0.4f, 1f);

	private static readonly Color s_colorB = new Color(2.2f, 2.5f, 0.4f, 1f);

	private const float s_outlineWidth = 3f;

	private const float s_widthBreathAmount = 2f;

	private const float s_lerpEffectColor = 0.4f;

	private const float s_breathPeriod = 1.2f;

	private const float s_breathInterval = 0.02f;

	private const float s_minIntensity = 0.6f;

	private const float s_maxIntensity = 2f;

	private GameObject m_timelineRoot;

	private readonly List<Renderer> m_outlinedRenderers = new List<Renderer>();

	private int m_breathTimerId;

	private ClothesControl.EClothesRegion m_lastRegion;

	public void Init(GameObject timelineRoot)
	{
		m_timelineRoot = timelineRoot;
	}

	public void OnWeaponLoaded(Transform weaponTransform)
	{
		if (m_lastRegion != ClothesControl.EClothesRegion.Weapon)
		{
			return;
		}
		(Color color, float width) tuple = CalculateBreathParams();
		Color item = tuple.color;
		float item2 = tuple.width;
		Renderer[] componentsInChildren = weaponTransform.GetComponentsInChildren<Renderer>(includeInactive: true);
		m_outlinedRenderers.Clear();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer == null)
			{
				continue;
			}
			EffectUtility.SetOutlineOn(renderer, enable: true);
			Material[] sharedMaterials = renderer.sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (sharedMaterials[j] != null)
				{
					EffectUtility.SetOutlineAnimOutline(sharedMaterials[j], item, 0.4f, item2);
				}
			}
			m_outlinedRenderers.Add(renderer);
		}
		StartBreathing();
	}

	public void ApplyOutline(ClothesControl.EClothesRegion region, int clothingId = 0)
	{
		if (region != ClothesControl.EClothesRegion.Cloth && region != ClothesControl.EClothesRegion.None)
		{
			m_lastRegion = region;
			ClearOutline();
			if (region == ClothesControl.EClothesRegion.Weapon)
			{
				ApplyWeaponOutline();
			}
			else
			{
				ApplyDecorateItemOutline(region, clothingId);
			}
		}
	}

	public void ClearOutline()
	{
		StopBreathing();
		foreach (Renderer outlinedRenderer in m_outlinedRenderers)
		{
			if (outlinedRenderer == null)
			{
				continue;
			}
			EffectUtility.SetOutlineOn(outlinedRenderer, enable: false);
			Material[] sharedMaterials = outlinedRenderer.sharedMaterials;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				if (sharedMaterials[i] != null)
				{
					EffectUtility.ClearOutlineAnim(sharedMaterials[i]);
				}
			}
		}
		m_outlinedRenderers.Clear();
	}

	public void Dispose()
	{
		StopBreathing();
		ClearOutline();
		m_timelineRoot = null;
	}

	private void ApplyDecorateItemOutline(ClothesControl.EClothesRegion region, int clothingId)
	{
		BiologyAvatar biologyAvatar = GetBiologyAvatar();
		if (biologyAvatar == null)
		{
			return;
		}
		ClothesControl clothesControl = biologyAvatar.decorateControlModel?.m_clothesControl;
		if (clothesControl == null)
		{
			return;
		}
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothingId);
		if (!(data == null))
		{
			string prefabPath = ((biologyAvatar.avatarController.Sex == 1) ? data.resPathM : data.resPathF);
			GameObject clothesPrefab = clothesControl.GetClothesPrefab(region, prefabPath);
			if (!(clothesPrefab == null))
			{
				Renderer[] componentsInChildren = clothesPrefab.GetComponentsInChildren<Renderer>(includeInactive: true);
				RecordAndEnable(componentsInChildren);
			}
		}
	}

	private BiologyAvatar GetBiologyAvatar()
	{
		if (m_timelineRoot == null)
		{
			return null;
		}
		GameObject gameObject = m_timelineRoot.transform.Find("[assets]/Actor")?.gameObject;
		if (gameObject == null)
		{
			return null;
		}
		return gameObject.GetComponentInChildren<BiologyAvatar>(includeInactive: true);
	}

	private void ApplyWeaponOutline()
	{
		if (m_timelineRoot == null)
		{
			return;
		}
		Transform transform = m_timelineRoot.transform.Find("[assets]");
		if (transform == null)
		{
			return;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.name.StartsWith("weapon_battle_"))
			{
				Renderer[] componentsInChildren = child.GetComponentsInChildren<Renderer>(includeInactive: true);
				RecordAndEnable(componentsInChildren);
				break;
			}
		}
	}

	private void RecordAndEnable(Renderer[] renderers)
	{
		(Color color, float width) tuple = CalculateBreathParams();
		Color item = tuple.color;
		float item2 = tuple.width;
		foreach (Renderer renderer in renderers)
		{
			if (renderer == null)
			{
				continue;
			}
			EffectUtility.SetOutlineOn(renderer, enable: true);
			Material[] sharedMaterials = renderer.sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (sharedMaterials[j] != null)
				{
					EffectUtility.SetOutlineAnimOutline(sharedMaterials[j], item, 0.4f, item2);
				}
			}
			m_outlinedRenderers.Add(renderer);
		}
		StartBreathing();
	}

	private (Color color, float width) CalculateBreathParams()
	{
		float num = (Mathf.Sin(Time.time / 1.2f * MathF.PI * 2f) + 1f) * 0.5f;
		float num2 = Mathf.Lerp(0.6f, 2f, num);
		float item = 3f + num * 2f;
		Color item2 = Color.Lerp(s_colorA, s_colorB, num);
		item2.r *= num2;
		item2.g *= num2;
		item2.b *= num2;
		return (color: item2, width: item);
	}

	private void StartBreathing()
	{
		StopBreathing();
		m_breathTimerId = TimerMgr.instance.Repeat(OnBreathUpdate, 0.02f);
	}

	private void StopBreathing()
	{
		if (TimerMgr.instance.Find(m_breathTimerId))
		{
			TimerMgr.instance.Stop(m_breathTimerId);
		}
		m_breathTimerId = 0;
	}

	private void OnBreathUpdate(float deltaTime)
	{
		if (m_outlinedRenderers.Count == 0)
		{
			return;
		}
		var (outlineColor, outlineWidth) = CalculateBreathParams();
		foreach (Renderer outlinedRenderer in m_outlinedRenderers)
		{
			if (outlinedRenderer == null)
			{
				continue;
			}
			Material[] sharedMaterials = outlinedRenderer.sharedMaterials;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				if (sharedMaterials[i] != null)
				{
					EffectUtility.SetOutlineAnimOutline(sharedMaterials[i], outlineColor, 0.4f, outlineWidth);
				}
			}
		}
	}
}
