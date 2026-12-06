using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class GridViewDemoScript2 : MonoBehaviour
{
	public LoopGridView mLoopGridView;

	private Button OODDCKHDNDP;

	private Button DGOOCEAAMCP;

	private Button BFMHDFNLGEN;

	private InputField LHDPDKMEHLK;

	private InputField KGDPKHMHALM;

	private InputField KJGOFKLHHBN;

	private Button LOACCADJNCH;

	private void Start()
	{
		mLoopGridView.HFJOMIHNIOI(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO, NFDEBNOFKEH);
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

	private void BJFJAANHKHG()
	{
		int result = 0;
		if (int.TryParse(KJGOFKLHHBN.text, out result))
		{
			if (result > DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
			{
				result = DataSourceMgr.GMBACJEEACH.HKCELMFCHDO;
			}
			if (result < 0)
			{
				result = 0;
			}
			mLoopGridView.FHFAPLPACHG(result);
		}
	}

	private void IMLFHMBNBOJ()
	{
		int result = 0;
		if (int.TryParse(KGDPKHMHALM.text, out result))
		{
			mLoopGridView.FHFAPLPACHG(result + mLoopGridView.OKNMDDOCCPI, HAGCBPBCANE: false);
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

	private void NBFPIDJHHGA()
	{
		int result = 0;
		if (int.TryParse(LHDPDKMEHLK.text, out result))
		{
			mLoopGridView.KHOMLCFHFDI(result);
		}
	}

	private LoopGridViewItem NFDEBNOFKEH(LoopGridView CMPPNDPBHJB, int FBLOLLOFEGM, int MBGNAOPMGKG, int EDKFLBJHOEB)
	{
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(FBLOLLOFEGM);
		if (mNBPLMIIKNL == null)
		{
			return null;
		}
		LoopGridViewItem loopGridViewItem = CMPPNDPBHJB.PIJCOLNPJJD("ItemPrefab0");
		ListItem18 component = loopGridViewItem.GetComponent<ListItem18>();
		if (!loopGridViewItem.LNNPDIMKPEC)
		{
			loopGridViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		component.AGBIEHDPONB(mNBPLMIIKNL, FBLOLLOFEGM, MBGNAOPMGKG, EDKFLBJHOEB);
		return loopGridViewItem;
	}
}
