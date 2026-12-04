using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[RequireComponent(typeof(ExText))]
public class UITextItemInfo : MonoBehaviour
{
	private ExText _text;

	public TextItem[] dataArray;

	public bool isHasImage;

	public bool isHasDiffColor;

	public UIImageItemInfo imageItemInfo;

	public ExText text
	{
		get
		{
			if (_text == null)
			{
				_text = gameObject.GetComponent<ExText>();
			}
			return _text;
		}
	}

	public void SetIndex(int index)
	{
		string index2 = GetIndex(index);
		SetText(index2);
		SetColor(GetTextColorByIndex(index));
		if (isHasImage && imageItemInfo != null)
		{
			imageItemInfo.SetIndex(index);
		}
	}

	public void SetIndex(int index, params string[] strFormat)
	{
		string index2 = GetIndex(index, strFormat);
		SetText(index2);
		SetColor(GetTextColorByIndex(index));
		if (isHasImage && imageItemInfo != null)
		{
			imageItemInfo.SetIndex(index);
		}
	}

	public string GetIndex(int index)
	{
		string result = null;
		if (dataArray != null && dataArray.Length > index && index >= 0)
		{
			result = dataArray[index].Content;
		}
		else
		{
			Debug.LogWarning($"{gameObject}:当前数组为空或者索引{index}越界，请检查");
		}
		return result;
	}

	public string GetIndex(int index, params string[] strFormat)
	{
		return string.Format(GetIndex(index), strFormat);
	}

	private Color? GetTextColorByIndex(int index)
	{
		if (dataArray != null && dataArray.Length > index && index >= 0)
		{
			return dataArray[index].TextColor;
		}
		return null;
	}

	public void SetText(string content)
	{
		text.text = content;
	}

	public void SetColor(Color? textColor)
	{
		if (isHasDiffColor && textColor.HasValue)
		{
			text.color = textColor.Value;
		}
	}

	public void ClearText()
	{
		text.text = string.Empty;
	}
}
