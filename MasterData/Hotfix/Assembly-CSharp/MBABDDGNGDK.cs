using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MBABDDGNGDK
{
	private enum MHBLJLKLPCO
	{
		Sended,
		CanSend,
		NoSend
	}

	[CompilerGenerated]
	private sealed class KLIPKFFOIPA
	{
		public RolePublicCmdData friendPublicCmdData;

		internal void EGDIDABKFCE(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
			if (cNGCIHFGPBD != null)
			{
				RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(cNGCIHFGPBD.ELNACDAMPEL, 0L);
				if (friendPublicCmdData != null)
				{
					rolePublicCmdData.IOAGMPDHOMG = friendPublicCmdData.IOAGMPDHOMG;
				}
				rolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
				BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(rolePublicCmdData);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
			}
		}

		public KLIPKFFOIPA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private int GBFDGLCHEBG;

	private NFPAIHFKCCO FBCAAHFOAEA;

	private Action<int, NFPAIHFKCCO> CPMJBAAIPAD;

	private OLDEEANKNNL CFGGIEKCLAJ;

	private FAKAOGGEFPN GJIOOKEJNPF;

	private MHBLJLKLPCO DBOEFIAGFNH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild LJHOJBNIPLB;

	private Text NDCFKGDPIOA;

	private Text KHGHOLHKKCM;

	private Text EGGFMCMCMOK;

	private Text AEAEMNGPIFA;

	private GFButton JJBOALMCFOJ;

	private RectTransform JOLOFOAEDII;

	private RectTransform GMJGMENDLDL;

	private string FCBPIHAHFIK(long NIOCKJHHLHI, long KHKEMDLALPD)
	{
		long num = KHKEMDLALPD - NIOCKJHHLHI;
		if (num <= 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390082));
		}
		long num2 = num / 60 / 60;
		long num3 = num2 / 24;
		if (num2 < 24)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390082));
		}
		return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390417), num3);
	}

	private void CLPBAHLDDKC()
	{
		KLIPKFFOIPA CS_0024_003C_003E8__locals3 = new KLIPKFFOIPA();
		if (GJIOOKEJNPF.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			return;
		}
		CS_0024_003C_003E8__locals3.friendPublicCmdData = Singleton<PDAFHONNGIH>.Instance.OHMLAGNBGHO(FBCAAHFOAEA.KHBLDMLHILE.EEKPIJAHOFK);
		Singleton<PDAFHONNGIH>.Instance.AKHHAFHKOAA(GJIOOKEJNPF.EEKPIJAHOFK, (int ret) =>
		{
			if (ret == -1000001)
			{
				OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
				if (cNGCIHFGPBD != null)
				{
					RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(cNGCIHFGPBD.ELNACDAMPEL, 0L);
					if (CS_0024_003C_003E8__locals3.friendPublicCmdData != null)
					{
						rolePublicCmdData.IOAGMPDHOMG = CS_0024_003C_003E8__locals3.friendPublicCmdData.IOAGMPDHOMG;
					}
					rolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
					BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(rolePublicCmdData);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
				}
			}
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LJHOJBNIPLB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mBtn_PlayerAvatar");
		NDCFKGDPIOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RemarksName");
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		JJBOALMCFOJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Bless");
		JOLOFOAEDII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NoTimes");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void AIMFAGGNGDE(GameObject PJIBLJBPEAO)
	{
		CPMJBAAIPAD?.Invoke(GBFDGLCHEBG, FBCAAHFOAEA);
	}

	public void BBHKCMPPLOE(Action<int, NFPAIHFKCCO> LPGOLOJIIDN)
	{
		CPMJBAAIPAD = LPGOLOJIIDN;
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(int LMOJOLOLOCJ, NFPAIHFKCCO BBGONEENAKE)
	{
		GBFDGLCHEBG = LMOJOLOLOCJ;
		FBCAAHFOAEA = BBGONEENAKE;
		PLPEFHFMAJH pLPEFHFMAJH = BBGONEENAKE.KHBLDMLHILE;
		long kHKEMDLALPD = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		AEAEMNGPIFA.text = FCBPIHAHFIK(pLPEFHFMAJH.PMBNHFBBLDJ, kHKEMDLALPD);
		string text = Singleton<KEOFKJALCNO>.Instance.NFOHNMBCPAM(pLPEFHFMAJH.EEKPIJAHOFK);
		NDCFKGDPIOA.gameObject.JMHGAPHAOEO(text != string.Empty);
		KHGHOLHKKCM.gameObject.JMHGAPHAOEO(text == string.Empty);
		NDCFKGDPIOA.text = text;
		KHGHOLHKKCM.text = pLPEFHFMAJH.MOLMKCBPIAH;
		if (pLPEFHFMAJH.CKDFAGOEICG.LNEHJDCIOMK != 0)
		{
			EGGFMCMCMOK.text = Singleton<KEOFKJALCNO>.Instance.CAHLIDGMMLK(pLPEFHFMAJH.CKDFAGOEICG.LNEHJDCIOMK);
		}
		else if (pLPEFHFMAJH.CKDFAGOEICG.FOLAHKCCLIB != null)
		{
			JDPFJEMAMIN.MHBPNNBFABI.HOLNGHJIKLB hOLNGHJIKLB = pLPEFHFMAJH.CKDFAGOEICG.FOLAHKCCLIB;
			EGGFMCMCMOK.text = Singleton<KEOFKJALCNO>.Instance.AIFMEKNGNAO(hOLNGHJIKLB.KPHCPDGPJBC, hOLNGHJIKLB.AKNKPAIBMKE);
		}
		if (CFGGIEKCLAJ == null)
		{
			CFGGIEKCLAJ = new OLDEEANKNNL(LJHOJBNIPLB.GHHMGPGKEBD());
		}
		CFGGIEKCLAJ.NHICJPKDHFC(CLPBAHLDDKC);
		if (GJIOOKEJNPF == null)
		{
			GJIOOKEJNPF = new FAKAOGGEFPN();
		}
		GJIOOKEJNPF.EEKPIJAHOFK = pLPEFHFMAJH.EEKPIJAHOFK;
		GJIOOKEJNPF.GDCAAELMKBE = pLPEFHFMAJH.GDCAAELMKBE;
		GJIOOKEJNPF.KAPPEHLAOFG = pLPEFHFMAJH.KAPPEHLAOFG;
		GJIOOKEJNPF.FNECFFMCLPM = pLPEFHFMAJH.FNECFFMCLPM;
		CFGGIEKCLAJ.PKBKGFGNFBL(GJIOOKEJNPF);
		bool flag = pLPEFHFMAJH.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID();
		CFGGIEKCLAJ.HGLGGKOKINM(!flag);
		if (BBGONEENAKE.JHOIKBGPPNG == NFPAIHFKCCO.BMLIILCBEON.JOJMEBNLOBC.Send)
		{
			DBOEFIAGFNH = MHBLJLKLPCO.Sended;
		}
		else
		{
			int num = Singleton<KEOFKJALCNO>.Instance.IBEKJDADCMN();
			int num2 = (int)LKPKEOCIFAI.EKBDJOKEDPG.FHENMOIINNK;
			if (num >= num2)
			{
				DBOEFIAGFNH = MHBLJLKLPCO.NoSend;
			}
			else
			{
				DBOEFIAGFNH = MHBLJLKLPCO.CanSend;
			}
		}
		if (flag)
		{
			DBOEFIAGFNH = MHBLJLKLPCO.NoSend;
		}
		JJBOALMCFOJ.gameObject.JMHGAPHAOEO(DBOEFIAGFNH == MHBLJLKLPCO.CanSend);
		JOLOFOAEDII.gameObject.JMHGAPHAOEO(DBOEFIAGFNH == MHBLJLKLPCO.NoSend);
		GMJGMENDLDL.gameObject.JMHGAPHAOEO(DBOEFIAGFNH == MHBLJLKLPCO.Sended);
	}

	public MBABDDGNGDK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(JJBOALMCFOJ).onClick = AIMFAGGNGDE;
		JJBOALMCFOJ.forbidRedundantClick = true;
	}
}
