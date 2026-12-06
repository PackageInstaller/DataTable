using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class TopToBottomSampleDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private Button OODDCKHDNDP;

	private Button MACAKNPMHEC;

	private Button FOJHIPBDJPG;

	private InputField LHDPDKMEHLK;

	private List<CLCJKCICNDB> JBOJOIPDBIG;

	private int LOAOIGKCCPE;

	private void JPPHHNLPPGP()
	{
		LOAOIGKCCPE++;
		CLCJKCICNDB cLCJKCICNDB = new CLCJKCICNDB();
		cLCJKCICNDB.NLKLHGOOPHG = "Item(-" + LOAOIGKCCPE + ")";
		JBOJOIPDBIG.Insert(0, cLCJKCICNDB);
	}

	private void MPCNKJNKGOL()
	{
		JBOJOIPDBIG = new List<CLCJKCICNDB>();
		int num = 100;
		for (int i = 0; i < num; i++)
		{
			CLCJKCICNDB cLCJKCICNDB = new CLCJKCICNDB();
			cLCJKCICNDB.NLKLHGOOPHG = "Item" + i;
			JBOJOIPDBIG.Add(cLCJKCICNDB);
		}
	}

	private void BAFLJGKJABF()
	{
		PLFCGEDONHH();
		mLoopListView.FHFAPLPACHG(JBOJOIPDBIG.Count, HAGCBPBCANE: false);
		mLoopListView.KLIHPBHEEFL();
	}

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= JBOJOIPDBIG.Count)
		{
			return null;
		}
		CLCJKCICNDB cLCJKCICNDB = JBOJOIPDBIG.get_Item(JFDBEBMJNEE);
		if (cLCJKCICNDB == null)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = DEDMDADKINL.PIJCOLNPJJD("ItemPrefab1");
		ListItem16 component = loopListViewItem.GetComponent<ListItem16>();
		if (!loopListViewItem.LNNPDIMKPEC)
		{
			loopListViewItem.LNNPDIMKPEC = true;
			component.LPGHBBNLIFA();
		}
		component.mNameText.text = cLCJKCICNDB.NLKLHGOOPHG;
		return loopListViewItem;
	}

	private void Start()
	{
		MPCNKJNKGOL();
		mLoopListView.HBHOBOKBGFC(JBOJOIPDBIG.Count, EHDIKOPBBJD);
		OODDCKHDNDP = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToButton").GetComponent<Button>();
		MACAKNPMHEC = GameObject.Find("ButtonPanel/buttonGroup3/AppendItemButton").GetComponent<Button>();
		FOJHIPBDJPG = GameObject.Find("ButtonPanel/buttonGroup3/InsertItemButton").GetComponent<Button>();
		LHDPDKMEHLK = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputField").GetComponent<InputField>();
		OODDCKHDNDP.onClick.AddListener(NBFPIDJHHGA);
		MACAKNPMHEC.onClick.AddListener(BAFLJGKJABF);
		FOJHIPBDJPG.onClick.AddListener(DACNEAFIHJF);
	}

	private void PLFCGEDONHH()
	{
		CLCJKCICNDB cLCJKCICNDB = new CLCJKCICNDB();
		cLCJKCICNDB.NLKLHGOOPHG = "Item" + JBOJOIPDBIG.Count;
		JBOJOIPDBIG.Add(cLCJKCICNDB);
	}

	private void DACNEAFIHJF()
	{
		JPPHHNLPPGP();
		mLoopListView.FHFAPLPACHG(JBOJOIPDBIG.Count, HAGCBPBCANE: false);
		mLoopListView.KLIHPBHEEFL();
	}

	private void NBFPIDJHHGA()
	{
		int result = 0;
		if (int.TryParse(LHDPDKMEHLK.text, out result))
		{
			mLoopListView.NEAGEGMOMMB(result, 0f);
		}
	}
}
