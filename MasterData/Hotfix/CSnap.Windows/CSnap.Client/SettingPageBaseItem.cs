using System.Collections.Generic;
using CSnap.Core;
using Main.Client;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.client;

namespace CSnap.Client;

public class SettingPageBaseItem : UIComponentBase
{
	public Transform contentGroup;

	public RectTransform RectViewport;

	private RectTransform rectTipsBg;

	private List<SettingInformationItemController> _infoItemList = new List<SettingInformationItemController>();

	[HideInInspector]
	public int currentSubPage;

	private SettingWindowPageEnum PageEnum;

	private SettingPageTipsItem _settingPageTipsItem;

	public float margin = 50f;

	public float horizontalSpacing = 20f;

	private RectTransform _tipsPanelTransform;

	public void SetParent(Transform parent)
	{
		transform.SetParent(parent, worldPositionStays: false);
	}

	public void Open(int pageEnum, int subPage, Transform transTipsBg)
	{
		PageEnum = (SettingWindowPageEnum)pageEnum;
		ShowPage(subPage, needRefresh: true);
		rectTipsBg = transTipsBg.GetComponent<RectTransform>();
		UIUtils.SetActive(rectTipsBg.gameObject, flag: false);
		rectTipsBg.GetComponent<SettingTransparentMask>().ClickMask = rectTipsBg.gameObject;
	}

	protected virtual SettingWindowPageEnum GetPageEnum()
	{
		return PageEnum;
	}

	public virtual void ShowPage(int subPage, bool needRefresh = false)
	{
		currentSubPage = subPage;
		Draw(subPage, needRefresh);
		Signals.Get<SettingShowTipsSignal>().AddListener(UpdatePanelPosition);
	}

	public virtual void HidePage()
	{
		Signals.Get<SettingShowTipsSignal>().RemoveListener(UpdatePanelPosition);
		gameObject.SetActive(value: false);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HidePage();
		foreach (SettingInformationItemController infoItem in _infoItemList)
		{
			Object.Destroy(infoItem);
		}
		if (_settingPageTipsItem != null)
		{
			Object.Destroy(_settingPageTipsItem);
		}
		_settingPageTipsItem = null;
		_tipsPanelTransform = null;
		rectTipsBg = null;
		_infoItemList = null;
	}

	private void Draw(int subPageId = 0, bool needRefresh = false)
	{
		List<SettingWindowSubPageData> list = ModelSetting.AllConfigData.get_Item((int)GetPageEnum());
		if (list.Count <= subPageId || list.get_Item(subPageId).itemDataList.Count == 0)
		{
			foreach (SettingInformationItemController infoItem in _infoItemList)
			{
				infoItem.gameObject.SetActive(value: false);
			}
			return;
		}
		List<SettingItemData> list2 = CollectionPool<List<SettingItemData>, SettingItemData>.Get();
		foreach (SettingItemData itemData in list.get_Item(subPageId).itemDataList)
		{
			bool flag = true;
			if (itemData.SourcePlayerPrefsName != null)
			{
				SettingStaticConfig settingStaticConfig = PbConfigManager.GetTables().TbSettingStaticConfig.Get(itemData.SourcePlayerPrefsName);
				if (settingStaticConfig == null || settingStaticConfig.Hide)
				{
					flag = false;
				}
				else
				{
					foreach (KeyValuePair<string, int> item in settingStaticConfig.PreKey)
					{
						int settingInitialValue = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(item.Key, getDefault: true);
						flag = PlayerPrefs.GetInt(CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(item.Key), settingInitialValue) == item.Value;
						if (settingStaticConfig.PreKeyParam == 0)
						{
							flag = !flag;
						}
						if (!flag)
						{
							break;
						}
					}
				}
			}
			itemData.enable = flag;
			if (flag)
			{
				list2.Add(itemData);
			}
		}
		RefreshPageItem(list2, needRefresh);
		CollectionPool<List<SettingItemData>, SettingItemData>.Release(list2);
	}

