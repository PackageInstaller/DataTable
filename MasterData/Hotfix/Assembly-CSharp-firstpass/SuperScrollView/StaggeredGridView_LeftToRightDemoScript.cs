using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class StaggeredGridView_LeftToRightDemoScript : MonoBehaviour
{
	public LoopStaggeredGridView mLoopListView;

	private Button OODDCKHDNDP;

	private Button DGOOCEAAMCP;

	private Button BFMHDFNLGEN;

	private InputField LHDPDKMEHLK;

	private InputField KGDPKHMHALM;

	private InputField KJGOFKLHHBN;

	private Button LOACCADJNCH;

	private int[] IGKMEIDJKPG;

	private LoopStaggeredGridViewItem EHDIKOPBBJD(LoopStaggeredGridView DEDMDADKINL, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return null;
		}
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(JFDBEBMJNEE);
		if (mNBPLMIIKNL == null)
		{
			return null;
		}
		LoopStaggeredGridViewItem loopStaggeredGridViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
		ListItem5 component = loopStaggeredGridViewItem.GetComponent<ListItem5>();
		if (!loopStaggeredGridViewItem.LNNPDIMKPEC)
		{
			loopStaggeredGridViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		component.AGBIEHDPONB(mNBPLMIIKNL, JFDBEBMJNEE);
		float size = 390f + (float)IGKMEIDJKPG[JFDBEBMJNEE % IGKMEIDJKPG.Length] * 10f;
		loopStaggeredGridViewItem.HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		return loopStaggeredGridViewItem;
	}

	private void BJFJAANHKHG()
	{
		int result = 0;
		if (int.TryParse(KJGOFKLHHBN.text, out result) && result >= 0 && result <= DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
		{
			mLoopListView.FHFAPLPACHG(result, HAGCBPBCANE: false);
		}
	}

	private void Start()
	{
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
		KPPNONJCEDK();
		OJKPAILCEDA oJKPAILCEDA = new OJKPAILCEDA();
		oJKPAILCEDA.KLHGNEOMGLN = 10f;
		oJKPAILCEDA.JNODBMMODFG = 10f;
		oJKPAILCEDA.IMPNIAODJDG = 2;
		oJKPAILCEDA.PJNMNDJMMCP = 219f;
		mLoopListView.HBHOBOKBGFC(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO, oJKPAILCEDA, EHDIKOPBBJD);
	}

	private void KPPNONJCEDK()
	{
		IGKMEIDJKPG = new int[100];
		for (int i = 0; i < IGKMEIDJKPG.Length; i++)
		{
			IGKMEIDJKPG[i] = Random.Range(0, 20);
		}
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
			mLoopListView.NEAGEGMOMMB(result, 0f);
		}
	}

	private void IMLFHMBNBOJ()
	{
		int result = 0;
		if (int.TryParse(KGDPKHMHALM.text, out result))
		{
			result = mLoopListView.OKNMDDOCCPI + result;
			if (result >= 0 && result <= DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
			{
				mLoopListView.FHFAPLPACHG(result, HAGCBPBCANE: false);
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
