using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class TreeViewDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private Button OODDCKHDNDP;

	private Button LNNKCMHKMGI;

	private Button PBPIMFOCODO;

	private InputField OLFJPGAINGK;

	private InputField PECEBHAGOIC;

	private Button LOACCADJNCH;

	private DMKNGPIFNNN PAEMPCELGIP = new DMKNGPIFNNN();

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
		mLoopListView.NEAGEGMOMMB(num, 0f);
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
		component2.AGBIEHDPONB(mNBPLMIIKNL, oNDNEADKFGP, num);
		return loopListViewItem2;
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
