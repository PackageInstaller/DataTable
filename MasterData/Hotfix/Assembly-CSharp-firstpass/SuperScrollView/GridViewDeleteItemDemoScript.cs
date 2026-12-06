using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class GridViewDeleteItemDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	public Button mSelectAllButton;

	public Button mCancelAllButton;

	public Button mDeleteButton;

	public Button mBackButton;

	private const int FNAIIFEOKBB = 3;

	private int KCGCNLOKHOJ;

	private void HHLGLFMDPHI(int CCFNJIAIHMB)
	{
		KCGCNLOKHOJ = CCFNJIAIHMB;
		if (KCGCNLOKHOJ < 0)
		{
			KCGCNLOKHOJ = 0;
		}
		if (KCGCNLOKHOJ > DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
		{
			KCGCNLOKHOJ = DataSourceMgr.GMBACJEEACH.HKCELMFCHDO;
		}
		int num = KCGCNLOKHOJ / 3;
		if (KCGCNLOKHOJ % 3 > 0)
		{
			num++;
		}
		mLoopListView.FHFAPLPACHG(num, HAGCBPBCANE: false);
		mLoopListView.KLIHPBHEEFL();
	}

	private void IKEPOMPANBB()
	{
		DataSourceMgr.GMBACJEEACH.PLEDCHMGICN();
		mLoopListView.KLIHPBHEEFL();
	}

	private void JLPIOEHBOBE()
	{
		DataSourceMgr.GMBACJEEACH.FCKMNGJCEGC();
		mLoopListView.KLIHPBHEEFL();
	}

	private void Start()
	{
		KCGCNLOKHOJ = DataSourceMgr.GMBACJEEACH.HKCELMFCHDO;
		int num = KCGCNLOKHOJ / 3;
		if (KCGCNLOKHOJ % 3 > 0)
		{
			num++;
		}
		mLoopListView.HBHOBOKBGFC(num, EHDIKOPBBJD);
		mBackButton.onClick.AddListener(KEMKJGFDHFA);
		mSelectAllButton.onClick.AddListener(JLPIOEHBOBE);
		mCancelAllButton.onClick.AddListener(IKEPOMPANBB);
		mDeleteButton.onClick.AddListener(KCLAEBBFKLB);
	}

	private void KCLAEBBFKLB()
	{
		if (DataSourceMgr.GMBACJEEACH.MCJEMHDEFLI())
		{
			HHLGLFMDPHI(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO);
		}
	}

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
		ListItem10 component = loopListViewItem.GetComponent<ListItem10>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		for (int i = 0; i < 3; i++)
		{
			int num = JFDBEBMJNEE * 3 + i;
			if (num >= KCGCNLOKHOJ)
			{
				component.mItemList[i].gameObject.SetActive(value: false);
				continue;
			}
			MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(num);
			if (mNBPLMIIKNL != null)
			{
				component.mItemList[i].gameObject.SetActive(value: true);
				component.mItemList[i].AGBIEHDPONB(mNBPLMIIKNL, num);
			}
			else
			{
				component.mItemList[i].gameObject.SetActive(value: false);
			}
		}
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
}
