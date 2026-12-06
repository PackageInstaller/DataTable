using System.Collections.Generic;
using Google.Protobuf.Collections;
using UnityEngine;

public class FPJGIDCOOHM : GDMLIEEAGPF
{
	public float MIFJMMAALAC;

	public Vector3 AFPNBFIGIDE;

	public PICDFLDFDMD IBBKJDOOCOG;

	public Sprite JHGFPLNPMLH;

	public float GAHJGGNCBOG = 2f;

	public EPGBMPBMCMA NHMIJNNLMKF;

	public List<EPGBMPBMCMA> OHGNIOMLFCL = new List<EPGBMPBMCMA>();

	public Dictionary<uint, EPGBMPBMCMA> FAACGBFNPPD = new Dictionary<uint, EPGBMPBMCMA>();

	public Dictionary<uint, EPGBMPBMCMA> EDLPCMHGDKD = new Dictionary<uint, EPGBMPBMCMA>();

	public Dictionary<uint, EPGBMPBMCMA> MEJPDAIAAKJ = new Dictionary<uint, EPGBMPBMCMA>();

	public List<uint> FJJCPALACMH()
	{
		string[] array = IBBKJDOOCOG.HGEAHIDNJHG.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		List<uint> list = new List<uint>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			uint.TryParse(array[i], out var result);
			list.Add(result);
		}
		return list;
	}

	public List<Rect> MJBOONEPKJH(List<uint> BBAFEJINIPF)
	{
		List<Rect> list = new List<Rect>();
		List<BOGLKKHBNEL> list2 = DMAIBPDOCDD.JOFCDBFLMNO.PNALLEPMBIM;
		if (list2 != null && list2.Count > 0)
		{
			RepeatedField<uint> repeatedField = IBBKJDOOCOG.KFHCIHILFEL;
			for (int i = 0; i < list2.Count; i++)
			{
				BOGLKKHBNEL bOGLKKHBNEL = list2.get_Item(i);
				if (BBAFEJINIPF.IndexOf(bOGLKKHBNEL.HFBHECCHPEO) < repeatedField.Count)
				{
					Vector2 size = new Vector2(bOGLKKHBNEL.EGJKHBMFPOB.x, bOGLKKHBNEL.EGJKHBMFPOB.z) * 0.01f * MIFJMMAALAC;
					Vector2 position = (new Vector2(bOGLKKHBNEL.LECFINBNEIO.x, bOGLKKHBNEL.LECFINBNEIO.z) * 0.01f + new Vector2(AFPNBFIGIDE.x, AFPNBFIGIDE.y)) * MIFJMMAALAC;
					Rect item = new Rect(position, size);
					list.Add(item);
				}
			}
		}
		return list;
	}
}
