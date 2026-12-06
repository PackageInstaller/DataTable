using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class GridViewDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private Button OODDCKHDNDP;

	private Button DGOOCEAAMCP;

	private Button BFMHDFNLGEN;

	private InputField LHDPDKMEHLK;

	private InputField KGDPKHMHALM;

	private InputField KJGOFKLHHBN;

	private Button LOACCADJNCH;

	private const int FNAIIFEOKBB = 3;

	private int KCGCNLOKHOJ;

	private void Start()
	{
		KCGCNLOKHOJ = DataSourceMgr.GMBACJEEACH.HKCELMFCHDO;
		int num = KCGCNLOKHOJ / 3;
		if (KCGCNLOKHOJ % 3 > 0)
		{
			num++;
		}
		mLoopListView.HBHOBOKBGFC(num, EHDIKOPBBJD);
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
			HHLGLFMDPHI(result);
		}
	}

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
		ListItem6 component = loopListViewItem.GetComponent<ListItem6>();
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
				component.mItemList.get_Item(i).gameObject.SetActive(value: false);
				continue;
			}
			MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(num);
			if (mNBPLMIIKNL != null)
			{
				component.mItemList.get_Item(i).gameObject.SetActive(value: true);
				component.mItemList.get_Item(i).AGBIEHDPONB(mNBPLMIIKNL, num);
			}
			else
			{
				component.mItemList.get_Item(i).gameObject.SetActive(value: false);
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

	private void IMLFHMBNBOJ()
	{
		int result = 0;
		if (int.TryParse(KGDPKHMHALM.text, out result))
		{
			HHLGLFMDPHI(KCGCNLOKHOJ + result);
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
			result++;
			int num = result / 3;
			if (result % 3 > 0)
			{
				num++;
			}
			if (num > 0)
			{
				num--;
			}
			mLoopListView.NEAGEGMOMMB(num, 0f);
		}
	}
}
