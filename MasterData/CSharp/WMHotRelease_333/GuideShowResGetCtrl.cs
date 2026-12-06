using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GuideShowResGetCtrl : WMBaseDialog
{
	public GameObject Mask;

	public Text ItemsTitle;

	public CanvasGroup ItemsBG;

	public RawImage BGTest;

	public GameObject ItemsGroup;

	public RectTransform ScrollRectTrans;

	private ResFinalData _data;

	private List<CanvasGroup> ItemList = new List<CanvasGroup>();

	private WMCallBackVoid _closeCallBack;

	private List<CommonResItemCtrl> _ItemShowList = new List<CommonResItemCtrl>();

	public static void Show(Transform parent, string data, WMCallBackVoid closeCallBack)
	{
		GuideShowResGetCtrl guideShowResGetCtrl = LogicUtils.AddChild<GuideShowResGetCtrl>(parent, "ScenePrefabs/Guide/GuideShowResGet.prefab", -1, string.Empty);
		Common.InitFullRect(guideShowResGetCtrl.transform);
		guideShowResGetCtrl.ShowItemsGet(data, closeCallBack);
	}

	private void ShowItemsGet(string data, WMCallBackVoid closeCallBack)
	{
		string[] array = data.Split(';');
		ResFinalData resData = new ResFinalData();
		resData.ResList = new List<object>();
		for (int i = 0; i < array.Length; i++)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string[] array2 = array[i].Split('-');
			int num = int.Parse(array2[0]);
			string text = array2[1];
			string text2 = array2[2];
			switch (num)
			{
			case 1:
			case 2:
				resData.CardIdList.Add(int.Parse(text));
				continue;
			case 7:
				resData.Exp = int.Parse(text2);
				continue;
			}
			dictionary.Add("r_id", text);
			dictionary.Add("r_num", text2);
			resData.ResList.Add(dictionary);
		}
		EffectUtils.ShowBlurEffect(gameObject, BGTest, () =>
		{
			_data = resData;
			_closeCallBack = closeCallBack;
			for (int j = 0; j < _data.ResList.Count; j++)
			{
				Dictionary<string, object> resDic = _data.ResList.get_Item(j) as Dictionary<string, object>;
				CommonResItemCtrl item = CommonResItemCtrl.GetItem(ItemsGroup, OnClickItem);
				item.ShowResWithNameColor(resDic, isJump: false, "#1f1e1c");
				item.ResRarity.GetComponent<CanvasGroup>().alpha = 0f;
				item.ResRarity.transform.localScale = new Vector3(1f, 1f, 1f);
				_ItemShowList.Add(item);
				ItemList.Add(item.ResRarity.GetComponent<CanvasGroup>());
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(ItemsGroup.GetComponent<RectTransform>());
			ScrollRectTrans.GetComponent<ScrollRect>().horizontalNormalizedPosition = 0f;
			ItemsBG.transform.localScale = new Vector3(1f, 0f, 1f);
			ItemsTitle.DOFade(1f, 0.3f).SetEase(Ease.OutCubic);
			ItemsBG.transform.DOScale(Vector3.one, 0.25f);
			ItemsBG.DOFade(1f, 0.2f).OnComplete(() =>
			{
				DoItems(ItemList, ScrollRectTrans.rect.width);
			}).SetEase(Ease.OutCubic);
		});
	}

	private void DoItems(List<CanvasGroup> Items, float scrollWidth)
	{
		float totalWidth = ItemsGroup.GetComponent<RectTransform>().rect.width;
		float itemWidth = Items.get_Item(0).GetComponent<RectTransform>().rect.width;
		Sequence sequence = DOTween.Sequence();
		for (int i = 0; i < Items.Count; i++)
		{
			CommonResItemCtrl item = _ItemShowList.get_Item(i);
			sequence.Append(Items.get_Item(i).transform.DOScale(Vector3.one, 0.1f).OnPlay(() =>
			{
				if (item.transform.localPosition.x + (totalWidth - itemWidth) / 2f < scrollWidth)
				{
					item.ShowLight();
				}
			}));
			sequence.Join(Items.get_Item(i).DOFade(1f, 0.1f)).SetEase(Ease.InCubic);
			sequence.AppendInterval(0.1f);
		}
		sequence.OnComplete(() =>
		{
			Mask.SetActive(value: true);
		});
	}

	private void OnClickItem(int resId)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _ItemShowList.Count; i++)
		{
			if (_ItemShowList.get_Item(i).GetResId() == resId)
			{
				zero = _ItemShowList.get_Item(i).transform.position;
				break;
			}
		}
		StorageResInfoDialogCtrl.GetDialog().Show(resId, isJump: false);
	}

	public void OnClickItemsContinue()
	{
		Mask.SetActive(value: false);
		if (_closeCallBack != null)
		{
			_closeCallBack();
		}
		HotBehaviour.Destroy(gameObject);
	}
}
