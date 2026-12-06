using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardGuidePanelCtrl : WMBaseDialog
{
	public RawImage BG;

	public Transform GuideGroup;

	public Transform PointGroup;

	public GameObject LeftArrow;

	public GameObject RightArrow;

	private List<GameObject> _miniIcon;

	private List<CanvasGroup> _guideList;

	private bool _inChange;

	private int _currentIndex = -1;

	private CallBackVoid _closeback;

	private float _startX;

	public static CardGuidePanelCtrl GetDialog()
	{
		CardGuidePanelCtrl cardGuidePanelCtrl = LogicUtils.AddChild<CardGuidePanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Card/CardGuidePanel.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(cardGuidePanelCtrl.transform);
		return cardGuidePanelCtrl;
	}

	public void Show(string[] imgArr, CallBackVoid closeback = null)
	{
		_closeback = closeback;
		_guideList = new List<CanvasGroup>();
		_miniIcon = new List<GameObject>();
		EffectUtils.ShowBlurEffect(gameObject, BG);
		foreach (string img in imgArr)
		{
			GuideImageCtrl item = GuideImageCtrl.GetItem(GuideGroup, img);
			_guideList.Add(item.GetComponent<CanvasGroup>());
			_miniIcon.Add(LogicUtils.AddGameObjectChild(PointGroup, "ScenePrefabs/Guide/Point.prefab", -1, string.Empty).transform.GetChild(0).gameObject);
		}
		if (_miniIcon.Count == 1)
		{
			PointGroup.gameObject.SetActive(value: false);
		}
		_currentIndex = 0;
		ShowScene(_currentIndex);
	}

	public void ClickReturn()
	{
		if (_closeback != null && _closeback != null)
		{
			_closeback();
		}
		HideDialog();
	}

	private void ShowScene(int newScene)
	{
		_miniIcon.get_Item(_currentIndex).SetActive(value: false);
		_guideList.get_Item(_currentIndex).DOFade(0f, 0.5f);
		_inChange = true;
		_guideList.get_Item(newScene).DOFade(1f, 0.5f).OnComplete(() =>
		{
			_inChange = false;
		});
		_miniIcon.get_Item(newScene).SetActive(value: true);
		_currentIndex = newScene;
		if (_currentIndex == _guideList.Count - 1)
		{
			RightArrow.SetActive(value: false);
		}
		else
		{
			RightArrow.SetActive(value: true);
		}
		if (_currentIndex == 0)
		{
			LeftArrow.SetActive(value: false);
		}
		else
		{
			LeftArrow.SetActive(value: true);
		}
	}

	public void ClickToLeft()
	{
		if (!_inChange)
		{
			int num = _currentIndex - 1;
			if (num >= 0)
			{
				ShowScene(num);
			}
		}
	}

	public void ClickToRight()
	{
		if (!_inChange)
		{
			int num = _currentIndex + 1;
			if (num < _guideList.Count)
			{
				ShowScene(num);
			}
		}
	}

	private void OnBeginDrag(PointerEventData eventData)
	{
		_startX = eventData.position.x;
	}

	private void OnEndDrag(PointerEventData eventData)
	{
		if (Mathf.Abs(eventData.delta.x) >= Mathf.Abs(eventData.delta.y))
		{
			if (eventData.position.x > _startX)
			{
				ClickToLeft();
			}
			else
			{
				ClickToRight();
			}
		}
	}
}
