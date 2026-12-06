using System.Collections.Generic;
using SuperScrollView;
using UnityEngine;

public class LNNKIBNCLEN
{
	private GameObject KLONABMLALJ;

	private string CGJBIHDPKPN;

	private int NNMOAIJPBGE = 1;

	private float LAKNGCEJOOK;

	private float CBPNPJCAONC;

	private List<LoopListViewItem2> JINJKECEPBP = new List<LoopListViewItem2>();

	private List<LoopListViewItem2> NCOMICEJKCF = new List<LoopListViewItem2>();

	private static int HIFHMFOAMID;

	private RectTransform LLMGGLPCGOP;

	private void IJNKLOJEEFA(LoopListViewItem2 OIAPNLFMIFI)
	{
		OIAPNLFMIFI.gameObject.SetActive(value: false);
		NCOMICEJKCF.Add(OIAPNLFMIFI);
	}

	public void LPGHBBNLIFA(GameObject BODGHINAGHM, float LIAJHOKAFPH, float BPGDFGLMCJG, int MMLBJAKBNPA, RectTransform NMMILDIJDLE)
	{
		KLONABMLALJ = BODGHINAGHM;
		CGJBIHDPKPN = KLONABMLALJ.name;
		NNMOAIJPBGE = MMLBJAKBNPA;
		LAKNGCEJOOK = LIAJHOKAFPH;
		CBPNPJCAONC = BPGDFGLMCJG;
		LLMGGLPCGOP = NMMILDIJDLE;
		KLONABMLALJ.SetActive(value: false);
		for (int i = 0; i < NNMOAIJPBGE; i++)
		{
			LoopListViewItem2 oIAPNLFMIFI = HONDOEGBPHO();
			IJNKLOJEEFA(oIAPNLFMIFI);
		}
	}

	public void NBMOCKPCHGI()
	{
		KEFJEOHBJHF();
		int count = NCOMICEJKCF.Count;
		for (int i = 0; i < count; i++)
		{
			Object.DestroyImmediate(NCOMICEJKCF.get_Item(i).gameObject);
		}
		NCOMICEJKCF.Clear();
	}

	public LoopListViewItem2 HECIANNKDEB()
	{
		HIFHMFOAMID++;
		LoopListViewItem2 loopListViewItem = null;
		if (JINJKECEPBP.Count > 0)
		{
			int count = JINJKECEPBP.Count;
			loopListViewItem = JINJKECEPBP.get_Item(count - 1);
			JINJKECEPBP.RemoveAt(count - 1);
			loopListViewItem.gameObject.SetActive(value: true);
		}
		else
		{
			int count2 = NCOMICEJKCF.Count;
			if (count2 == 0)
			{
				loopListViewItem = HONDOEGBPHO();
			}
			else
			{
				loopListViewItem = NCOMICEJKCF.get_Item(count2 - 1);
				NCOMICEJKCF.RemoveAt(count2 - 1);
				loopListViewItem.gameObject.SetActive(value: true);
			}
		}
		loopListViewItem.HHNFJCNFFPH = LAKNGCEJOOK;
		loopListViewItem.HFECNFHCGGM = HIFHMFOAMID;
		return loopListViewItem;
	}

	public void KEFJEOHBJHF()
	{
		int count = JINJKECEPBP.Count;
		if (count != 0)
		{
			for (int i = 0; i < count; i++)
			{
				IJNKLOJEEFA(JINJKECEPBP.get_Item(i));
			}
			JINJKECEPBP.Clear();
		}
	}

	public LoopListViewItem2 HONDOEGBPHO()
	{
		GameObject gameObject = Object.Instantiate(KLONABMLALJ, Vector3.zero, Quaternion.identity, LLMGGLPCGOP);
		gameObject.SetActive(value: true);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.localScale = Vector3.one;
		component.anchoredPosition3D = Vector3.zero;
		component.localEulerAngles = Vector3.zero;
		LoopListViewItem2 component2 = gameObject.GetComponent<LoopListViewItem2>();
		component2.IOHDHNKAMDO = CGJBIHDPKPN;
		component2.EGBHPIOMCFM = CBPNPJCAONC;
		return component2;
	}

	public void IEJNHIHECKI(LoopListViewItem2 OIAPNLFMIFI)
	{
		JINJKECEPBP.Add(OIAPNLFMIFI);
	}
}
