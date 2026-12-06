using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class TreeViewWithStickyHeadDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private Button OODDCKHDNDP;

	private Button LNNKCMHKMGI;

	private Button PBPIMFOCODO;

	private InputField OLFJPGAINGK;

	private InputField PECEBHAGOIC;

	private Button LOACCADJNCH;

	private Button PIIGKDPNFMK;

	private InputField PGODBMFHABJ;

	private InputField GJMJMECIKGF;

	private DMKNGPIFNNN PAEMPCELGIP = new DMKNGPIFNNN();

	public ListItem12 mStickeyHeadItem;

	private RectTransform EMGBAIBEDFB;

	private float KJENGJLDKBG = -1f;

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

	private void PCEHLJIJAIK(Vector2 HIBJHKBGELE)
	{
		LFBCHEEPDMA();
	}

	private void LFBCHEEPDMA()
	{
		bool activeSelf = mStickeyHeadItem.gameObject.activeSelf;
		int num = mLoopListView.OPDDMFMMOIB;
		if (num == 0)
		{
			if (activeSelf)
			{
				mStickeyHeadItem.gameObject.SetActive(value: false);
			}
			return;
		}
		LoopListViewItem2 loopListViewItem = mLoopListView.NJONHKLJOJP(0);
		Vector3 vector = mLoopListView.HKHKMNFAEMB(loopListViewItem, OCGHMIKPMEO.LeftTop);
		LoopListViewItem2 loopListViewItem2 = null;
		float y = vector.y;
		float num2 = y - loopListViewItem.HOPGCDGFGHA;
		int num3 = -1;
		if (y <= 0f)
		{
			if (activeSelf)
			{
				mStickeyHeadItem.gameObject.SetActive(value: false);
			}
			return;
		}
		if (num2 < 0f)
		{
			loopListViewItem2 = loopListViewItem;
			num3 = 0;
		}
		else
		{
			for (int i = 1; i < num; i++)
			{
				LoopListViewItem2 loopListViewItem3 = mLoopListView.LNJLCMNDCKA(i);
				float num4 = num2;
				num2 = num4 - loopListViewItem3.HOPGCDGFGHA;
				if (num4 >= 0f && num2 <= 0f)
				{
					loopListViewItem2 = loopListViewItem3;
					num3 = i;
					break;
				}
			}
		}
		if (loopListViewItem2 == null)
		{
			if (activeSelf)
			{
				mStickeyHeadItem.gameObject.SetActive(value: false);
			}
			return;
		}
		int num5 = loopListViewItem2.PEMGDDLJMHL;
		_ = loopListViewItem2.NOBIALNBAEN;
		OIKPKNOOFME oIKPKNOOFME = PAEMPCELGIP.PKDKPBBPOKG(num5);
		if (oIKPKNOOFME == null)
		{
			if (activeSelf)
			{
				mStickeyHeadItem.gameObject.SetActive(value: false);
			}
			return;
		}
		if (!oIKPKNOOFME.MDFDOPJPJCL || oIKPKNOOFME.DLGHJHINMHD == 0)
		{
			if (activeSelf)
			{
				mStickeyHeadItem.gameObject.SetActive(value: false);
			}
			return;
		}
		if (!activeSelf)
		{
			mStickeyHeadItem.gameObject.SetActive(value: true);
		}
		if (mStickeyHeadItem.CLLCFFKOKAA != num5)
		{
			FMPHKGBBPGG fMPHKGBBPGG = TreeViewDataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(num5);
			mStickeyHeadItem.mText.text = fMPHKGBBPGG.IELMFHBLJPM;
			mStickeyHeadItem.AGBIEHDPONB(num5, oIKPKNOOFME.MDFDOPJPJCL);
		}
		mStickeyHeadItem.gameObject.transform.localPosition = Vector3.zero;
		float num6 = 0f - num2;
		float num7 = loopListViewItem2.HHNFJCNFFPH;
		if (num6 - num7 >= KJENGJLDKBG)
		{
			return;
		}
		for (int j = num3 + 1; j < num; j++)
		{
			LoopListViewItem2 loopListViewItem4 = mLoopListView.LNJLCMNDCKA(j);
			if (loopListViewItem4.PEMGDDLJMHL != num5)
			{
				break;
			}
			num6 += loopListViewItem4.HOPGCDGFGHA;
			num7 = loopListViewItem4.HHNFJCNFFPH;
			if (num6 - num7 >= KJENGJLDKBG)
			{
				return;
			}
		}
		float y2 = KJENGJLDKBG - (num6 - num7);
		EMGBAIBEDFB.anchoredPosition3D = new Vector3(0f, y2, 0f);
	}

	private void NBFPIDJHHGA()
	{
		int result = 0;
		int result2 = 0;
		int num = 0;
		if (!int.TryParse(OLFJPGAINGK.text, out result))
		{
			return;
		}
		if (!int.TryParse(PECEBHAGOIC.text, out result2))
		{
			result2 = 0;
		}
		if (result2 < 0)
		{
			result2 = 0;
		}
		OIKPKNOOFME oIKPKNOOFME = PAEMPCELGIP.PKDKPBBPOKG(result);
		if (oIKPKNOOFME == null)
		{
			return;
		}
		int dLGHJHINMHD = oIKPKNOOFME.DLGHJHINMHD;
		if (!oIKPKNOOFME.MDFDOPJPJCL || dLGHJHINMHD == 0 || result2 == 0)
		{
			num = oIKPKNOOFME.NBEGLEPNHPM;
		}
		else
		{
			if (result2 > dLGHJHINMHD)
			{
				result2 = dLGHJHINMHD;
			}
			if (result2 < 1)
			{
				result2 = 1;
			}
			num = oIKPKNOOFME.NBEGLEPNHPM + result2;
		}
		mLoopListView.NEAGEGMOMMB(num, KJENGJLDKBG);
	}

	private void JOANFJHEOLC()
	{
		int result = 0;
		int result2 = 0;
		if (int.TryParse(PGODBMFHABJ.text, out result))
		{
			if (!int.TryParse(GJMJMECIKGF.text, out result2))
			{
				result2 = 0;
			}
			if (result2 < 0)
			{
				result2 = 0;
			}
			OIKPKNOOFME oIKPKNOOFME = PAEMPCELGIP.PKDKPBBPOKG(result);
			if (oIKPKNOOFME != null)
			{
				TreeViewDataSourceMgr.GMBACJEEACH.KBJHIMCKFOL(result, result2);
				int dLGHJHINMHD = oIKPKNOOFME.DLGHJHINMHD;
				PAEMPCELGIP.MELEBEGKFIE(result, dLGHJHINMHD + 1);
				mLoopListView.FHFAPLPACHG(PAEMPCELGIP.EGGFPODLFLC(), HAGCBPBCANE: false);
				mLoopListView.KLIHPBHEEFL();
			}
		}
	}

	private void DPHIOMFNEJD()
	{
		int num = PAEMPCELGIP.JPKGJAKAFDN;
		for (int i = 0; i < num; i++)
		{
			PAEMPCELGIP.ACIOMHMDJNP(i, HDLCPDJDIEG: true);
		}
		mLoopListView.FHFAPLPACHG(PAEMPCELGIP.EGGFPODLFLC(), HAGCBPBCANE: false);
		mLoopListView.KLIHPBHEEFL();
	}

	public void DLPPDLEBKME(int JFDBEBMJNEE)
	{
		PAEMPCELGIP.GGIGFHMPDMJ(JFDBEBMJNEE);
		mLoopListView.FHFAPLPACHG(PAEMPCELGIP.EGGFPODLFLC(), HAGCBPBCANE: false);
		mLoopListView.KLIHPBHEEFL();
	}

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return null;
		}
		OIKPKNOOFME oIKPKNOOFME = PAEMPCELGIP.MJOCICFCCKI(JFDBEBMJNEE);
		if (oIKPKNOOFME == null)
		{
			return null;
		}
		int oNDNEADKFGP = oIKPKNOOFME.ONDNEADKFGP;
		FMPHKGBBPGG fMPHKGBBPGG = TreeViewDataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(oNDNEADKFGP);
		if (!oIKPKNOOFME.FOPEOJEBPAB(JFDBEBMJNEE))
		{
			LoopListViewItem2 loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
			ListItem12 component = loopListViewItem.GetComponent<ListItem12>();
			if (!loopListViewItem.LNNPDIMKPEC)
			{
				loopListViewItem.LNNPDIMKPEC = true;
				component.LPGHBBNLIFA();
				component.FKMOPLFDHKC(DLPPDLEBKME);
			}
			loopListViewItem.PEMGDDLJMHL = oNDNEADKFGP;
			loopListViewItem.NOBIALNBAEN = 0;
			component.mText.text = fMPHKGBBPGG.IELMFHBLJPM;
			component.AGBIEHDPONB(oNDNEADKFGP, oIKPKNOOFME.MDFDOPJPJCL);
			return loopListViewItem;
		}
		int num = oIKPKNOOFME.NLNLOCKPKJJ(JFDBEBMJNEE);
		MNBPLMIIKNL mNBPLMIIKNL = fMPHKGBBPGG.JBJILGPFMHJ(num);
		if (mNBPLMIIKNL == null)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem2 = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab2");
		ListItem13 component2 = loopListViewItem2.GetComponent<ListItem13>();
		if (!loopListViewItem2.LNNPDIMKPEC)
		{
			loopListViewItem2.LNNPDIMKPEC = true;
			component2.LPGHBBNLIFA();
		}
		loopListViewItem2.PEMGDDLJMHL = oNDNEADKFGP;
		loopListViewItem2.NOBIALNBAEN = num;
		component2.AGBIEHDPONB(mNBPLMIIKNL, oNDNEADKFGP, num);
		float size = Random.Range(200, 400);
		loopListViewItem2.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
		return loopListViewItem2;
	}

	private void Start()
	{
		int num = TreeViewDataSourceMgr.GMBACJEEACH.JPKGJAKAFDN;
		for (int i = 0; i < num; i++)
		{
			int cCFNJIAIHMB = TreeViewDataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(i).KLDBLKOODBI;
			PAEMPCELGIP.DGAHBKAIJLL(cCFNJIAIHMB, HDLCPDJDIEG: true);
		}
		mLoopListView.HBHOBOKBGFC(PAEMPCELGIP.EGGFPODLFLC(), EHDIKOPBBJD);
		LNNKCMHKMGI = GameObject.Find("ButtonPanel/buttonGroup1/ExpandAllButton").GetComponent<Button>();
		OODDCKHDNDP = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToButton").GetComponent<Button>();
		PBPIMFOCODO = GameObject.Find("ButtonPanel/buttonGroup3/CollapseAllButton").GetComponent<Button>();
		OLFJPGAINGK = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputFieldItem").GetComponent<InputField>();
		PECEBHAGOIC = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputFieldChild").GetComponent<InputField>();
		OODDCKHDNDP.onClick.AddListener(NBFPIDJHHGA);
		LOACCADJNCH = GameObject.Find("ButtonPanel/BackButton").GetComponent<Button>();
		LOACCADJNCH.onClick.AddListener(KEMKJGFDHFA);
		LNNKCMHKMGI.onClick.AddListener(DPHIOMFNEJD);
		PBPIMFOCODO.onClick.AddListener(BNPIAIHGAJE);
		PIIGKDPNFMK = GameObject.Find("ButtonPanel/buttonGroup4/AddNewButton").GetComponent<Button>();
		PGODBMFHABJ = GameObject.Find("ButtonPanel/buttonGroup4/AddNewInputFieldItem").GetComponent<InputField>();
		GJMJMECIKGF = GameObject.Find("ButtonPanel/buttonGroup4/AddNewInputFieldChild").GetComponent<InputField>();
		PIIGKDPNFMK.onClick.AddListener(JOANFJHEOLC);
		KJENGJLDKBG = mStickeyHeadItem.GetComponent<RectTransform>().rect.height;
		mStickeyHeadItem.LPGHBBNLIFA();
		mStickeyHeadItem.FKMOPLFDHKC(DLPPDLEBKME);
		EMGBAIBEDFB = mStickeyHeadItem.gameObject.GetComponent<RectTransform>();
		mLoopListView.JCDPLPCPPDA.onValueChanged.AddListener(PCEHLJIJAIK);
		LFBCHEEPDMA();
	}

	private void BNPIAIHGAJE()
	{
		int num = PAEMPCELGIP.JPKGJAKAFDN;
		for (int i = 0; i < num; i++)
		{
			PAEMPCELGIP.ACIOMHMDJNP(i, HDLCPDJDIEG: false);
		}
		mLoopListView.FHFAPLPACHG(PAEMPCELGIP.EGGFPODLFLC(), HAGCBPBCANE: false);
		mLoopListView.KLIHPBHEEFL();
	}
}
