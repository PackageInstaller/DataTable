using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiCategoryGridPage")]
public class UguiCategoryGridPage : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public Action<UguiCategoryGridPage> OpenCurrentCategory;

		public UguiCategoryGridPage _003C_003E4__this;

		public _003C_003Ec__DisplayClass9_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CInit_003Eb__0(int index)
		{
			OpenCurrentCategory(_003C_003E4__this);
		}
	}

	public UguiGridPage gridPage;

	public UguiToggleGroupIndexed categoryToggleGroup;

	public UguiAlignGroup categoryAlignGroup;

	public GameObject categoryPrefab;

	public List<Sprite> buttonSpriteList;

	private string[] categoryList;

	public string CurrentCategory
	{
		get
		{
			if (categoryList == null)
			{
				return "";
			}
			if (categoryToggleGroup.CurrentIndex >= categoryList.Length)
			{
				return "";
			}
			return categoryList[categoryToggleGroup.CurrentIndex];
		}
	}

	public void Clear()
	{
		categoryToggleGroup.ClearToggles();
		categoryAlignGroup.DestroyAllChildren();
		gridPage.ClearItems();
	}

	public void Init(string[] categoryList, Action<UguiCategoryGridPage> OpenCurrentCategory)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals5.OpenCurrentCategory = OpenCurrentCategory;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		this.categoryList = categoryList;
		categoryToggleGroup.ClearToggles();
		categoryAlignGroup.DestroyAllChildren();
		if (categoryList.Length > 1)
		{
			foreach (GameObject item in categoryAlignGroup.AddChildrenFromPrefab(categoryList.Length, categoryPrefab, CreateTabButton))
			{
				categoryToggleGroup.Add(item.GetComponent<Toggle>());
			}
			categoryToggleGroup.CurrentIndex = 0;
		}
		categoryToggleGroup.OnValueChanged.AddListener((int index) =>
		{
			CS_0024_003C_003E8__locals5.OpenCurrentCategory(CS_0024_003C_003E8__locals5._003C_003E4__this);
		});
		CS_0024_003C_003E8__locals5.OpenCurrentCategory(this);
	}

	private void CreateTabButton(GameObject go, int index)
	{
		Text componentInChildren = go.GetComponentInChildren<Text>();
		if ((bool)componentInChildren && index < categoryList.Length)
		{
			componentInChildren.text = categoryList[index];
		}
		Image componentInChildren2 = go.GetComponentInChildren<Image>();
		if ((bool)componentInChildren2 && index < buttonSpriteList.Count)
		{
			componentInChildren2.sprite = buttonSpriteList.get_Item(index);
		}
	}

	public void OpenCurrentCategory(int itemCount, Action<GameObject, int> CreateItem)
	{
		gridPage.Init(itemCount, CreateItem);
		gridPage.CreateItems(0);
	}

	public UguiCategoryGridPage()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
