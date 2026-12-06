using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LEEFEPOKGKL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IECLPJOFLEC
	{
		public LuaBindingNew mainLuaBinding;

		public LEEFEPOKGKL _003C_003E4__this;

		public IECLPJOFLEC()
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

		internal void KOHEGLBKOPG()
		{
			_003C_003E4__this.JINLOLAEAPL.EJIOKCJNFOL(JMIBAFKJDJF: true);
		}

		internal void LCKOOIGPJKJ()
		{
			_003C_003E4__this.JINLOLAEAPL.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}

		internal void LOLAHEANDMD()
		{
			mainLuaBinding.DHNDPMHPEJB(_003C_003E4__this.IPCOEILOOAK.transform);
		}
	}

	[CompilerGenerated]
	private sealed class OIIPPMMPFPK
	{
		public AKIONMDGAAB param;

		public ButtonEventTriggerListener.KLCLKGNOJHB _003C_003E9__0;

		public OIIPPMMPFPK()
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

		internal void FMJLJNGPJNK(GameObject o)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteSkillDetailDialog, param);
		}
	}

	private Transform BPHPBDCOEMM;

	private Transform ONAHKCACMHK;

	private Transform PPCAIHKEIFM;

	private Transform BNLMHKEMEKC;

	private Transform FGFGEIIEHKB;

	private Transform CELCJNLKPAD;

	private Transform COJDKIHCFBG;

	private Transform ODPOBPIHBBN;

	private Transform NIBIHKMINOI;

	private Transform MAPPPADFFEB;

	private Transform IELBLHAMOKK;

	private Transform FFPGPMJNAHC;

	private Transform IECCFCNEHMI;

	private Transform ODFEBICAPAL;

	private Transform AEEAFLDLLDG;

	private Transform ADKIAFLJOLI;

	private Transform ONKIGDJIFKL;

	private ScrollListChild CCFBHLJDCHM;

	private Text EIKNFCJCKBD;

	private Text GAJLPFPHIAM;

	private Text JGFNJNBDHCJ;

	private Text DCLHIBHKHKB;

	private Text NDHDMGMHDEH;

	private Text NPBAPGONLDB;

	private Text ANLJEBGNAMP;

	private Text PPOIHCEGEPH;

	private ScrollListChild FAALMOIFKAC;

	private Button EBKJPOHGDOK;

	private Button GDAFPBPJKPG;

	private Button EKLHLCICAGO;

	private ACGENCJKGPO JPCDKDEOKMG;

	private HHJMIOFNAOC GGOAFPJADHM;

	private OJKLJBHFLLF GNBGNKJJAKF;

	private List<NHFOMMIOHMI> BGKNAMPJFNF = new List<NHFOMMIOHMI>(4);

	private List<FBOCCJNCLND> ANFMMFKNPKI = new List<FBOCCJNCLND>(3);

	private List<MJHJCPICCOD> PJLFIDAFHLB = new List<MJHJCPICCOD>();

	private List<PCIJOMHBKIE> KPNMPENKPAE = new List<PCIJOMHBKIE>();

	private GFPSNavigableGrid IPCOEILOOAK;

	private RectTransform JINLOLAEAPL;

	private bool JGJBOHJIBNM;

	private const int OIOHECLJDMG = 3;

	private bool CDACKBAEAOB;

	private string BDOJAPFNCIC = HOMJKCMHFCE.OEFJKLGKDEC(310036);

	private string GDNKPCKMJJC = HOMJKCMHFCE.OEFJKLGKDEC(310029);

	private string AIAJFFBFIDJ = HOMJKCMHFCE.OEFJKLGKDEC(310030);

	private Dictionary<int, uint> OENLKIHIJPB = new Dictionary<int, uint>();

	private void NMGMMINKLBN()
	{
		ONKIGDJIFKL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (JPCDKDEOKMG.FMBIOPPCNFE != 0 && !CDACKBAEAOB)
		{
			ONKIGDJIFKL.gameObject.JMHGAPHAOEO(JPCDKDEOKMG.NLAKDMGIHLJ.AGCCHIDIENA);
		}
	}

	private void DOACLDNAAAH()
	{
		List<uint> list = new List<uint>();
		foreach (PCIJOMHBKIE item in KPNMPENKPAE)
		{
			item.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (GGOAFPJADHM != null)
		{
			foreach (uint item2 in GGOAFPJADHM.PLPJIDFANEB)
			{
				AHPDGDEPHKO dataById = LKPKEOCIFAI.ECOINIOPLML.GetDataById(item2);
				if (dataById == null)
				{
					continue;
				}
				foreach (uint item3 in dataById.EDNMOGOFAGA)
				{
					if (!list.Contains(item3))
					{
						list.Add(item3);
					}
				}
			}
		}
		int count = list.Count;
		bool flag = count > 0;
		ODPOBPIHBBN.gameObject.KLCJCELOAKB(flag);
		if (!flag)
		{
			return;
		}
		OIIPPMMPFPK CS_0024_003C_003E8__locals2 = new OIIPPMMPFPK();
		CS_0024_003C_003E8__locals2.param = new AKIONMDGAAB(list);
		for (int i = 0; i < count; i++)
		{
			uint iHCHOJFOAAJ = list.get_Item(i);
			if (i >= KPNMPENKPAE.Count)
			{
				PCIJOMHBKIE pCIJOMHBKIE = new PCIJOMHBKIE(UnityEngine.Object.Instantiate(BNLMHKEMEKC, PPCAIHKEIFM));
				KPNMPENKPAE.Add(pCIJOMHBKIE);
				MHCKECCEIAH.DCCGIKDBLPO(pCIJOMHBKIE.BHMBNPHKLKN).onClick = (GameObject o) =>
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteSkillDetailDialog, CS_0024_003C_003E8__locals2.param);
				};
			}
			PCIJOMHBKIE pCIJOMHBKIE2 = KPNMPENKPAE.get_Item(i);
			pCIJOMHBKIE2.FPNPPHIPMGF(JMIBAFKJDJF: true);
			pCIJOMHBKIE2.PKBKGFGNFBL(iHCHOJFOAAJ, JPCDKDEOKMG.JPAPDACHEFJ.PAPJDGEPNMB);
		}
	}

	private void NEKNLCBFDGN()
	{
		if (JPCDKDEOKMG.NLAKDMGIHLJ.ANPOOLOPBPL)
		{
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(JPCDKDEOKMG.NLAKDMGIHLJ.FGFDEEDIBAO);
			EIKNFCJCKBD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(393016), "#325563", dataById.EGJDDMCBANP);
			FJCGPAFIHFP dataById2 = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(JPCDKDEOKMG.IDOGHHILKMH.PHFCPKNENHD);
			JGJBOHJIBNM = JPCDKDEOKMG.IDOGHHILKMH.MDDPNHHJHFK >= dataById2.DKCJECGOOKP;
			return;
		}
		foreach (NHFOMMIOHMI item2 in BGKNAMPJFNF)
		{
			item2.FPNPPHIPMGF(JLDANEKNAAH: false);
		}
		HNOIJIAPLAD hNOIJIAPLAD = JPCDKDEOKMG.JPAPDACHEFJ;
		RepeatedField<uint> repeatedField = hNOIJIAPLAD.EODFAJBFABI;
		int count = repeatedField.Count;
		GNBGNKJJAKF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hNOIJIAPLAD.IHCHOJFOAAJ);
		JGJBOHJIBNM = GNBGNKJJAKF.IGAHIEELFOG > 0;
		uint aCCGGGPIHAM = GNBGNKJJAKF.ILCLKEOEEBF;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			DDHFNMNJJGP dDHFNMNJJGP = HOMJKCMHFCE.DMGLMKFNMCJ(repeatedField[i]);
			if (i >= BGKNAMPJFNF.Count)
			{
				NHFOMMIOHMI item = new NHFOMMIOHMI(UnityEngine.Object.Instantiate(ONAHKCACMHK, BPHPBDCOEMM));
				BGKNAMPJFNF.Add(item);
			}
			NHFOMMIOHMI nHFOMMIOHMI = BGKNAMPJFNF.get_Item(i);
			nHFOMMIOHMI.FPNPPHIPMGF(JLDANEKNAAH: true);
			bool flag = Singleton<ANLAMDLLMCM>.Instance.GBDFBGAHJFO(aCCGGGPIHAM, 1 << i) > 0;
			if (flag)
			{
				num++;
			}
			nHFOMMIOHMI.EPABFMENDJL(flag);
			nHFOMMIOHMI.OGGCIBGBFGL(dDHFNMNJJGP.JNKJGPLPKNN.EFBNCCHMFCE);
		}
		if (count <= num)
		{
			CDACKBAEAOB = true;
		}
	}

	private void FMGKFHCONNH()
	{
		foreach (MJHJCPICCOD item2 in PJLFIDAFHLB)
		{
			item2.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		MapField<uint, uint> mapField = JPCDKDEOKMG.JPAPDACHEFJ.DFIPPKOLGFJ;
		List<uint> list = mapField.Keys.ToList();
		list.Sort((uint x, uint y) => CPCHHGOFGPK.GICCLPGNCIE(x, y));
		int num = 0;
		foreach (uint item3 in list)
		{
			uint iNBEPFFJIJG = mapField[item3];
			if (num >= PJLFIDAFHLB.Count)
			{
				MJHJCPICCOD item = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				PJLFIDAFHLB.Add(item);
			}
			MJHJCPICCOD mJHJCPICCOD = PJLFIDAFHLB.get_Item(num);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.OEFDOBHINHI(item3, (int)iNBEPFFJIJG, 0L);
			if (JPCDKDEOKMG.NLAKDMGIHLJ.ANPOOLOPBPL)
			{
				mJHJCPICCOD.EJPEDHAFEKI(!JGJBOHJIBNM);
				mJHJCPICCOD.FJMNGEOGJKF(JGJBOHJIBNM);
			}
			else
			{
				mJHJCPICCOD.EJPEDHAFEKI(!JGJBOHJIBNM);
				mJHJCPICCOD.FJMNGEOGJKF(JGJBOHJIBNM);
			}
			num++;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		MAPPPADFFEB.gameObject.JMHGAPHAOEO(!JPCDKDEOKMG.NLAKDMGIHLJ.ANPOOLOPBPL);
		IECCFCNEHMI.gameObject.JMHGAPHAOEO(!JPCDKDEOKMG.NLAKDMGIHLJ.ANPOOLOPBPL);
		IELBLHAMOKK.gameObject.JMHGAPHAOEO(JPCDKDEOKMG.NLAKDMGIHLJ.ANPOOLOPBPL);
		FFPGPMJNAHC.gameObject.JMHGAPHAOEO(JPCDKDEOKMG.NLAKDMGIHLJ.ANPOOLOPBPL);
		ODFEBICAPAL.gameObject.JMHGAPHAOEO(JPCDKDEOKMG.NLAKDMGIHLJ.ANPOOLOPBPL);
		NEKNLCBFDGN();
		IKFNAJOIBDO();
		DOACLDNAAAH();
		KOPBEGBIPAH();
		NOEKCDLJBPP();
		NMGMMINKLBN();
		base.HEIOIBOCHLK();
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1801u, JHDFPMNHBNF);
		foreach (FBOCCJNCLND item in ANFMMFKNPKI)
		{
			item.MHEEICBDOEE();
		}
		ANFMMFKNPKI.Clear();
		foreach (NHFOMMIOHMI item2 in BGKNAMPJFNF)
		{
			item2.MHEEICBDOEE();
		}
		BGKNAMPJFNF.Clear();
		foreach (MJHJCPICCOD item3 in PJLFIDAFHLB)
		{
			item3.MHEEICBDOEE();
		}
		PJLFIDAFHLB.Clear();
		foreach (PCIJOMHBKIE item4 in KPNMPENKPAE)
		{
			item4.MHEEICBDOEE();
		}
		KPNMPENKPAE.Clear();
		base.FALCDMCOLAO();
	}

	private void DHKANLEIBBF()
	{
		PDNHDPKADLI();
	}

	private void NECGNMNOAGI(int JFDBEBMJNEE, uint JDIOPLGDMBD)
	{
		OENLKIHIJPB.set_Item(JFDBEBMJNEE, JDIOPLGDMBD);
		NOEKCDLJBPP();
	}

	private void DGODDHGMIIL(GameObject BPHHALPPCME)
	{
		if (JPCDKDEOKMG.NLAKDMGIHLJ.ANPOOLOPBPL)
		{
			FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(JPCDKDEOKMG.IDOGHHILKMH.PHFCPKNENHD);
			if (JPCDKDEOKMG.IDOGHHILKMH.MDDPNHHJHFK >= dataById.DKCJECGOOKP)
			{
				PDNHDPKADLI();
				return;
			}
			if (OOIBPELEFIF() >= dataById.DKCJECGOOKP)
			{
				PDNHDPKADLI();
				return;
			}
			OAHHBHPLKLK oAHHBHPLKLK = new OAHHBHPLKLK();
			oAHHBHPLKLK.GOLAOIABNFD = HOMJKCMHFCE.OEFJKLGKDEC(393019);
			oAHHBHPLKLK.NGKDJOAJPGD = HOMJKCMHFCE.OEFJKLGKDEC(393018);
			oAHHBHPLKLK.JNGLEAMMPGM = TextAnchor.MiddleCenter;
			oAHHBHPLKLK.OFLMODLFFIJ = DHKANLEIBBF;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildMemberUpDialog, oAHHBHPLKLK);
		}
		else
		{
			PDNHDPKADLI();
		}
	}

	public LEEFEPOKGKL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
		NGHOELNANMG = false;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void ICFHOFOHAOH()
	{
		foreach (FBOCCJNCLND item5 in ANFMMFKNPKI)
		{
			item5.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		int num = 0;
		Dictionary<int, List<EBCCCDFHLDC>> dictionary = new Dictionary<int, List<EBCCCDFHLDC>>();
		string[] array = GGOAFPJADHM.LHANPFPKDAI.Split('|');
		bool jMIBAFKJDJF = false;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split(':');
			int.TryParse(array3[0], out var result);
			int val = result - 1;
			num = Math.Max(num, result);
			val = Math.Max(0, val);
			_ = dictionary.Count;
			if (!dictionary.ContainsKey(val))
			{
				dictionary.Add(val, new List<EBCCCDFHLDC>());
			}
			List<EBCCCDFHLDC> list = dictionary.get_Item(val);
			string[] array4;
			if (array3.Length > 2)
			{
				array4 = array3[1].Split(',');
				for (int j = 0; j < array4.Length; j++)
				{
					if (!uint.TryParse(array4[j], out var result2))
					{
						continue;
					}
					KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(result2);
					if (kIGIFPPMDJM != null)
					{
						list.Add(new EBCCCDFHLDC
						{
							MBOJBMMMKMN = result,
							AJKFHCPKDPE = false,
							CBJIPHODKNB = kIGIFPPMDJM
						});
						continue;
					}
					MODJOHAABAE dataById = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(result2);
					if (dataById == null)
					{
						continue;
					}
					list.Add(new EBCCCDFHLDC
					{
						MBOJBMMMKMN = result,
						AJKFHCPKDPE = false,
						FIMFBMBPEOE = dataById
					});
					foreach (uint item6 in dataById.OKIEGDMKKBL)
					{
						HLNADPBABED dataById2 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(item6);
						if (dataById2 != null && dataById2.HCDCPELLODK)
						{
							list.Add(new EBCCCDFHLDC
							{
								MBOJBMMMKMN = result,
								AJKFHCPKDPE = false,
								LHCFDKAOEJJ = dataById2,
								AINPKHLOLNM = (int)result2
							});
						}
					}
				}
			}
			if (array3.Length <= 2)
			{
				continue;
			}
			array4 = array3[2].Split(',');
			for (int j = 0; j < array4.Length; j++)
			{
				if (!uint.TryParse(array4[j], out var result3))
				{
					continue;
				}
				KIGIFPPMDJM kIGIFPPMDJM2 = HOMJKCMHFCE.BCAMEMFLENF(result3);
				if (kIGIFPPMDJM2 != null)
				{
					EBCCCDFHLDC item = new EBCCCDFHLDC
					{
						MBOJBMMMKMN = result,
						AJKFHCPKDPE = true
					};
					jMIBAFKJDJF = true;
					item.CBJIPHODKNB = kIGIFPPMDJM2;
					list.Add(item);
					continue;
				}
				MODJOHAABAE dataById3 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(result3);
				if (dataById3 == null)
				{
					continue;
				}
				EBCCCDFHLDC item2 = new EBCCCDFHLDC
				{
					MBOJBMMMKMN = result,
					AJKFHCPKDPE = true
				};
				jMIBAFKJDJF = true;
				item2.FIMFBMBPEOE = dataById3;
				list.Add(item2);
				foreach (uint item7 in dataById3.OKIEGDMKKBL)
				{
					HLNADPBABED dataById4 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(item7);
					if (dataById4 != null && dataById4.HCDCPELLODK)
					{
						EBCCCDFHLDC item3 = new EBCCCDFHLDC
						{
							MBOJBMMMKMN = result,
							AJKFHCPKDPE = true
						};
						jMIBAFKJDJF = true;
						item3.LHCFDKAOEJJ = dataById4;
						item3.AINPKHLOLNM = (int)result3;
						list.Add(item3);
					}
				}
			}
		}
		uint num2 = JPCDKDEOKMG.NLAKDMGIHLJ.FGFDEEDIBAO;
		HNOIJIAPLAD dataById5 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num2);
		int num3 = 0;
		for (int k = 0; k < num; k++)
		{
			if (dictionary.TryGetValue(k, out var value) && value.Count > 0)
			{
				if (num3 >= ANFMMFKNPKI.Count)
				{
					FBOCCJNCLND item4 = new FBOCCJNCLND(UnityEngine.Object.Instantiate(FGFGEIIEHKB, FGFGEIIEHKB.parent));
					ANFMMFKNPKI.Add(item4);
				}
				string eFBNCCHMFCE = string.Format(BDOJAPFNCIC, k + 1);
				FBOCCJNCLND fBOCCJNCLND = ANFMMFKNPKI.get_Item(num3);
				fBOCCJNCLND.FPNPPHIPMGF(JMIBAFKJDJF: true);
				fBOCCJNCLND.OGGCIBGBFGL(eFBNCCHMFCE);
				fBOCCJNCLND.KALPBHHJHLF((int)dataById5.DEEHHMGDHMB);
				fBOCCJNCLND.CMOAPHLBAJD(JPCDKDEOKMG.JPAPDACHEFJ);
				fBOCCJNCLND.FJCBEKEDNED(value);
				num3++;
			}
		}
		NIBIHKMINOI.gameObject.KLCJCELOAKB(jMIBAFKJDJF);
	}

	private void NOEKCDLJBPP()
	{
		int num = OOIBPELEFIF();
		GAJLPFPHIAM.text = string.Concat(num);
		FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(JPCDKDEOKMG.IDOGHHILKMH.PHFCPKNENHD);
		JGFNJNBDHCJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(393017), num, dataById.DKCJECGOOKP);
		ADKIAFLJOLI.gameObject.JMHGAPHAOEO(num < dataById.DKCJECGOOKP);
		AEEAFLDLLDG.gameObject.JMHGAPHAOEO(num >= dataById.DKCJECGOOKP);
	}

	private void IKFNAJOIBDO()
	{
		HNOIJIAPLAD hNOIJIAPLAD = JPCDKDEOKMG.JPAPDACHEFJ;
		PPOIHCEGEPH.text = hNOIJIAPLAD.CLPIBAHMDDP;
		DCLHIBHKHKB.text = hNOIJIAPLAD.LOFOELMBDBM.EFBNCCHMFCE;
		NDHDMGMHDEH.text = string.Format(GDNKPCKMJJC, GGOAFPJADHM.BMHPKCIODBM);
		uint num = JPCDKDEOKMG.NLAKDMGIHLJ.FGFDEEDIBAO;
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
		NPBAPGONLDB.text = ((dataById.EOKOKEOPBGK == 0) ? "" : string.Format(AIAJFFBFIDJ, dataById.EOKOKEOPBGK));
		ANLJEBGNAMP.text = hNOIJIAPLAD.NBJGJHLOPNJ.EFBNCCHMFCE;
		FMGKFHCONNH();
	}

	private void PDNHDPKADLI()
	{
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		foreach (KeyValuePair<int, uint> item in OENLKIHIJPB)
		{
			if (item.Value != 0)
			{
				repeatedField.Add(item.Value);
			}
		}
		Singleton<FBMILMFLJFI>.Instance.HHPBMINKLMM(JPCDKDEOKMG.JPAPDACHEFJ, GNBGNKJJAKF, JPCDKDEOKMG.IDOGHHILKMH.PHFCPKNENHD, repeatedField, KENDHBLOKBB: false, FGLMOKPIEGA: false, JPCDKDEOKMG.FMBIOPPCNFE);
		Singleton<KILGDGPEMBF>.Instance.FAMPLIDKFCN(JPCDKDEOKMG.IDOGHHILKMH.PHFCPKNENHD);
		Singleton<KILGDGPEMBF>.Instance.HMIDFHLNMPG(JPCDKDEOKMG.JPAPDACHEFJ.IHCHOJFOAAJ);
		NKLBABKMABP.JKKINPFEHHB.Clear();
		if (JPCDKDEOKMG.NLAKDMGIHLJ.AGCCHIDIENA)
		{
			FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(JPCDKDEOKMG.IDOGHHILKMH.PHFCPKNENHD);
			for (int i = 0; i < dataById.LFDIBLKCBNJ.Count && dataById.LFDIBLKCBNJ[i] != JPCDKDEOKMG.NLAKDMGIHLJ.ADOJIOMJMAD; i++)
			{
				IILCJCLDEJN dataById2 = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(dataById.LFDIBLKCBNJ[i]);
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.MKFKIGOPDGB, NOFFPLPFIDD: false);
				if (dataById2.AGCCHIDIENA && (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0))
				{
					NKLBABKMABP.JKKINPFEHHB.Add(dataById.LFDIBLKCBNJ[i]);
				}
			}
			NKLBABKMABP.MOCANMMNIJF = JPCDKDEOKMG.NLAKDMGIHLJ.ADOJIOMJMAD;
		}
		NODMPBIEKNK(null);
	}

	private void JHDFPMNHBNF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NODMPBIEKNK(null);
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void KOPBEGBIPAH()
	{
		FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(JPCDKDEOKMG.IDOGHHILKMH.PHFCPKNENHD);
		for (int i = 0; i < dataById.IKAOMALKKKF.Count; i++)
		{
			OMDBBJONJND oMDBBJONJND = new OMDBBJONJND(CCFBHLJDCHM.GHHMGPGKEBD());
			oMDBBJONJND.PKBKGFGNFBL(i, dataById.IKAOMALKKKF[i]);
			oMDBBJONJND.PPCLPDHBEPJ(NECGNMNOAGI);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		IECLPJOFLEC CS_0024_003C_003E8__locals38 = new IECLPJOFLEC();
		CS_0024_003C_003E8__locals38._003C_003E4__this = this;
		CS_0024_003C_003E8__locals38.mainLuaBinding = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BPHPBDCOEMM = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_InfoRoot");
		ONAHKCACMHK = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_Info");
		PPCAIHKEIFM = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_BuffRoot");
		BNLMHKEMEKC = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_Buff");
		FGFGEIIEHKB = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_EnemyWave");
		CELCJNLKPAD = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_BtnConfirm");
		COJDKIHCFBG = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_Close");
		ODPOBPIHBBN = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_EnemyIncrease");
		NIBIHKMINOI = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_RandomInfo");
		MAPPPADFFEB = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_Challenge");
		IELBLHAMOKK = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_ExInfo");
		FFPGPMJNAHC = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_AttrUp");
		CCFBHLJDCHM = FFPGPMJNAHC.GetComponent<ScrollListChild>();
		IECCFCNEHMI = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTransTitle");
		ODFEBICAPAL = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTransExTitle");
		AEEAFLDLLDG = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mImg_Hong");
		ADKIAFLJOLI = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mImg_Hui");
		ONKIGDJIFKL = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Transform>("mTrans_OneclickComplete");
		EIKNFCJCKBD = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Text>("mText_ExChallenge");
		GAJLPFPHIAM = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Text>("mText_ExLv");
		JGFNJNBDHCJ = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Text>("mText_ExTitle");
		DCLHIBHKHKB = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Text>("mText_Name");
		NDHDMGMHDEH = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Text>("mText_ChrNum");
		NPBAPGONLDB = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Text>("mText_EnemyNum");
		ANLJEBGNAMP = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Text>("mText_LeveContent");
		PPOIHCEGEPH = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Text>("mText_Deco");
		IPCOEILOOAK = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<GFPSNavigableGrid>("mGFPSNavigableGrid_Right");
		JINLOLAEAPL = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<RectTransform>("mTrans_RightPS");
		CS_0024_003C_003E8__locals38.mainLuaBinding.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick_Right, JINLOLAEAPL, () =>
		{
			CS_0024_003C_003E8__locals38.mainLuaBinding.DHNDPMHPEJB(CS_0024_003C_003E8__locals38._003C_003E4__this.IPCOEILOOAK.transform);
		});
		CS_0024_003C_003E8__locals38.mainLuaBinding.BBHACHIMJDN(IPCOEILOOAK.transform, () =>
		{
			CS_0024_003C_003E8__locals38._003C_003E4__this.JINLOLAEAPL.EJIOKCJNFOL(JMIBAFKJDJF: false);
		});
		CS_0024_003C_003E8__locals38.mainLuaBinding.LPFGCBMGACF(IPCOEILOOAK.transform, () =>
		{
			CS_0024_003C_003E8__locals38._003C_003E4__this.JINLOLAEAPL.EJIOKCJNFOL(JMIBAFKJDJF: true);
		});
		FAALMOIFKAC = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EBKJPOHGDOK = CS_0024_003C_003E8__locals38.mainLuaBinding.GMBACJEEACH<Button>("mBtn_BGClose");
		GDAFPBPJKPG = MHCKECCEIAH.LAHMENLJLNI(COJDKIHCFBG);
		EKLHLCICAGO = MHCKECCEIAH.LAHMENLJLNI(CELCJNLKPAD);
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = DGODDHGMIIL;
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK).onClick = NODMPBIEKNK;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
		Singleton<MessageSystemEx>.Instance.AddListener(1801u, JHDFPMNHBNF);
		JPCDKDEOKMG = MMCIMBBDCPD.CEGOMBCLFEM as ACGENCJKGPO;
		GGOAFPJADHM = HOMJKCMHFCE.JPIBJONFMDH(JPCDKDEOKMG.JPAPDACHEFJ.DABMILPHGHA);
		FGFGEIIEHKB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		ICFHOFOHAOH();
		base.FAGHHFMMNLH();
	}

	protected override void INBCAKGPCNG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private int OOIBPELEFIF()
	{
		int num = 0;
		foreach (KeyValuePair<int, uint> item in OENLKIHIJPB)
		{
			if (item.Value != 0)
			{
				JCCMMKKEOCC dataById = LKPKEOCIFAI.DFOKJLDEGBM.GetDataById(item.Value);
				num += (int)dataById.CBLHHMLLKCE;
			}
		}
		return num;
	}
}
