using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FillColorMuralAreaUI : UIControllerBase
{
	public int m_muralAreaId;

	public CommonUIStateController m_lineUIState;

	public Dictionary<int, FillColorMuralRegionUI> m_muralRegionUIs = new Dictionary<int, FillColorMuralRegionUI>();

	public FillColorWallPaintingUIController.MuralMode m_muralMode;

	public Coroutine m_fillColorAnimCoroutine;

	public void InitMuralAreaUI(int p1, Dictionary<int, List<ConfigDataDunHuangMuralRegionInfo>> p2, FillColorWallPaintingUIController.MuralMode p3, Transform p4)
	{
		m_muralAreaId = p1;
		m_muralMode = p3;
		m_lineUIState = p4.GetComponent<CommonUIStateController>();
		Transform transform = base.transform;
		List<ConfigDataDunHuangMuralRegionInfo> value = null;
		if (!p2.TryGetValue(p1, out value))
		{
			Debug.LogError("muralRegionDic 不存在 AreaId:" + p1);
			return;
		}
		foreach (ConfigDataDunHuangMuralRegionInfo item in value)
		{
			FillColorMuralRegionUI fillColorMuralRegionUI = GameObjectUtility.AddControllerToGameObject<FillColorMuralRegionUI>(transform.Find(item.PrefabLabel).gameObject);
			fillColorMuralRegionUI.Init(item.ID);
			m_muralRegionUIs.Add(item.ID, fillColorMuralRegionUI);
		}
	}

	public void AllRegionComplete(bool p1)
	{
		foreach (FillColorMuralRegionUI value in m_muralRegionUIs.Values)
		{
			value.ShowCompleteUI(p1);
		}
	}

	public void ShowFillColorAnim(List<DunHuangMuralRegionInfo> p1)
	{
		m_fillColorAnimCoroutine = StartCoroutine(FillColorAnimCoroutine(p1));
	}

	private IEnumerator FillColorAnimCoroutine(List<DunHuangMuralRegionInfo> p1)
	{
		int totalMs = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DunHuangStageListBGDrawTimeLimit);
		int onceMs = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DunHuangStageListBGDrawTimeOnce);
		DateTime startTime = DateTime.Now;
		while (DateTime.Now < startTime + TimeSpan.FromMilliseconds(totalMs))
		{
			yield return new WaitSeconds((float)onceMs / 1000f);
			float num = Mathf.Clamp01((float)((DateTime.Now - startTime).TotalMilliseconds / (double)totalMs));
			foreach (DunHuangMuralRegionInfo item in p1)
			{
				if (!m_muralRegionUIs.TryGetValue(item.RegionId, out var value))
				{
					Debug.LogError($"找不到FillColorMuralRegionUI RegionId：{item.RegionId}");
					continue;
				}
				DunHuangPaintColorRGBInfo currentColor = item.CurrentColor;
				value.SetColor((int)((float)(currentColor.P1 - 255) * num) + 255, (int)((float)(currentColor.P2 - 255) * num) + 255, (int)((float)(currentColor.P3 - 255) * num) + 255, (int)((float)currentColor.P4 * num));
			}
		}
	}

	public void StopFillColorAnim()
	{
		if (m_fillColorAnimCoroutine != null)
		{
			StopCoroutine(m_fillColorAnimCoroutine);
			m_fillColorAnimCoroutine = null;
			StopAllCoroutines();
		}
	}

	private void OnDisable()
	{
		StopFillColorAnim();
	}

	public void RefreshColor()
	{
		List<DunHuangMuralRegionInfo> p = null;
		DunHuangHelper.HasFillColorHistory(m_muralAreaId, out p);
		switch (m_muralMode)
		{
		case FillColorWallPaintingUIController.MuralMode.ChapterPreview:
			RefreshToHistoryOrNoColor();
			ShowLineUI(AnyRegionHasColor());
			break;
		case FillColorWallPaintingUIController.MuralMode.FillColorPreview:
			RefreshToHistoryOrNoColor();
			ShowLineUI(AnyRegionHasColor());
			break;
		case FillColorWallPaintingUIController.MuralMode.InPaint:
			RefreshToHistoryOrNoColor();
			ShowLineUI(AnyRegionHasColor());
			break;
		case FillColorWallPaintingUIController.MuralMode.Share:
			RefreshToHistoryOrNoColor();
			ShowLineUI(AnyRegionHasColor());
			break;
		}
	}

	public void SetSelectRegion(int p1)
	{
		FillColorMuralRegionUI value = null;
		if (!m_muralRegionUIs.TryGetValue(p1, out value))
		{
			Debug.LogError($"muralRegionUI 不存在 muralRegionId：{p1}");
			return;
		}
		foreach (FillColorMuralRegionUI value2 in m_muralRegionUIs.Values)
		{
			if (value2.m_regionId == value.m_regionId)
			{
				value2.ShowSelectUI();
			}
			else
			{
				value2.ShowNoneUI(p1: true);
			}
		}
	}

	public FillColorMuralRegionUI GetMuralRegionUI(int p1)
	{
		FillColorMuralRegionUI value = null;
		m_muralRegionUIs.TryGetValue(p1, out value);
		return value;
	}

	public bool AnyRegionHasColor()
	{
		foreach (FillColorMuralRegionUI value in m_muralRegionUIs.Values)
		{
			if (value.HasColor())
			{
				return true;
			}
		}
		return false;
	}

	public void ReSetAllRegionToNoColor()
	{
		foreach (FillColorMuralRegionUI value in m_muralRegionUIs.Values)
		{
			value.ReSetToNoColor();
		}
	}

	public void RefreshToHistoryOrNoColor()
	{
		foreach (FillColorMuralRegionUI value in m_muralRegionUIs.Values)
		{
			DunHuangMuralRegionInfo muralRegionInfo = DunHuangHelper.GetMuralRegionInfo(m_muralAreaId, value.m_regionId);
			if (muralRegionInfo == null)
			{
				value.ReSetToNoColor();
				continue;
			}
			value.m_selectColorConfigId = muralRegionInfo.SelectedColorId;
			value.SetColor(muralRegionInfo.CurrentColor, muralRegionInfo.CurrentColor.P4);
		}
	}

	public void RefreshToHistoryOrDefaultColor()
	{
		Debug.Log("RefreshToHistoryOrDefaultColor");
		foreach (FillColorMuralRegionUI value in m_muralRegionUIs.Values)
		{
			DunHuangMuralRegionInfo muralRegionInfo = DunHuangHelper.GetMuralRegionInfo(m_muralAreaId, value.m_regionId);
			if (muralRegionInfo == null || (muralRegionInfo.CurrentColor.P1 == 255 && muralRegionInfo.CurrentColor.P2 == 255 && muralRegionInfo.CurrentColor.P3 == 255))
			{
				value.ReSetToDefaultColor();
				continue;
			}
			value.m_selectColorConfigId = muralRegionInfo.SelectedColorId;
			value.SetColor(muralRegionInfo.CurrentColor, muralRegionInfo.CurrentColor.P4);
		}
	}

	public bool HasDiffColorCompareHistory()
	{
		List<DunHuangMuralRegionInfo> p = null;
		if (!DunHuangHelper.HasFillColorHistory(m_muralAreaId, out p))
		{
			return AnyRegionHasColor();
		}
		foreach (DunHuangMuralRegionInfo item in p)
		{
			FillColorMuralRegionUI value = null;
			if (!m_muralRegionUIs.TryGetValue(item.RegionId, out value))
			{
				return true;
			}
			if (value.IsDiffColor(item.CurrentColor))
			{
				return true;
			}
		}
		return false;
	}

	public List<DunHuangMuralRegionInfo> GetMuralRegionInfoList()
	{
		List<DunHuangMuralRegionInfo> list = new List<DunHuangMuralRegionInfo>();
		foreach (FillColorMuralRegionUI value in m_muralRegionUIs.Values)
		{
			DunHuangMuralRegionInfo dunHuangMuralRegionInfo = new DunHuangMuralRegionInfo();
			dunHuangMuralRegionInfo.RegionId = value.m_regionId;
			dunHuangMuralRegionInfo.CurrentColor = new DunHuangPaintColorRGBInfo
			{
				P1 = value.m_colorValue.x,
				P2 = value.m_colorValue.y,
				P3 = value.m_colorValue.z,
				P4 = value.m_colorValue.w
			};
			dunHuangMuralRegionInfo.SelectedColorId = value.m_selectColorConfigId;
			list.Add(dunHuangMuralRegionInfo);
		}
		return list;
	}

	private void RefreshToDefaultShowColor()
	{
		foreach (FillColorMuralRegionUI value in m_muralRegionUIs.Values)
		{
			value.ReSetToDefaultColor();
		}
	}

	private void ShowLineUI(bool p1)
	{
		m_lineUIState.SetToUIStateExtra(p1 ? "Normal" : "Dodge", p2: true, p3: false);
	}
}
