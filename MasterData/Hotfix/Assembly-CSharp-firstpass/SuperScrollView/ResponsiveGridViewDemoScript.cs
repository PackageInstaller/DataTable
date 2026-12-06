using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ResponsiveGridViewDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private Button OODDCKHDNDP;

	private Button DGOOCEAAMCP;

	private Button BFMHDFNLGEN;

	private InputField LHDPDKMEHLK;

	private InputField KGDPKHMHALM;

	private InputField KJGOFKLHHBN;

	private Button LOACCADJNCH;

	private int FNAIIFEOKBB = 3;

	private int KCGCNLOKHOJ;

	public DragChangSizeScript mDragChangSizeScript;

	private void IMLFHMBNBOJ()
	{
		int result = 0;
		if (int.TryParse(KGDPKHMHALM.text, out result))
		{
			HHLGLFMDPHI(KCGCNLOKHOJ + result);
		}
	}

	private void EBNKADOFONC()
	{
		GOAJFMFPGBB();
		HHLGLFMDPHI(KCGCNLOKHOJ);
	}

	private void Start()
	{
		KCGCNLOKHOJ = DataSourceMgr.GMBACJEEACH.HKCELMFCHDO;
		int num = KCGCNLOKHOJ / FNAIIFEOKBB;
		if (KCGCNLOKHOJ % FNAIIFEOKBB > 0)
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
		mDragChangSizeScript.mOnDragEndAction = EBNKADOFONC;
		EBNKADOFONC();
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
		int num = KCGCNLOKHOJ / FNAIIFEOKBB;
		if (KCGCNLOKHOJ % FNAIIFEOKBB > 0)
		{
			num++;
		}
		mLoopListView.FHFAPLPACHG(num, HAGCBPBCANE: false);
		mLoopListView.KLIHPBHEEFL();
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
		for (int i = 0; i < FNAIIFEOKBB; i++)
		{
			int num = JFDBEBMJNEE * FNAIIFEOKBB + i;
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

	private void BJFJAANHKHG()
	{
		int result = 0;
		if (int.TryParse(KJGOFKLHHBN.text, out result))
		{
			HHLGLFMDPHI(result);
		}
	}

	private void GOAJFMFPGBB()
	{
		GameObject mItemPrefab = mLoopListView.ANILOEHACNJ("ItemPrefab1").mItemPrefab;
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
		mLoopListView.NFHPHAFGGAL("ItemPrefab1");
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
			mLoopListView.NEAGEGMOMMB(num, 0f);
		}
	}
}
