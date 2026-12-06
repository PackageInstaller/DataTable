using System.Collections.Generic;
using SuperScrollView;
using UnityEngine;

public class PFNPAIIFGAK
{
	private GameObject KLONABMLALJ;

	private string CGJBIHDPKPN;

	private int NNMOAIJPBGE = 1;

	private float LAKNGCEJOOK;

	private List<LoopStaggeredGridViewItem> JINJKECEPBP = new List<LoopStaggeredGridViewItem>();

	private List<LoopStaggeredGridViewItem> NCOMICEJKCF = new List<LoopStaggeredGridViewItem>();

	private static int HIFHMFOAMID;

	private RectTransform LLMGGLPCGOP;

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

	public void IEJNHIHECKI(LoopStaggeredGridViewItem OIAPNLFMIFI)
	{
		JINJKECEPBP.Add(OIAPNLFMIFI);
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

	private void IJNKLOJEEFA(LoopStaggeredGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.gameObject.SetActive(value: false);
		NCOMICEJKCF.Add(OIAPNLFMIFI);
	}

	public void LPGHBBNLIFA(GameObject BODGHINAGHM, float LIAJHOKAFPH, int MMLBJAKBNPA, RectTransform NMMILDIJDLE)
	{
		KLONABMLALJ = BODGHINAGHM;
		CGJBIHDPKPN = KLONABMLALJ.name;
		NNMOAIJPBGE = MMLBJAKBNPA;
		LAKNGCEJOOK = LIAJHOKAFPH;
		LLMGGLPCGOP = NMMILDIJDLE;
		KLONABMLALJ.SetActive(value: false);
		for (int i = 0; i < NNMOAIJPBGE; i++)
		{
			LoopStaggeredGridViewItem oIAPNLFMIFI = HONDOEGBPHO();
			IJNKLOJEEFA(oIAPNLFMIFI);
		}
	}

	public LoopStaggeredGridViewItem HECIANNKDEB()
	{
		HIFHMFOAMID++;
		LoopStaggeredGridViewItem loopStaggeredGridViewItem = null;
		if (JINJKECEPBP.Count > 0)
		{
			int count = JINJKECEPBP.Count;
			loopStaggeredGridViewItem = JINJKECEPBP.get_Item(count - 1);
			JINJKECEPBP.RemoveAt(count - 1);
			loopStaggeredGridViewItem.gameObject.SetActive(value: true);
		}
		else
		{
			int count2 = NCOMICEJKCF.Count;
			if (count2 == 0)
			{
				loopStaggeredGridViewItem = HONDOEGBPHO();
			}
			else
			{
				loopStaggeredGridViewItem = NCOMICEJKCF.get_Item(count2 - 1);
				NCOMICEJKCF.RemoveAt(count2 - 1);
				loopStaggeredGridViewItem.gameObject.SetActive(value: true);
			}
		}
		loopStaggeredGridViewItem.HHNFJCNFFPH = LAKNGCEJOOK;
		loopStaggeredGridViewItem.HFECNFHCGGM = HIFHMFOAMID;
		return loopStaggeredGridViewItem;
	}

	public LoopStaggeredGridViewItem HONDOEGBPHO()
	{
		GameObject gameObject = Object.Instantiate(KLONABMLALJ, Vector3.zero, Quaternion.identity, LLMGGLPCGOP);
		gameObject.SetActive(value: true);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.localScale = Vector3.one;
		component.anchoredPosition3D = Vector3.zero;
		component.localEulerAngles = Vector3.zero;
		LoopStaggeredGridViewItem component2 = gameObject.GetComponent<LoopStaggeredGridViewItem>();
		component2.IOHDHNKAMDO = CGJBIHDPKPN;
		component2.EGBHPIOMCFM = 0f;
		return component2;
	}
}
