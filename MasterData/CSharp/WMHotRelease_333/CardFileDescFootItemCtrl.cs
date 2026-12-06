using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CardFileDescFootItemCtrl : HotBehaviour
{
	public TextMeshProUGUI Desc;

	public TextMeshProUGUI Foot;

	private float _before;

	private CallBackFloat _callBack;

	public static CardFileDescFootItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardFile/CardFileDescFootItem", -1, string.Empty).GetHotComponent<CardFileDescFootItemCtrl>();
	}

	public float Show(string info, CallBackFloat callBack)
	{
		_callBack = callBack;
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
		}
		string empty = string.Empty;
		empty = info.Replace("\\n", "\n");
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicSpecialWordsConfig = LogicCache.DicSpecialWordsConfig;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicSpecialWordsConfig)
		{
			string text = item.Value.get_Item("before");
			string newValue = item.Value.get_Item("after");
			if (info.IndexOf(text) != -1)
			{
				empty = info.Replace(text, newValue);
			}
		}
		string[] array = empty.Split('@');
		Desc.text = "<line-height=100%><voffset=1em>" + array[0];
		Desc.rectTransform.sizeDelta = new Vector2(Desc.rectTransform.sizeDelta.x, Desc.preferredHeight + 25f);
		float num = 0f;
		if (array.Length > 1)
		{
			Foot.text = "<line-height=100%><voffset=1em>" + array[1];
			num += Foot.preferredHeight + 20f;
			if (Foot.GetTextInfo(Foot.text).lineCount == 1)
			{
				Foot.alignment = TextAlignmentOptions.TopRight;
			}
			else
			{
				Foot.alignment = TextAlignmentOptions.TopLeft;
			}
		}
		num += Desc.preferredHeight + 30f;
		_before = Desc.preferredHeight;
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			if (_before < Desc.preferredHeight && _callBack != null)
			{
				_callBack(Desc.preferredHeight - _before);
			}
		});
		return num;
	}
}
