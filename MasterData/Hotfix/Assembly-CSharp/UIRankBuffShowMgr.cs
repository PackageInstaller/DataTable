using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UIRankBuffShowMgr : MonoBehaviour
{
	public UIRankBuffShowItem[] LevelItems;

	private List<UIRankBuffShowItem> showList;

	private void Awake()
	{
		showList = new List<UIRankBuffShowItem>();
		for (int i = 0; i < LevelItems.Length; i++)
		{
			LevelItems[i].level = i + 1;
			LevelItems[i].Hide();
		}
	}

	public void ShowNewItem(GameData_Buff buff)
	{
		string[] array = ConvertInfo(buff);
		if (int.TryParse(array[0], out var result))
		{
			CheckLevelAndRemoveItem(result);
			UIRankBuffShowItem item = GetItem(result);
			showList.Add(item);
			item.Show(array, () =>
			{
				showList.Remove(item);
				RefreshPositon();
			});
			RefreshPositon();
		}
	}

	private void RefreshPositon()
	{
		if (showList.Count >= 1)
		{
			float num = showList.get_Item(0).height / 2f;
			for (int i = 0; i < showList.Count; i++)
			{
				num -= showList.get_Item(i).height / 2f;
				Vector3 localPosition = showList.get_Item(i).transform.localPosition;
				localPosition.y = num;
				showList.get_Item(i).transform.localPosition = localPosition;
				num -= showList.get_Item(i).height / 2f;
			}
		}
	}

	private string[] ConvertInfo(GameData_Buff buff)
	{
		string[] array = buff.rankshow.Split("|");
		if (array.Length > 2)
		{
			string text = array[2];
			float num = 0f;
			int num2 = text.IndexOf("int_param");
			int num3 = text.IndexOf("float_param");
			int result2;
			if (num2 >= 0)
			{
				if (int.TryParse(text.Substring(num2 + 9), out var result) && buff.intParam.Length > result)
				{
					num = buff.intParam[result];
				}
			}
			else if (num3 >= 0 && int.TryParse(text.Substring(num3 + 11), out result2) && buff.floatParam.Length > result2)
			{
				num = buff.floatParam[result2];
			}
			if (text.StartsWith("%"))
			{
				num /= 100f;
			}
			array[2] = num.ToString();
		}
		return array;
	}

	private UIRankBuffShowItem GetItem(int level)
	{
		UIRankBuffShowItem[] componentsInChildren = transform.GetComponentsInChildren<UIRankBuffShowItem>(includeInactive: true);
		foreach (UIRankBuffShowItem uIRankBuffShowItem in componentsInChildren)
		{
			if (!uIRankBuffShowItem.gameObject.activeSelf && uIRankBuffShowItem.level == level)
			{
				return uIRankBuffShowItem;
			}
		}
		UIRankBuffShowItem uIRankBuffShowItem2 = GLMisc.Clone(LevelItems[level - 1].transform, transform).gameObject.SafeAddComponent<UIRankBuffShowItem>();
		uIRankBuffShowItem2.level = level;
		return uIRankBuffShowItem2;
	}

	private void CheckLevelAndRemoveItem(int level)
	{
		if (level == 1)
		{
			int num = 0;
			int index = -1;
			for (int num2 = showList.Count - 1; num2 >= 0; num2--)
			{
				if (showList.get_Item(num2).level == 1)
				{
					num++;
					index = num2;
				}
			}
			if (num >= 2)
			{
				showList.get_Item(index).Hide();
				return;
			}
		}
		while (showList.Count >= 4)
		{
			for (int i = 0; i < showList.Count; i++)
			{
				if (showList.get_Item(i).level != 1)
				{
					showList.get_Item(i).Hide();
					return;
				}
			}
			if (showList.Count > 0)
			{
				showList.get_Item(0).Hide();
			}
		}
	}
}
