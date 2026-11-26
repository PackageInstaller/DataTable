using System;
using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public class PlatformBev
{
	public EPlatform platform = EPlatform.Standalone;

	public EPlatformBevType bevType;

	public GameObject gameObject;

	public bool booleanVal;

	public float fVal = 0.8f;

	public Vector2 fVec2 = Vector2.zero;

	public int fInt;

	public float fSize;

	public TMP_FontAsset fFontAsset;

	public virtual void Refresh(EPlatform curPlatForm)
	{
		bool flag = curPlatForm == platform;
		if (platform == EPlatform.PS5 && curPlatForm == EPlatform.iOS)
		{
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		switch (bevType)
		{
		case EPlatformBevType.Active:
			if ((bool)gameObject)
			{
				gameObject.ActiveTrans(booleanVal);
			}
			else
			{
				MJLog.LogError("[PlatformBev] GameObject missing for {0}", bevType);
			}
			break;
		case EPlatformBevType.Size:
			if ((bool)gameObject)
			{
				gameObject.transform.localScale = new Vector3(fVal, fVal, fVal);
			}
			else
			{
				MJLog.LogError("[PlatformBev] GameObject missing for {0}", bevType);
			}
			break;
		case EPlatformBevType.UISize:
			if ((bool)gameObject)
			{
				gameObject.transform.localScale = new Vector3(fVal, fVal, 1f);
			}
			else
			{
				MJLog.LogError("[PlatformBev] GameObject missing for {0}", bevType);
			}
			break;
		case EPlatformBevType.RectTransform_AnchoredPos:
		{
			RectTransform rectTransform4 = (gameObject ? gameObject.GetComponent<RectTransform>() : null);
			if ((bool)rectTransform4)
			{
				rectTransform4.anchoredPosition = fVec2;
			}
			else
			{
				MJLog.LogError("[PlatformBev] RectTransform missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.RectTransform_SizeDelta:
		{
			RectTransform rectTransform2 = (gameObject ? gameObject.GetComponent<RectTransform>() : null);
			if ((bool)rectTransform2)
			{
				Vector2 sizeDelta = rectTransform2.sizeDelta;
				fVec2.x = ((fVec2.x < 0f) ? sizeDelta.x : fVec2.x);
				fVec2.y = ((fVec2.y < 0f) ? sizeDelta.y : fVec2.y);
				rectTransform2.sizeDelta = fVec2;
			}
			else
			{
				MJLog.LogError("[PlatformBev] RectTransform missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.RectTransform_OffsetMax:
		{
			RectTransform rectTransform = (gameObject ? gameObject.GetComponent<RectTransform>() : null);
			if ((bool)rectTransform)
			{
				rectTransform.offsetMax = fVec2;
			}
			else
			{
				MJLog.LogError("[PlatformBev] RectTransform missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.RectTransform_OffsetMin:
		{
			RectTransform rectTransform3 = (gameObject ? gameObject.GetComponent<RectTransform>() : null);
			if ((bool)rectTransform3)
			{
				rectTransform3.offsetMin = fVec2;
			}
			else
			{
				MJLog.LogError("[PlatformBev] RectTransform missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.LGridView_ConstraintCount:
		{
			LGridView lGridView2 = (gameObject ? gameObject.GetComponent<LGridView>() : null);
			if ((bool)lGridView2)
			{
				lGridView2.gridContentConstraint = fInt;
			}
			else
			{
				MJLog.LogError("[PlatformBev] LGridView missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.CanvasScaler_ReferenceResolution:
		{
			CanvasScaler canvasScaler = (gameObject ? gameObject.GetComponent<CanvasScaler>() : null);
			if ((bool)canvasScaler)
			{
				canvasScaler.referenceResolution = fVec2;
			}
			else
			{
				MJLog.LogError("[PlatformBev] CanvasScaler missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.LGridView_Spacing:
		{
			LGridView lGridView = (gameObject ? gameObject.GetComponent<LGridView>() : null);
			if ((bool)lGridView)
			{
				lGridView.gridGridSpacing = fVec2;
			}
			else
			{
				MJLog.LogError("[PlatformBev] LGridView missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.GridLayoutGroup_Spacing:
		{
			GridLayoutGroup gridLayoutGroup = (gameObject ? gameObject.GetComponent<GridLayoutGroup>() : null);
			if ((bool)gridLayoutGroup)
			{
				gridLayoutGroup.spacing = fVec2;
			}
			else
			{
				MJLog.LogError("[PlatformBev] GridLayoutGroup missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.layoutGroup_Spacing:
		{
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = (gameObject ? gameObject.GetComponent<HorizontalOrVerticalLayoutGroup>() : null);
			if ((bool)horizontalOrVerticalLayoutGroup)
			{
				horizontalOrVerticalLayoutGroup.spacing = fVal;
			}
			else
			{
				MJLog.LogError("[PlatformBev] HorizontalOrVerticalLayoutGroup missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.LTableView_Spacing:
		{
			LTableView lTableView = (gameObject ? gameObject.GetComponent<LTableView>() : null);
			if ((bool)lTableView)
			{
				lTableView.cellSpacing = fVal;
			}
			else
			{
				MJLog.LogError("[PlatformBev] LTableView missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.layoutElement_PreferredWidth:
		{
			LayoutElement layoutElement2 = (gameObject ? gameObject.GetComponent<LayoutElement>() : null);
			if ((bool)layoutElement2)
			{
				layoutElement2.preferredWidth = fVal;
			}
			else
			{
				MJLog.LogError("[PlatformBev] LayoutElement missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.layoutElement_PreferredHeight:
		{
			LayoutElement layoutElement = (gameObject ? gameObject.GetComponent<LayoutElement>() : null);
			if ((bool)layoutElement)
			{
				layoutElement.preferredHeight = fVal;
			}
			else
			{
				MJLog.LogError("[PlatformBev] LayoutElement missing on {0} for {1}", gameObject.name, bevType);
			}
			break;
		}
		case EPlatformBevType.GridLayoutGroup_ConstraintCount:
			gameObject.GetComponent<GridLayoutGroup>().constraintCount = fInt;
			break;
		case EPlatformBevType.LTMProFontSize:
			gameObject.GetComponent<LTextMeshProUGUI>().fontSize = fSize;
			break;
		case EPlatformBevType.LTMProFontAsset:
			gameObject.GetComponent<LTextMeshProUGUI>().font = fFontAsset;
			break;
		}
	}
}
