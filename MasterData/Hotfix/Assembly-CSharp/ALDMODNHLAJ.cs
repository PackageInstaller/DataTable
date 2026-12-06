using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ALDMODNHLAJ
{
	private KHPEGFKDONB DOOKDDOEPED;

	public uint NAJIIMOICOE;

	private long LGFAONMHIMA;

	public PLJKGHBCCNC AMMIMNMLBLG;

	public bool AEMBKGEGPNE;

	public bool KPEGDNEHICJ;

	public string DOENJMFOPIF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	private RectTransform FBIJGPNLDOE;

	private RectTransform HDNOCBKKKCH;

	private RectTransform BHKOOKHEOHA;

	private RectTransform FNGDPHLLAIN;

	private Image JBBKCJMPHKB;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void PJMOFPFFLAO()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - LGFAONMHIMA;
		uint num2 = AMMIMNMLBLG.AONOBFFFPFK * 60;
		AEMBKGEGPNE = num >= 0 && num >= num2;
		KPEGDNEHICJ = Singleton<GAIMAAJAEGN>.Instance.JBCLJKHDFHI(NAJIIMOICOE);
		if (!AEMBKGEGPNE)
		{
			DOENJMFOPIF = NJLJGIPKOMP.DPNHHMCGAOC(LGFAONMHIMA + num2);
			DOENJMFOPIF = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(420005), DOENJMFOPIF);
		}
		else if (!KPEGDNEHICJ)
		{
			DOENJMFOPIF = "";
			for (int i = 0; i < AMMIMNMLBLG.AKJFLNJEBCF.Count; i++)
			{
				uint num3 = AMMIMNMLBLG.AKJFLNJEBCF[i];
				GBBGALKHGAE dataById = LKPKEOCIFAI.OCFCDFCAEDK.GetDataById(num3);
				if (dataById != null)
				{
					DOENJMFOPIF += JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC);
					if (i < AMMIMNMLBLG.AKJFLNJEBCF.Count - 1)
					{
						DOENJMFOPIF += ";";
					}
				}
			}
		}
		if (AEMBKGEGPNE && KPEGDNEHICJ)
		{
			BDOHHLOOFPP.SetBool("Bool", value: false);
			bool flag = Singleton<GAIMAAJAEGN>.Instance.BLHPDNMJEON(NAJIIMOICOE);
			HDNOCBKKKCH.KJKHOEOBEPE(!flag && !DOOKDDOEPED.CHLCBMGIDNK(NAJIIMOICOE));
		}
		else
		{
			BDOHHLOOFPP.SetBool("Bool", value: true);
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public ALDMODNHLAJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(KHPEGFKDONB DOOKDDOEPED, uint NAJIIMOICOE, long LGFAONMHIMA)
	{
		this.DOOKDDOEPED = DOOKDDOEPED;
		this.NAJIIMOICOE = NAJIIMOICOE;
		this.LGFAONMHIMA = LGFAONMHIMA;
		AMMIMNMLBLG = LKPKEOCIFAI.JJHGCBJDOEL.GetDataById(NAJIIMOICOE);
		FBIJGPNLDOE.KJKHOEOBEPE(AMMIMNMLBLG.PAPJDGEPNMB == 2);
		int num = -1;
		GBBFEFKBNKJ.NCHCMKFKMBF.AGIGCLBHAHL aGIGCLBHAHL = Singleton<GAIMAAJAEGN>.Instance.GILKPHKEFKK(NAJIIMOICOE);
		if (aGIGCLBHAHL != null)
		{
			OMNMNIKIIMC dataById = LKPKEOCIFAI.CKOPOBJMFNH.GetDataById(AMMIMNMLBLG.GMBGEJMOFAI);
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				uint num2 = dataById.BJHIGAPDGBP[dataById.BJHIGAPDGBP.Count - 1 - i];
				if (LKPKEOCIFAI.GILPDNJAIMM.GetDataById(num2).HHJBAGHDJII <= aGIGCLBHAHL.JPHBINHCMEL)
				{
					num = i;
					break;
				}
			}
		}
		if (num >= 0 && num <= 2)
		{
			BHKOOKHEOHA.KJKHOEOBEPE(JLDANEKNAAH: false);
			FNGDPHLLAIN.KJKHOEOBEPE(JLDANEKNAAH: true);
			JBBKCJMPHKB.sprite = PDAMNNPCIGP.CBCCOEEJCOB($"UIRes/Atlas/ActivityMiniGame/Motorcycle/Img_MotorcycleMainLevel_Score{num + 1}");
		}
		else
		{
			BHKOOKHEOHA.KJKHOEOBEPE(JLDANEKNAAH: true);
			FNGDPHLLAIN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		PJMOFPFFLAO();
	}

	public Button MJLBLFMILPK()
	{
		return BHMBNPHKLKN;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		FBIJGPNLDOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBoundless ");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		BHKOOKHEOHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNormal");
		FNGDPHLLAIN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgScore");
		JBBKCJMPHKB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgScore");
	}
}
