using UnityEngine;

namespace SuperScrollView;

public class GridViewSampleDemo : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private const int FNAIIFEOKBB = 3;

	private int GBIIJKFIOHC = 100;

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int BECGCGLLFNG)
	{
		if (BECGCGLLFNG < 0)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("RowPrefab");
		ListItem15 component = loopListViewItem.GetComponent<ListItem15>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		for (int i = 0; i < 3; i++)
		{
			int num = BECGCGLLFNG * 3 + i;
			if (num >= GBIIJKFIOHC)
			{
				component.mItemList.get_Item(i).gameObject.SetActive(value: false);
				continue;
			}
			component.mItemList.get_Item(i).gameObject.SetActive(value: true);
			component.mItemList.get_Item(i).mNameText.text = "Item" + num;
		}
		return loopListViewItem;
	}

	private void Start()
	{
		int num = GBIIJKFIOHC / 3;
		if (GBIIJKFIOHC % 3 > 0)
		{
			num++;
		}
		mLoopListView.HBHOBOKBGFC(num, EHDIKOPBBJD);
	}
}
