using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class AOBGNMCNGKP : Singleton<AOBGNMCNGKP>
{
	public class MAHOEEBCHJD
	{
		private RepeatedField<int> FJOCHKMEICF = new RepeatedField<int>();

		private int GFJBLABKFPD;

		private BarrackCharacterTouchController.IBCHPHGDMBH AGJGCDIDOIH;

		private int OLKPFGMHBNJ = CPPLLPJENKN;

		private float MLOBDNOBGFI = 1000000f;

		private float OMKGGEFPHNA = 1E-06f;

		public RepeatedField<int> JDFHMGKADFD => FJOCHKMEICF;

		public int NLMAHKPGIOH => GFJBLABKFPD;

		public MAHOEEBCHJD()
		{
			for (int i = 0; i < OLKPFGMHBNJ; i++)
			{
				FJOCHKMEICF.Add(0);
			}
		}

		public void GGMBBFPLMHH()
		{
			FJOCHKMEICF.Clear();
		}

		public void ODOKOLKLMAI(uint GLMHFKJLMDP)
		{
			BarrackCharacterTouchController barrackCharacterTouchController = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PAMFMLPHAKK;
			AGJGCDIDOIH = barrackCharacterTouchController.JFIGJPHHHIL();
			FJOCHKMEICF.Clear();
			GFJBLABKFPD = (int)GLMHFKJLMDP;
			FJOCHKMEICF.Add(GFJBLABKFPD);
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.DEFOAMHMDLH * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.ICLEKPNHJIH * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.JOIDIJOGHOB * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.EMEOIDHKHAC * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.NLGELOCPHJD.x * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.NLGELOCPHJD.y * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.NLGELOCPHJD.z * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.CCPHPEKCAOP.x * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.CCPHPEKCAOP.y * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.CCPHPEKCAOP.z * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.OOIEJDNNFBN * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.DHPIMCBDLHM.x * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.DHPIMCBDLHM.y * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.DHPIMCBDLHM.z * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.MJCMFLMCPIL.x * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.MJCMFLMCPIL.y * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.MJCMFLMCPIL.z * MLOBDNOBGFI));
			FJOCHKMEICF.Add(Convert.ToInt32(AGJGCDIDOIH.OMIAMIPOGAK * MLOBDNOBGFI));
		}

		public void FPOLHIKDPCK()
		{
			BarrackCharacterTouchController barrackCharacterTouchController = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PAMFMLPHAKK;
			if (!(null == barrackCharacterTouchController) && GFJBLABKFPD != 0)
			{
				barrackCharacterTouchController.EGFMAICCGBN(AGJGCDIDOIH);
			}
		}

		public void MHIPNHLHDFI(RepeatedField<int> CGFAALBMEKF)
		{
			FJOCHKMEICF.Clear();
			FJOCHKMEICF.AddRange(CGFAALBMEKF);
			if (FJOCHKMEICF.Length < OLKPFGMHBNJ)
			{
				FJOCHKMEICF = new RepeatedField<int>();
				for (int i = 0; i < OLKPFGMHBNJ; i++)
				{
					FJOCHKMEICF.Add(0);
				}
			}
			AGJGCDIDOIH = default;
			GFJBLABKFPD = FJOCHKMEICF[0];
			AGJGCDIDOIH.DEFOAMHMDLH = (float)FJOCHKMEICF[1] * OMKGGEFPHNA;
			AGJGCDIDOIH.ICLEKPNHJIH = (float)FJOCHKMEICF[2] * OMKGGEFPHNA;
			AGJGCDIDOIH.JOIDIJOGHOB = (float)FJOCHKMEICF[3] * OMKGGEFPHNA;
			AGJGCDIDOIH.EMEOIDHKHAC = (float)FJOCHKMEICF[4] * OMKGGEFPHNA;
			AGJGCDIDOIH.NLGELOCPHJD = new Vector3(FJOCHKMEICF[5], FJOCHKMEICF[6], FJOCHKMEICF[7]) * OMKGGEFPHNA;
			AGJGCDIDOIH.CCPHPEKCAOP = new Vector3(FJOCHKMEICF[8], FJOCHKMEICF[9], FJOCHKMEICF[10]) * OMKGGEFPHNA;
			AGJGCDIDOIH.OOIEJDNNFBN = (float)FJOCHKMEICF[11] * OMKGGEFPHNA;
			AGJGCDIDOIH.DHPIMCBDLHM = new Vector3(FJOCHKMEICF[12], FJOCHKMEICF[13], FJOCHKMEICF[14]) * OMKGGEFPHNA;
			AGJGCDIDOIH.MJCMFLMCPIL = new Vector3(FJOCHKMEICF[15], FJOCHKMEICF[16], FJOCHKMEICF[17]) * OMKGGEFPHNA;
			AGJGCDIDOIH.OMIAMIPOGAK = (float)FJOCHKMEICF[18] * OMKGGEFPHNA;
		}

		public void MHIPNHLHDFI(RepeatedField<int> CGFAALBMEKF, int JFDBEBMJNEE)
		{
			RepeatedField<int> repeatedField = new RepeatedField<int>();
			if (CGFAALBMEKF.Length < (JFDBEBMJNEE + 1) * OLKPFGMHBNJ)
			{
				for (int i = 0; i < OLKPFGMHBNJ; i++)
				{
					repeatedField.Add(0);
				}
			}
			else
			{
				for (int j = JFDBEBMJNEE * OLKPFGMHBNJ; j < (JFDBEBMJNEE + 1) * OLKPFGMHBNJ; j++)
				{
					repeatedField.Add(CGFAALBMEKF[j]);
				}
			}
			MHIPNHLHDFI(repeatedField);
		}
	}

	[CompilerGenerated]
	private sealed class AIEMOOICPAP
	{
		public AOBGNMCNGKP _003C_003E4__this;

		public Action confirmCallback;

		internal void KPENFKOMMDL(bool isUse, int setIndex)
		{
			EKJNBKINFDN CS_0024_003C_003E8__locals6 = new EKJNBKINFDN();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals6.isUse = isUse;
			_003C_003E4__this.AGABAINNCEO = setIndex;
			if (CPCHHGOFGPK.NADKMOPHAHO())
			{
				return;
			}
			CPCHHGOFGPK.HLOBHDPCLOL();
			if (CS_0024_003C_003E8__locals6.isUse)
			{
				CS_0024_003C_003E8__locals6.GGHGFOJFNJD();
			}
			else if (Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == _003C_003E4__this.ICJHOLGBLHI && setIndex == _003C_003E4__this.NEPCJCNHLLG)
			{
				MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(280038), (object obj) =>
				{
					CS_0024_003C_003E8__locals6.GGHGFOJFNJD();
				}, (object obj) =>
				{
				});
			}
			else
			{
				CS_0024_003C_003E8__locals6.GIFMDAEKBNO();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormCommandCenterBgSetDialog);
			}
		}

		public AIEMOOICPAP()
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

	[CompilerGenerated]
	private sealed class EKJNBKINFDN
	{
		public bool isUse;

		public AIEMOOICPAP CS_0024_003C_003E8__locals1;

		internal void MNGNNHCJJKO(int ret)
		{
			if (ret == -1000001)
			{
				GIFMDAEKBNO();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormCommandCenterBgSetDialog);
			}
		}

		internal void GGHGFOJFNJD()
		{
			isUse = true;
			Singleton<EBENCENPCAO>.Instance.LMCBIKNFMDJ(CS_0024_003C_003E8__locals1._003C_003E4__this.ICJHOLGBLHI, (int ret) =>
			{
				if (ret == -1000001)
				{
					GIFMDAEKBNO();
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormCommandCenterBgSetDialog);
				}
			});
		}

		public EKJNBKINFDN()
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

		internal void GBJJOEPJIAD(object obj)
		{
			GGHGFOJFNJD();
		}

		internal void GIFMDAEKBNO()
		{
			if (isUse)
			{
				Singleton<EBENCENPCAO>.Instance.JMJBOPOFNGL(Singleton<AOBGNMCNGKP>.Instance.ICJHOLGBLHI);
				Singleton<EBENCENPCAO>.Instance.ODGHLAEHJIJ(Singleton<AOBGNMCNGKP>.Instance.ICJHOLGBLHI);
				CS_0024_003C_003E8__locals1._003C_003E4__this.HDDJKACPHJB();
				CS_0024_003C_003E8__locals1._003C_003E4__this.DCLJGAAEIEK = true;
			}
			Singleton<AOBGNMCNGKP>.Instance.ODOKOLKLMAI();
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113008));
			CS_0024_003C_003E8__locals1.confirmCallback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class DBNPAAAGKGC
	{
		public bool needBlack;

		public AOBGNMCNGKP _003C_003E4__this;

		public int index;

		public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF basePanelUI;

		public Action callback;

		public Action _003C_003E9__2;

		internal void GFJFNLPJDLF()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(MCNJLOMGIPL.MKFECPCLLOE, () =>
			{
				basePanelUI.DLODMMBEMDK(NGADOECMJMP: true);
				callback?.Invoke();
			});
		}

		internal void EAPPCKAINAD()
		{
			basePanelUI.DLODMMBEMDK(NGADOECMJMP: true);
			callback?.Invoke();
		}

		internal void CLHJMBHLKGA()
		{
			if (needBlack)
			{
				_003C_003E4__this.HJCEFCAMGHG(index, () =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(MCNJLOMGIPL.MKFECPCLLOE, () =>
					{
						basePanelUI.DLODMMBEMDK(NGADOECMJMP: true);
						callback?.Invoke();
					});
				});
			}
			else
			{
				_003C_003E4__this.HJCEFCAMGHG(index);
				basePanelUI.DLODMMBEMDK(NGADOECMJMP: true);
				callback?.Invoke();
			}
		}

		public DBNPAAAGKGC()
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

	public uint ICJHOLGBLHI = 998u;

	private int AGABAINNCEO;

	private int NEPCJCNHLLG;

	private int ECMDIEMPPGK = -1;

	public static int CPPLLPJENKN = 19;

	private bool DCLJGAAEIEK;

	private MAHOEEBCHJD[] AIDGLFEDKHA = new MAHOEEBCHJD[3];

	private const string ALNJGCNMCAI = "BarrackVisualRedPointKey";

	private AJKNCHEJGEA DDFPJOAEEFL;

	public int AKCLPGOAGCC => AGABAINNCEO;

	public int JGELOKIHLDD => NEPCJCNHLLG;

	public bool EHCOOCKEIEA => DCLJGAAEIEK;

	private MAHOEEBCHJD FOJOHJNOJLL
	{
		get
		{
			if (AIDGLFEDKHA.Length > AGABAINNCEO)
			{
				return AIDGLFEDKHA[AGABAINNCEO];
			}
			if (AIDGLFEDKHA.Length != 0)
			{
				return AIDGLFEDKHA[0];
			}
			return null;
		}
	}

	public RepeatedField<int> DBJKLGINPBG()
	{
		RepeatedField<int> repeatedField = new RepeatedField<int>();
		bool flag = true;
		if (AIDGLFEDKHA.Length > NEPCJCNHLLG)
		{
			MAHOEEBCHJD mAHOEEBCHJD = AIDGLFEDKHA[NEPCJCNHLLG];
			if (mAHOEEBCHJD == null || mAHOEEBCHJD.NLMAHKPGIOH == 0)
			{
				flag = false;
			}
		}
		else
		{
			flag = false;
		}
		if (flag)
		{
			MAHOEEBCHJD[] aIDGLFEDKHA = AIDGLFEDKHA;
			foreach (MAHOEEBCHJD mAHOEEBCHJD2 in aIDGLFEDKHA)
			{
				repeatedField.AddRange(mAHOEEBCHJD2.JDFHMGKADFD);
			}
			repeatedField.Add(NEPCJCNHLLG);
			return repeatedField;
		}
		if (Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == EBENCENPCAO.BGGGBIECFDL)
		{
			Singleton<EBENCENPCAO>.Instance.JMJBOPOFNGL(EBENCENPCAO.MMINFANDLDC);
		}
		return repeatedField;
	}

	public void ODOKOLKLMAI()
	{
		uint gLMHFKJLMDP = (uint)BarrackHelper.JNODPEICECO.AOGLCINKCFP;
		FOJOHJNOJLL.ODOKOLKLMAI(gLMHFKJLMDP);
		FDIMMLBKCHI();
	}

	public void GGMBBFPLMHH()
	{
		DJNPDFEBNKJ();
		Singleton<AccountNetCmdHandler>.Instance.CFOFOOGPNDD();
	}

	public uint NPGNMGGGMNG()
	{
		if (FOJOHJNOJLL == null)
		{
			return 0u;
		}
		return (uint)FOJOHJNOJLL.NLMAHKPGIOH;
	}

	private void FDIMMLBKCHI()
	{
		Singleton<AccountNetCmdHandler>.Instance.CFOFOOGPNDD();
	}

	public void LIECKMJFODD()
	{
		if (PGCDLFJOLEL.OOCOIBFDPPE("BarrackVisualRedPointKey", 0) == 0)
		{
			PGCDLFJOLEL.JLMFMPLFJFL("BarrackVisualRedPointKey", 1);
		}
	}

	public void HJCEFCAMGHG(int JFDBEBMJNEE, Action JJKNCOLEFOO = null)
	{
		if (AGABAINNCEO != JFDBEBMJNEE)
		{
			AGABAINNCEO = JFDBEBMJNEE;
			BarrackHelper.JNODPEICECO.NEAKPCGMBJB(JJKNCOLEFOO);
			FPOLHIKDPCK();
		}
	}

	public void CJLENCNKECP(Action GABHIJJKEOE, Action OHGNMLCHPAA)
	{
		AIEMOOICPAP CS_0024_003C_003E8__locals11 = new AIEMOOICPAP();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.confirmCallback = OHGNMLCHPAA;
		PFBGCEMMBHO dataById = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(Singleton<AOBGNMCNGKP>.Instance.ICJHOLGBLHI);
		GPAFMOJAGAI.AGDNFPLAJBD aGDNFPLAJBD = new GPAFMOJAGAI.AGDNFPLAJBD();
		aGDNFPLAJBD.BLLCEAEBIGO = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		aGDNFPLAJBD.FLENMJFHPKK = GABHIJJKEOE;
		aGDNFPLAJBD.NPCLPGFHFGO = (bool isUse, int setIndex) =>
		{
			EKJNBKINFDN CS_0024_003C_003E8__locals13 = new EKJNBKINFDN();
			CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals11;
			CS_0024_003C_003E8__locals13.isUse = isUse;
			CS_0024_003C_003E8__locals11._003C_003E4__this.AGABAINNCEO = setIndex;
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				if (CS_0024_003C_003E8__locals13.isUse)
				{
					CS_0024_003C_003E8__locals13.GGHGFOJFNJD();
				}
				else if (Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == CS_0024_003C_003E8__locals11._003C_003E4__this.ICJHOLGBLHI && setIndex == CS_0024_003C_003E8__locals11._003C_003E4__this.NEPCJCNHLLG)
				{
					MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(280038), (object obj) =>
					{
						CS_0024_003C_003E8__locals13.GGHGFOJFNJD();
					}, (object obj) =>
					{
					});
				}
				else
				{
					CS_0024_003C_003E8__locals13.GIFMDAEKBNO();
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormCommandCenterBgSetDialog);
				}
			}
		};
		aGDNFPLAJBD.NHFBOLLACCB = new List<MPLJONDBJPN.FNOJNLNEGFK>();
		for (int num = 0; num < 3; num++)
		{
			MPLJONDBJPN.FNOJNLNEGFK fNOJNLNEGFK = new MPLJONDBJPN.FNOJNLNEGFK();
			fNOJNLNEGFK.JGHOMMNALCB = num;
			fNOJNLNEGFK.JGOFGBGIEGH = HOMJKCMHFCE.OEFJKLGKDEC(280030 + num + 1);
			string iDBHMFEEAAF = "";
			int num2 = AIDGLFEDKHA[num].NLMAHKPGIOH;
			if (num2 != 0)
			{
				iDBHMFEEAAF = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num2).GOPBIHCCKAD.LOFOELMBDBM.EFBNCCHMFCE;
			}
			fNOJNLNEGFK.IDBHMFEEAAF = iDBHMFEEAAF;
			aGDNFPLAJBD.NHFBOLLACCB.Add(fNOJNLNEGFK);
		}
		aGDNFPLAJBD.JGHOMMNALCB = ECMDIEMPPGK;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormCommandCenterBgSetDialog, aGDNFPLAJBD);
	}

	public CELIGHEOLLK CDGBJADDODI()
	{
		CELIGHEOLLK cELIGHEOLLK = new CELIGHEOLLK();
		MAHOEEBCHJD mAHOEEBCHJD = AIDGLFEDKHA[AGABAINNCEO];
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(mAHOEEBCHJD.NLMAHKPGIOH);
		cELIGHEOLLK.BJHIGAPDGBP = AGABAINNCEO;
		cELIGHEOLLK.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(280030 + AGABAINNCEO + 1) + " " + eOICOPLMKAL.GOPBIHCCKAD.LOFOELMBDBM.EFBNCCHMFCE;
		return cELIGHEOLLK;
	}

	public void JCLIEIAIDEP()
	{
		DCLJGAAEIEK = false;
	}

	public List<CELIGHEOLLK> HJJPHEJDNDJ()
	{
		List<CELIGHEOLLK> list = new List<CELIGHEOLLK>();
		for (int i = 0; i < AIDGLFEDKHA.Length; i++)
		{
			MAHOEEBCHJD mAHOEEBCHJD = AIDGLFEDKHA[i];
			if (mAHOEEBCHJD.NLMAHKPGIOH != 0)
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(mAHOEEBCHJD.NLMAHKPGIOH);
				CELIGHEOLLK cELIGHEOLLK = new CELIGHEOLLK();
				cELIGHEOLLK.BJHIGAPDGBP = i;
				cELIGHEOLLK.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(280030 + i + 1) + " " + eOICOPLMKAL.GOPBIHCCKAD.LOFOELMBDBM.EFBNCCHMFCE;
				list.Add(cELIGHEOLLK);
			}
		}
		return list;
	}

	public void MCNMBNMMNOD()
	{
		ECMDIEMPPGK = -1;
	}

	public bool NJDMPAIDLJC()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("BarrackVisualRedPointKey", 0) == 0;
	}

	public bool LPHFAHIGPFN()
	{
		return NPGNMGGGMNG() != 0;
	}

	public bool DBFMPIKKPGE()
	{
		return NEPCJCNHLLG == AGABAINNCEO;
	}

	public void FPOLHIKDPCK()
	{
		FOJOHJNOJLL.FPOLHIKDPCK();
	}

	public void HDDJKACPHJB()
	{
		NEPCJCNHLLG = AGABAINNCEO;
	}

	public void GOIKIFGFMKA(int JFDBEBMJNEE, Action JJKNCOLEFOO = null, bool LDMPKKKGCEJ = true)
	{
		DBNPAAAGKGC CS_0024_003C_003E8__locals18 = new DBNPAAAGKGC();
		CS_0024_003C_003E8__locals18.needBlack = LDMPKKKGCEJ;
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals18.callback = JJKNCOLEFOO;
		if (AGABAINNCEO == CS_0024_003C_003E8__locals18.index)
		{
			return;
		}
		CS_0024_003C_003E8__locals18.basePanelUI = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
		CS_0024_003C_003E8__locals18.basePanelUI.DLODMMBEMDK(NGADOECMJMP: false);
		if (CS_0024_003C_003E8__locals18.needBlack)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(MCNJLOMGIPL.MKFECPCLLOE, () =>
			{
				if (CS_0024_003C_003E8__locals18.needBlack)
				{
					CS_0024_003C_003E8__locals18._003C_003E4__this.HJCEFCAMGHG(CS_0024_003C_003E8__locals18.index, () =>
					{
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(MCNJLOMGIPL.MKFECPCLLOE, () =>
						{
							CS_0024_003C_003E8__locals18.basePanelUI.DLODMMBEMDK(NGADOECMJMP: true);
							CS_0024_003C_003E8__locals18.callback?.Invoke();
						});
					});
				}
				else
				{
					CS_0024_003C_003E8__locals18._003C_003E4__this.HJCEFCAMGHG(CS_0024_003C_003E8__locals18.index);
					CS_0024_003C_003E8__locals18.basePanelUI.DLODMMBEMDK(NGADOECMJMP: true);
					CS_0024_003C_003E8__locals18.callback?.Invoke();
				}
			});
		}
		else
		{
			CS_0024_003C_003E8__locals18.CLHJMBHLKGA();
		}
	}

	public void DJNPDFEBNKJ()
	{
		AGABAINNCEO = NEPCJCNHLLG;
	}

	public CELIGHEOLLK BLJIHGGKJML()
	{
		CELIGHEOLLK cELIGHEOLLK = new CELIGHEOLLK();
		MAHOEEBCHJD mAHOEEBCHJD = AIDGLFEDKHA[NEPCJCNHLLG];
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(mAHOEEBCHJD.NLMAHKPGIOH);
		cELIGHEOLLK.BJHIGAPDGBP = NEPCJCNHLLG;
		cELIGHEOLLK.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(280030 + NEPCJCNHLLG + 1) + " " + eOICOPLMKAL.GOPBIHCCKAD.LOFOELMBDBM.EFBNCCHMFCE;
		return cELIGHEOLLK;
	}

	public void HOGDLCPOPMO(RepeatedField<int> CGFAALBMEKF)
	{
		AGABAINNCEO = 0;
		AIDGLFEDKHA = new MAHOEEBCHJD[3];
		for (int i = 0; i < 3; i++)
		{
			AIDGLFEDKHA[i] = new MAHOEEBCHJD();
		}
		if (CGFAALBMEKF.Length == 0)
		{
			if (Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == EBENCENPCAO.BGGGBIECFDL)
			{
				Singleton<EBENCENPCAO>.Instance.JMJBOPOFNGL(EBENCENPCAO.MMINFANDLDC);
			}
			return;
		}
		int num = ((CGFAALBMEKF.Length != CPPLLPJENKN) ? CGFAALBMEKF[CGFAALBMEKF.Length - 1] : 0);
		if (CGFAALBMEKF.Length != CPPLLPJENKN * 3 + 1 || num < 0 || num >= 3)
		{
			if (Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == EBENCENPCAO.BGGGBIECFDL)
			{
				Singleton<EBENCENPCAO>.Instance.JMJBOPOFNGL(EBENCENPCAO.MMINFANDLDC);
			}
			return;
		}
		AGABAINNCEO = num;
		NEPCJCNHLLG = AGABAINNCEO;
		for (int j = 0; j < AIDGLFEDKHA.Length; j++)
		{
			AIDGLFEDKHA[j].MHIPNHLHDFI(CGFAALBMEKF, j);
		}
	}

	public void EAJFFJJNPDC(int MAAAEGGLGON)
	{
		ECMDIEMPPGK = MAAAEGGLGON;
	}
}
