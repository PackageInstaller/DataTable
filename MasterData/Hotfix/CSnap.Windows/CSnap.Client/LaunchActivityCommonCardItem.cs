using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class LaunchActivityCommonCardItem : AUIItemView
{
	[SerializeField]
	private GameObject go_SelectCircle;

	[SerializeField]
	private GameObject go_SelectShadow;

	private MonoLaunchActivityCardCollectCardItem monoData;

	private UIButton _btn;

	private int _btnIndex;

	private int _count;

	private int _cardId;

	private Animation anim;

	private Animation _imgAnim;

	private bool isGrey;

	protected override void OnInit()
	{
		base.OnInit();
		monoData = GetComponent<MonoLaunchActivityCardCollectCardItem>();
		_btn = GetComponent<UIButton>();
		_btn.onClick.AddListener(ClickEvent);
		if (anim == null)
		{
			anim = transform.GetChild(0).GetComponent<Animation>();
		}
	}

	public void SetIndex(int curIndex, int cardCount, int cardId)
	{
		_btnIndex = curIndex;
		_count = cardCount;
		_cardId = cardId;
		RefreshUI();
	}

	public void RefreshUI()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityCardCollectCardItem>();
		}
		SetToGrey(_count == 0);
		if (_count == 0)
		{
			monoData.rawimageCard.GetComponent<RawImage>().color = new Color(0.54f, 0.54f, 0.54f);
		}
		else
		{
			monoData.rawimageCard.GetComponent<RawImage>().color = new Color(1f, 1f, 1f);
		}
		monoData.goNum.SetActive(_count != 0);
		monoData.txtNum.text = "×" + _count;
	}

	public void SetToGrey(bool isgrey)
	{
		if (isGrey != isgrey)
		{
			isGrey = isgrey;
			if (_imgAnim == null)
			{
				_imgAnim = monoData.rawimageCard.GetComponent<Animation>();
			}
			if (isGrey)
			{
				_imgAnim.get_Item(_imgAnim.clip.name).speed = 1f;
				_imgAnim.get_Item(_imgAnim.clip.name).time = 0f;
				_imgAnim.Play();
			}
			else
			{
				_imgAnim.get_Item(_imgAnim.clip.name).speed = -1f;
				_imgAnim.get_Item(_imgAnim.clip.name).time = _imgAnim.get_Item(_imgAnim.clip.name).length;
				_imgAnim.Play();
			}
		}
	}

	public void SetSelectState(bool isSelect)
	{
		go_SelectCircle.SetActive(isSelect);
		go_SelectShadow.SetActive(isSelect);
		GetComponent<UIButton>().interactable = !isSelect;
		if (isSelect)
		{
			if (!(anim.gameObject.transform.GetChild(0).localScale.x > 1f))
			{
				anim.get_Item(anim.clip.name).speed = 1f;
				anim.get_Item(anim.clip.name).time = 0f;
				anim.Play();
				transform.parent.SetAsLastSibling();
			}
			return;
		}
		if (_btnIndex == 6)
		{
			monoData.goNum.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		}
		if (anim.gameObject.transform.GetChild(0).localScale.x > 1f)
		{
			anim.get_Item(anim.clip.name).speed = -1f;
			anim.get_Item(anim.clip.name).time = anim.get_Item(anim.clip.name).length;
			anim.Play();
		}
	}

	private void ClickEvent()
	{
		if (_count <= 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(193020uL);
			return;
		}
		Signals.Get<CardCollectSelectCardRefreshSignal>().Dispatch(_btnIndex);
		Signals.Get<CardCollectGiveItemSelectSignal>().Dispatch(_cardId, 0);
	}
}
