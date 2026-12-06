using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StorageResInfoDialogCtrl : WMBaseDialog
{
	public RawImage BG;

	public RawImage ResIcon;

	public VerticalLayoutGroup ResFromItemParent;

	public RectTransform ResFromItemParentRect;

	public GameObject UseBtn;

	public Text Name;

	public Text Count;

	public Text Desc;

	public RectTransform ResInfoField;

	public RectTransform PanelRectTrans;

	public GameObject ResTittle;

	private int _resId;

	private string _resType;

	private bool _isJump;

	private int _needCount;

	private bool _hideFromOptionalPack;

	private long _resCount;

	private const float showUseBtnAddHeight = 60f;

	private List<StorageResFromItemCtrl> _formList = new List<StorageResFromItemCtrl>();

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged += OnResChanged;
	}

	private void OnDisable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= OnResChanged;
		}
	}

	private void OnResChanged(ResourceModel resModel)
	{
		if (resModel.r_id != _resId)
		{
			return;
		}
		_resCount = resModel.r_num;
		Count.text = resModel.r_num.ToString();
		Count.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Count.preferredWidth);
		foreach (StorageResFromItemCtrl form in _formList)
		{
			int count = (int)((_needCount - _resCount <= 0) ? 0 : (_needCount - _resCount));
			form.SaveResCount(_resId.ToString(), count);
		}
	}

	public static StorageResInfoDialogCtrl GetDialog()
	{
		StorageResInfoDialogCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Storage/StorageResInfo", -1, string.Empty).GetHotComponent<StorageResInfoDialogCtrl>();
		hotComponent.ShowBG();
		return hotComponent;
	}

	private void ShowBG()
	{
		EffectUtils.ShowBlurEffect(gameObject, BG, () =>
		{
			BG.gameObject.SetActive(value: true);
			ShowUI();
		});
	}

	public void Show(int resId, bool isJump, int needCount = 0, bool hideFromOptionalPack = false)
	{
		_resId = resId;
		_isJump = isJump;
		_needCount = needCount;
		_hideFromOptionalPack = hideFromOptionalPack;
	}

	private void ShowUI()
	{
		ShowResInfo();
		ShowResFrom();
	}

	private void ShowResInfo()
	{
		_resCount = ClientCache.GetResourceContainer().GetResById(_resId, fwzNeedSift: true).r_num;
		Count.text = _resCount.ToString();
		Count.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Count.preferredWidth);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_resId);
		Name.text = readOnlyDictionary.get_Item("name");
		Desc.text = readOnlyDictionary.get_Item("desc");
		bool flag = readOnlyDictionary.get_Item("use_in_storage") == "1" && _resCount > 0;
		UseBtn.SetActive(flag);
		if (flag)
		{
			PanelRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, PanelRectTrans.sizeDelta.y + 60f);
			PanelRectTrans.localPosition = new Vector2(PanelRectTrans.localPosition.x, PanelRectTrans.localPosition.y + 30f);
		}
		_resType = readOnlyDictionary.get_Item("r_type");
		WMResourcesHelper.LoadTextureToRawImage(ResIcon, "Textures/ResTexture/Res168/" + readOnlyDictionary.get_Item("img") + ".png", (Texture tex) =>
		{
			ResIcon.SetNativeSize();
		});
	}

	private void ShowResFrom()
	{
		string text = LogicCache.DicResInfo.get_Item(_resId).get_Item("way");
		string text2 = LogicCache.DicResInfo.get_Item(_resId).get_Item("param");
		string text3 = LogicCache.DicResInfo.get_Item(_resId).get_Item("get_desc");
		Dictionary<GotoType, List<string>> dictionary = new Dictionary<GotoType, List<string>>();
		Dictionary<GotoType, List<string>> dictionary2 = new Dictionary<GotoType, List<string>>();
		string[] array = Array.Empty<string>();
		string[] array2 = ((!string.IsNullOrEmpty(text)) ? text.Split(';') : array);
		string[] array3 = ((!string.IsNullOrEmpty(text2)) ? text2.Split(';') : array);
		string[] array4 = ((!string.IsNullOrEmpty(text3)) ? text3.Split(';') : array);
		if (array2.Length != array4.Length || array2.Length != array3.Length)
		{
			Debug.LogError("资源获得途径配置错误，id：" + _resId);
		}
		if (array2.Length == 0 && array4.Length == 0 && array3.Length == 0)
		{
			ResTittle.SetActive(value: false);
		}
		else
		{
			ResTittle.SetActive(value: true);
		}
		for (int i = 0; i < array2.Length; i++)
		{
			GotoType key = (GotoType)int.Parse(array2[i]);
			if (!dictionary.ContainsKey(key))
			{
				dictionary.set_Item(key, new List<string>());
			}
			dictionary.get_Item(key).Add(array3[i]);
			if (!dictionary2.ContainsKey(key))
			{
				dictionary2.set_Item(key, new List<string>());
			}
			dictionary2.get_Item(key).Add(array4[i]);
		}
		_formList.Clear();
		foreach (KeyValuePair<GotoType, List<string>> item2 in dictionary)
		{
			GotoType key2 = item2.Key;
			List<string> list = dictionary.get_Item(key2);
			List<string> list2 = dictionary2.get_Item(key2);
			for (int j = 0; j < list.Count; j++)
			{
				string text4 = list.get_Item(j);
				if (key2 == GotoType.OpenOptionalPack)
				{
					if (_hideFromOptionalPack)
					{
						continue;
					}
					int id = int.Parse(text4);
					long r_num = ClientCache.GetResourceContainer().GetResById(id).r_num;
					if (r_num <= 0)
					{
						continue;
					}
				}
				StorageResFromItemCtrl item = StorageResFromItemCtrl.GetItem(ResFromItemParent.transform);
				item.Init(key2, text4, list2.get_Item(j), _isJump, _resId);
				int count = (int)((_needCount - _resCount <= 0) ? 0 : (_needCount - _resCount));
				item.SaveResCount(_resId.ToString(), count);
				_formList.Add(item);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(ResFromItemParentRect);
		Vector2 sizeDelta = ResFromItemParentRect.sizeDelta;
		sizeDelta.y = ResFromItemParent.preferredHeight + 1f;
		ResFromItemParentRect.sizeDelta = sizeDelta;
	}

	public void OnClickUseBtn()
	{
		if (_resType == "10")
		{
			CardSelectInfoPanelCtrl.Show(_resId, () =>
			{
				OnClose();
			});
		}
		else if (_resType == "14")
		{
			StorageResInfoType2DialogCtrl dialog = StorageResInfoType2DialogCtrl.GetDialog();
			dialog.Show(_resId, (int useNum) =>
			{
				OptionalPackSelectPanelCtrl.Show(_resId, useNum, () =>
				{
					dialog.OnClickMask();
					OnClose();
				});
			});
		}
		else
		{
			AlertManager.ShowModal(string.Format(HotBehaviour.LANG("449"), Name.text), UseRes, null, string.Empty, string.Empty);
		}
	}

	private void UseRes()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("paras", (object)(_resType + "-" + _resId + "-1"));
		RpcClient.inst.RpcWait("main.logic_res.on_subRes", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.get_Item("key").ToString() == "Key161")
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key161"));
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("450"));
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
		HideDialog();
	}

	public void OnClose()
	{
		HideDialog();
	}
}
