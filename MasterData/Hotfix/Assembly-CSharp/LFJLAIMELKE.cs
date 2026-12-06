using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LFJLAIMELKE
{
	private List<LayoutElement> EBCMIINADEI = new List<LayoutElement>();

	private List<KDGMDEHFOEK> NCAPOFCLIGN = new List<KDGMDEHFOEK>();

	private int FNABKCDNAAD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FIPGIMALIHA;

	private ScrollListChild EAKKDLGEDJN;

	private SmoothMask GAHJJKDAJFO;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FIPGIMALIHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Background");
		EAKKDLGEDJN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_SlideProcess");
		GAHJJKDAJFO = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlide_Content");
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < NCAPOFCLIGN.Count; i++)
		{
			NCAPOFCLIGN.get_Item(i).MHEEICBDOEE();
		}
		NCAPOFCLIGN.Clear();
		EBCMIINADEI.Clear();
		EAKKDLGEDJN.PNIJEOPHBEE();
		FIPGIMALIHA.PNIJEOPHBEE();
	}

	public LFJLAIMELKE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void GNPEAJPFKJJ(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < NCAPOFCLIGN.Count)
		{
			NCAPOFCLIGN.get_Item(FNABKCDNAAD).OCJHPGDFPFE(BBIDFCCAKMM: false);
			FNABKCDNAAD = JFDBEBMJNEE;
			NCAPOFCLIGN.get_Item(FNABKCDNAAD).OCJHPGDFPFE(BBIDFCCAKMM: true);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void HPEJOCHBAFM()
	{
		long count = LKPKEOCIFAI.IDKGOMPHBHP.Count;
		for (int i = 0; i < count; i++)
		{
			KDGMDEHFOEK item = new KDGMDEHFOEK(EAKKDLGEDJN.JBJILGPFMHJ());
			NCAPOFCLIGN.Add(item);
			LayoutElement component = FIPGIMALIHA.JBJILGPFMHJ().GetComponent<LayoutElement>();
			EBCMIINADEI.Add(component);
		}
		int num = 10000;
		for (int num2 = (int)count - 1; num2 >= 0; num2--)
		{
			OAHPCCIACKP dataByIndex = LKPKEOCIFAI.IDKGOMPHBHP.GetDataByIndex(num2);
			int num3 = num - (int)dataByIndex.FJPHINJAGBC;
			NCAPOFCLIGN.get_Item(num2).HJELLJMHDDG(num3);
			EBCMIINADEI.get_Item(num2).flexibleWidth = num3;
			num = (int)dataByIndex.FJPHINJAGBC;
		}
	}

	public void BMIFFDJFELM(uint AIJFCOCOIDE)
	{
		GAHJJKDAJFO.FillAmount = (float)AIJFCOCOIDE / 10000f;
	}
}
