using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SuperScrollView;

internal class MenuSceneScript : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class GPMKIHCEGNN
	{
		public FFEOIOLPPAJ info;

		public GPMKIHCEGNN()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal void MMIMFGLCJIP()
		{
			SceneManager.LoadScene(info.INHNGJCLMML);
		}
	}

	public Transform mButtonPanelTf;

	private FFEOIOLPPAJ[] OFAACFEHIGA = new FFEOIOLPPAJ[18]
	{
		new FFEOIOLPPAJ("Staggered GridView1", "StaggeredGridView_TopToBottom"),
		new FFEOIOLPPAJ("Staggered GridView2", "StaggeredGridView_LeftToRight"),
		new FFEOIOLPPAJ("Chat Message List", "ChatMsgListViewDemo"),
		new FFEOIOLPPAJ("Horizontal Gallery", "HorizontalGalleryDemo"),
		new FFEOIOLPPAJ("Vertical Gallery", "VerticalGalleryDemo"),
		new FFEOIOLPPAJ("GridView", "GridView_TopLeftToBottomRight"),
		new FFEOIOLPPAJ("PageView", "PageViewDemo"),
		new FFEOIOLPPAJ("TreeView", "TreeViewDemo"),
		new FFEOIOLPPAJ("Spin Date Picker", "SpinDatePickerDemo"),
		new FFEOIOLPPAJ("Pull Down To Refresh", "PullAndRefreshDemo"),
		new FFEOIOLPPAJ("TreeView\nWith Sticky Head", "TreeViewWithStickyHeadDemo"),
		new FFEOIOLPPAJ("Change Item Height", "ChangeItemHeightDemo"),
		new FFEOIOLPPAJ("Pull Up To Load More", "PullAndLoadMoreDemo"),
		new FFEOIOLPPAJ("Click Load More", "ClickAndLoadMoreDemo"),
		new FFEOIOLPPAJ("Select And Delete", "DeleteItemDemo"),
		new FFEOIOLPPAJ("GridView Select Delete ", "GridViewDeleteItemDemo"),
		new FFEOIOLPPAJ("Responsive GridView", "ResponsiveGridViewDemo"),
		new FFEOIOLPPAJ("TreeView\nWith Children Indent", "TreeViewWithChildrenIndentDemo")
	};

	private void Start()
	{
		LOCHEHCOEKO();
		int childCount = mButtonPanelTf.childCount;
		int num = OFAACFEHIGA.Length;
		for (int i = 0; i < childCount; i++)
		{
			GPMKIHCEGNN CS_0024_003C_003E8__locals3 = new GPMKIHCEGNN();
			if (i >= num)
			{
				mButtonPanelTf.GetChild(i).gameObject.SetActive(value: false);
				continue;
			}
			mButtonPanelTf.GetChild(i).gameObject.SetActive(value: true);
			CS_0024_003C_003E8__locals3.info = OFAACFEHIGA[i];
			Button component = mButtonPanelTf.GetChild(i).GetComponent<Button>();
			component.onClick.AddListener(() =>
			{
				SceneManager.LoadScene(CS_0024_003C_003E8__locals3.info.INHNGJCLMML);
			});
			component.transform.Find("Text").GetComponent<Text>().text = CS_0024_003C_003E8__locals3.info.IELMFHBLJPM;
		}
	}

	private void LOCHEHCOEKO()
	{
		if (!(Object.FindObjectOfType<FPSDisplay>() != null))
		{
			GameObject gameObject = new GameObject();
			gameObject.name = "FPSDisplay";
			gameObject.AddComponent<FPSDisplay>();
			Object.DontDestroyOnLoad(gameObject);
		}
	}
}
