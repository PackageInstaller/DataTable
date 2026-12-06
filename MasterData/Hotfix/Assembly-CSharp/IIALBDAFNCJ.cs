using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IIALBDAFNCJ : OHHIHILEOGG
{
	private class OIIDINKMFOM
	{
		public Text DCLHIBHKHKB;

		public GFButton LFKFLJAFHKF;

		public RectTransform HCCCMKBBEIF;

		public RectTransform DLKGNKNFGEA;

		public Image FBPCMDMBEHO;

		public CanvasGroup KPBFJPDCEGC;

		public RectTransform MKLLFHOCHEB;

		public RectTransform GPODBHLHPDP;

		public OIIDINKMFOM(GameObject LLJMDMEOLKJ)
		{
			LuaBindingNew componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			LFKFLJAFHKF = componentInChildren.GMBACJEEACH<GFButton>("mBtn_SimCombatProfessionaItem");
			HCCCMKBBEIF = componentInChildren.GMBACJEEACH<RectTransform>("mObj_RedPoint");
			DLKGNKNFGEA = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Lock");
			FBPCMDMBEHO = componentInChildren.GMBACJEEACH<Image>("mImage_DutyIcon");
			KPBFJPDCEGC = componentInChildren.GMBACJEEACH<CanvasGroup>("mCanvasGroup");
			MKLLFHOCHEB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Line");
			GPODBHLHPDP = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Recommend");
		}
	}

	private uint IEIBFCDKJDK;

	private CPCBPKGPFOG HCEDGMFPMMF;

	private int OFIODIIEEBC;

	private Action<int> DALNIJFAHFB;

	private bool MLAEJJNBIAI;

	private bool LNNJAJPDCIK;

	private OIIDINKMFOM BBMNEBPFMPL;

	public void NGFHOCBBLPB(bool KGLHBNLBMMA)
	{
		BBMNEBPFMPL.GPODBHLHPDP.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
	}

	public override void GCOIBHGFMOC()
	{
		HCEDGMFPMMF = null;
		DALNIJFAHFB = null;
		BBMNEBPFMPL = null;
		UnityEngine.Object.Destroy(OCJJGAOBAFC.gameObject);
	}

	public bool IGEOKNILOCF()
	{
		return MLAEJJNBIAI;
	}

	public CPCBPKGPFOG PPOOJPHMDAB()
	{
		return HCEDGMFPMMF;
	}

	public void PKBKGFGNFBL(uint IEIBFCDKJDK, int OFIODIIEEBC, Action<int> DALNIJFAHFB)
	{
		this.IEIBFCDKJDK = IEIBFCDKJDK;
		HCEDGMFPMMF = LKPKEOCIFAI.NLLBDMOIFII.GetDataById(this.IEIBFCDKJDK);
		this.OFIODIIEEBC = OFIODIIEEBC;
		this.DALNIJFAHFB = DALNIJFAHFB;
		MLAEJJNBIAI = FFCPKNEIDJI();
		LNNJAJPDCIK = ONGEJLLAIFJ();
	}

	public uint EPONAAMJCHJ()
	{
		return HCEDGMFPMMF.AKJFLNJEBCF;
	}

	public bool CPFDFBDLDFF()
	{
		return LNNJAJPDCIK;
	}

	public void GEDICHJCIBN(bool KGLHBNLBMMA)
	{
		BBMNEBPFMPL.MKLLFHOCHEB.gameObject.BOCNBCKMHOI(KGLHBNLBMMA);
	}

	public IIALBDAFNCJ(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		BBMNEBPFMPL = new OIIDINKMFOM(IIHMKDNGOAA.gameObject);
		CPCHHGOFGPK.JPPFKIJODAG(BBMNEBPFMPL.LFKFLJAFHKF.gameObject, PHKMMPGAKNC);
		BBMNEBPFMPL.HCCCMKBBEIF.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
	}

	public bool NAOENJOIJJP()
	{
		return BBMNEBPFMPL.LFKFLJAFHKF.interactable;
	}

	public void PMIBPHFKOAG(bool NMBFAHLNFFF)
	{
		BBMNEBPFMPL.LFKFLJAFHKF.enabled = NMBFAHLNFFF;
	}

	public void IGHBHNGFACP()
	{
		BBMNEBPFMPL.LFKFLJAFHKF.interactable = true;
	}

	public void MLOGMAKDOEA()
	{
		BBMNEBPFMPL.LFKFLJAFHKF.interactable = false;
	}

	private bool ONGEJLLAIFJ()
	{
		return Singleton<KILGDGPEMBF>.Instance.DFDCJEJFMNG(HCEDGMFPMMF.IHCHOJFOAAJ);
	}

	private bool FFCPKNEIDJI()
	{
		if (HCEDGMFPMMF.AKJFLNJEBCF != 0)
		{
			return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(HCEDGMFPMMF.AKJFLNJEBCF);
		}
		return true;
	}

	private void PHKMMPGAKNC()
	{
		DALNIJFAHFB?.Invoke(OFIODIIEEBC);
	}

	public new void OOBMAFNFHCM()
	{
		bool flag = MLAEJJNBIAI && LNNJAJPDCIK;
		BBMNEBPFMPL.FBPCMDMBEHO.gameObject.BOCNBCKMHOI(flag);
		BBMNEBPFMPL.DLKGNKNFGEA.gameObject.BOCNBCKMHOI(!flag);
		if (HCEDGMFPMMF.DHLDFIDOIKP != 0)
		{
			NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(HCEDGMFPMMF.DHLDFIDOIKP);
			BBMNEBPFMPL.FBPCMDMBEHO.sprite = APCFNMEIDEM.NICJEEFJIAD(dataById.HJANMMINPGN);
		}
		else
		{
			BBMNEBPFMPL.FBPCMDMBEHO.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		}
		BBMNEBPFMPL.DCLHIBHKHKB.text = HCEDGMFPMMF.CBLNILEIJLA.EFBNCCHMFCE;
	}
}
