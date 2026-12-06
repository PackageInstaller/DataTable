using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ClickAndLoadMoreDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private ANJKIHNNMKL HDPNBEMMJKC;

	private int DELEBKBLLGM = 20;

	private Button OODDCKHDNDP;

	private InputField LHDPDKMEHLK;

	private Button LOACCADJNCH;

	private void MNHFCFMCOMI()
	{
		if (mLoopListView.OPDDMFMMOIB != 0 && HDPNBEMMJKC == ANJKIHNNMKL.None)
		{
			LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO);
			if (!(loopListViewItem == null))
			{
				HDPNBEMMJKC = ANJKIHNNMKL.WaitLoad;
				KNDCMBOMFNP(loopListViewItem);
				DataSourceMgr.GMBACJEEACH.BBACOEICAJE(DELEBKBLLGM, MBJDNMADLBE);
			}
		}
	}

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = null;
		if (JFDBEBMJNEE == DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
		{
			loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab0");
			if (!loopListViewItem.LNNPDIMKPEC)
			{
				loopListViewItem.LNNPDIMKPEC = true;
				loopListViewItem.GetComponent<ListItem11>().mRootButton.onClick.AddListener(MNHFCFMCOMI);
			}
			KNDCMBOMFNP(loopListViewItem);
			return loopListViewItem;
		}
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(JFDBEBMJNEE);
		if (mNBPLMIIKNL == null)
		{
			return null;
		}
		loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
		ListItem2 component = loopListViewItem.GetComponent<ListItem2>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		component.AGBIEHDPONB(mNBPLMIIKNL, JFDBEBMJNEE);
		return loopListViewItem;
	}

	private void Start()
	{
		mLoopListView.HBHOBOKBGFC(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO + 1, EHDIKOPBBJD);
		OODDCKHDNDP = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToButton").GetComponent<Button>();
		LHDPDKMEHLK = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputField").GetComponent<InputField>();
		OODDCKHDNDP.onClick.AddListener(NBFPIDJHHGA);
		LOACCADJNCH = GameObject.Find("ButtonPanel/BackButton").GetComponent<Button>();
		LOACCADJNCH.onClick.AddListener(KEMKJGFDHFA);
	}

	private void MBJDNMADLBE()
	{
		if (mLoopListView.OPDDMFMMOIB != 0 && HDPNBEMMJKC == ANJKIHNNMKL.WaitLoad)
		{
			HDPNBEMMJKC = ANJKIHNNMKL.None;
			mLoopListView.FHFAPLPACHG(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO + 1, HAGCBPBCANE: false);
			mLoopListView.KLIHPBHEEFL();
		}
	}

	private void NBFPIDJHHGA()
	{
		int result = 0;
		if (int.TryParse(LHDPDKMEHLK.text, out result) && result >= 0)
		{
			mLoopListView.NEAGEGMOMMB(result, 0f);
		}
	}

	private void KNDCMBOMFNP(LoopListViewItem2 OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		ListItem11 component = OIAPNLFMIFI.GetComponent<ListItem11>();
		if (!(component == null))
		{
			if (HDPNBEMMJKC == ANJKIHNNMKL.None)
			{
				component.mText.text = "Click to Load More";
				component.mWaitingIcon.SetActive(value: false);
			}
			else if (HDPNBEMMJKC == ANJKIHNNMKL.WaitLoad)
			{
				component.mWaitingIcon.SetActive(value: true);
				component.mText.text = "Loading ...";
			}
		}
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
