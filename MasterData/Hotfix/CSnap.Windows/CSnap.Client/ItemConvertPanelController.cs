using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class ItemConvertPanelController : APanelController
{
	private MonoItemConvertPanelController monoData;

	private ConvertPanelParamData _convertPanelParamData;

	private List<Transform> convertList = new List<Transform>();

	private List<Transform> beConvertList = new List<Transform>();

	private bool isPlayerClose;

	protected override void OnOpen()
	{
		monoData.txtTitle.SetText(992uL);
		if (Data == null)
		{
			return;
		}
		_convertPanelParamData = (ConvertPanelParamData)Data;
		UIUtils.SetActive(monoData.scrollRewardList1.gameObject, flag: true);
		UIUtils.SetActive(monoData.scrollRewardList2.gameObject, flag: true);
		int num = 0;
		foreach (KeyValuePair<uint, long> cacheConvertItem in _convertPanelParamData.CacheConvertItemList)
		{
			if (num >= convertList.Count)
			{
				Transform transform = Object.Instantiate(monoData.contentItemTemp, monoData.contenrConvert);
				transform.GetComponentInChildren<ComItem>().ShowItemView((int)cacheConvertItem.Key, cacheConvertItem.Value);
				convertList.Add(transform);
			}
			else
			{
				convertList.get_Item(num).GetComponentInChildren<ComItem>().ShowItemView((int)cacheConvertItem.Key, cacheConvertItem.Value);
			}
			UIUtils.SetActive(convertList.get_Item(num).gameObject, flag: true);
			num++;
		}
		if (convertList.Count > num)
		{
			for (int i = num + 1; i < convertList.Count; i++)
			{
				UIUtils.SetActive(convertList.get_Item(i).gameObject, flag: false);
			}
		}
		num = 0;
		foreach (KeyValuePair<uint, long> cacheBeConvertItem in _convertPanelParamData.CacheBeConvertItemList)
		{
			if (num >= beConvertList.Count)
			{
				Transform transform2 = Object.Instantiate(monoData.contentItemTemp, monoData.contentBeConvert);
				transform2.GetComponentInChildren<ComItem>().ShowItemView((int)cacheBeConvertItem.Key, cacheBeConvertItem.Value);
				beConvertList.Add(transform2);
			}
			else
			{
				beConvertList.get_Item(num).GetComponentInChildren<ComItem>().ShowItemView((int)cacheBeConvertItem.Key, cacheBeConvertItem.Value);
			}
			UIUtils.SetActive(beConvertList.get_Item(num).gameObject, flag: true);
			num++;
		}
		if (beConvertList.Count > num)
		{
			for (int j = num + 1; j < beConvertList.Count; j++)
			{
				UIUtils.SetActive(beConvertList.get_Item(j).gameObject, flag: false);
			}
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		UIUtils.SetActive(monoData.scrollRewardList1.gameObject, flag: false);
		UIUtils.SetActive(monoData.scrollRewardList2.gameObject, flag: false);
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		if (isPlayerClose)
		{
			model.ClearShowCacheConvertList();
			model.ResetQueuePopShowDiry();
		}
		else
		{
			model.ClearAllCache();
		}
		foreach (Transform convert in convertList)
		{
			Object.Destroy(convert.gameObject);
		}
		convertList.Clear();
		foreach (Transform beConvert in beConvertList)
		{
			Object.Destroy(beConvert.gameObject);
		}
		beConvertList.Clear();
		isPlayerClose = false;
	}

	protected override void OnShow()
	{
		monoData.SimpleReturnBgBtnItem.GetComponent<SimpleReturnBtnItem>().Refresh(OnBtnOKClick);
		monoData.ComReturnBtnItem.GetComponent<ComReturnBtnItem>().Refresh(OnBtnOKClick, 0uL);
	}

	protected override void OnHide()
	{
	}

	private void OnBtnOKClick()
	{
		isPlayerClose = true;
		Close();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoItemConvertPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnOK.onClick.AddListener(OnBtnOKClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnOK.onClick.RemoveListener(OnBtnOKClick);
	}
}
