using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResInfoTipCtrl : WMBaseDialog
{
	public VerticalLayoutGroup ResFromItemParent;

	public VerticalLayoutGroup InfoField;

	public Text Name;

	public Text Count;

	public Text Desc;

	public Text GroupName;

	public RawImage Bg;

	public RawImage ResIcon;

	public GameObject InfoUI;

	private RectTransform _dialogRect;

	private int _resId;

	private string _resType;

	private bool _isJump;

	public static ResInfoTipCtrl GetDialog(Transform parent)
	{
		ResInfoTipCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ResInfoTip/ResInfoTip", -1, string.Empty).GetHotComponent<ResInfoTipCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Show(int resId, Vector3 itemWorldPos, bool isJump)
	{
		_dialogRect = InfoUI.transform as RectTransform;
		_resId = resId;
		_isJump = isJump;
		SetPos(itemWorldPos);
		ShowResInfo();
		ShowResFrom();
		RectTransform rectTransform = InfoField.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
		Vector2 sizeDelta = rectTransform.sizeDelta;
		sizeDelta.y = InfoField.preferredHeight + 1f;
		rectTransform.sizeDelta = sizeDelta;
	}

	private void ShowResInfo()
	{
		int num = int.Parse(LogicCache.DicResInfo.get_Item(_resId).get_Item("rarity"));
		WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/ResTexture/ResRarity148/ui-mrqd-jlk-" + num + ".png", (Texture tex) =>
		{
			Bg.SetNativeSize();
		});
		string text = LogicCache.DicResInfo.get_Item(_resId).get_Item("img");
		WMResourcesHelper.LoadTextureToRawImage(ResIcon, "ResTexture/Res132/" + text + ".png", (Texture tex) =>
		{
			ResIcon.SetNativeSize();
		});
		Count.text = ClientCache.GetResourceContainer().GetResById(_resId).r_num.ToString();
		Name.text = LogicCache.DicResInfo.get_Item(_resId).get_Item("name");
		Desc.text = LogicCache.DicResInfo.get_Item(_resId).get_Item("desc");
		Vector2 sizeDelta = Desc.rectTransform.sizeDelta;
		sizeDelta.y = Desc.preferredHeight + 1f;
		Desc.rectTransform.sizeDelta = sizeDelta;
		_resType = LogicCache.DicResInfo.get_Item(_resId).get_Item("r_type");
	}

	private void ShowResFrom()
	{
		string text = LogicCache.DicResInfo.get_Item(_resId).get_Item("way");
		string text2 = LogicCache.DicResInfo.get_Item(_resId).get_Item("param");
		string text3 = LogicCache.DicResInfo.get_Item(_resId).get_Item("get_desc");
		Dictionary<GotoType, List<string>> dictionary = new Dictionary<GotoType, List<string>>();
		Dictionary<GotoType, List<string>> dictionary2 = new Dictionary<GotoType, List<string>>();
		string[] array = text.Split(';');
		string[] array2 = text2.Split(';');
		string[] array3 = text3.Split(';');
		if (array.Length != array3.Length || array.Length != array2.Length)
		{
			Debug.LogError("资源获得途径配置错误，id：" + _resId);
		}
		for (int i = 0; i < array.Length; i++)
		{
			GotoType key = (GotoType)int.Parse(array[i]);
			if (!dictionary.ContainsKey(key))
			{
				dictionary.set_Item(key, new List<string>());
			}
			dictionary.get_Item(key).Add(array2[i]);
			if (!dictionary2.ContainsKey(key))
			{
				dictionary2.set_Item(key, new List<string>());
			}
			dictionary2.get_Item(key).Add(array3[i]);
		}
		foreach (KeyValuePair<GotoType, List<string>> item2 in dictionary)
		{
			GotoType key2 = item2.Key;
			List<string> list = dictionary.get_Item(key2);
			List<string> list2 = dictionary2.get_Item(key2);
			for (int j = 0; j < list.Count; j++)
			{
				StorageResFromItemCtrl item = StorageResFromItemCtrl.GetItem(ResFromItemParent.transform, isStorage: false);
				item.Init(key2, list.get_Item(j), list2.get_Item(j), _isJump);
			}
		}
		RectTransform rectTransform = ResFromItemParent.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
		Vector2 sizeDelta = rectTransform.sizeDelta;
		sizeDelta.y = ResFromItemParent.preferredHeight + 1f;
		rectTransform.sizeDelta = sizeDelta;
	}

	private void SetPos(Vector3 itemWorldPos)
	{
		float num = _dialogRect.sizeDelta.y * 0.5f;
		float num2 = _dialogRect.sizeDelta.x * 0.5f;
		Vector2 canvasSize = UIRootCtrl.inst.canvasSize;
		Vector3 localPosition = UIRootCtrl.inst.defaultPanel.transform.InverseTransformPoint(itemWorldPos);
		float num3 = canvasSize.y * 0.5f;
		if (localPosition.y + num > num3)
		{
			localPosition.y = num3 - num;
		}
		float num4 = canvasSize.y * -0.5f;
		if (localPosition.y - num < num4)
		{
			localPosition.y = num4 + num;
		}
		float num5 = canvasSize.x * -0.5f;
		if (localPosition.x - num2 < num5)
		{
			localPosition.x = num5 + num2;
		}
		float num6 = canvasSize.x * 0.5f;
		if (localPosition.x + num2 > num6)
		{
			localPosition.x = num6 - num2;
		}
		InfoUI.transform.localPosition = localPosition;
	}

	public void OnClose()
	{
		HideDialog();
	}

	public void OnDeselect()
	{
		OnClose();
	}
}
