using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ResponsiveGridViewDemoScript2 : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private ANJKIHNNMKL EMAPFDLLIGB;

	private ANJKIHNNMKL GNLOGIFCNCO;

	private float HODEPCMIEMF;

	private float FDEOIMHOGFH = 100f;

	private float COMKLGHNDAC = 100f;

	private int DELEBKBLLGM = 20;

	private Button OODDCKHDNDP;

	private InputField LHDPDKMEHLK;

	private Button LOACCADJNCH;

	private int FNAIIFEOKBB = 3;

	public DragChangSizeScript mDragChangSizeScript;

	private void MBJDNMADLBE()
	{
		if (mLoopListView.OPDDMFMMOIB != 0 && GNLOGIFCNCO == ANJKIHNNMKL.WaitLoad)
		{
			GNLOGIFCNCO = ANJKIHNNMKL.None;
			mLoopListView.FHFAPLPACHG(MFEHFDMLHCO() + 2, HAGCBPBCANE: false);
			mLoopListView.KLIHPBHEEFL();
		}
	}

	private int MFEHFDMLHCO()
	{
		int num = DataSourceMgr.GMBACJEEACH.HKCELMFCHDO / FNAIIFEOKBB;
		if (DataSourceMgr.GMBACJEEACH.HKCELMFCHDO % FNAIIFEOKBB > 0)
		{
			num++;
		}
		return num;
	}

	private void PIGNEDJJIEG(LoopListViewItem2 OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, mLoopListView.OOLJNABNOPN);
		ListItem17 component = OIAPNLFMIFI.GetComponent<ListItem17>();
		if (!(component == null))
		{
			if (EMAPFDLLIGB == ANJKIHNNMKL.None)
			{
				component.mRoot1.SetActive(value: false);
				component.mRoot.SetActive(value: false);
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
			}
			else if (EMAPFDLLIGB == ANJKIHNNMKL.WaitContinureDrag)
			{
				component.mRoot1.SetActive(value: true);
				component.mRoot.SetActive(value: false);
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
			}
			else if (EMAPFDLLIGB == ANJKIHNNMKL.WaitRelease)
			{
				component.mRoot1.SetActive(value: false);
				component.mRoot.SetActive(value: true);
				component.mText.text = "Release to Refresh";
				component.mArrow.SetActive(value: true);
				component.mWaitingIcon.SetActive(value: false);
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, FDEOIMHOGFH);
			}
			else if (EMAPFDLLIGB == ANJKIHNNMKL.WaitLoad)
			{
				component.mRoot1.SetActive(value: false);
				component.mRoot.SetActive(value: true);
				component.mArrow.SetActive(value: false);
				component.mWaitingIcon.SetActive(value: true);
				component.mText.text = "Loading ...";
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, FDEOIMHOGFH);
			}
			else if (EMAPFDLLIGB == ANJKIHNNMKL.Loaded)
			{
				component.mRoot1.SetActive(value: false);
				component.mRoot.SetActive(value: true);
				component.mArrow.SetActive(value: false);
				component.mWaitingIcon.SetActive(value: false);
				component.mText.text = "Refreshed Success";
				OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, FDEOIMHOGFH);
			}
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

	private void JHHKBEGIHCL()
	{
		LPKNPPMEJCD();
		EBIDPNNIHJF();
	}

	private void Start()
	{
		mLoopListView.HBHOBOKBGFC(MFEHFDMLHCO() + 2, EHDIKOPBBJD);
		mDragChangSizeScript.mOnDragEndAction = EBNKADOFONC;
		mLoopListView.mOnDragingAction = JHHKBEGIHCL;
		mLoopListView.mOnEndDragAction = DIHJNMIPNJM;
		EBNKADOFONC();
		OODDCKHDNDP = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToButton").GetComponent<Button>();
		LHDPDKMEHLK = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputField").GetComponent<InputField>();
		OODDCKHDNDP.onClick.AddListener(NBFPIDJHHGA);
		LOACCADJNCH = GameObject.Find("ButtonPanel/BackButton").GetComponent<Button>();
		LOACCADJNCH.onClick.AddListener(KEMKJGFDHFA);
	}

	private void OJLNLHIFENC()
	{
		if (mLoopListView.OPDDMFMMOIB == 0)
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
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(MFEHFDMLHCO() + 1);
		if (loopListViewItem == null)
		{
			return;
		}
		LoopListViewItem2 loopListViewItem2 = mLoopListView.HLGHJGFADJB(MFEHFDMLHCO());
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

	private void GOAJFMFPGBB()
	{
		GameObject mItemPrefab = mLoopListView.ANILOEHACNJ("ItemPrefab2").mItemPrefab;
		RectTransform component = mItemPrefab.GetComponent<RectTransform>();
		ListItem6 component2 = mItemPrefab.GetComponent<ListItem6>();
		float num = mLoopListView.OOLJNABNOPN;
		int count = component2.mItemList.Count;
		GameObject gameObject = component2.mItemList.get_Item(0).gameObject;
		float width = gameObject.GetComponent<RectTransform>().rect.width;
		int num2 = Mathf.FloorToInt(num / width);
		if (num2 == 0)
		{
			num2 = 1;
		}
		FNAIIFEOKBB = num2;
		float num3 = (num - width * (float)num2) / (float)(num2 + 1);
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
		if (num2 > count)
		{
			int num4 = num2 - count;
			for (int i = 0; i < num4; i++)
			{
				GameObject gameObject2 = Object.Instantiate(gameObject, Vector3.zero, Quaternion.identity, component);
				RectTransform component3 = gameObject2.GetComponent<RectTransform>();
				component3.localScale = Vector3.one;
				component3.anchoredPosition3D = Vector3.zero;
				component3.rotation = Quaternion.identity;
				ListItem5 component4 = gameObject2.GetComponent<ListItem5>();
				component2.mItemList.Add(component4);
			}
		}
		else if (num2 < count)
		{
			int num5 = count - num2;
			for (int j = 0; j < num5; j++)
			{
				ListItem5 listItem = component2.mItemList.get_Item(component2.mItemList.Count - 1);
				component2.mItemList.RemoveAt(component2.mItemList.Count - 1);
				Object.DestroyImmediate(listItem.gameObject);
			}
		}
		float num6 = num3;
		for (int k = 0; k < component2.mItemList.Count; k++)
		{
			component2.mItemList.get_Item(k).gameObject.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(num6, 0f, 0f);
			num6 = num6 + width + num3;
		}
		mLoopListView.NFHPHAFGGAL("ItemPrefab2");
	}

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int MBGNAOPMGKG)
	{
		if (MBGNAOPMGKG < 0)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = null;
		if (MBGNAOPMGKG == 0)
		{
			loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab0");
			PIGNEDJJIEG(loopListViewItem);
			return loopListViewItem;
		}
		if (MBGNAOPMGKG == MFEHFDMLHCO() + 1)
		{
			loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
			KFNCOCBEALA(loopListViewItem);
			return loopListViewItem;
		}
		int num = MBGNAOPMGKG - 1;
		loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab2");
		ListItem6 component = loopListViewItem.GetComponent<ListItem6>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		for (int i = 0; i < FNAIIFEOKBB; i++)
		{
			int num2 = num * FNAIIFEOKBB + i;
			if (num2 >= DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
			{
				component.mItemList.get_Item(i).gameObject.SetActive(value: false);
				continue;
			}
			MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(num2);
			if (mNBPLMIIKNL != null)
			{
				component.mItemList.get_Item(i).gameObject.SetActive(value: true);
				component.mItemList.get_Item(i).AGBIEHDPONB(mNBPLMIIKNL, num2);
			}
			else
			{
				component.mItemList.get_Item(i).gameObject.SetActive(value: false);
			}
		}
		return loopListViewItem;
	}

	private void EBNKADOFONC()
	{
		GOAJFMFPGBB();
		mLoopListView.FHFAPLPACHG(MFEHFDMLHCO() + 2, HAGCBPBCANE: false);
		mLoopListView.KLIHPBHEEFL();
	}

	private void NBFPIDJHHGA()
	{
		int result = 0;
		if (int.TryParse(LHDPDKMEHLK.text, out result))
		{
			if (result < 0)
			{
				result = 0;
			}
			result++;
			int num = result / FNAIIFEOKBB;
			if (result % FNAIIFEOKBB > 0)
			{
				num++;
			}
			if (num > 0)
			{
				num--;
			}
			num++;
			mLoopListView.NEAGEGMOMMB(num, 0f);
		}
	}

	private void LPKNPPMEJCD()
	{
		if (mLoopListView.OPDDMFMMOIB == 0 || (EMAPFDLLIGB != ANJKIHNNMKL.None && EMAPFDLLIGB != ANJKIHNNMKL.WaitRelease && EMAPFDLLIGB != ANJKIHNNMKL.WaitContinureDrag))
		{
			return;
		}
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(0);
		if (loopListViewItem == null)
		{
			return;
		}
		Vector3 anchoredPosition3D = mLoopListView.JCDPLPCPPDA.content.anchoredPosition3D;
		if (anchoredPosition3D.y >= 0f)
		{
			if (EMAPFDLLIGB == ANJKIHNNMKL.WaitContinureDrag)
			{
				EMAPFDLLIGB = ANJKIHNNMKL.None;
				PIGNEDJJIEG(loopListViewItem);
				loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, 0f, 0f);
			}
		}
		else if (anchoredPosition3D.y < 0f && anchoredPosition3D.y > 0f - FDEOIMHOGFH)
		{
			if (EMAPFDLLIGB == ANJKIHNNMKL.None || EMAPFDLLIGB == ANJKIHNNMKL.WaitRelease)
			{
				EMAPFDLLIGB = ANJKIHNNMKL.WaitContinureDrag;
				PIGNEDJJIEG(loopListViewItem);
				loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, 0f, 0f);
			}
		}
		else if (anchoredPosition3D.y <= 0f - FDEOIMHOGFH && EMAPFDLLIGB == ANJKIHNNMKL.WaitContinureDrag)
		{
			EMAPFDLLIGB = ANJKIHNNMKL.WaitRelease;
			PIGNEDJJIEG(loopListViewItem);
			loopListViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(0f, FDEOIMHOGFH, 0f);
		}
	}

	private void KFNCOCBEALA(LoopListViewItem2 OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		OIAPNLFMIFI.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, mLoopListView.OOLJNABNOPN);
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
		LoopListViewItem2 loopListViewItem = mLoopListView.HLGHJGFADJB(MFEHFDMLHCO() + 1);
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
}
