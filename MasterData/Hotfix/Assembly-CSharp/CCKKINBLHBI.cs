using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CCKKINBLHBI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class LNLIEIMGPIK
	{
		public CCKKINBLHBI _003C_003E4__this;

		public uint _submoduleId;

		internal void INIFJEHAPPG()
		{
			_003C_003E4__this.CFHIPHDPNFF(_submoduleId);
		}

		public LNLIEIMGPIK()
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

	private uint DJNFMGONDPM;

	private uint KDABBICNPDJ;

	private Dictionary<uint, EIHMCBFJKCK> NKNHGMDPAOP = new Dictionary<uint, EIHMCBFJKCK>();

	private DALANANJKPD ECHMEODICMO;

	private KCGABDGICPG LCKIJLBGJKO;

	private MFNFLIEADHP AIEEOHNGEGG;

	private FIIHKPPPKLA KNPGPGKIGOM;

	private AJKNCHEJGEA PEKEFNBJNHJ;

	private AJKNCHEJGEA OLIHHOFNDOL;

	public static uint GFFDLAIBOMC = 176502u;

	private static uint NHNKMBPDIMJ = 5u;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text AEAEMNGPIFA;

	private Text MDJHMONOKAJ;

	private Text ALECGJNLLNK;

	private Text MKPNIMBEHGA;

	private Text PCDAIGGMDHP;

	private Text KFHBKPNFOLI;

	private Text JELBFNDMMMF;

	private Text FMMGFNCEGCG;

	private GFButton MEOEIIDBAIO;

	private GFButton ALCNDGNNJGF;

	private GFButton ODJHMGOABKM;

	private GFButton BMFLGJDEFJK;

	private GFButton ODMAPHHAGMC;

	private Button IMBBKLOFMAA;

	private Button CAHPDPEEBFC;

	private Button AJIAMBNCPLM;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild NFOGLFEOGKJ;

	private ScrollListChild CAGOOGALKNF;

	private RectTransform BIADDINIJDP;

	private RectTransform FOJDEKDGKJO;

	private RectTransform AGCGFGAFECA;

	private Text PNHHJKCMLCP;

	private RectTransform FGGNEDGFHEO;

	private RectTransform NMNNFCFIBOE;

	private RectTransform JCHINCDOGGM;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private RectTransform PPJLLJAAKJN;

	private RectTransform LAJMPDNBNJG;

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		Singleton<FDBHFFLALCK>.Instance.OCLEACEAJMH(DJNFMGONDPM, KDABBICNPDJ);
		JELKHJJEHDL();
		JMIMJLGFKGJ();
		OCLEOMFCKIB();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public CCKKINBLHBI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		JMIMJLGFKGJ();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MLMKNPCIAIB(CFPODFFLANF.RefreshRedPoint, JMIMJLGFKGJ);
		MLMKNPCIAIB(1152u, FGIGFEIJEMG);
		MLMKNPCIAIB(OCCHHEPOCNL.ThemeActivityEnd, LKGAFLNJHPK);
		MLMKNPCIAIB(6011u, ODFEFCOAJDA);
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(MEOEIIDBAIO).onClick = NKDFCACHBJG;
		ButtonEventTriggerListener.GMBACJEEACH(ALCNDGNNJGF).onClick = MEBGPKLLOPA;
		if (MMCIMBBDCPD.CEGOMBCLFEM is uint dJNFMGONDPM)
		{
			DJNFMGONDPM = dJNFMGONDPM;
		}
		else
		{
			DJNFMGONDPM = 15001u;
		}
		Singleton<FDBHFFLALCK>.Instance.OCLEACEAJMH(DJNFMGONDPM, KDABBICNPDJ);
		Singleton<MGAKAMGODCN>.Instance.BBKJLDMDLAG = DJNFMGONDPM;
		ECHMEODICMO = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(DJNFMGONDPM);
		KDABBICNPDJ = ECHMEODICMO.DJLAMPPNPGE[0];
		LCKIJLBGJKO = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		AIEEOHNGEGG = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(LCKIJLBGJKO.FNFIJGALEAC);
		MDPHBEDHNFI.text = ECHMEODICMO.LOFOELMBDBM.EFBNCCHMFCE;
		KNPGPGKIGOM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(LCKIJLBGJKO.JCBIJCJMMHJ);
		if (KNPGPGKIGOM != null)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(KNPGPGKIGOM.PJGLDKEOBNI);
			DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(KNPGPGKIGOM.DPNEGCDHJHI);
			string arg = dateTime.ToString("yyyy.MM.dd/HH:mm");
			string arg2 = dateTime2.ToString("yyyy.MM.dd/HH:mm");
			AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(274308), arg, arg2);
			KNNGPIDBHCE();
		}
		ButtonEventTriggerListener.GMBACJEEACH(ODJHMGOABKM).onClick = MCMGNPGGMHL;
		ButtonEventTriggerListener.GMBACJEEACH(BMFLGJDEFJK).onClick = ADLMNONNEKA;
		ButtonEventTriggerListener.GMBACJEEACH(ODMAPHHAGMC).onClick = FOEFMDEABCJ;
		HMFDPAGOLHP(23001u, IMBBKLOFMAA.transform);
		HMFDPAGOLHP(23003u, CAHPDPEEBFC.transform);
		HMFDPAGOLHP(23002u, AJIAMBNCPLM.transform);
		IDJFLOAMICM();
	}

	[CompilerGenerated]
	private void NPMBLNPFPHI(object BPHHALPPCME)
	{
		IDJFLOAMICM();
	}

	private void MEBGPKLLOPA(GameObject PJIBLJBPEAO)
	{
		if (AIEEOHNGEGG.IHKPHLFBMKJ.TryGetValue(11001u, out var value))
		{
			PMFKKOLKOEO.LEAPIPKKACH dMLAAAJAFLL = new PMFKKOLKOEO.LEAPIPKKACH(value);
			Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN(dMLAAAJAFLL);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IDJFLOAMICM()
	{
		JELKHJJEHDL();
		JMIMJLGFKGJ();
		OCLEOMFCKIB();
		if (AIEEOHNGEGG == null)
		{
			return;
		}
		long num = long.MaxValue;
		long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (KeyValuePair<uint, uint> item in AIEEOHNGEGG.HOADMGEFGNP)
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(item.Value);
			if (dataById == null)
			{
				continue;
			}
			if (num2 < dataById.EFEEKGFGNAF())
			{
				long num3 = dataById.EFEEKGFGNAF() - num2;
				if (num > num3)
				{
					num = num3;
				}
			}
			else if (num2 < dataById.COCEFBFAFOA())
			{
				long num4 = dataById.COCEFBFAFOA() - num2;
				if (num > num4)
				{
					num = num4;
				}
			}
		}
		if (KNPGPGKIGOM != null)
		{
			if (num2 < KNPGPGKIGOM.EFEEKGFGNAF())
			{
				long num5 = KNPGPGKIGOM.EFEEKGFGNAF() - num2;
				if (num > num5)
				{
					num = num5;
				}
			}
			else if (num2 < KNPGPGKIGOM.COCEFBFAFOA())
			{
				long num6 = KNPGPGKIGOM.COCEFBFAFOA() - num2;
				if (num >= num6)
				{
					num = num6;
					if (OLIHHOFNDOL == null)
					{
						OLIHHOFNDOL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
						{
							KNNGPIDBHCE();
						}, null, 0);
					}
				}
			}
		}
		if (num != long.MaxValue)
		{
			DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL((uint)num2);
			uint num7 = 0u;
			num7 = ((dateTime.Hour < NHNKMBPDIMJ) ? (NJLJGIPKOMP.CMICHFAEINJ() + NHNKMBPDIMJ * 3600) : (NJLJGIPKOMP.MLKPLLMDONJ() + NHNKMBPDIMJ * 3600));
			long num8 = num7 - num2;
			if (num > num8)
			{
				num = num8;
			}
		}
		if (num != long.MaxValue)
		{
			num++;
			PEKEFNBJNHJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object BPHHALPPCME) =>
			{
				IDJFLOAMICM();
			});
		}
	}

	private void KOALMJLMCPE(uint OILOCBFJNAI, RectTransform NDHJNFKKDJJ, RectTransform IEHCBIACCLL, Text MEGHLNMGPLF, Text HDDMCBLGPID)
	{
		bool flag = Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out var _, out var PAPJDGEPNMB);
		if (PAPJDGEPNMB == 1 || PAPJDGEPNMB == 2)
		{
			NDHJNFKKDJJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			MEGHLNMGPLF.text = HOMJKCMHFCE.OEFJKLGKDEC(274322);
		}
		else
		{
			NDHJNFKKDJJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (flag || PAPJDGEPNMB == 4)
		{
			IEHCBIACCLL.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (PAPJDGEPNMB == 4)
			{
				HDDMCBLGPID.text = HOMJKCMHFCE.OEFJKLGKDEC(274323);
			}
			else
			{
				if (!AIEEOHNGEGG.JFGMAJNDNND.TryGetValue(OILOCBFJNAI, out var value))
				{
					return;
				}
				AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(value, ignoreEmpty: true);
				float num = 0f;
				if (dataById.INJMNEOMHJB.Count > 0)
				{
					int num2 = Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(dataById.IHCHOJFOAAJ);
					uint num3 = dataById.INJMNEOMHJB[dataById.INJMNEOMHJB.Count - 1];
					num = math.floor((float)num2 / (float)num3 * 100f);
				}
				else
				{
					List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(dataById.IHCHOJFOAAJ, EPDPIGGHLGA: false);
					float num4 = 0f;
					for (int i = 0; i < list.Count; i++)
					{
						if (Singleton<MGAKAMGODCN>.Instance.OFLBACIGMDO(dataById.JCBIJCJMMHJ, list.get_Item(i).IHCHOJFOAAJ))
						{
							num4++;
						}
					}
					num = math.floor(num4 / (float)list.Count * 100f);
				}
				num = Mathf.Min(num, 100f);
				HDDMCBLGPID.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(274321), num);
			}
		}
		else
		{
			IEHCBIACCLL.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void ODFEFCOAJDA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ >= (long)(ulong)(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void HMFDPAGOLHP(uint OILOCBFJNAI, Transform PPJGFEAOAKE)
	{
		LNLIEIMGPIK CS_0024_003C_003E8__locals7 = new LNLIEIMGPIK();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		MapField<uint, uint> mapField = AIEEOHNGEGG.HOADMGEFGNP;
		EIHMCBFJKCK eIHMCBFJKCK = new EIHMCBFJKCK(PPJGFEAOAKE);
		CS_0024_003C_003E8__locals7._submoduleId = OILOCBFJNAI;
		uint cILOLBFHGEB = 0u;
		if (mapField.ContainsKey(CS_0024_003C_003E8__locals7._submoduleId))
		{
			cILOLBFHGEB = mapField[CS_0024_003C_003E8__locals7._submoduleId];
		}
		bool flag = OILOCBFJNAI == 2001 || OILOCBFJNAI == 2005;
		eIHMCBFJKCK.PKBKGFGNFBL(KDABBICNPDJ, CS_0024_003C_003E8__locals7._submoduleId, cILOLBFHGEB, flag, () =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals7._submoduleId);
		});
		if (flag)
		{
			uint jBNLGMDCFFI = AIEEOHNGEGG.JFGMAJNDNND[OILOCBFJNAI];
			eIHMCBFJKCK.PKGCMHDMGHN(Singleton<MGAKAMGODCN>.Instance.DBOHBLJILEI(jBNLGMDCFFI));
			eIHMCBFJKCK.BNGPMGBBNEO(jBNLGMDCFFI);
		}
		NKNHGMDPAOP.Add(OILOCBFJNAI, eIHMCBFJKCK);
	}

	private void MCMGNPGGMHL(GameObject PJIBLJBPEAO)
	{
		CFHIPHDPNFF(2003u);
	}

	private void LKGAFLNJHPK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num != 0 && num == KDABBICNPDJ)
		{
			Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
		}
	}

	private void JELKHJJEHDL()
	{
	}

	private void FOEFMDEABCJ(GameObject PJIBLJBPEAO)
	{
		CFHIPHDPNFF(2002u);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MDJHMONOKAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LastTime");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MKPNIMBEHGA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Per");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
		KFHBKPNFOLI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Per_1");
		JELBFNDMMMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock_1");
		FMMGFNCEGCG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Per_2");
		MEOEIIDBAIO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Popularity");
		ALCNDGNNJGF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Story");
		ODJHMGOABKM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Ordinary");
		BMFLGJDEFJK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hard");
		ODMAPHHAGMC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Challenge");
		IMBBKLOFMAA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnEnterAudition");
		CAHPDPEEBFC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnEnterCardFlip");
		AJIAMBNCPLM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnEnterCandyCatch");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		NFOGLFEOGKJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_RedPoint");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		FOJDEKDGKJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock_1");
		AGCGFGAFECA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock_2");
		PNHHJKCMLCP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock_2");
		FGGNEDGFHEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPrograss");
		NMNNFCFIBOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPrograss_1");
		JCHINCDOGGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPrograss_2");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		PPJLLJAAKJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_2");
		LAJMPDNBNJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_3");
	}

	private void JMIMJLGFKGJ()
	{
		ALECGJNLLNK.text = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(GFFDLAIBOMC, MDNIILLFDAD: false, 0L).ToString();
		HCCCMKBBEIF.KJKHOEOBEPE(Singleton<FDBHFFLALCK>.Instance.EGKOIPLPCNN(KDABBICNPDJ, 2003u, CCFOGINKHGI: true, OAEFANHMKGK: false));
		HLCPHHNFPDO.KJKHOEOBEPE(Singleton<FDBHFFLALCK>.Instance.EGKOIPLPCNN(KDABBICNPDJ, 2004u, CCFOGINKHGI: true, OAEFANHMKGK: false));
		PPJLLJAAKJN.KJKHOEOBEPE(Singleton<FDBHFFLALCK>.Instance.EGKOIPLPCNN(KDABBICNPDJ, 2002u, CCFOGINKHGI: true, OAEFANHMKGK: false));
		LAJMPDNBNJG.KJKHOEOBEPE(Singleton<FDBHFFLALCK>.Instance.EGKOIPLPCNN(KDABBICNPDJ, 11004u, CCFOGINKHGI: false));
		foreach (KeyValuePair<uint, EIHMCBFJKCK> item in NKNHGMDPAOP)
		{
			item.Value.JMIMJLGFKGJ();
		}
	}

	private void CFHIPHDPNFF(uint OILOCBFJNAI)
	{
		LoggerHelper.Info(OILOCBFJNAI);
		if (!Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out var KNPGPGKIGOM, out var PAPJDGEPNMB))
		{
			uint value;
			if ((PAPJDGEPNMB & 2) != 0)
			{
				if (AIEEOHNGEGG != null)
				{
					string format = HOMJKCMHFCE.OHCJMPDJEOL(271122, DJNFMGONDPM, 1u, AIEEOHNGEGG.PAPJDGEPNMB);
					string arg = ((KNPGPGKIGOM != null) ? NJLJGIPKOMP.DPNHHMCGAOC(KNPGPGKIGOM.PJGLDKEOBNI) : "");
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(format, arg));
				}
			}
			else if ((PAPJDGEPNMB & 4) != 0)
			{
				if (AIEEOHNGEGG != null)
				{
					string format2 = HOMJKCMHFCE.OHCJMPDJEOL(271123, DJNFMGONDPM, 1u, AIEEOHNGEGG.PAPJDGEPNMB);
					string arg2 = ((KNPGPGKIGOM != null) ? NJLJGIPKOMP.DPNHHMCGAOC(KNPGPGKIGOM.PJGLDKEOBNI) : "");
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(format2, arg2));
				}
			}
			else if ((PAPJDGEPNMB & 1) != 0 && AIEEOHNGEGG.ADMDOAHIKJH.TryGetValue(OILOCBFJNAI, out value))
			{
				IOCMAIHBBPM dataById = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(value);
				if (dataById != null)
				{
					PDOCNHDPILG.DLPJCGHFIBL(dataById.BFMLOLHOLPC.EFBNCCHMFCE);
				}
			}
		}
		else
		{
			Singleton<FDBHFFLALCK>.Instance.NHOGKGNONIA(KDABBICNPDJ, OILOCBFJNAI);
			JMIMJLGFKGJ();
			Singleton<FDBHFFLALCK>.Instance.MLGLFNIOIHF(KDABBICNPDJ, OILOCBFJNAI, DJNFMGONDPM);
		}
	}

	protected override void FALCDMCOLAO()
	{
		if (PEKEFNBJNHJ != null)
		{
			PEKEFNBJNHJ.OFCHJEBIIKP();
			PEKEFNBJNHJ = null;
		}
		if (OLIHHOFNDOL != null)
		{
			OLIHHOFNDOL.OFCHJEBIIKP();
			OLIHHOFNDOL = null;
		}
		base.FALCDMCOLAO();
	}

	private void KNNGPIDBHCE()
	{
		MDJHMONOKAJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(274309), NJLJGIPKOMP.DPNHHMCGAOC(KNPGPGKIGOM.DPNEGCDHJHI));
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void JMIMJLGFKGJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ >= (long)(ulong)(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void ADLMNONNEKA(GameObject PJIBLJBPEAO)
	{
		CFHIPHDPNFF(2004u);
	}

	private void OCLEOMFCKIB()
	{
		bool flag = false;
		if (KNPGPGKIGOM != null)
		{
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num >= KNPGPGKIGOM.PJGLDKEOBNI && num < KNPGPGKIGOM.DPNEGCDHJHI)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
			return;
		}
		KOALMJLMCPE(2003u, BIADDINIJDP, FGGNEDGFHEO, PCDAIGGMDHP, MKPNIMBEHGA);
		KOALMJLMCPE(2004u, FOJDEKDGKJO, NMNNFCFIBOE, JELBFNDMMMF, KFHBKPNFOLI);
		KOALMJLMCPE(2002u, AGCGFGAFECA, JCHINCDOGGM, PNHHJKCMLCP, FMMGFNCEGCG);
		foreach (KeyValuePair<uint, EIHMCBFJKCK> item in NKNHGMDPAOP)
		{
			item.Value.Update();
		}
	}

	private void NKDFCACHBJG(GameObject PJIBLJBPEAO)
	{
		uint bOMMPOGHGMC = Singleton<MGAKAMGODCN>.Instance.DGIPNOEPILJ(DJNFMGONDPM, PAOHBBIKMBI.ItemTask);
		if (!AIEEOHNGEGG.HOADMGEFGNP.TryGetValue(11004u, out var value))
		{
			value = KNPGPGKIGOM.IHCHOJFOAAJ;
		}
		KJENFMDMCBJ.HHJGKOMGPAM lCHDHKPOFMB = new KJENFMDMCBJ.HHJGKOMGPAM(bOMMPOGHGMC, value);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIQiuhuaPopularityDialog, lCHDHKPOFMB);
	}

	[CompilerGenerated]
	private void LEDFOKJEBLM(object BPHHALPPCME)
	{
		KNNGPIDBHCE();
	}
}
