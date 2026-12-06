using System.Collections.Generic;
using SuperScrollView;
using UnityEngine;

public class DNNODLFFKAA
{
	private GameObject KLONABMLALJ;

	private string CGJBIHDPKPN;

	private int NNMOAIJPBGE = 1;

	private readonly List<LoopGridViewItem> JINJKECEPBP = new List<LoopGridViewItem>();

	private readonly List<LoopGridViewItem> NCOMICEJKCF = new List<LoopGridViewItem>();

	private static int HIFHMFOAMID;

	private RectTransform LLMGGLPCGOP;

	private LoopGridViewItem.DNEDBAFKGHA NKJMEKNGBBG;

	private void IJNKLOJEEFA(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.FCHGPGONDMM(KGLHBNLBMMA: false);
		NCOMICEJKCF.Add(OIAPNLFMIFI);
	}

	public void LPGHBBNLIFA(GameObject BODGHINAGHM, int MMLBJAKBNPA, RectTransform NMMILDIJDLE, LoopGridViewItem.DNEDBAFKGHA HMPDEOHJCCK)
	{
		KLONABMLALJ = BODGHINAGHM;
		CGJBIHDPKPN = KLONABMLALJ.name;
		NNMOAIJPBGE = MMLBJAKBNPA;
		LLMGGLPCGOP = NMMILDIJDLE;
		NKJMEKNGBBG = HMPDEOHJCCK;
		for (int i = 0; i < NNMOAIJPBGE; i++)
		{
			LoopGridViewItem oIAPNLFMIFI = HONDOEGBPHO();
			IJNKLOJEEFA(oIAPNLFMIFI);
		}
	}

	public void IJOLIHMLOHE(LoopGridViewItem.DNEDBAFKGHA HMPDEOHJCCK)
	{
		NKJMEKNGBBG = HMPDEOHJCCK;
		foreach (LoopGridViewItem item in NCOMICEJKCF)
		{
			item.IJOLIHMLOHE(HMPDEOHJCCK);
		}
		foreach (LoopGridViewItem item2 in JINJKECEPBP)
		{
			item2.IJOLIHMLOHE(HMPDEOHJCCK);
		}
	}

	public LoopGridViewItem HECIANNKDEB()
	{
		HIFHMFOAMID++;
		LoopGridViewItem loopGridViewItem = null;
		if (JINJKECEPBP.Count > 0)
		{
			int count = JINJKECEPBP.Count;
			loopGridViewItem = JINJKECEPBP.get_Item(count - 1);
			JINJKECEPBP.RemoveAt(count - 1);
			loopGridViewItem.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		else
		{
			int count2 = NCOMICEJKCF.Count;
			if (count2 == 0)
			{
				loopGridViewItem = HONDOEGBPHO();
			}
			else
			{
				loopGridViewItem = NCOMICEJKCF.get_Item(count2 - 1);
				NCOMICEJKCF.RemoveAt(count2 - 1);
				loopGridViewItem.FCHGPGONDMM(KGLHBNLBMMA: true);
			}
		}
		loopGridViewItem.HFECNFHCGGM = HIFHMFOAMID;
		return loopGridViewItem;
	}

	public void IEJNHIHECKI(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DFIBDEPGFIF = null;
		OIAPNLFMIFI.OGIMJEELNCK = null;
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

	public LoopGridViewItem HONDOEGBPHO()
	{
		GameObject gameObject = Object.Instantiate(KLONABMLALJ, Vector3.zero, Quaternion.identity, LLMGGLPCGOP);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.localScale = Vector3.one;
		component.anchoredPosition3D = Vector3.zero;
		component.localEulerAngles = Vector3.zero;
		LoopGridViewItem loopGridViewItem = gameObject.GetComponent<LoopGridViewItem>();
		if (loopGridViewItem == null)
		{
			loopGridViewItem = gameObject.AddComponent<LoopGridViewItem>();
		}
		loopGridViewItem.IJOLIHMLOHE(NKJMEKNGBBG);
		loopGridViewItem.FCHGPGONDMM(KGLHBNLBMMA: true);
		loopGridViewItem.IOHDHNKAMDO = CGJBIHDPKPN;
		return loopGridViewItem;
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
		HIFHMFOAMID = 0;
	}
}
