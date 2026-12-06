using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class TopToBottomFilterSampleDemoScript : MonoBehaviour
{
	public LoopListView2 mLoopListView;

	private Button OODDCKHDNDP;

	private InputField LHDPDKMEHLK;

	private Button MHOIJFHCKKJ;

	private InputField NGKEMCMBKHK;

	private List<JJJHFEKLLAM> DEJHPJIPJOP;

	private List<JJJHFEKLLAM> HMFNFHFGJMF;

	private string LLBELCMHFGI = "";

	private int LOAOIGKCCPE;

	private void IEFFBINOEMD()
	{
		HMFNFHFGJMF.Clear();
		if (string.IsNullOrEmpty(LLBELCMHFGI))
		{
			HMFNFHFGJMF.AddRange(DEJHPJIPJOP);
			return;
		}
		foreach (JJJHFEKLLAM item in DEJHPJIPJOP)
		{
			if (item.NLKLHGOOPHG.Contains(LLBELCMHFGI))
			{
				HMFNFHFGJMF.Add(item);
			}
		}
	}

	private LoopListViewItem2 EHDIKOPBBJD(LoopListView2 DEDMDADKINL, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= HMFNFHFGJMF.Count)
		{
			return null;
		}
		JJJHFEKLLAM jJJHFEKLLAM = HMFNFHFGJMF.get_Item(JFDBEBMJNEE);
		if (jJJHFEKLLAM == null)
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
		component.mNameText.text = jJJHFEKLLAM.NLKLHGOOPHG;
		return loopListViewItem;
	}

	private void PIMCDIAAAEH()
	{
		string text = NGKEMCMBKHK.text;
		if (!(text == LLBELCMHFGI))
		{
			LLBELCMHFGI = text;
			IEFFBINOEMD();
			mLoopListView.FHFAPLPACHG(HMFNFHFGJMF.Count, HAGCBPBCANE: false);
			mLoopListView.KLIHPBHEEFL();
		}
	}

	private void Start()
	{
		LLBELCMHFGI = "";
		MPCNKJNKGOL();
		IEFFBINOEMD();
		mLoopListView.HBHOBOKBGFC(HMFNFHFGJMF.Count, EHDIKOPBBJD);
		OODDCKHDNDP = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToButton").GetComponent<Button>();
		LHDPDKMEHLK = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputField").GetComponent<InputField>();
		OODDCKHDNDP.onClick.AddListener(NBFPIDJHHGA);
		MHOIJFHCKKJ = GameObject.Find("ButtonPanel/buttonGroup2/FilterButton").GetComponent<Button>();
		NGKEMCMBKHK = GameObject.Find("ButtonPanel/buttonGroup2/FilterInputField").GetComponent<InputField>();
		MHOIJFHCKKJ.onClick.AddListener(PIMCDIAAAEH);
	}

	private void NBFPIDJHHGA()
	{
		int result = 0;
		if (int.TryParse(LHDPDKMEHLK.text, out result))
		{
			mLoopListView.NEAGEGMOMMB(result, 0f);
		}
	}

	private void MPCNKJNKGOL()
	{
		DEJHPJIPJOP = new List<JJJHFEKLLAM>();
		HMFNFHFGJMF = new List<JJJHFEKLLAM>();
		int num = 100;
		for (int i = 0; i < num; i++)
		{
			JJJHFEKLLAM jJJHFEKLLAM = new JJJHFEKLLAM();
			jJJHFEKLLAM.NLKLHGOOPHG = "Item" + i;
			DEJHPJIPJOP.Add(jJJHFEKLLAM);
		}
	}
}
