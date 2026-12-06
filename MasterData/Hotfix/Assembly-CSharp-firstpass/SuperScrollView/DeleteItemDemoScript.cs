using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class DeleteItemDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	public Button mSelectAllButton;

	public Button mCancelAllButton;

	public Button mDeleteButton;

	public Button mBackButton;

	private void Start()
	{
		mLoopListView.HBHOBOKBGFC(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO, EHDIKOPBBJD);
		mSelectAllButton.onClick.AddListener(JLPIOEHBOBE);
		mCancelAllButton.onClick.AddListener(IKEPOMPANBB);
		mDeleteButton.onClick.AddListener(KCLAEBBFKLB);
		mBackButton.onClick.AddListener(KEMKJGFDHFA);
	}

	private void JLPIOEHBOBE()
	{
		DataSourceMgr.GMBACJEEACH.FCKMNGJCEGC();
		mLoopListView.KLIHPBHEEFL();
	}

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
		{
			return null;
		}
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(JFDBEBMJNEE);
		if (mNBPLMIIKNL == null)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
		ListItem3 component = loopListViewItem.GetComponent<ListItem3>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		component.AGBIEHDPONB(mNBPLMIIKNL, JFDBEBMJNEE);
		return loopListViewItem;
	}

	private void KEMKJGFDHFA()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 123 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void KCLAEBBFKLB()
	{
		if (DataSourceMgr.GMBACJEEACH.MCJEMHDEFLI())
		{
			mLoopListView.FHFAPLPACHG(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO, HAGCBPBCANE: false);
			mLoopListView.KLIHPBHEEFL();
		}
	}

	private void IKEPOMPANBB()
	{
		DataSourceMgr.GMBACJEEACH.PLEDCHMGICN();
		mLoopListView.KLIHPBHEEFL();
	}
}
