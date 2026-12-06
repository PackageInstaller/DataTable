using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LBEJEGJLOIO
{
	private uint IHGDNGKAEBP;

	private uint JDELLKJPCJH;

	private bool BJPKAKADIDC;

	private static readonly int AEKKIFDNCHB = Animator.StringToHash("Locked");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private Text MNPGFBDPMJC;

	private Text DAHMOOJFHIJ;

	private GFButton FFMKONOGMHJ;

	private Image JOHIBGPDAMP;

	private Animator IIELBLPBLKC;

	private RectTransform MKLLFHOCHEB;

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1422u, FEJNAIOBFCG);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		FHFFPEKHGMJ();
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public uint BLPHMPLFDJN()
	{
		return LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(IHGDNGKAEBP).IHCHOJFOAAJ;
	}

	public void MAIFJPCNBGP()
	{
		AODKIODEIAG dataById = LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(IHGDNGKAEBP);
		bool flag = Singleton<OAFHAKMMDCN>.Instance.PDMMNBBILFB(dataById.IHCHOJFOAAJ);
		bool flag2 = Singleton<OAFHAKMMDCN>.Instance.NFIENMKLBKK(JDELLKJPCJH, dataById.IHCHOJFOAAJ);
		bool flag3 = Singleton<OAFHAKMMDCN>.Instance.DLCODAEPGOI(dataById.IHCHOJFOAAJ);
		HDNOCBKKKCH.gameObject.SetActive((flag3 && !flag) | flag2);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MNPGFBDPMJC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chr");
		DAHMOOJFHIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name1");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		JOHIBGPDAMP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrHead");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
	}

	private void FEJNAIOBFCG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PKBKGFGNFBL(IHGDNGKAEBP, BJPKAKADIDC, JDELLKJPCJH);
	}

	public LBEJEGJLOIO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PEFEECLIDJG();
	}

	private void DIAOCBNCOLB(GameObject PJIBLJBPEAO)
	{
		AODKIODEIAG dataById = LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(IHGDNGKAEBP);
		if (Singleton<OAFHAKMMDCN>.Instance.NFDJDLKHJMA(JDELLKJPCJH, dataById.IHCHOJFOAAJ))
		{
			int nPFIMMGKEMM = Singleton<OAFHAKMMDCN>.Instance.GFGAJJLNEGP(JDELLKJPCJH, dataById.IHCHOJFOAAJ);
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260019, NJLJGIPKOMP.HOFFFBMMPNI(nPFIMMGKEMM))));
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1421u, this, dataById.IHCHOJFOAAJ);
		}
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, bool NHLLDNKMFMG, uint BBADBPKMNDA)
	{
		IHGDNGKAEBP = IHCHOJFOAAJ;
		BJPKAKADIDC = NHLLDNKMFMG;
		JDELLKJPCJH = BBADBPKMNDA;
		PPLLHILLAJP();
		OJEBPCEDGBL();
	}

	public void GHFBIPNAGJM(bool NMBFAHLNFFF)
	{
		FFMKONOGMHJ.interactable = NMBFAHLNFFF;
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = DIAOCBNCOLB;
	}

	private void PPLLHILLAJP()
	{
		AODKIODEIAG dataById = LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(IHGDNGKAEBP);
		if (dataById.NMFABOJBEAO != string.Empty)
		{
			JOHIBGPDAMP.sprite = APCFNMEIDEM.MGDHICNJGFG(dataById.NMFABOJBEAO);
		}
		else
		{
			JOHIBGPDAMP.sprite = APCFNMEIDEM.MGDHICNJGFG(dataById.OHLLIMACAID);
		}
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.DHHPFKEAOPE);
		DAHMOOJFHIJ.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.DHHPFKEAOPE);
		if (dataById.JPLNIBLBCOI.EFBNCCHMFCE.Length > 7)
		{
			string text = dataById.JPLNIBLBCOI.EFBNCCHMFCE.Substring(0, 7);
			MNPGFBDPMJC.text = text + "...";
		}
		else
		{
			MNPGFBDPMJC.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.JPLNIBLBCOI);
		}
		MKLLFHOCHEB.gameObject.SetActive(!BJPKAKADIDC);
		AODKIODEIAG dataById2 = LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(IHGDNGKAEBP);
		bool flag = Singleton<OAFHAKMMDCN>.Instance.NFDJDLKHJMA(JDELLKJPCJH, dataById2.IHCHOJFOAAJ);
		if (flag)
		{
			int nPFIMMGKEMM = Singleton<OAFHAKMMDCN>.Instance.GFGAJJLNEGP(JDELLKJPCJH, dataById2.IHCHOJFOAAJ);
			string text2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260019, NJLJGIPKOMP.HOFFFBMMPNI(nPFIMMGKEMM)));
			DAHMOOJFHIJ.text = text2;
		}
		IIELBLPBLKC.SetBool(AEKKIFDNCHB, !flag);
		MAIFJPCNBGP();
	}

	private void FHFFPEKHGMJ()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1422u, FEJNAIOBFCG);
	}
}
