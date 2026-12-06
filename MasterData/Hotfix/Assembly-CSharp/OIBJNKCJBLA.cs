using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OIBJNKCJBLA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class MPCHCPNOLPM
	{
		public OIBJNKCJBLA _003C_003E4__this;

		public int index;

		public Action<int, uint> _003C_003E9__0;

		internal void ECEFEKMGGFE(int idx, uint buffId)
		{
			_003C_003E4__this.NECGNMNOAGI(index, idx, buffId);
		}

		public MPCHCPNOLPM()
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

	private ACGENCJKGPO NEEBPPIPBBP;

	private Dictionary<int, uint> NJFJKNBOGFC = new Dictionary<int, uint>();

	private Dictionary<int, uint> OMLHKNHFAJP = new Dictionary<int, uint>();

	private List<ONINGFHBMLD> BIOKKJLLDMG = new List<ONINGFHBMLD>();

	private List<OMDBBJONJND> AHKGNPPKPBO = new List<OMDBBJONJND>();

	private List<FBOCCJNCLND> ILJIGPBOOMJ = new List<FBOCCJNCLND>();

	private List<CAPOFMCMIOD> IAFKBGKNJAH = new List<CAPOFMCMIOD>();

	private bool PIHFDOHKALD;

	private List<ENGFLPIMHBK> LHOBLOPLOKK = new List<ENGFLPIMHBK>();

	private FJCGPAFIHFP PBLGBBODGLC;

	private bool HMOFLGNILLF;

	private LuaBindingNew EBPOFLJGDIC;

	private Image HFBNPHKJLBK;

	private Text DCLHIBHKHKB;

	private Text EGGFMCMCMOK;

	private Button GDAFPBPJKPG;

	private Text JNIFLDMOINM;

	private Text GAPBBEOBNKF;

	private ScrollListChild BHHAOKAGEED;

	private ScrollListChild JFJHFKLCNEJ;

	private RectTransform FGFGEIIEHKB;

	private Button LOMPONBKBOP;

	private Button FBNCNCLPELK;

	private Text JHLCGCEPODD;

	private Text DBFHOHHAFIG;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform LCJBOPKNICI;

	private RectTransform MNIMDPJAEFF;

	private Text ALECGJNLLNK;

	private Button LKCDBAIEFKO;

	private RectTransform HLEIIJPIHBB;

	private void IOAPFBBOHNM()
	{
		PBLGBBODGLC = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(NEEBPPIPBBP.IDOGHHILKMH.PHFCPKNENHD);
		LHOBLOPLOKK.Add(new ENGFLPIMHBK
		{
			AMAINBNGKAK = PBLGBBODGLC.DKCJECGOOKP,
			BAAFFGEDLBK = HOMJKCMHFCE.FKPHOLEIBBK(PBLGBBODGLC.APCFDAJPMJH)
		});
		if (PBLGBBODGLC.KFGHBKDNHMF != 0 && PBLGBBODGLC.HNLANJOGPAJ.Length > 0)
		{
			LHOBLOPLOKK.Add(new ENGFLPIMHBK
			{
				AMAINBNGKAK = PBLGBBODGLC.KFGHBKDNHMF,
				BAAFFGEDLBK = HOMJKCMHFCE.FKPHOLEIBBK(PBLGBBODGLC.HNLANJOGPAJ)
			});
		}
		if (PBLGBBODGLC.DEDEKOHJHEG != 0 && PBLGBBODGLC.PEHPKBOEIKM.Length > 0)
		{
			LHOBLOPLOKK.Add(new ENGFLPIMHBK
			{
				AMAINBNGKAK = PBLGBBODGLC.DEDEKOHJHEG,
				BAAFFGEDLBK = HOMJKCMHFCE.FKPHOLEIBBK(PBLGBBODGLC.PEHPKBOEIKM)
			});
		}
		if (PBLGBBODGLC.OGEGCBLLOAF != 0 && PBLGBBODGLC.PJLOGAIEOKO.Length > 0)
		{
			LHOBLOPLOKK.Add(new ENGFLPIMHBK
			{
				AMAINBNGKAK = PBLGBBODGLC.OGEGCBLLOAF,
				BAAFFGEDLBK = HOMJKCMHFCE.FKPHOLEIBBK(PBLGBBODGLC.PJLOGAIEOKO)
			});
		}
		NJFJKNBOGFC = NEEBPPIPBBP.AIDFHAEOIJB;
		OMLHKNHFAJP = NEEBPPIPBBP.FLECCDCJFMO;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private int KEHCIOADCNM(Dictionary<int, uint> LFDMOFIHHII)
	{
		int num = 0;
		foreach (KeyValuePair<int, uint> item in LFDMOFIHHII)
		{
			if (item.Value != 0)
			{
				JCCMMKKEOCC dataById = LKPKEOCIFAI.DFOKJLDEGBM.GetDataById(item.Value);
				num += (int)dataById.CBLHHMLLKCE;
			}
		}
		return num;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IOAPFBBOHNM();
		NMGGHMIEONN();
		NIBFPBNGICO();
	}

	[CompilerGenerated]
	private void EPPCGOJKHFH(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			NLKBINKHJGO();
		}
	}

	private void NIBFPBNGICO()
	{
		if (NEEBPPIPBBP == null)
		{
			return;
		}
		HMOFLGNILLF = NEEBPPIPBBP.IDOGHHILKMH != null && NEEBPPIPBBP.IDOGHHILKMH.BFNMHCFDELN == AEJILDMIJJK.FinishOne;
		HLEIIJPIHBB.KJKHOEOBEPE(HMOFLGNILLF);
		FBNCNCLPELK.transform.parent.KJKHOEOBEPE(HMOFLGNILLF);
		LOMPONBKBOP.transform.parent.KJKHOEOBEPE(HMOFLGNILLF);
		MNIMDPJAEFF.gameObject.KJKHOEOBEPE(HMOFLGNILLF);
		if (HMOFLGNILLF)
		{
			int num = KEHCIOADCNM(NJFJKNBOGFC);
			ALECGJNLLNK.text = num.ToString();
			LKCDBAIEFKO.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(80094);
		}
		else
		{
			LKCDBAIEFKO.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(560018);
		}
		HFBNPHKJLBK.sprite = APCFNMEIDEM.KDFHGNJCNMG(PBLGBBODGLC.MKLBCLDCCAK);
		DCLHIBHKHKB.text = NEEBPPIPBBP.JPAPDACHEFJ.LOFOELMBDBM.EFBNCCHMFCE;
		EGGFMCMCMOK.text = NEEBPPIPBBP.JPAPDACHEFJ.NBJGJHLOPNJ.EFBNCCHMFCE;
		JNIFLDMOINM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310113), "#325563", NEEBPPIPBBP.JPAPDACHEFJ.EGJDDMCBANP, PBLGBBODGLC.KDIAKAFBMFF);
		if (NEEBPPIPBBP.NLAKDMGIHLJ.DBDMHNGGMGH != 0)
		{
			PIHFDOHKALD = false;
			for (int i = 0; i < 2; i++)
			{
				if (i >= BIOKKJLLDMG.Count)
				{
					BIOKKJLLDMG.Add(new ONINGFHBMLD(BHHAOKAGEED.GHHMGPGKEBD()));
				}
				BIOKKJLLDMG.get_Item(i).PKBKGFGNFBL(i, (i == 0) ? NEEBPPIPBBP.NLAKDMGIHLJ.FGFDEEDIBAO : NEEBPPIPBBP.NLAKDMGIHLJ.DBDMHNGGMGH, PPCKKOCPOMJ);
				BIOKKJLLDMG.get_Item(i).OBOONDNMPED((i != 0) ? ONINGFHBMLD.LFLALAEJOHK.Lock : ONINGFHBMLD.LFLALAEJOHK.UnLock);
			}
		}
		else
		{
			BHHAOKAGEED.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		PPCKKOCPOMJ(0);
		HHJMIOFNAOC hHJMIOFNAOC = HOMJKCMHFCE.JPIBJONFMDH(NEEBPPIPBBP.JPAPDACHEFJ.DABMILPHGHA);
		if (hHJMIOFNAOC != null)
		{
			JHLCGCEPODD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310029), hHJMIOFNAOC.BMHPKCIODBM);
		}
		DBFHOHHAFIG.text = ((NEEBPPIPBBP.JPAPDACHEFJ.EOKOKEOPBGK == 0) ? "" : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310030), NEEBPPIPBBP.JPAPDACHEFJ.EOKOKEOPBGK));
		FMGKFHCONNH();
		DDENIJADGMB();
	}

	private void ICFHOFOHAOH(int JFDBEBMJNEE)
	{
		uint num = ((JFDBEBMJNEE == 0) ? NEEBPPIPBBP.NLAKDMGIHLJ.FGFDEEDIBAO : NEEBPPIPBBP.NLAKDMGIHLJ.DBDMHNGGMGH);
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
		HHJMIOFNAOC hHJMIOFNAOC = HOMJKCMHFCE.JPIBJONFMDH(dataById.DABMILPHGHA);
		foreach (FBOCCJNCLND item2 in ILJIGPBOOMJ)
		{
			item2.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		int num2 = 0;
		Dictionary<int, List<EBCCCDFHLDC>> dictionary = new Dictionary<int, List<EBCCCDFHLDC>>();
		string[] array = hHJMIOFNAOC.LHANPFPKDAI.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			int.TryParse(array2[0], out var result);
			int val = result - 1;
			num2 = Math.Max(num2, result);
			val = Math.Max(0, val);
			if (!dictionary.ContainsKey(val))
			{
				dictionary.Add(val, new List<EBCCCDFHLDC>());
			}
			List<EBCCCDFHLDC> list = dictionary.get_Item(val);
			string[] array3;
			if (array2.Length > 1)
			{
				array3 = array2[1].Split(',');
				for (int j = 0; j < array3.Length; j++)
				{
					if (!uint.TryParse(array3[j], out var result2))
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
					MODJOHAABAE dataById2 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(result2);
					if (dataById2 == null)
					{
						continue;
					}
					list.Add(new EBCCCDFHLDC
					{
						MBOJBMMMKMN = result,
						AJKFHCPKDPE = false,
						FIMFBMBPEOE = dataById2
					});
					foreach (uint item3 in dataById2.OKIEGDMKKBL)
					{
						HLNADPBABED dataById3 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(item3);
						if (dataById3 != null && dataById3.HCDCPELLODK)
						{
							list.Add(new EBCCCDFHLDC
							{
								MBOJBMMMKMN = result,
								AJKFHCPKDPE = false,
								LHCFDKAOEJJ = dataById3,
								AINPKHLOLNM = (int)result2
							});
						}
					}
				}
			}
			if (array2.Length <= 2)
			{
				continue;
			}
			array3 = array2[2].Split(',');
			for (int j = 0; j < array3.Length; j++)
			{
				if (!uint.TryParse(array3[j], out var result3))
				{
					continue;
				}
				KIGIFPPMDJM kIGIFPPMDJM2 = HOMJKCMHFCE.BCAMEMFLENF(result3);
				if (kIGIFPPMDJM2 != null)
				{
					list.Add(new EBCCCDFHLDC
					{
						MBOJBMMMKMN = result,
						AJKFHCPKDPE = true,
						CBJIPHODKNB = kIGIFPPMDJM2
					});
					continue;
				}
				MODJOHAABAE dataById4 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(result3);
				if (dataById4 == null)
				{
					continue;
				}
				list.Add(new EBCCCDFHLDC
				{
					MBOJBMMMKMN = result,
					AJKFHCPKDPE = true,
					FIMFBMBPEOE = dataById4
				});
				foreach (uint item4 in dataById4.OKIEGDMKKBL)
				{
					HLNADPBABED dataById5 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(item4);
					if (dataById5 != null && dataById5.HCDCPELLODK)
					{
						list.Add(new EBCCCDFHLDC
						{
							MBOJBMMMKMN = result,
							AJKFHCPKDPE = true,
							LHCFDKAOEJJ = dataById5,
							AINPKHLOLNM = (int)result3
						});
					}
				}
			}
		}
		FGFGEIIEHKB.KJKHOEOBEPE(JLDANEKNAAH: false);
		int num3 = 0;
		for (int k = 0; k < num2; k++)
		{
			if (dictionary.TryGetValue(k, out var value) && value.Count > 0)
			{
				if (num3 >= ILJIGPBOOMJ.Count)
				{
					FBOCCJNCLND item = new FBOCCJNCLND(UnityEngine.Object.Instantiate(FGFGEIIEHKB, FGFGEIIEHKB.parent));
					ILJIGPBOOMJ.Add(item);
				}
				string eFBNCCHMFCE = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310036), k + 1);
				FBOCCJNCLND fBOCCJNCLND = ILJIGPBOOMJ.get_Item(num3);
				fBOCCJNCLND.FPNPPHIPMGF(JMIBAFKJDJF: true);
				fBOCCJNCLND.OGGCIBGBFGL(eFBNCCHMFCE);
				fBOCCJNCLND.KALPBHHJHLF((int)dataById.DEEHHMGDHMB);
				fBOCCJNCLND.CMOAPHLBAJD(dataById);
				fBOCCJNCLND.FJCBEKEDNED(value);
				num3++;
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void PPCKKOCPOMJ(int JFDBEBMJNEE)
	{
		MPCHCPNOLPM CS_0024_003C_003E8__locals8 = new MPCHCPNOLPM();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.index = JFDBEBMJNEE;
		for (int i = 0; i < BIOKKJLLDMG.Count; i++)
		{
			BIOKKJLLDMG.get_Item(i).OLMPNMAHAEE(i != CS_0024_003C_003E8__locals8.index);
		}
		RepeatedField<uint> repeatedField = ((CS_0024_003C_003E8__locals8.index == 0) ? PBLGBBODGLC.IKAOMALKKKF : PBLGBBODGLC.FBAPPMJNHPI);
		Dictionary<int, uint> dictionary = ((CS_0024_003C_003E8__locals8.index == 0) ? NJFJKNBOGFC : OMLHKNHFAJP);
		for (int j = 0; j < AHKGNPPKPBO.Count; j++)
		{
			AHKGNPPKPBO.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int k = 0; k < repeatedField.Count; k++)
		{
			if (k >= AHKGNPPKPBO.Count)
			{
				AHKGNPPKPBO.Add(new OMDBBJONJND(JFJHFKLCNEJ.GHHMGPGKEBD()));
			}
			AHKGNPPKPBO.get_Item(k).AGHHMENBCAK(IDJOLHPECMD: true);
			AHKGNPPKPBO.get_Item(k).PKBKGFGNFBL(k, repeatedField[k]);
			AHKGNPPKPBO.get_Item(k).PPCLPDHBEPJ((int idx, uint buffId) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.NECGNMNOAGI(CS_0024_003C_003E8__locals8.index, idx, buffId);
			});
			if (dictionary.TryGetValue(k, out var value))
			{
				AHKGNPPKPBO.get_Item(k).JIMKOMFNGKN(value);
			}
		}
		ICFHOFOHAOH(CS_0024_003C_003E8__locals8.index);
	}

	private string CHKBHPHGBCN(string AKOPIEPIMGE)
	{
		string text = "";
		if (NEEBPPIPBBP.BLKFJPCJEMJ != null)
		{
			for (int i = 0; i < NEEBPPIPBBP.BLKFJPCJEMJ.Count; i++)
			{
				text += $" | team{i}: guns={NEEBPPIPBBP.BLKFJPCJEMJ.get_Item(i)?.Count ?? 0}";
			}
		}
		string text2 = "";
		if (NEEBPPIPBBP.OFJJPEFOPKH != null)
		{
			for (int j = 0; j < NEEBPPIPBBP.OFJJPEFOPKH.Count; j++)
			{
				text2 += $" formateId{j}={NEEBPPIPBBP.OFJJPEFOPKH.get_Item(j)}";
			}
		}
		return $"[UIUniteSeasonInfoDialog] {AKOPIEPIMGE} lineUps={((NEEBPPIPBBP.BLKFJPCJEMJ != null) ? NEEBPPIPBBP.BLKFJPCJEMJ.Count : 0)}{text}{text2}";
	}

	public OIBJNKCJBLA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		NEEBPPIPBBP = MMCIMBBDCPD.CEGOMBCLFEM as ACGENCJKGPO;
	}

	private List<int> MFHICFEBLAP()
	{
		if (NEEBPPIPBBP.GKFGNLDMGMD == null || NEEBPPIPBBP.GKFGNLDMGMD.Count < 2)
		{
			return null;
		}
		for (int i = 0; i < NEEBPPIPBBP.GKFGNLDMGMD.Count; i++)
		{
			if (NEEBPPIPBBP.GKFGNLDMGMD.get_Item(i) <= 0)
			{
				return null;
			}
		}
		return NEEBPPIPBBP.GKFGNLDMGMD;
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

	private void IKGNJCOGENC()
	{
		List<List<uint>> list = null;
		if (NEEBPPIPBBP.BLKFJPCJEMJ != null && NEEBPPIPBBP.BLKFJPCJEMJ.Count > 0)
		{
			bool flag = true;
			for (int i = 0; i < NEEBPPIPBBP.BLKFJPCJEMJ.Count; i++)
			{
				if (NEEBPPIPBBP.BLKFJPCJEMJ.get_Item(i) == null || NEEBPPIPBBP.BLKFJPCJEMJ.get_Item(i).Count == 0)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list = NEEBPPIPBBP.BLKFJPCJEMJ;
			}
		}
		List<int> list2 = MFHICFEBLAP();
		List<List<EOICOPLMKAL>> list3 = null;
		if (list2 == null || list == null)
		{
			List<int> list4 = new List<int>();
			list3 = NKLBABKMABP.ACIGKHENKMF(NEEBPPIPBBP.IDOGHHILKMH.PHFCPKNENHD, NEEBPPIPBBP.NLAKDMGIHLJ.ADOJIOMJMAD, list4);
			if (list2 == null)
			{
				list2 = list4;
			}
		}
		if (list == null)
		{
			if (list3 == null || list3.Count == 0)
			{
				Debug.Log(CHKBHPHGBCN("EnterSecondBattlefieldFromRetreat"));
				OAPHGOBMKJJ.IONGDPIGPCF iONGDPIGPCF = new OAPHGOBMKJJ.IONGDPIGPCF();
				iONGDPIGPCF.GGKBAGLDEPD = NEEBPPIPBBP.IDOGHHILKMH;
				iONGDPIGPCF.JPEHDHPINMA = NEEBPPIPBBP.NLAKDMGIHLJ;
				iONGDPIGPCF.INAMGLMBJLK = NEEBPPIPBBP.FMBIOPPCNFE;
				iONGDPIGPCF.HPOFMLPILJM = NEEBPPIPBBP.JPAPDACHEFJ;
				iONGDPIGPCF.AIDFHAEOIJB = NJFJKNBOGFC;
				iONGDPIGPCF.FLECCDCJFMO = OMLHKNHFAJP;
				iONGDPIGPCF.OFJJPEFOPKH = NEEBPPIPBBP.OFJJPEFOPKH;
				iONGDPIGPCF.MDHEOLPNACC = NEEBPPIPBBP.BLKFJPCJEMJ;
				iONGDPIGPCF.CNIDKLMHDFK = NEEBPPIPBBP.GKFGNLDMGMD;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteFleetPanel, iONGDPIGPCF);
				return;
			}
			list = new List<List<uint>>();
			for (int j = 0; j < list3.Count; j++)
			{
				List<uint> list5 = new List<uint>();
				List<EOICOPLMKAL> list6 = list3.get_Item(j);
				if (list6 != null)
				{
					for (int k = 0; k < list6.Count; k++)
					{
						list5.Add((uint)list6.get_Item(k).BJHIGAPDGBP);
					}
				}
				list.Add(list5);
			}
		}
		HNOIJIAPLAD pLIAKPIMEOB = NEEBPPIPBBP.JPAPDACHEFJ;
		if (NEEBPPIPBBP.NLAKDMGIHLJ.DBDMHNGGMGH != 0 && NEEBPPIPBBP.JPAPDACHEFJ.IHCHOJFOAAJ != NEEBPPIPBBP.NLAKDMGIHLJ.DBDMHNGGMGH)
		{
			pLIAKPIMEOB = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(NEEBPPIPBBP.NLAKDMGIHLJ.DBDMHNGGMGH);
		}
		NKLBABKMABP.PDNHDPKADLI(NJFJKNBOGFC, pLIAKPIMEOB, NEEBPPIPBBP.IDOGHHILKMH.PHFCPKNENHD, NEEBPPIPBBP.FMBIOPPCNFE, NEEBPPIPBBP.NLAKDMGIHLJ, OMLHKNHFAJP, list2, list);
		PMFPKGHKKNI(null);
	}

	[CompilerGenerated]
	private void LCDLCFEAFIL(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			if (Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(NEEBPPIPBBP.IDOGHHILKMH.PHFCPKNENHD, out var value) && value != null)
			{
				NEEBPPIPBBP.LDHENMPFEOE(value);
			}
			NJFJKNBOGFC.Clear();
			OMLHKNHFAJP.Clear();
			NEEBPPIPBBP.BLKFJPCJEMJ.Clear();
			NEEBPPIPBBP.GKFGNLDMGMD.Clear();
			NEEBPPIPBBP.OFJJPEFOPKH.Clear();
			BJKJLDGBGOL();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void HHCFCBDNPNP(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			Debug.Log(CHKBHPHGBCN("OnClickFleet"));
			OAPHGOBMKJJ.IONGDPIGPCF iONGDPIGPCF = new OAPHGOBMKJJ.IONGDPIGPCF();
			iONGDPIGPCF.GGKBAGLDEPD = NEEBPPIPBBP.IDOGHHILKMH;
			iONGDPIGPCF.JPEHDHPINMA = NEEBPPIPBBP.NLAKDMGIHLJ;
			iONGDPIGPCF.INAMGLMBJLK = NEEBPPIPBBP.FMBIOPPCNFE;
			iONGDPIGPCF.HPOFMLPILJM = NEEBPPIPBBP.JPAPDACHEFJ;
			iONGDPIGPCF.AIDFHAEOIJB = NJFJKNBOGFC;
			iONGDPIGPCF.FLECCDCJFMO = OMLHKNHFAJP;
			iONGDPIGPCF.OFJJPEFOPKH = NEEBPPIPBBP.OFJJPEFOPKH;
			iONGDPIGPCF.MDHEOLPNACC = NEEBPPIPBBP.BLKFJPCJEMJ;
			iONGDPIGPCF.CNIDKLMHDFK = NEEBPPIPBBP.GKFGNLDMGMD;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteFleetPanel, iONGDPIGPCF);
		}
	}

	private void FMGKFHCONNH()
	{
		for (int i = 0; i < LHOBLOPLOKK.Count; i++)
		{
			if (i >= IAFKBGKNJAH.Count)
			{
				IAFKBGKNJAH.Add(new CAPOFMCMIOD(FAALMOIFKAC.GHHMGPGKEBD()));
			}
			IAFKBGKNJAH.get_Item(i).PKBKGFGNFBL(i, LHOBLOPLOKK.get_Item(i), NEEBPPIPBBP.IDOGHHILKMH.MDDPNHHJHFK);
		}
	}

	private void DHKANLEIBBF()
	{
		PDNHDPKADLI();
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

	private void NECGNMNOAGI(int OFIODIIEEBC, int JFDBEBMJNEE, uint JDIOPLGDMBD)
	{
		if (HMOFLGNILLF)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(310111));
			((OFIODIIEEBC == 0) ? NJFJKNBOGFC : OMLHKNHFAJP).TryGetValue(JFDBEBMJNEE, out var value);
			AHKGNPPKPBO.get_Item(JFDBEBMJNEE).JIMKOMFNGKN(value);
			return;
		}
		if (OFIODIIEEBC == 0)
		{
			if (JDIOPLGDMBD != 0)
			{
				int num = KEHCIOADCNM(NJFJKNBOGFC);
				NJFJKNBOGFC.TryGetValue(JFDBEBMJNEE, out var value2);
				if (value2 != 0)
				{
					JCCMMKKEOCC dataById = LKPKEOCIFAI.DFOKJLDEGBM.GetDataById(value2);
					if (dataById != null)
					{
						num -= (int)dataById.CBLHHMLLKCE;
					}
				}
				JCCMMKKEOCC dataById2 = LKPKEOCIFAI.DFOKJLDEGBM.GetDataById(JDIOPLGDMBD);
				if (dataById2 != null)
				{
					num += (int)dataById2.CBLHHMLLKCE;
				}
				if (num > (int)PBLGBBODGLC.OEJCLMEEFIP)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(805025));
					AHKGNPPKPBO.get_Item(JFDBEBMJNEE).JIMKOMFNGKN(value2);
					return;
				}
			}
			NJFJKNBOGFC.set_Item(JFDBEBMJNEE, JDIOPLGDMBD);
		}
		else
		{
			OMLHKNHFAJP.set_Item(JFDBEBMJNEE, JDIOPLGDMBD);
		}
		NKLBABKMABP.LNCNNEOLFEL(NEEBPPIPBBP.IDOGHHILKMH.PFINJNBFBFG, NJFJKNBOGFC, OMLHKNHFAJP);
		DDENIJADGMB();
	}

	private void PDNHDPKADLI()
	{
		NKLBABKMABP.PDNHDPKADLI(NJFJKNBOGFC, NEEBPPIPBBP.JPAPDACHEFJ, NEEBPPIPBBP.IDOGHHILKMH.PHFCPKNENHD, NEEBPPIPBBP.FMBIOPPCNFE, NEEBPPIPBBP.NLAKDMGIHLJ);
		PMFPKGHKKNI(null);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void KKEPAJBBJMB(object BLBAOLKJKLI)
	{
		Singleton<KILGDGPEMBF>.Instance.PEBEHADOMOH(NEEBPPIPBBP.IDOGHHILKMH.PHFCPKNENHD, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				NLKBINKHJGO();
			}
		});
	}

	private void NMGGHMIEONN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(FBNCNCLPELK).onClick = HHCFCBDNPNP;
		MHCKECCEIAH.DCCGIKDBLPO(LOMPONBKBOP).onClick = CNKNCCFEFIP;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = FACEKGCKGEN;
	}

	private void NLKBINKHJGO()
	{
		Singleton<KILGDGPEMBF>.Instance.EGAAOGADCGG((int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				if (Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(NEEBPPIPBBP.IDOGHHILKMH.PHFCPKNENHD, out var value) && value != null)
				{
					NEEBPPIPBBP.LDHENMPFEOE(value);
				}
				NJFJKNBOGFC.Clear();
				OMLHKNHFAJP.Clear();
				NEEBPPIPBBP.BLKFJPCJEMJ.Clear();
				NEEBPPIPBBP.GKFGNLDMGMD.Clear();
				NEEBPPIPBBP.OFJJPEFOPKH.Clear();
				BJKJLDGBGOL();
			}
		});
	}

	private void BJKJLDGBGOL()
	{
		LHOBLOPLOKK.Clear();
		IOAPFBBOHNM();
		NIBFPBNGICO();
	}

	private void FACEKGCKGEN(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (HMOFLGNILLF)
		{
			IKGNJCOGENC();
			return;
		}
		int num = KEHCIOADCNM(NJFJKNBOGFC);
		bool flag = false;
		if (num >= PBLGBBODGLC.LPDOLIHCGPI && NEEBPPIPBBP.NLAKDMGIHLJ.DBDMHNGGMGH != 0)
		{
			flag = true;
		}
		if (flag)
		{
			Debug.Log(CHKBHPHGBCN("OnClickStart"));
			OAPHGOBMKJJ.IONGDPIGPCF iONGDPIGPCF = new OAPHGOBMKJJ.IONGDPIGPCF();
			iONGDPIGPCF.GGKBAGLDEPD = NEEBPPIPBBP.IDOGHHILKMH;
			iONGDPIGPCF.JPEHDHPINMA = NEEBPPIPBBP.NLAKDMGIHLJ;
			iONGDPIGPCF.INAMGLMBJLK = NEEBPPIPBBP.FMBIOPPCNFE;
			iONGDPIGPCF.HPOFMLPILJM = NEEBPPIPBBP.JPAPDACHEFJ;
			iONGDPIGPCF.AIDFHAEOIJB = NJFJKNBOGFC;
			iONGDPIGPCF.FLECCDCJFMO = OMLHKNHFAJP;
			iONGDPIGPCF.OFJJPEFOPKH = NEEBPPIPBBP.OFJJPEFOPKH;
			iONGDPIGPCF.MDHEOLPNACC = NEEBPPIPBBP.BLKFJPCJEMJ;
			iONGDPIGPCF.CNIDKLMHDFK = NEEBPPIPBBP.GKFGNLDMGMD;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteFleetPanel, iONGDPIGPCF);
		}
		else if (NEEBPPIPBBP.IDOGHHILKMH.MDDPNHHJHFK >= PBLGBBODGLC.DKCJECGOOKP)
		{
			PDNHDPKADLI();
		}
		else if (num >= PBLGBBODGLC.DKCJECGOOKP)
		{
			PDNHDPKADLI();
		}
		else
		{
			OAHHBHPLKLK oAHHBHPLKLK = new OAHHBHPLKLK();
			oAHHBHPLKLK.GOLAOIABNFD = HOMJKCMHFCE.OEFJKLGKDEC(393019);
			oAHHBHPLKLK.NGKDJOAJPGD = HOMJKCMHFCE.OEFJKLGKDEC(393018);
			oAHHBHPLKLK.JNGLEAMMPGM = TextAnchor.MiddleCenter;
			oAHHBHPLKLK.OFLMODLFFIJ = DHKANLEIBBF;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildMemberUpDialog, oAHHBHPLKLK);
		}
	}

	private void CNKNCCFEFIP(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(310112), (object BLBAOLKJKLI) =>
		{
			Singleton<KILGDGPEMBF>.Instance.PEBEHADOMOH(NEEBPPIPBBP.IDOGHHILKMH.PHFCPKNENHD, (int JENJHNLHGFO) =>
			{
				if (JENJHNLHGFO == -1000001)
				{
					NLKBINKHJGO();
				}
			});
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HFBNPHKJLBK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic1");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		BHHAOKAGEED = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabList");
		JFJHFKLCNEJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ItemInfo");
		FGFGEIIEHKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EnemyWave");
		LOMPONBKBOP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Retreat");
		FBNCNCLPELK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Fleet");
		JHLCGCEPODD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Max");
		DBFHOHHAFIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv1");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		MNIMDPJAEFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Num");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		HLEIIJPIHBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftBtn");
	}

	private void DDENIJADGMB()
	{
		int num = KEHCIOADCNM(NJFJKNBOGFC);
		int num2 = KEHCIOADCNM(OMLHKNHFAJP);
		int num3 = num;
		if (num >= PBLGBBODGLC.LPDOLIHCGPI)
		{
			num3 += num2;
		}
		GAPBBEOBNKF.text = num3.ToString();
		LCJBOPKNICI.KJKHOEOBEPE(!HMOFLGNILLF && num3 >= PBLGBBODGLC.MDNEEDICPKH);
		for (int i = 0; i < IAFKBGKNJAH.Count; i++)
		{
			IAFKBGKNJAH.get_Item(i).PIFEODEPDGD(num3);
		}
		if (NEEBPPIPBBP.NLAKDMGIHLJ.DBDMHNGGMGH == 0)
		{
			return;
		}
		if (BIOKKJLLDMG.Count > 0)
		{
			BIOKKJLLDMG.get_Item(0).PIFEODEPDGD(num, (int)PBLGBBODGLC.OEJCLMEEFIP);
		}
		bool flag = num >= PBLGBBODGLC.LPDOLIHCGPI;
		if (BIOKKJLLDMG.Count > 1)
		{
			if (flag)
			{
				BIOKKJLLDMG.get_Item(1).PIFEODEPDGD(num2);
			}
			else
			{
				BIOKKJLLDMG.get_Item(1).KDPAOPBDMIO((int)PBLGBBODGLC.LPDOLIHCGPI);
			}
			if (flag != PIHFDOHKALD)
			{
				PIHFDOHKALD = flag;
				BIOKKJLLDMG.get_Item(1).OBOONDNMPED(flag ? ONINGFHBMLD.LFLALAEJOHK.LockToUnlock : ONINGFHBMLD.LFLALAEJOHK.UnlockToLock);
			}
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
