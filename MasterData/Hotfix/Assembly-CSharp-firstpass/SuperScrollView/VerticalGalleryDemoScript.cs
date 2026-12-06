using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class VerticalGalleryDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private Button OODDCKHDNDP;

	private Button DGOOCEAAMCP;

	private Button BFMHDFNLGEN;

	private InputField LHDPDKMEHLK;

	private InputField KGDPKHMHALM;

	private InputField KJGOFKLHHBN;

	private Button LOACCADJNCH;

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

	private void BJFJAANHKHG()
	{
		int result = 0;
		if (int.TryParse(KJGOFKLHHBN.text, out result) && result >= 0 && result <= DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
		{
			mLoopListView.FHFAPLPACHG(result, HAGCBPBCANE: false);
		}
	}

	private void NBFPIDJHHGA()
	{
		int result = 0;
		if (int.TryParse(LHDPDKMEHLK.text, out result))
		{
			result -= 2;
			if (result < 0)
			{
				result = 0;
			}
			mLoopListView.NEAGEGMOMMB(result, 0f);
			mLoopListView.JMGKEPAKEFK();
		}
	}

	private void Start()
	{
		mLoopListView.HBHOBOKBGFC(DataSourceMgr.GMBACJEEACH.HKCELMFCHDO, EHDIKOPBBJD);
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

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= DataSourceMgr.GMBACJEEACH.HKCELMFCHDO)
		{
			return null;
		}
		MNBPLMIIKNL mNBPLMIIKNL = DataSourceMgr.GMBACJEEACH.BIDHDBHGKKG(JFDBEBMJNEE);
		if (mNBPLMIIKNL == null)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
		ListItem2 component = loopListViewItem.GetComponent<ListItem2>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		component.AGBIEHDPONB(mNBPLMIIKNL, JFDBEBMJNEE);
		return loopListViewItem;
	}

	private void LateUpdate()
	{
		mLoopListView.HCNHOGMNKDM();
		int num = mLoopListView.OPDDMFMMOIB;
		for (int i = 0; i < num; i++)
		{
			LoopListViewItem2 loopListViewItem = mLoopListView.NJONHKLJOJP(i);
			ListItem2 component = loopListViewItem.GetComponent<ListItem2>();
			float value = 1f - Mathf.Abs(loopListViewItem.NECFPCPBBNN) / 700f;
			value = Mathf.Clamp(value, 0.4f, 1f);
			component.mContentRootObj.GetComponent<CanvasGroup>().alpha = value;
			component.mContentRootObj.transform.localScale = new Vector3(value, value, 1f);
		}
	}
}
