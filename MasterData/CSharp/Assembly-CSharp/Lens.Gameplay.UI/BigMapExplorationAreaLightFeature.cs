using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class BigMapExplorationAreaLightFeature
{
	private sealed class AreaLightCell
	{
		public int areaId;

		public GameObject go;

		public Animation areaAnim;

		public LImage lightNight;

		public LImage lightHigh;

		public Transform preAreaMaskTrans;

		public bool isHighlighted;
	}

	private const string AreaMaskLightPrefabPath = "UI/MapMask/MaskPrefab/cell_AreaMask_Light.prefab";

	private const string AnimLightIn = "anim_bigmap_light_in";

	private const string AnimLightOut = "anim_bigmap_light_out";

	private const string AreaNodeName = "Area";

	private const string LightNightNodeName = "light_night";

	private const string LightHighNodeName = "light_high";

	private const string PreAreaMaskNodeName = "pre_AreaMask";

	private const string Outline1NodeName = "outline1";

	private const string Outline2NodeName = "outline2";

	private const string Outline3NodeName = "outline3";

	private const float LightAnimDuration = 0.333334f;

	private const string OutTimerNamePrefix = "BigMap.AreaLightOut.";

	private readonly PageBigMap.BigMapFeatureContext m_Context;

	private readonly List<AreaLightCell> m_cells = new List<AreaLightCell>();

	private int m_lastSelectedAreaId;

	private bool m_isShown;

	public bool IsShown => m_isShown;

	public BigMapExplorationAreaLightFeature(PageBigMap.BigMapFeatureContext context)
	{
		m_Context = context;
	}

	public void Show(int selectedAreaId)
	{
		if (!(m_Context.MapMaskNode == null))
		{
			CreateAllCells();
			m_isShown = true;
			PlayLightIn(selectedAreaId);
			m_lastSelectedAreaId = selectedAreaId;
		}
	}

	public void SwitchSelection(int newAreaId)
	{
		if (!m_isShown)
		{
			Show(newAreaId);
		}
		else
		{
			if (newAreaId == m_lastSelectedAreaId)
			{
				return;
			}
			foreach (AreaLightCell cell in m_cells)
			{
				if (cell.isHighlighted)
				{
					PlayLightOutCell(cell);
				}
			}
			PlayLightIn(newAreaId);
			m_lastSelectedAreaId = newAreaId;
		}
	}

	public void Hide()
	{
		CancelAllOutTimers();
		DestroyAllCells();
		m_isShown = false;
		m_lastSelectedAreaId = 0;
	}

	private void CreateAllCells()
	{
		if (m_cells.Count > 0 || m_Context.AreaBlockDic == null || !m_Context.AreaBlockDic.TryGetValue("areaMask", out var value))
		{
			return;
		}
		foreach (MapNodeBase item in value)
		{
			if (item is MapAreaMaskNode mapAreaMaskNode && !(mapAreaMaskNode.go == null) && !string.IsNullOrEmpty(mapAreaMaskNode.iconPath))
			{
				GameObject gameObject = PrefabManager.Instance.Instantiate("UI/MapMask/MaskPrefab/cell_AreaMask_Light.prefab", m_Context.MapMaskNode);
				if (!(gameObject == null))
				{
					RectTransform component = gameObject.GetComponent<RectTransform>();
					component.Reset(m_Context.MapMaskNode);
					component.offsetMax = Vector2.zero;
					component.offsetMin = Vector2.zero;
					component.SetScale(1f, 1f, 1f);
					component.localPosition = Vector3.zero;
					component.SetAsLastSibling();
					Transform transform = component.transform.Find("Area");
					Animation component2 = transform.GetComponent<Animation>();
					LImage component3 = transform.Find("light_night").GetComponent<LImage>();
					LImage component4 = transform.Find("light_high").GetComponent<LImage>();
					Transform preAreaMaskTrans = FindPreAreaMaskTransform(component, transform);
					component3.LoadSprite(mapAreaMaskNode.iconPath, isAtlas: false);
					component4.LoadSprite(mapAreaMaskNode.iconPath, isAtlas: false);
					ApplyPreAreaMaskVisual(preAreaMaskTrans, mapAreaMaskNode.iconPath);
					ApplyDimmedState(component3, component4);
					SetPreAreaMaskGoldBorderShown(preAreaMaskTrans, shown: false);
					m_cells.Add(new AreaLightCell
					{
						areaId = mapAreaMaskNode.areaId,
						go = gameObject,
						areaAnim = component2,
						lightNight = component3,
						lightHigh = component4,
						preAreaMaskTrans = preAreaMaskTrans
					});
				}
			}
		}
	}

	private static Transform FindPreAreaMaskTransform(RectTransform cellTrans, Transform areaTrans)
	{
		Transform transform = cellTrans.transform.Find("pre_AreaMask");
		if (transform != null)
		{
			return transform;
		}
		return areaTrans.Find("pre_AreaMask");
	}

	private static void ApplyPreAreaMaskVisual(Transform preAreaMaskTrans, string iconPath)
	{
		if (!(preAreaMaskTrans == null))
		{
			preAreaMaskTrans.GetComponent<LMaskImage>().LoadSprite(iconPath, isSpriteAtlas: false);
			preAreaMaskTrans.Find("outline1").GetComponent<LImage>().LoadSprite(iconPath, isAtlas: false);
			preAreaMaskTrans.Find("outline2").GetComponent<LImage>().LoadSprite(iconPath, isAtlas: false);
			preAreaMaskTrans.Find("outline3").GetComponent<LImage>().LoadSprite(iconPath, isAtlas: false);
		}
	}

	private static void SetPreAreaMaskGoldBorderShown(Transform preAreaMaskTrans, bool shown)
	{
		if (!(preAreaMaskTrans == null))
		{
			preAreaMaskTrans.gameObject.SetActive(shown);
			if (shown)
			{
				preAreaMaskTrans.GetComponent<LMaskImage>().enabled = false;
				preAreaMaskTrans.Find("outline1").gameObject.SetActive(value: false);
			}
		}
	}

	private void PlayLightIn(int areaId)
	{
		foreach (AreaLightCell cell in m_cells)
		{
			if (cell.areaId == areaId)
			{
				PlayLightInCell(cell);
			}
		}
	}

	private void PlayLightInCell(AreaLightCell cell)
	{
		if (!(cell.areaAnim == null))
		{
			CancelOutTimer(cell);
			ApplyDimmedState(cell.lightNight, cell.lightHigh);
			SetPreAreaMaskGoldBorderShown(cell.preAreaMaskTrans, shown: true);
			cell.areaAnim.get_Item("anim_bigmap_light_in").wrapMode = WrapMode.Once;
			cell.areaAnim.Stop();
			cell.areaAnim.Play("anim_bigmap_light_in");
			cell.isHighlighted = true;
		}
	}

	private void PlayLightOutCell(AreaLightCell cell)
	{
		if (!(cell.areaAnim == null))
		{
			CancelOutTimer(cell);
			ApplyHighlightedState(cell.lightNight, cell.lightHigh);
			SetPreAreaMaskGoldBorderShown(cell.preAreaMaskTrans, shown: false);
			cell.areaAnim.get_Item("anim_bigmap_light_out").wrapMode = WrapMode.Once;
			cell.areaAnim.Stop();
			cell.areaAnim.Play("anim_bigmap_light_out");
			cell.isHighlighted = false;
			m_Context.Timer.AddTimerOnce(GetOutTimerName(cell), (float _) =>
			{
				ApplyDimmedState(cell.lightNight, cell.lightHigh);
			}, 0.333334f);
		}
	}

	private static void ApplyDimmedState(LImage lightNight, LImage lightHigh)
	{
		lightNight.gameObject.SetActive(value: true);
		Color color = lightNight.color;
		color.a = 1f;
		lightNight.color = color;
		lightHigh.gameObject.SetActive(value: false);
	}

	private static void ApplyHighlightedState(LImage lightNight, LImage lightHigh)
	{
		lightNight.gameObject.SetActive(value: true);
		Color color = lightNight.color;
		color.a = 0f;
		lightNight.color = color;
		lightHigh.gameObject.SetActive(value: true);
		Color color2 = lightHigh.color;
		color2.a = 1f;
		lightHigh.color = color2;
	}

	private static string GetOutTimerName(AreaLightCell cell)
	{
		return "BigMap.AreaLightOut." + cell.go.GetInstanceID();
	}

	private void CancelOutTimer(AreaLightCell cell)
	{
		m_Context.Timer.RemoveTimer(GetOutTimerName(cell));
	}

	private void CancelAllOutTimers()
	{
		foreach (AreaLightCell cell in m_cells)
		{
			CancelOutTimer(cell);
		}
	}

	private void DestroyAllCells()
	{
		foreach (AreaLightCell cell in m_cells)
		{
			if (cell.go == null)
			{
				continue;
			}
			LImage[] componentsInChildren = cell.go.GetComponentsInChildren<LImage>(includeInactive: true);
			foreach (LImage lImage in componentsInChildren)
			{
				if (!(lImage == null))
				{
					lImage.LoadSprite(string.Empty, isAtlas: false);
					lImage.assetOperation.Dispose();
				}
			}
			LMaskImage[] componentsInChildren2 = cell.go.GetComponentsInChildren<LMaskImage>(includeInactive: true);
			foreach (LMaskImage lMaskImage in componentsInChildren2)
			{
				if (!(lMaskImage == null))
				{
					lMaskImage.LoadSprite(string.Empty, isSpriteAtlas: false);
					lMaskImage.assetOperation.Dispose();
				}
			}
			PrefabManager.Instance.Destroy(cell.go);
		}
		m_cells.Clear();
	}
}
