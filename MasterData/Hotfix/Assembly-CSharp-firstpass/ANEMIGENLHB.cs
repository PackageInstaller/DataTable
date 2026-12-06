using System.Collections.Generic;
using SuperScrollView;
using UnityEngine;

public class ANEMIGENLHB
{
	private GameObject KLONABMLALJ;

	private string CGJBIHDPKPN;

	private int NNMOAIJPBGE = 1;

	private float LAKNGCEJOOK;

	private float CBPNPJCAONC;

	private readonly List<LoopListViewItem2ForChat> JINJKECEPBP = new List<LoopListViewItem2ForChat>();

	private readonly List<LoopListViewItem2ForChat> NCOMICEJKCF = new List<LoopListViewItem2ForChat>();

	private static int HIFHMFOAMID;

	private RectTransform LLMGGLPCGOP;

	private RectOffset OPCKKDMOOKF;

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

	public LoopListViewItem2ForChat HECIANNKDEB()
	{
		HIFHMFOAMID++;
		LoopListViewItem2ForChat loopListViewItem2ForChat = null;
		if (JINJKECEPBP.Count > 0)
		{
			int count = JINJKECEPBP.Count;
			loopListViewItem2ForChat = JINJKECEPBP.get_Item(count - 1);
			JINJKECEPBP.RemoveAt(count - 1);
			loopListViewItem2ForChat.gameObject.SetActive(value: true);
		}
		else
		{
			int count2 = NCOMICEJKCF.Count;
			if (count2 == 0)
			{
				loopListViewItem2ForChat = HONDOEGBPHO();
			}
			else
			{
				loopListViewItem2ForChat = NCOMICEJKCF.get_Item(count2 - 1);
				NCOMICEJKCF.RemoveAt(count2 - 1);
				loopListViewItem2ForChat.gameObject.SetActive(value: true);
			}
		}
		loopListViewItem2ForChat.HHNFJCNFFPH = LAKNGCEJOOK;
		loopListViewItem2ForChat.HFECNFHCGGM = HIFHMFOAMID;
		return loopListViewItem2ForChat;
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

	public void IEJNHIHECKI(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		JINJKECEPBP.Add(OIAPNLFMIFI);
	}

	public LoopListViewItem2ForChat HONDOEGBPHO()
	{
		GameObject gameObject = Object.Instantiate(KLONABMLALJ, Vector3.zero, Quaternion.identity, LLMGGLPCGOP);
		gameObject.SetActive(value: true);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.localScale = Vector3.one;
		component.anchoredPosition3D = Vector3.zero;
		component.localEulerAngles = Vector3.zero;
		LoopListViewItem2ForChat component2 = gameObject.GetComponent<LoopListViewItem2ForChat>();
		component2.IOHDHNKAMDO = CGJBIHDPKPN;
		component2.HJLPBGEKBPO = OPCKKDMOOKF;
		component2.EGBHPIOMCFM = CBPNPJCAONC;
		return component2;
	}

	private void IJNKLOJEEFA(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		OIAPNLFMIFI.gameObject.SetActive(value: false);
		NCOMICEJKCF.Add(OIAPNLFMIFI);
	}

	public void LPGHBBNLIFA(GameObject BODGHINAGHM, float LIAJHOKAFPH, float BPGDFGLMCJG, int MMLBJAKBNPA, RectTransform NMMILDIJDLE, RectOffset NOJDGLMNGDB)
	{
		KLONABMLALJ = BODGHINAGHM;
		CGJBIHDPKPN = KLONABMLALJ.name;
		NNMOAIJPBGE = MMLBJAKBNPA;
		LAKNGCEJOOK = LIAJHOKAFPH;
		CBPNPJCAONC = BPGDFGLMCJG;
		OPCKKDMOOKF = NOJDGLMNGDB;
		LLMGGLPCGOP = NMMILDIJDLE;
		KLONABMLALJ.SetActive(value: false);
		for (int i = 0; i < NNMOAIJPBGE; i++)
		{
			LoopListViewItem2ForChat oIAPNLFMIFI = HONDOEGBPHO();
			IJNKLOJEEFA(oIAPNLFMIFI);
		}
	}
}
