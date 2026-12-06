using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TrialCardHeadItemCtrl : HotBehaviour
{
	public RawImage CardFace;

	public RawImage CardFace2;

	public GameObject ChoseMask;

	public Toggle toggle;

	public Transform RedParent;

	private int _cardId;

	private bool _isOn;

	private CallBackInt _callBackVoid;

	private Sequence _seq;

	private float keepTime = 2.5f;

	private float switchDuration = 1f;

	public static TrialCardHeadItemCtrl GetItem(Transform parent)
	{
		TrialCardHeadItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ActivityScene/TrialCardHeadItem.prefab", -1, string.Empty).GetHotComponent<TrialCardHeadItemCtrl>();
		hotComponent.transform.localScale = new Vector3(0.85f, 0.85f, 0.85f);
		return hotComponent;
	}

	public void Init(int cardId, CallBackInt callBackVoid)
	{
		_cardId = cardId;
		_callBackVoid = callBackVoid;
		toggle.onValueChanged.AddListener(OnClickToggle);
		SetHeadImg();
		Hide();
		RedPoint.Show(RedParent);
		RedParent.gameObject.SetActive(value: false);
	}

	private void OnClickToggle(bool isOn)
	{
		if (_isOn != isOn)
		{
			if (isOn)
			{
				Show();
			}
			else
			{
				Hide();
			}
			_isOn = isOn;
		}
	}

	private void Show()
	{
		ChoseMask.gameObject.SetActive(value: true);
		if (_callBackVoid != null)
		{
			_callBackVoid(_cardId);
		}
	}

	private void Hide()
	{
		ChoseMask.gameObject.SetActive(value: false);
	}

	private void SetHeadImg()
	{
		WMResourcesHelper.LoadTextureToRawImage(CardFace, "CardFace/zqbd-tx/zqbd-tx-" + _cardId + "_" + 1 + ".png");
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(_cardId);
		string text = readOnlyDictionary.get_Item("is_exchange_face");
		if (string.IsNullOrEmpty(text) || int.Parse(text) != 1)
		{
			CardFace2.color = new Color(1f, 1f, 1f, 0f);
			CardFace.color = new Color(1f, 1f, 1f, 1f);
			_seq.Pause();
			return;
		}
		Texture texture = WMResources.Load<Texture>($"Textures/CardFace/zqbd-tx/zqbd-tx-{_cardId}_10{1}.png", showErrorIfNotExisted: false);
		if ((bool)texture)
		{
			CardFace2.texture = texture;
			CardFace2.color = new Color(1f, 1f, 1f, 0f);
			CardFace2.gameObject.SetActive(value: true);
			if (_seq == null)
			{
				_seq = DOTween.Sequence();
			}
			_seq.Play();
			_seq.AppendInterval(keepTime);
			_seq.Append(CardFace.DOFade(0f, switchDuration));
			_seq.Join(CardFace2.DOFade(1f, switchDuration));
			_seq.AppendInterval(keepTime);
			_seq.Append(CardFace.DOFade(1f, switchDuration));
			_seq.Join(CardFace2.DOFade(0f, switchDuration));
			_seq.SetLoops(-1);
		}
	}

	public void SetRedPonitActive(bool active)
	{
		RedParent.gameObject.SetActive(active);
	}
}
