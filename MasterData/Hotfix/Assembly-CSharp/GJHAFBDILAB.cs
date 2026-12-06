using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GJHAFBDILAB
{
	public uint MAHPLAAOBNC;

	private readonly GFButton LGIJLGKEHGO;

	private bool NGOGKGHKNBA;

	private bool JGOFOKFGDKI;

	private bool EILPLGCGFJN;

	private long FNCDCLDNEHD;

	private long ICNAKEEELJO;

	private uint HHPGPDFHFCE;

	private uint JGGOJKINHBF;

	private uint MFKPKHGPOCK;

	private int DFLEKEAPNCA;

	private Action<GJHAFBDILAB> FAPMMFAGJFE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild KOAOKFEEHHA;

	private Animator MDDHODHIMPB;

	private Text IMKIHMAHPHJ;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Image AGOKBDPADPF;

	private RectTransform KNHCHBNEDKL;

	private RectTransform FOAMHCANCNA;

	public int DFGKEMAJING => DFLEKEAPNCA;

	public bool NFKODGGHKBI => NGOGKGHKNBA;

	public bool MMJHOHOADHL => EILPLGCGFJN;

	public bool CHBHOPHEGHL
	{
		get
		{
			if (!NGOGKGHKNBA && MAHPLAAOBNC != 0 && !EILPLGCGFJN && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= FNCDCLDNEHD)
			{
				return FNCDCLDNEHD > 0;
			}
			return false;
		}
	}

	public long PHGHMPLHCJJ => FNCDCLDNEHD;

	public long DEJHDANKMGP => ICNAKEEELJO;

	public uint IKBOIGNNMKI => HHPGPDFHFCE;

	public uint OHFFKFNEOPP => JGGOJKINHBF;

	public uint DMPHBCMIKDG => MFKPKHGPOCK;

	public void PKBKGFGNFBL(uint MAHPLAAOBNC, Action<GJHAFBDILAB> FAPMMFAGJFE = null, uint AIHEPMBNIJA = 0u, int DFLEKEAPNCA = 0)
	{
		this.MAHPLAAOBNC = MAHPLAAOBNC;
		this.FAPMMFAGJFE = FAPMMFAGJFE;
		this.DFLEKEAPNCA = DFLEKEAPNCA;
		NGOGKGHKNBA = false;
		EILPLGCGFJN = false;
		FNCDCLDNEHD = 0L;
		ICNAKEEELJO = 0L;
		HHPGPDFHFCE = 0u;
		MFKPKHGPOCK = 0u;
		if (AGOKBDPADPF != null)
		{
			AGOKBDPADPF.fillAmount = 0f;
		}
		GICGOCMNOEG();
		GEEIGPGPFDB();
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC);
		if (dataById == null)
		{
			return;
		}
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
		if (dataById2 != null)
		{
			new DBOBBPFKBFN(KOAOKFEEHHA.GHHMGPGKEBD()).PKBKGFGNFBL(dataById.HFECNFHCGGM);
			if (DCLHIBHKHKB != null)
			{
				DCLHIBHKHKB.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
			}
			uint oBMMJFNAGLB = 1u;
			if (ALECGJNLLNK != null)
			{
				ALECGJNLLNK.text = "×" + JKDJEHCNDOC(dataById.HDCICCGPIGL, oBMMJFNAGLB, AIHEPMBNIJA, dataById.JFDCJHCLCCB);
			}
			CNDFNNPFBJL();
		}
	}

	public void MHEEICBDOEE()
	{
		EILPLGCGFJN = false;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void GICGOCMNOEG()
	{
		if (LGIJLGKEHGO != null)
		{
			LGIJLGKEHGO.interactable = !NGOGKGHKNBA && !JGOFOKFGDKI;
		}
	}

	private void IENHJLMKDOE()
	{
		if (!(AGOKBDPADPF == null) && ICNAKEEELJO > 0)
		{
			long num = FNCDCLDNEHD - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num < 0)
			{
				num = 0L;
			}
			AGOKBDPADPF.fillAmount = Mathf.Clamp01(1f - (float)num / (float)ICNAKEEELJO);
		}
	}

	public void CJAEKACFDDN(long JIOKLLGBMKC)
	{
		FNCDCLDNEHD = JIOKLLGBMKC;
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= FNCDCLDNEHD)
		{
			EILPLGCGFJN = false;
			JHCLDGJNNAJ(2);
			if (AGOKBDPADPF != null)
			{
				AGOKBDPADPF.fillAmount = 1f;
			}
		}
		else
		{
			EILPLGCGFJN = true;
			IENHJLMKDOE();
		}
	}

	public void CNDFNNPFBJL()
	{
		if (NGOGKGHKNBA || MAHPLAAOBNC == 0)
		{
			FOAMHCANCNA.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		bool jLDANEKNAAH = Singleton<MHJIIPMGNOD>.Instance.ONHPBKPIILK(MAHPLAAOBNC) < 1;
		FOAMHCANCNA.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public static long ABEEEEJLEPC(uint GBLMEBJJGJL, uint OBMMJFNAGLB, uint AIHEPMBNIJA, uint FKJJGPHLCDO = 0u)
	{
		if (GBLMEBJJGJL == 0 || OBMMJFNAGLB == 0)
		{
			return 0L;
		}
		int num = ((AIHEPMBNIJA == 0) ? 1000 : Singleton<MHJIIPMGNOD>.Instance.OKHHEJOOBPL(AIHEPMBNIJA));
		int num2 = ((FKJJGPHLCDO == 0) ? 1000 : Singleton<MHJIIPMGNOD>.Instance.PNKKOOECFOC(FKJJGPHLCDO));
		if (num <= 0)
		{
			num = 1;
		}
		if (num2 <= 0)
		{
			num2 = 1;
		}
		long num3 = (long)Math.Floor((float)GBLMEBJJGJL / ((float)num / 1000f) / ((float)num2 / 1000f));
		if (num3 < 0)
		{
			num3 = 0L;
		}
		return num3 * OBMMJFNAGLB;
	}

	private void GEEIGPGPFDB()
	{
		foreach (Transform item in KOAOKFEEHHA.transform)
		{
			if (item.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
	}

	public void LKOLLIOIEBI(Action CKEAAHJJKIJ = null)
	{
		if (!EILPLGCGFJN)
		{
			return;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= FNCDCLDNEHD)
		{
			EILPLGCGFJN = false;
			JHCLDGJNNAJ(2);
			if (AGOKBDPADPF != null)
			{
				AGOKBDPADPF.fillAmount = 1f;
			}
			CKEAAHJJKIJ?.Invoke();
		}
		else
		{
			IENHJLMKDOE();
		}
	}

	public void JGIKLODKMBM(bool OOCIJJKLLCI, uint MFKPKHGPOCK, EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG CMGICGNOAJD, Action<GJHAFBDILAB> FAPMMFAGJFE = null, uint AIHEPMBNIJA = 0u)
	{
		this.FAPMMFAGJFE = FAPMMFAGJFE;
		this.MFKPKHGPOCK = MFKPKHGPOCK;
		DFLEKEAPNCA = (int)MFKPKHGPOCK;
		EILPLGCGFJN = false;
		HHPGPDFHFCE = 0u;
		JGGOJKINHBF = 0u;
		AGOKBDPADPF.fillAmount = 0f;
		if (!OOCIJJKLLCI || CMGICGNOAJD == null || CMGICGNOAJD.PJANDAKLMFD == 0)
		{
			MAHPLAAOBNC = 0u;
			NGOGKGHKNBA = true;
			JGOFOKFGDKI = false;
			FNCDCLDNEHD = 0L;
			ICNAKEEELJO = 0L;
			GEEIGPGPFDB();
			JHCLDGJNNAJ(3);
			FOAMHCANCNA.KJKHOEOBEPE(JLDANEKNAAH: false);
			GICGOCMNOEG();
			return;
		}
		NGOGKGHKNBA = false;
		PKBKGFGNFBL(CMGICGNOAJD.PJANDAKLMFD, FAPMMFAGJFE, AIHEPMBNIJA, (int)MFKPKHGPOCK);
		FOAMHCANCNA.KJKHOEOBEPE(JLDANEKNAAH: false);
		this.MFKPKHGPOCK = MFKPKHGPOCK;
		DFLEKEAPNCA = (int)MFKPKHGPOCK;
		HHPGPDFHFCE = CMGICGNOAJD.PLOJGEPEHHL;
		JGGOJKINHBF = CMGICGNOAJD.OHFFKFNEOPP;
		bool flag = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CMGICGNOAJD.OLHCEDOOEKK;
		JHCLDGJNNAJ((!flag) ? 1 : 2);
		GICGOCMNOEG();
		if (ALECGJNLLNK != null)
		{
			ALECGJNLLNK.text = "×" + CMGICGNOAJD.OHFFKFNEOPP;
		}
		if (flag)
		{
			FNCDCLDNEHD = CMGICGNOAJD.OLHCEDOOEKK;
			if (AGOKBDPADPF != null)
			{
				AGOKBDPADPF.fillAmount = 1f;
			}
			return;
		}
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(CMGICGNOAJD.PJANDAKLMFD, ignoreEmpty: true);
		ICNAKEEELJO = ((dataById != null) ? ABEEEEJLEPC(dataById.APHEOMOOJKF, CMGICGNOAJD.PLOJGEPEHHL, AIHEPMBNIJA, dataById.JFDCJHCLCCB) : 0);
		if (ICNAKEEELJO <= 0)
		{
			ICNAKEEELJO = 1L;
		}
		FNCDCLDNEHD = CMGICGNOAJD.OLHCEDOOEKK;
		EILPLGCGFJN = true;
		IENHJLMKDOE();
	}

	public void JHCLDGJNNAJ(int FJNECCFGFAL)
	{
		if (MDDHODHIMPB != null)
		{
			MDDHODHIMPB.SetInteger("Switch", FJNECCFGFAL);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		MDDHODHIMPB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESScienceComposeItem");
		IMKIHMAHPHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Empty");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		KNHCHBNEDKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgHL");
		FOAMHCANCNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock");
	}

	public static uint JKDJEHCNDOC(uint PGCNJGEPIEH, uint OBMMJFNAGLB, uint AIHEPMBNIJA, uint FKJJGPHLCDO = 0u)
	{
		if (PGCNJGEPIEH == 0 || OBMMJFNAGLB == 0)
		{
			return 0u;
		}
		int num = Singleton<MHJIIPMGNOD>.Instance.DBDIECLFJLL(FKJJGPHLCDO);
		if (num <= 0)
		{
			num = 1000;
		}
		return (uint)Math.Floor((float)PGCNJGEPIEH * ((float)num / 1000f)) * OBMMJFNAGLB;
	}

	public GJHAFBDILAB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LGIJLGKEHGO = IIHMKDNGOAA.GetComponent<GFButton>();
		if (IMKIHMAHPHJ != null)
		{
			IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2018038);
		}
		if (LGIJLGKEHGO != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = LFOBCGNGCPB;
		}
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		JGOFOKFGDKI = AEGBDPPNNHC;
		GICGOCMNOEG();
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		if (!NGOGKGHKNBA)
		{
			FAPMMFAGJFE?.Invoke(this);
		}
	}
}
