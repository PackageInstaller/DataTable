using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class PullToRefreshAndLoadMoreDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private ANJKIHNNMKL EMAPFDLLIGB;

	private ANJKIHNNMKL GNLOGIFCNCO;

	private float HODEPCMIEMF;

	private float FDEOIMHOGFH = 100f;

	private float COMKLGHNDAC = 100f;

	private int DELEBKBLLGM = 20;

	private Button OODDCKHDNDP;

	private Button DGOOCEAAMCP;

	private Button BFMHDFNLGEN;

	private InputField LHDPDKMEHLK;

	private InputField KGDPKHMHALM;

	private InputField KJGOFKLHHBN;

	private Button LOACCADJNCH;

	private void MBJDNMADLBE()
	{
		if (mLoopListView.OPDDMFMMOIB != 0 && GNLOGIFCNCO == ANJKIHNNMKL.WaitLoad)
		{
			GNLOGIFCNCO = ANJKIHNNMKL.None;
			mLoopListView.FHFAPLPACHG(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO + 2, HAGCBPBCANE: false);
			mLoopListView.KLIHPBHEEFL();
		}
	}

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = null;
		if (JFDBEBMJNEE == 0)
		{
			loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab0");
			PIGNEDJJIEG(loopListViewItem);
			return loopListViewItem;
		}
		if (JFDBEBMJNEE == DataSourceMgr.GMBACJEEACH.HKCELMFCHDO + 1)
		{
			loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
			KFNCOCBEALA(loopListViewItem);
			return loopListViewItem;
		}
		int num = JFDBEBMJNEE - 1;
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(num);
		if (mNBPLMIIKNL == null)
		{
			return null;
		}
		loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab2");
		ListItem2 component = loopListViewItem.GetComponent<ListItem2>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		if (JFDBEBMJNEE == DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
		{
			loopListViewItem.HHNFJCNFFPH = 0f;
		}
		component.AGBIEHDPONB(mNBPLMIIKNL, num);
		return loopListViewItem;
	}

	private void Start()
	{
		mLoopListView.HBHOBOKBGFC(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO + 2, EHDIKOPBBJD);
		mLoopListView.mOnDragingAction = JHHKBEGIHCL;
		mLoopListView.mOnEndDragAction = DIHJNMIPNJM;
		OODDCKHDNDP = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToButton").GetComponent<Button>();
		LHDPDKMEHLK = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputField").GetComponent<InputField>();
		OODDCKHDNDP.onClick.AddListener(NBFPIDJHHGA);
		LOACCADJNCH = GameObject.Find("ButtonPanel/BackButton").GetComponent<Button>();
		LOACCADJNCH.onClick.AddListener(KEMKJGFDHFA);
	}

	private void BNFNAAKGJOP()
	{
		if (mLoopListView.OPDDMFMMOIB != 0 && EMAPFDLLIGB == ANJKIHNNMKL.WaitLoad)
		{
			EMAPFDLLIGB = ANJKIHNNMKL.Loaded;
			HODEPCMIEMF = 0.7f;
			LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(0);
			if (!(loopListViewItem == null))
			{
				PIGNEDJJIEG(loopListViewItem);
				mLoopListView.KLIHPBHEEFL();
			}
		}
	}

	private void DIHJNMIPNJM()
	{
		OJLNLHIFENC();
		JFCDGIOLMMN();
	}

	private void LPKNPPMEJCD()
	{
		if (mLoopListView.OPDDMFMMOIB == 0 || (EMAPFDLLIGB != ANJKIHNNMKL.None && EMAPFDLLIGB != ANJKIHNNMKL.WaitRelease))
		{
			return;
		}
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(0);
		if (loopListViewItem == null)
		{
			return;
		}
		if (mLoopListView.JCDPLPCPPDA.content.anchoredPosition3D.y < 0f - FDEOIMHOGFH)
		{
			if (EMAPFDLLIGB == ANJKIHNNMKL.None)
			{
				EMAPFDLLIGB = ANJKIHNNMKL.WaitRelease;
				PIGNEDJJIEG(loopListViewItem);
				loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, FDEOIMHOGFH, 0f);
			}
		}
		else if (EMAPFDLLIGB == ANJKIHNNMKL.WaitRelease)
		{
			EMAPFDLLIGB = ANJKIHNNMKL.None;
			PIGNEDJJIEG(loopListViewItem);
			loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, 0f, 0f);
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

	private void JFCDGIOLMMN()
	{
		if (mLoopListView.OPDDMFMMOIB == 0 || (GNLOGIFCNCO != ANJKIHNNMKL.None && GNLOGIFCNCO != ANJKIHNNMKL.WaitRelease))
		{
			return;
		}
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO + 1);
		if (!(loopListViewItem == null))
		{
			mLoopListView.BCHFPAIGGDC(loopListViewItem.CKBCDPFIMLH);
			if (GNLOGIFCNCO == ANJKIHNNMKL.WaitRelease)
			{
				GNLOGIFCNCO = ANJKIHNNMKL.WaitLoad;
				KFNCOCBEALA(loopListViewItem);
				DataSourceMgr.GMBACJEEACH.BBACOEICAJE(DELEBKBLLGM, MBJDNMADLBE);
			}
		}
	}

	private void JHHKBEGIHCL()
	{
		LPKNPPMEJCD();
		EBIDPNNIHJF();
	}

	private void KFNCOCBEALA(LoopListViewItem2 OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		ListItem0 component = OIAPNLFMIFI.GetComponent<ListItem0>();
		if (!(component == null))
		{
			if (GNLOGIFCNCO == ANJKIHNNMKL.None)
			{
				component.mRoot.SetActive(value: false);
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
			}
			else if (GNLOGIFCNCO == ANJKIHNNMKL.WaitRelease)
			{
				component.mRoot.SetActive(value: true);
				component.mText.text = "Release to Load More";
				component.mArrow.SetActive(value: true);
				component.mWaitingIcon.SetActive(value: false);
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, COMKLGHNDAC);
			}
			else if (GNLOGIFCNCO == ANJKIHNNMKL.WaitLoad)
			{
				component.mRoot.SetActive(value: true);
				component.mArrow.SetActive(value: false);
				component.mWaitingIcon.SetActive(value: true);
				component.mText.text = "Loading ...";
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, COMKLGHNDAC);
			}
		}
	}

	private void PIGNEDJJIEG(LoopListViewItem2 OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		ListItem0 component = OIAPNLFMIFI.GetComponent<ListItem0>();
		if (!(component == null))
		{
			if (EMAPFDLLIGB == ANJKIHNNMKL.None)
			{
				component.mRoot.SetActive(value: false);
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
			}
			else if (EMAPFDLLIGB == ANJKIHNNMKL.WaitRelease)
			{
				component.mRoot.SetActive(value: true);
				component.mText.text = "Release to Refresh";
				component.mArrow.SetActive(value: true);
				component.mWaitingIcon.SetActive(value: false);
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, FDEOIMHOGFH);
			}
			else if (EMAPFDLLIGB == ANJKIHNNMKL.WaitLoad)
			{
				component.mRoot.SetActive(value: true);
				component.mArrow.SetActive(value: false);
				component.mWaitingIcon.SetActive(value: true);
				component.mText.text = "Loading ...";
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, FDEOIMHOGFH);
			}
			else if (EMAPFDLLIGB == ANJKIHNNMKL.Loaded)
			{
				component.mRoot.SetActive(value: true);
				component.mArrow.SetActive(value: false);
				component.mWaitingIcon.SetActive(value: false);
				component.mText.text = "Refreshed Success";
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, FDEOIMHOGFH);
			}
		}
	}

	private void OJLNLHIFENC()
	{
		if (mLoopListView.OPDDMFMMOIB == 0 || (EMAPFDLLIGB != ANJKIHNNMKL.None && EMAPFDLLIGB != ANJKIHNNMKL.WaitRelease))
		{
			return;
		}
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(0);
		if (!(loopListViewItem == null))
		{
			mLoopListView.BCHFPAIGGDC(loopListViewItem.CKBCDPFIMLH);
			if (EMAPFDLLIGB == ANJKIHNNMKL.WaitRelease)
			{
				EMAPFDLLIGB = ANJKIHNNMKL.WaitLoad;
				PIGNEDJJIEG(loopListViewItem);
				DataSourceMgr.GMBACJEEACH.FIFGJCGKJKM(BNFNAAKGJOP);
			}
		}
	}

	private void EBIDPNNIHJF()
	{
		if (mLoopListView.OPDDMFMMOIB == 0 || (GNLOGIFCNCO != ANJKIHNNMKL.None && GNLOGIFCNCO != ANJKIHNNMKL.WaitRelease))
		{
			return;
		}
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO + 1);
		if (loopListViewItem == null)
		{
			return;
		}
		LoopListViewItem2 loopListViewItem2 = mLoopListView.HLGHJGFADJB(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO);
		if (loopListViewItem2 == null)
		{
			return;
		}
		if (mLoopListView.HKHKMNFAEMB(loopListViewItem2).y + mLoopListView.FCBAPBJEOMG >= COMKLGHNDAC)
		{
			if (GNLOGIFCNCO == ANJKIHNNMKL.None)
			{
				GNLOGIFCNCO = ANJKIHNNMKL.WaitRelease;
				KFNCOCBEALA(loopListViewItem);
			}
		}
		else if (GNLOGIFCNCO == ANJKIHNNMKL.WaitRelease)
		{
			GNLOGIFCNCO = ANJKIHNNMKL.None;
			KFNCOCBEALA(loopListViewItem);
		}
	}

	private void Update()
	{
		if (mLoopListView.OPDDMFMMOIB == 0 || EMAPFDLLIGB != ANJKIHNNMKL.Loaded)
		{
			return;
		}
		HODEPCMIEMF -= Time.deltaTime;
		if (HODEPCMIEMF <= 0f)
		{
			EMAPFDLLIGB = ANJKIHNNMKL.None;
			LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(0);
			if (!(loopListViewItem == null))
			{
				PIGNEDJJIEG(loopListViewItem);
				loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, 0f - FDEOIMHOGFH, 0f);
				mLoopListView.BCHFPAIGGDC(0);
			}
		}
	}

	private void NBFPIDJHHGA()
	{
		int result = 0;
		if (int.TryParse(LHDPDKMEHLK.text, out result) && result >= 0)
		{
			result++;
			mLoopListView.NEAGEGMOMMB(result, 0f);
		}
	}
}
