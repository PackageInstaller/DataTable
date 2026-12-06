using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GuideScriptManager : HotBehaviour
{
	private static GuideScriptManager _inst;

	public GameObject ScreenMask;

	public static GuideScriptManager Inst => _inst;

	public RectTransform ClickBtnResponseArea { get; private set; }

	public Button ClickBtn { get; private set; }

	public GameObject GuideImg { get; private set; }

	public UIGuideImage GuideImgCtrl { get; private set; }

	public bool IsInGuide { get; set; }

	public static void Init()
	{
		if (_inst == null)
		{
			GameObject gameObject = new GameObject("GuideScriptManager");
			gameObject.transform.SetParent(UIRootCtrl.inst.transform);
			_inst = gameObject.AddHotComponent<GuideScriptManager>();
		}
	}

	public void ShowScreenClickMask()
	{
		if (ScreenMask == null)
		{
			ScreenMask = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultCanvas.transform, "ScenePrefabs/Guide/GuideScreenMask.prefab", -1, string.Empty);
		}
		Common.InitFullRect(ScreenMask.transform);
		ScreenMask.SetActive(value: true);
		ScreenMask.transform.SetAsLastSibling();
		CanClick();
		if (ClickBtnResponseArea == null)
		{
			ClickBtnResponseArea = LogicUtils.AddGameObjectChild(ScreenMask.transform, "ScenePrefabs/Guide/GuideClickMask.prefab", -1, string.Empty).transform as RectTransform;
			ClickBtn = ClickBtnResponseArea.GetChild(0).GetComponent<Button>();
		}
		else
		{
			ClickBtn.transform.SetParent(ClickBtnResponseArea.transform);
			ClickBtnResponseArea.anchorMin = new Vector2(0.5f, 0.5f);
			ClickBtnResponseArea.anchorMax = new Vector2(0.5f, 0.5f);
			ClickBtnResponseArea.pivot = new Vector2(0.5f, 0.5f);
			ClickBtn.onClick.RemoveAllListeners();
		}
		ClickBtnResponseArea.gameObject.SetActive(value: false);
		ClickBtnCanClick();
		if (GuideImg == null)
		{
			GuideImg = LogicUtils.AddGameObjectChild(ScreenMask.transform, "ScenePrefabs/Guide/GuideRectRange.prefab", -1, string.Empty);
		}
		GuideImgCtrl = GuideImg.GetComponent<UIGuideImage>();
		GuideImg.GetComponent<RectTransform>().sizeDelta = ScreenMask.transform.GetComponent<RectTransform>().sizeDelta;
		GuideImg.SetActive(value: false);
	}

	public void AddClickMask(RectTransform Rect, UnityAction clickEvent, Vector2 appendLeftBottom, Vector2 appendRightTop, bool useFullScreen = false)
	{
		if (!(ScreenMask == null))
		{
			ClickBtnResponseArea.gameObject.SetActive(value: true);
			GuideImg.SetActive(value: true);
			ScreenMask.GetComponent<CanvasGroup>().alpha = 0f;
			ScreenMask.GetComponent<CanvasGroup>().DOFade(1f, 2f);
			Vector3 localPosition = UIRootCtrl.inst.defaultCanvas.transform.InverseTransformPoint(Rect.position);
			ClickBtnResponseArea.localPosition = localPosition;
			ClickBtnResponseArea.SetAsLastSibling();
			ClickBtnResponseArea.gameObject.SetActive(value: true);
			ClickBtnResponseArea.pivot = Rect.pivot;
			ClickBtnResponseArea.sizeDelta = Rect.sizeDelta;
			ClickBtnResponseArea.offsetMax += appendRightTop;
			ClickBtnResponseArea.offsetMin += appendLeftBottom;
			GuideImg.SetActive(value: true);
			GuideImgCtrl.SetRangeWithUI(ClickBtnResponseArea);
			ClickBtn.onClick.RemoveAllListeners();
			if (clickEvent != null)
			{
				ClickBtn.onClick.AddListener(clickEvent);
			}
			if (useFullScreen)
			{
				ClickBtn.transform.SetParent(ScreenMask.transform);
				ClickBtn.GetComponent<RectTransform>().offsetMax = new Vector2(0f, 0f);
				ClickBtn.GetComponent<RectTransform>().offsetMin = new Vector2(0f, 0f);
			}
			else
			{
				ClickBtn.transform.SetParent(ClickBtnResponseArea.transform);
				ClickBtn.GetComponent<RectTransform>().offsetMax = new Vector2(0f, 0f);
				ClickBtn.GetComponent<RectTransform>().offsetMin = new Vector2(0f, 0f);
			}
		}
	}

	public void HideClickMask()
	{
		if (ClickBtnResponseArea != null)
		{
			ClickBtn.transform.SetParent(ClickBtnResponseArea.transform);
			ClickBtnResponseArea.gameObject.SetActive(value: false);
		}
		if (GuideImg != null)
		{
			GuideImg.SetActive(value: false);
		}
	}

	public void GuideBtnBanClick()
	{
		if (ClickBtn != null)
		{
			ClickBtn.GetComponent<Empty4Raycast>().raycastTarget = false;
		}
	}

	public void ClickBtnCanClick()
	{
		if (ClickBtn != null)
		{
			ClickBtn.GetComponent<Empty4Raycast>().raycastTarget = true;
		}
	}

	public void GuideFinish()
	{
		IsInGuide = false;
		if (ScreenMask != null)
		{
			ScreenMask.SetActive(value: false);
		}
	}

	public void Clear()
	{
		if (ScreenMask != null)
		{
			int childCount = ScreenMask.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				HotBehaviour.Destroy(ScreenMask.transform.GetChild(i).gameObject);
			}
			ClickBtnResponseArea = null;
			ClickBtn = null;
			GuideImgCtrl = null;
			GuideImg = null;
		}
	}

	public void DestorySelf()
	{
		HotBehaviour.Destroy(gameObject);
		_inst = null;
	}

	public void CanClick()
	{
		if (ScreenMask != null)
		{
			ScreenMask.GetComponent<Empty4Raycast>().raycastTarget = false;
		}
	}

	public void BanClick()
	{
		if (ScreenMask != null)
		{
			ScreenMask.GetComponent<Empty4Raycast>().raycastTarget = true;
		}
	}
}
