using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDCMMFHNICG : OHHIHILEOGG
{
	private class JJBKGGKBPAB
	{
		public Text JOOFEJIOFPO;

		public Text LILEADAFNMB;

		public Button PGPGDMDFONA;

		public RectTransform DCBFDAKGNMO;

		public RectTransform IMHIHCIEABM;

		public Image FDICMEEPPGO;

		public Text MDPHBEDHNFI;

		public Text AJOHJGGBABP;

		public RectTransform GEIBMLMGLKI;

		public GFButton PNKIBPJNPPM;

		public RectTransform MPIJNJIAOMB;

		public RectTransform HDNOCBKKKCH;

		public RectTransform HFIPFIJPNDL;

		public Image JLAOPHIJGLJ;

		public Text BALPIFAECBK;

		public RectTransform JMDKAKKIACM;

		public JJBKGGKBPAB(GameObject LLJMDMEOLKJ)
		{
			LuaBindingNew componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			JOOFEJIOFPO = componentInChildren.GMBACJEEACH<Text>("mText_ExtraNum");
			LILEADAFNMB = componentInChildren.GMBACJEEACH<Text>("mText_ChallengeNum");
			PGPGDMDFONA = componentInChildren.GMBACJEEACH<Button>("mBtn_Hint");
			DCBFDAKGNMO = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpExtra");
			IMHIHCIEABM = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpChallenge");
			FDICMEEPPGO = componentInChildren.GMBACJEEACH<Image>("mImage_Bg");
			MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
			AJOHJGGBABP = componentInChildren.GMBACJEEACH<Text>("mText_ChallengeTitle");
			GEIBMLMGLKI = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_TextDec");
			PNKIBPJNPPM = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Avatar");
			MPIJNJIAOMB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Add");
			HDNOCBKKKCH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
			HFIPFIJPNDL = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Avatar");
			JLAOPHIJGLJ = componentInChildren.GMBACJEEACH<Image>("mImg_Avatar");
			BALPIFAECBK = componentInChildren.GMBACJEEACH<Text>("mText_Des");
			JMDKAKKIACM = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_HintRedPoint");
		}
	}

	private uint PIKKLLGDAFK;

	private uint MHINIHNAKLO;

	private MFPBCEEADJK GHIBHHMOPPN;

	private CPCBPKGPFOG HCEDGMFPMMF;

	private JJBKGGKBPAB BBMNEBPFMPL;

	private string DGDFIPPNFFF = "WeaponModGun";

	private KHCMNEHDGJD GMAFOHEBMIB;

	private void AABPHEFGLGL(bool ONFGCOFLKCN)
	{
		int num = HNPDKPBBNJF.PKJPHFKJKFG(IPJEBGDPLAL.WeaponModStage);
		bool eCACABAAFDJ = GHIBHHMOPPN.IHCHOJFOAAJ == num && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ModGunRecommend);
		BBMNEBPFMPL.PNKIBPJNPPM.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
		int num2 = PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_" + DGDFIPPNFFF, 0);
		BBMNEBPFMPL.HDNOCBKKKCH.gameObject.JMHGAPHAOEO(num2 == 0);
		uint num3 = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(Singleton<AccountNetCmdHandler>.Instance.LCIGCPDIAJL());
		if (num3 != 0)
		{
			BBMNEBPFMPL.MPIJNJIAOMB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			BBMNEBPFMPL.HFIPFIJPNDL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num3);
			string text = "1A2C33";
			if (dataById.LLHOLOLDGHL == 4)
			{
				text = "AC65E8";
			}
			else if (dataById.LLHOLOLDGHL == 5)
			{
				text = "EDA51C";
			}
			BBMNEBPFMPL.JLAOPHIJGLJ.sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.CLPIBAHMDDP);
			BBMNEBPFMPL.BALPIFAECBK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103502), "<color=#" + text + ">" + dataById.MOLMKCBPIAH.EFBNCCHMFCE + "</color>", "");
			if (ONFGCOFLKCN)
			{
				RepeatedField<uint> repeatedField = LKPKEOCIFAI.NHGMELIBPCD.GetDataById(num3)?.BJHIGAPDGBP;
				if (repeatedField != null && HOMJKCMHFCE.LCKCNCHCODK(repeatedField[0], HOMJKCMHFCE.AMIMOHLAOML.SuitGun))
				{
					FKIMCGPHGID dataById2 = LKPKEOCIFAI.EMFJMALGIBD.GetDataById(repeatedField[0]);
					GMAFOHEBMIB.EFJCHNAHFOB(dataById2.KKGANCLOMCD);
				}
			}
		}
		else
		{
			BBMNEBPFMPL.MPIJNJIAOMB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			BBMNEBPFMPL.HFIPFIJPNDL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			BBMNEBPFMPL.BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(103501);
			GMAFOHEBMIB.CIODAKDLDBJ();
		}
	}

	public void HBGGBLLJILB(bool GIPKNPHAONB)
	{
		BBMNEBPFMPL.JMDKAKKIACM.KJKHOEOBEPE(GIPKNPHAONB);
	}

	private void BOCNBCKMHOI(Component AAKDAINNPBB, bool KGLHBNLBMMA)
	{
		if (!(AAKDAINNPBB == null))
		{
			AAKDAINNPBB.gameObject.BOCNBCKMHOI(KGLHBNLBMMA);
		}
	}

	public void KNFEPFFHNOO(ButtonEventTriggerListener.KLCLKGNOJHB DALNIJFAHFB)
	{
		MHCKECCEIAH.DCCGIKDBLPO(BBMNEBPFMPL.PGPGDMDFONA.gameObject).onClick = DALNIJFAHFB;
		BBMNEBPFMPL.PGPGDMDFONA.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void NIAEDPLPIOK(GameObject PJIBLJBPEAO)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_" + DGDFIPPNFFF, 1);
		BBMNEBPFMPL.HDNOCBKKKCH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		List<uint> list = new List<uint>();
		uint num = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(Singleton<AccountNetCmdHandler>.Instance.LCIGCPDIAJL());
		if (num != 0)
		{
			list.Add(num);
		}
		EFEAFMAHAIN.OFMEJNLIEHO lCHDHKPOFMB = new EFEAFMAHAIN.OFMEJNLIEHO(list, async (IList<uint> EGEPAPIPAOE) =>
		{
			if (EGEPAPIPAOE.Count > 0)
			{
				uint iHCHOJFOAAJ = EGEPAPIPAOE.get_Item(0);
				Singleton<AccountNetCmdHandler>.Instance.BBGLAGCIPBE(iHCHOJFOAAJ);
			}
			else
			{
				Singleton<AccountNetCmdHandler>.Instance.BBGLAGCIPBE(0u);
			}
			AABPHEFGLGL(ONFGCOFLKCN: true);
		}, 1u, HOMJKCMHFCE.OEFJKLGKDEC(103503));
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChooseChrDialog, lCHDHKPOFMB);
	}

	public override void GCOIBHGFMOC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(BBMNEBPFMPL.PGPGDMDFONA.gameObject).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(BBMNEBPFMPL.PNKIBPJNPPM.gameObject).onClick = null;
		BBMNEBPFMPL.PGPGDMDFONA.KJKHOEOBEPE(JLDANEKNAAH: false);
		PIKKLLGDAFK = 0u;
		GHIBHHMOPPN = null;
		BBMNEBPFMPL = null;
	}

	public HDCMMFHNICG(RectTransform IIHMKDNGOAA, KHCMNEHDGJD CHFDFLNNFEC)
		: base(IIHMKDNGOAA)
	{
		BBMNEBPFMPL = new JJBKGGKBPAB(IIHMKDNGOAA.gameObject);
		GMAFOHEBMIB = CHFDFLNNFEC;
		Singleton<MessageSystemEx>.Instance.AddListener(1430u, HIALCGMLAEN);
		MHCKECCEIAH.DCCGIKDBLPO(BBMNEBPFMPL.PNKIBPJNPPM.gameObject).onClick = NIAEDPLPIOK;
	}

	public new void OOBMAFNFHCM()
	{
		EAHEOGHAAMB();
		NNHECKOKOOD();
		LJGJMGCPGCG();
		AEPHKJEPMDL();
	}

	public void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1430u, HIALCGMLAEN);
	}

	private void LJGJMGCPGCG(DIHPDNLGMIN.GNJLHHLJNPO CKNFLAKJNKG = DIHPDNLGMIN.GNJLHHLJNPO.OnTop)
	{
		BOCNBCKMHOI(BBMNEBPFMPL.DCBFDAKGNMO, KGLHBNLBMMA: false);
		BOCNBCKMHOI(BBMNEBPFMPL.IMHIHCIEABM, KGLHBNLBMMA: false);
		BOCNBCKMHOI(BBMNEBPFMPL.GEIBMLMGLKI, KGLHBNLBMMA: false);
		AABPHEFGLGL(CKNFLAKJNKG == DIHPDNLGMIN.GNJLHHLJNPO.OnShowStart);
		Debug.Log(MHINIHNAKLO);
		int num = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(HCEDGMFPMMF.EPKOKPLGNFI, KAFGHMIAFED: true, 0L);
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(HCEDGMFPMMF.GCANBMFJJIN, ignoreEmpty: true);
		uint num2 = 0u;
		if (dataById != null && HCEDGMFPMMF.EPKOKPLGNFI != 0 && dataById.LNGFOILBKBF.TryGetValue(HCEDGMFPMMF.EPKOKPLGNFI, out var value))
		{
			num2 = value;
		}
		if (HCEDGMFPMMF.EPKOKPLGNFI != 0 && num2 != 0)
		{
			MapField<uint, KDPAGOKLCAH> mapField = Singleton<AccountNetCmdHandler>.Instance.DBCJFCMEBJG();
			bool flag = false;
			foreach (uint key in mapField.Keys)
			{
				if (LKPKEOCIFAI.ILGNFMPHBPM.GetDataById((int)key).OGHCFDDBOEP.Count > 0)
				{
					flag = true;
				}
			}
			if (flag)
			{
				uint num3 = 0u;
				foreach (KeyValuePair<uint, KDPAGOKLCAH> item in mapField)
				{
					if (item.Value.CDBNNOBMGMK > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
					{
						CFGJFMNHKLD dataById2 = LKPKEOCIFAI.ILGNFMPHBPM.GetDataById(item.Key);
						if (dataById2.JCJHFIJDFOB.ContainsKey(HCEDGMFPMMF.EPKOKPLGNFI))
						{
							num3 += dataById2.JCJHFIJDFOB[HCEDGMFPMMF.EPKOKPLGNFI];
						}
					}
				}
				string text = $"<color=#F0AF14>{num}</color>/{num2}";
				BBMNEBPFMPL.JOOFEJIOFPO.text = text;
				BOCNBCKMHOI(BBMNEBPFMPL.GEIBMLMGLKI, KGLHBNLBMMA: true);
			}
			else
			{
				string text2 = $"<color=#FFFFFF>{num}</color>/{num2}";
				BBMNEBPFMPL.JOOFEJIOFPO.text = text2;
			}
			if (num != 0)
			{
				BOCNBCKMHOI(BBMNEBPFMPL.DCBFDAKGNMO, KGLHBNLBMMA: true);
			}
			return;
		}
		uint num4 = GHIBHHMOPPN.CICBJAGANKJ;
		if (num4 == 0)
		{
			return;
		}
		BOCNBCKMHOI(BBMNEBPFMPL.IMHIHCIEABM, KGLHBNLBMMA: true);
		num = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(num4, KAFGHMIAFED: true, 0L);
		MapField<uint, KDPAGOKLCAH> mapField2 = Singleton<AccountNetCmdHandler>.Instance.DBCJFCMEBJG();
		bool flag2 = false;
		foreach (uint key2 in mapField2.Keys)
		{
			if (LKPKEOCIFAI.ILGNFMPHBPM.GetDataById((int)key2).OGHCFDDBOEP.Count > 0)
			{
				flag2 = true;
			}
		}
		if (flag2)
		{
			uint num5 = 0u;
			foreach (KeyValuePair<uint, KDPAGOKLCAH> item2 in mapField2)
			{
				if (item2.Value.CDBNNOBMGMK > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
				{
					CFGJFMNHKLD dataById3 = LKPKEOCIFAI.ILGNFMPHBPM.GetDataById(item2.Key);
					if (dataById3.JCJHFIJDFOB.ContainsKey(num4))
					{
						num5 += dataById3.JCJHFIJDFOB[num4];
					}
				}
			}
			MFPBCEEADJK gHIBHHMOPPN = GHIBHHMOPPN;
			dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(gHIBHHMOPPN.AKEPCIAHMJC);
			num2 = 0u;
			if (dataById != null && dataById.LNGFOILBKBF.TryGetValue(gHIBHHMOPPN.CICBJAGANKJ, out var value2))
			{
				num2 = value2;
			}
			string text3 = $"<color=#F0AF14>{num}</color>/{num2}";
			BBMNEBPFMPL.LILEADAFNMB.text = text3;
			BOCNBCKMHOI(BBMNEBPFMPL.GEIBMLMGLKI, KGLHBNLBMMA: true);
		}
		else
		{
			MFPBCEEADJK gHIBHHMOPPN2 = GHIBHHMOPPN;
			dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(gHIBHHMOPPN2.AKEPCIAHMJC);
			num2 = 0u;
			if (dataById != null && dataById.LNGFOILBKBF.TryGetValue(gHIBHHMOPPN2.CICBJAGANKJ, out var value3))
			{
				num2 = value3;
			}
			string text4 = $"<color=#FFFFFF>{num}</color>/{num2}";
			BBMNEBPFMPL.LILEADAFNMB.text = text4;
		}
		string text5 = HOMJKCMHFCE.OEFJKLGKDEC((int)GHIBHHMOPPN.JLIFLHHJAEI);
		BBMNEBPFMPL.AJOHJGGBABP.text = text5;
	}

	public void PKBKGFGNFBL(uint PIKKLLGDAFK, uint MHINIHNAKLO, DIHPDNLGMIN.GNJLHHLJNPO CKNFLAKJNKG = DIHPDNLGMIN.GNJLHHLJNPO.OnTop)
	{
		this.PIKKLLGDAFK = PIKKLLGDAFK;
		this.MHINIHNAKLO = MHINIHNAKLO;
		GHIBHHMOPPN = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(PIKKLLGDAFK);
		HCEDGMFPMMF = LKPKEOCIFAI.NLLBDMOIFII.GetDataById(MHINIHNAKLO);
		LJGJMGCPGCG(CKNFLAKJNKG);
	}

	private void EAHEOGHAAMB()
	{
		if (GHIBHHMOPPN != null)
		{
			BBMNEBPFMPL.MDPHBEDHNFI.text = GHIBHHMOPPN.LOFOELMBDBM.EFBNCCHMFCE;
		}
	}

	private void HIALCGMLAEN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (PIKKLLGDAFK != 0 && DKMPBDOFJNA.PGLIFEADPLM is uint mHINIHNAKLO)
		{
			PKBKGFGNFBL(PIKKLLGDAFK, mHINIHNAKLO);
		}
	}

	private void NNHECKOKOOD()
	{
		bool flag = true;
		for (int i = 0; i < GHIBHHMOPPN.FBCOBKDKNDG.Count; i++)
		{
			uint iEIBFCDKJDK = GHIBHHMOPPN.FBCOBKDKNDG[i];
			flag = flag && Singleton<KILGDGPEMBF>.Instance.DFDCJEJFMNG(iEIBFCDKJDK);
			if (!flag)
			{
				break;
			}
		}
	}

	[CompilerGenerated]
	private async void NAAEIFBADAB(IList<uint> EGEPAPIPAOE)
	{
		if (EGEPAPIPAOE.Count > 0)
		{
			uint iHCHOJFOAAJ = EGEPAPIPAOE.get_Item(0);
			Singleton<AccountNetCmdHandler>.Instance.BBGLAGCIPBE(iHCHOJFOAAJ);
		}
		else
		{
			Singleton<AccountNetCmdHandler>.Instance.BBGLAGCIPBE(0u);
		}
		AABPHEFGLGL(ONFGCOFLKCN: true);
	}

	private void AEPHKJEPMDL()
	{
		CPCBPKGPFOG dataById = LKPKEOCIFAI.NLLBDMOIFII.GetDataById(MHINIHNAKLO);
		BBMNEBPFMPL.FDICMEEPPGO.sprite = APCFNMEIDEM.DJPIJMGCPPB(dataById.GPCAEFFCAME);
	}
}
