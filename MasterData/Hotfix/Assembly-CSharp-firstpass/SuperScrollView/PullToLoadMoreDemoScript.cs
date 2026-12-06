using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class PullToLoadMoreDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private ANJKIHNNMKL HDPNBEMMJKC;

	private float GDCPJGGGBHB = 100f;

	private int DELEBKBLLGM = 20;

	private Button OODDCKHDNDP;

	private InputField LHDPDKMEHLK;

	private Button LOACCADJNCH;

	private void KNDCMBOMFNP(LoopListViewItem2 OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		ListItem0 component = OIAPNLFMIFI.GetComponent<ListItem0>();
		if (!(component == null))
		{
			if (HDPNBEMMJKC == ANJKIHNNMKL.None)
			{
				component.mRoot.SetActive(value: false);
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
			}
			else if (HDPNBEMMJKC == ANJKIHNNMKL.WaitRelease)
			{
				component.mRoot.SetActive(value: true);
				component.mText.text = "Release to Load More";
				component.mArrow.SetActive(value: true);
				component.mWaitingIcon.SetActive(value: false);
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, GDCPJGGGBHB);
			}
			else if (HDPNBEMMJKC == ANJKIHNNMKL.WaitLoad)
			{
				component.mRoot.SetActive(value: true);
				component.mArrow.SetActive(value: false);
				component.mWaitingIcon.SetActive(value: true);
				component.mText.text = "Loading ...";
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, GDCPJGGGBHB);
			}
		}
	}

	private void Start()
	{
		mLoopListView.HBHOBOKBGFC(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO + 1, EHDIKOPBBJD);
		mLoopListView.mOnBeginDragAction = BONEDDNPILJ;
		mLoopListView.mOnDragingAction = JHHKBEGIHCL;
		mLoopListView.mOnEndDragAction = DIHJNMIPNJM;
		OODDCKHDNDP = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToButton").GetComponent<Button>();
		LHDPDKMEHLK = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputField").GetComponent<InputField>();
		OODDCKHDNDP.onClick.AddListener(NBFPIDJHHGA);
		LOACCADJNCH = GameObject.Find("ButtonPanel/BackButton").GetComponent<Button>();
		LOACCADJNCH.onClick.AddListener(KEMKJGFDHFA);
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

	private void MBJDNMADLBE()
	{
		if (mLoopListView.OPDDMFMMOIB != 0 && HDPNBEMMJKC == ANJKIHNNMKL.WaitLoad)
		{
			HDPNBEMMJKC = ANJKIHNNMKL.None;
			mLoopListView.FHFAPLPACHG(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO + 1, HAGCBPBCANE: false);
			mLoopListView.KLIHPBHEEFL();
		}
	}

	private void BONEDDNPILJ()
	{
	}

	private void DIHJNMIPNJM()
	{
		if (mLoopListView.OPDDMFMMOIB == 0 || (HDPNBEMMJKC != ANJKIHNNMKL.None && HDPNBEMMJKC != ANJKIHNNMKL.WaitRelease))
		{
			return;
		}
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO);
		if (!(loopListViewItem == null))
		{
			mLoopListView.BCHFPAIGGDC(loopListViewItem.CKBCDPFIMLH);
			if (HDPNBEMMJKC == ANJKIHNNMKL.WaitRelease)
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
		if (JFDBEBMJNEE == DataSourceMgr.GMBACJEEACH.HKCELMFCHDO - 1)
		{
			loopListViewItem.HHNFJCNFFPH = 0f;
		}
		component.AGBIEHDPONB(mNBPLMIIKNL, JFDBEBMJNEE);
		return loopListViewItem;
	}

	private void JHHKBEGIHCL()
	{
		if (mLoopListView.OPDDMFMMOIB == 0 || (HDPNBEMMJKC != ANJKIHNNMKL.None && HDPNBEMMJKC != ANJKIHNNMKL.WaitRelease))
		{
			return;
		}
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO);
		if (loopListViewItem == null)
		{
			return;
		}
		LoopListViewItem2 loopListViewItem2 = mLoopListView.HLGHJGFADJB(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO - 1);
		if (loopListViewItem2 == null)
		{
			return;
		}
		if (mLoopListView.HKHKMNFAEMB(loopListViewItem2).y + mLoopListView.FCBAPBJEOMG >= GDCPJGGGBHB)
		{
			if (HDPNBEMMJKC == ANJKIHNNMKL.None)
			{
				HDPNBEMMJKC = ANJKIHNNMKL.WaitRelease;
				KNDCMBOMFNP(loopListViewItem);
			}
		}
		else if (HDPNBEMMJKC == ANJKIHNNMKL.WaitRelease)
		{
			HDPNBEMMJKC = ANJKIHNNMKL.None;
			KNDCMBOMFNP(loopListViewItem);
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
}