	private void RefreshPageItem(List<SettingItemData> itemDataList, bool needRefresh = false)
	{
		Transform transHorizontal = contentGroup;
		bool flag = false;
		int num = PlayerPrefs.GetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, 0);
		for (int i = 0; i < itemDataList.Count; i++)
		{
			SettingItemData settingItemData = itemDataList.get_Item(i);
			if (_infoItemList.Count <= i)
			{
				GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject("SettingInformationItem", transHorizontal);
				if (gameObject != null)
				{
					SettingInformationItemController component = gameObject.GetComponent<SettingInformationItemController>();
					_infoItemList.Add(component);
				}
			}
			SettingInformationItemController settingInformationItemController = _infoItemList.get_Item(i);
			if (settingItemData.Type == SettingItemType.BeginHorizontal && settingInformationItemController.transHorizontal != null)
			{
				transHorizontal = settingInformationItemController.transHorizontal;
			}
			else if (settingItemData.Type == SettingItemType.EndHorizontal)
			{
				transHorizontal = contentGroup;
			}
			settingInformationItemController.transform.SetParent(transHorizontal);
			settingInformationItemController.Reset();
			if (itemDataList.get_Item(i).Type == SettingItemType.CommunityJump)
			{
				flag = true;
			}
			itemDataList.get_Item(i).currentSelectedRoleId = num;
			ESettingItemStatus settingItemStatus = SettingUtility.GetSettingItemStatus(itemDataList.get_Item(i), num);
			itemDataList.get_Item(i).SettingItemStatus = settingItemStatus;
			switch (settingItemStatus)
			{
			case ESettingItemStatus.Enable:
				settingInformationItemController.Draw(itemDataList.get_Item(i));
				settingInformationItemController.gameObject.SetActive(value: true);
				break;
			case ESettingItemStatus.Disable:
				settingInformationItemController.Draw(itemDataList.get_Item(i));
				settingInformationItemController.gameObject.SetActive(value: true);
				break;
			case ESettingItemStatus.Hide:
				settingInformationItemController.gameObject.SetActive(value: false);
				break;
			}
			settingInformationItemController.transform.SetSiblingIndex(i);
		}
		ScrollRect component2 = RectViewport.transform.parent.gameObject.GetComponent<ScrollRect>();
		if (needRefresh)
		{
			component2.content.anchoredPosition = Vector2.zero;
			component2.velocity = Vector2.zero;
		}
		component2.vertical = !flag;
		if (itemDataList.Count < _infoItemList.Count)
		{
			for (int j = itemDataList.Count; j < _infoItemList.Count; j++)
			{
				_infoItemList.get_Item(j).gameObject.SetActive(value: false);
			}
		}
	}

	public void DropDownReturnSelect(string playerPrefName, int lastIndex)
	{
		if (ModelSetting.AllConfigData.get_Item((int)GetPageEnum()).get_Item(currentSubPage) == null || ModelSetting.AllConfigData.get_Item((int)GetPageEnum()).get_Item(currentSubPage).itemDataList == null)
		{
			return;
		}
		for (int i = 0; i < ModelSetting.AllConfigData.get_Item((int)GetPageEnum()).get_Item(currentSubPage).itemDataList.Count; i++)
		{
			if (playerPrefName == ModelSetting.AllConfigData.get_Item((int)GetPageEnum()).get_Item(currentSubPage).itemDataList.get_Item(i).PlayerPrefsName)
			{
				_infoItemList.get_Item(i).dropdownType.value = lastIndex;
			}
		}
	}

	public void ToggleThreeItemShowHide(List<string> playerPrefsList, bool value, bool isOn)
	{
		if (ModelSetting.AllConfigData.get_Item((int)GetPageEnum()).get_Item(currentSubPage) == null || ModelSetting.AllConfigData.get_Item((int)GetPageEnum()).get_Item(currentSubPage).itemDataList == null)
		{
			return;
		}
		for (int i = 0; i < ModelSetting.AllConfigData.get_Item((int)GetPageEnum()).get_Item(currentSubPage).itemDataList.Count; i++)
		{
			if (playerPrefsList.Contains(ModelSetting.AllConfigData.get_Item((int)GetPageEnum()).get_Item(currentSubPage).itemDataList.get_Item(i).PlayerPrefsName))
			{
				_infoItemList.get_Item(i)?.gameObject.SetActive(value & isOn);
			}
		}
	}

	public void BtnDefault()
	{
		foreach (SettingInformationItemController infoItem in _infoItemList)
		{
			infoItem.BtnDefault();
		}
	}

	private void CreateTipsItem(Transform parent, ulong title, ulong des)
	{
		SettingTransparentMask component = rectTipsBg.GetComponent<SettingTransparentMask>();
		if (component.ButtonTip == parent)
		{
			component.CloseThis();
			return;
		}
		if (_settingPageTipsItem == null)
		{
			GameObject gameObject = ((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3) ? AssetFacade4Battle.InstantiateGameObject("SettingPageTipsItem", parent) : AssetFacade4Lobby.InstantiateGameObject("SettingPageTipsItem", parent));
			_settingPageTipsItem = gameObject.GetComponent<SettingPageTipsItem>();
			_tipsPanelTransform = _settingPageTipsItem.GetComponent<RectTransform>();
		}
		component.TipsGO = _settingPageTipsItem.gameObject;
		component.ButtonTip = parent;
		UIUtils.SetActive(rectTipsBg.gameObject, flag: true);
		UIUtils.SetActive(_settingPageTipsItem.gameObject, flag: true);
		_settingPageTipsItem.SetText(des);
		_settingPageTipsItem.transform.SetParent(RectViewport);
	}

	private void UpdatePanelPosition(Transform itemTransform, ulong title, ulong des)
	{
		CreateTipsItem(itemTransform, title, des);
		RectTransform component = itemTransform.GetComponent<RectTransform>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(_tipsPanelTransform);
		Vector2 vector = RectViewport.InverseTransformPoint(component.position);
		bool flag = vector.x > 0f;
		bool flag2 = vector.y > 0f;
		int num = 0;
		if (!flag)
		{
			num += 2;
			if (!flag2)
			{
				num++;
			}
		}
		else if (flag2)
		{
			num++;
		}
		Vector3[] array = new Vector3[4];
		component.GetWorldCorners(array);
		Vector2 vector2 = RectViewport.InverseTransformPoint(array[num]);
		if (flag)
		{
			vector2.x -= horizontalSpacing;
		}
		else
		{
			vector2.x += horizontalSpacing;
		}
		float num2 = 0f;
		float num3 = 0f;
		Vector2 vector3 = vector2;
		if (flag)
		{
			vector3.x -= _tipsPanelTransform.rect.width;
			if (RectViewport.rect.xMin + margin > vector3.x)
			{
				num2 = RectViewport.rect.xMin + margin - vector3.x;
			}
		}
		else
		{
			vector3.x += _tipsPanelTransform.rect.width;
			if (RectViewport.rect.xMax - margin < vector3.x)
			{
				num2 = RectViewport.rect.xMax - margin - vector3.x;
			}
		}
		if (flag2)
		{
			vector3.y -= _tipsPanelTransform.rect.height;
			if (RectViewport.rect.yMin + margin > vector3.y)
			{
				num3 = RectViewport.rect.yMin + margin - vector3.y;
			}
		}
		else
		{
			vector3.y += _tipsPanelTransform.rect.height;
			if (RectViewport.rect.yMax - margin < vector3.y)
			{
				num3 = RectViewport.rect.yMax - margin - vector3.y;
			}
		}
		vector2.x += num2;
		vector2.y += num3;
		if (flag)
		{
			vector2.x -= _tipsPanelTransform.rect.width;
		}
		if (!flag2)
		{
			vector2.y += _tipsPanelTransform.rect.height;
		}
		_tipsPanelTransform.pivot = Vector2.up;
		_tipsPanelTransform.anchoredPosition = vector2;
		_settingPageTipsItem.transform.SetParent(contentGroup, worldPositionStays: true);
		_tipsPanelTransform.SetAsLastSibling();
	}
}
