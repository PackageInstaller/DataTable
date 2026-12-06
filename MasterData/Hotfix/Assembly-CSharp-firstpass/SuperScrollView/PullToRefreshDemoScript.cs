using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class PullToRefreshDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private ANJKIHNNMKL HDPNBEMMJKC;

	private float HODEPCMIEMF;

	private float GDCPJGGGBHB = 100f;

	private Button OODDCKHDNDP;

	private Button DGOOCEAAMCP;

	private Button BFMHDFNLGEN;

	private InputField LHDPDKMEHLK;

	private InputField KGDPKHMHALM;

	private InputField KJGOFKLHHBN;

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
				component.mText.text = "Release to Refresh";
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
			else if (HDPNBEMMJKC == ANJKIHNNMKL.Loaded)
			{
				component.mRoot.SetActive(value: true);
				component.mArrow.SetActive(value: false);
				component.mWaitingIcon.SetActive(value: false);
				component.mText.text = "Refreshed Success";
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, GDCPJGGGBHB);
			}
		}
	}

	private void JHHKBEGIHCL()
	{
		if (mLoopListView.OPDDMFMMOIB == 0 || (HDPNBEMMJKC != ANJKIHNNMKL.None && HDPNBEMMJKC != ANJKIHNNMKL.WaitRelease))
		{
			return;
		}
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(0);
		if (loopListViewItem == null)
		{
			return;
		}
		if (mLoopListView.JCDPLPCPPDA.content.anchoredPosition3D.y < 0f - GDCPJGGGBHB)
		{
			if (HDPNBEMMJKC == ANJKIHNNMKL.None)
			{
				HDPNBEMMJKC = ANJKIHNNMKL.WaitRelease;
				KNDCMBOMFNP(loopListViewItem);
				loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, GDCPJGGGBHB, 0f);
			}
		}
		else if (HDPNBEMMJKC == ANJKIHNNMKL.WaitRelease)
		{
			HDPNBEMMJKC = ANJKIHNNMKL.None;
			KNDCMBOMFNP(loopListViewItem);
			loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, 0f, 0f);
		}
	}

	private void Start()
	{
		mLoopListView.HBHOBOKBGFC(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO + 1, EHDIKOPBBJD);
		mLoopListView.mOnBeginDragAction = BONEDDNPILJ;
		mLoopListView.mOnDragingAction = JHHKBEGIHCL;
		mLoopListView.mOnEndDragAction = DIHJNMIPNJM;
		BFMHDFNLGEN = GameObject.Find("ButtonPanel/buttonGroup1/SetCountButton").GetComponent<Button>();
		OODDCKHDNDP = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToButton").GetComponent<Button>();
		DGOOCEAAMCP = GameObject.Find("ButtonPanel/buttonGroup3/AddItemButton").GetComponent<Button>();
		KJGOFKLHHBN = GameObject.Find("ButtonPanel/buttonGroup1/SetCountInputField").GetComponent<InputField>();
		LHDPDKMEHLK = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputField").GetComponent<InputField>();
		KGDPKHMHALM = GameObject.Find("ButtonPanel/buttonGroup3/AddItemInputField").GetComponent<InputField>();
		OODDCKHDNDP.onClick.AddListener(NBFPIDJHHGA);
		DGOOCEAAMCP.onClick.AddListener(IMLFHMBNBOJ);
		BFMHDFNLGEN.onClick.AddListener(BJFJAANHKHG);
		LOACCADJNCH = GameObject.Find("ButtonPanel/BackButton").GetComponent<Button>();
		LOACCADJNCH.onClick.AddListener(KEMKJGFDHFA);
	}

	private void IMLFHMBNBOJ()
	{
		if (mLoopListView.OKNMDDOCCPI < 0)
		{
			return;
		}
		int result = 0;
		if (int.TryParse(KGDPKHMHALM.text, out result))
		{
			result = mLoopListView.OKNMDDOCCPI + result;
			if (result >= 0 && result <= DataSourceMgr.GMBACJEEACH.HKCELMFCHDO + 1)
			{
				mLoopListView.FHFAPLPACHG(result, HAGCBPBCANE: false);
			}
		}
	}

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE > DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = null;
		if (JFDBEBMJNEE == 0)
		{
			loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab0");
			KNDCMBOMFNP(loopListViewItem);
			return loopListViewItem;
		}
		int num = JFDBEBMJNEE - 1;
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(num);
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
		component.AGBIEHDPONB(mNBPLMIIKNL, num);
		return loopListViewItem;
	}

	private void BNFNAAKGJOP()
	{
		if (mLoopListView.OPDDMFMMOIB != 0 && HDPNBEMMJKC == ANJKIHNNMKL.WaitLoad)
		{
			HDPNBEMMJKC = ANJKIHNNMKL.Loaded;
			HODEPCMIEMF = 0.7f;
			LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(0);
			if (!(loopListViewItem == null))
			{
				KNDCMBOMFNP(loopListViewItem);
				mLoopListView.KLIHPBHEEFL();
			}
		}
	}

	private void Update()
	{
		if (mLoopListView.OPDDMFMMOIB == 0 || HDPNBEMMJKC != ANJKIHNNMKL.Loaded)
		{
			return;
		}
		HODEPCMIEMF -= Time.deltaTime;
		if (HODEPCMIEMF <= 0f)
		{
			HDPNBEMMJKC = ANJKIHNNMKL.None;
			LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(0);
			if (!(loopListViewItem == null))
			{
				KNDCMBOMFNP(loopListViewItem);
				loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, 0f - GDCPJGGGBHB, 0f);
				mLoopListView.BCHFPAIGGDC(0);
			}
		}
	}

	private void DIHJNMIPNJM()
	{
		if (mLoopListView.OPDDMFMMOIB == 0 || (HDPNBEMMJKC != ANJKIHNNMKL.None && HDPNBEMMJKC != ANJKIHNNMKL.WaitRelease))
		{
			return;
		}
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(0);
		if (!(loopListViewItem == null))
		{
			mLoopListView.BCHFPAIGGDC(loopListViewItem.CKBCDPFIMLH);
			if (HDPNBEMMJKC == ANJKIHNNMKL.WaitRelease)
			{
				HDPNBEMMJKC = ANJKIHNNMKL.WaitLoad;
				KNDCMBOMFNP(loopListViewItem);
				DataSourceMgr.GMBACJEEACH.FIFGJCGKJKM(BNFNAAKGJOP);
			}
		}
	}

	private void BONEDDNPILJ()
	{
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

	private void BJFJAANHKHG()
	{
		int result = 0;
		if (int.TryParse(KJGOFKLHHBN.text, out result) && result >= 0 && result <= DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
		{
			result++;
			mLoopListView.FHFAPLPACHG(result, HAGCBPBCANE: false);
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
