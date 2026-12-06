using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;

public static class KOJCBFMCIKO
{
	[CompilerGenerated]
	private sealed class BILPOGPNFIL
	{
		public OIJFLKHENML data;

		internal void JPCAMNEKJHK()
		{
			KHKMBAEBCCK lCHDHKPOFMB = new KHKMBAEBCCK
			{
				OEDJAIAEONJ = data
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryComposeDialog, lCHDHKPOFMB);
		}

		public BILPOGPNFIL()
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
	private sealed class CJNKPNKCFHK
	{
		public BBIPLPPPFFN item;

		public CJNKPNKCFHK()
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

		internal void PAEELOGCKBK()
		{
			AEPAJHMCKDM.PNOONBJFEGM(item.CICBJAGANKJ);
		}
	}

	private static bool KAOHGGPGFIB(DHINCIELGNC MFDFOIHKJFL, uint KOKKEMABOMA, out LDLDDKKCPLH MONHIAFDPBF, out bool OHPBGKHMLLJ)
	{
		OHPBGKHMLLJ = false;
		MONHIAFDPBF = null;
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		List<LDLDDKKCPLH> eCHJIGODBLP = new List<LDLDDKKCPLH>();
		if (MFDFOIHKJFL.HADLJHNHFNC != 0)
		{
			DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(MFDFOIHKJFL.HADLJHNHFNC);
			MFNFLIEADHP mFNFLIEADHP = null;
			if (dataById != null)
			{
				for (int i = 0; i < dataById.FOPMADAGIDE.Count; i++)
				{
					KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById.FOPMADAGIDE[i], ignoreEmpty: true);
					if (dataById2 != null)
					{
						FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.JCBIJCJMMHJ, ignoreEmpty: true);
						if (dataById3 != null && num >= dataById3.PJGLDKEOBNI && num < dataById3.DPNEGCDHJHI)
						{
							mFNFLIEADHP = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById2.FNFIJGALEAC, ignoreEmpty: true);
							break;
						}
					}
				}
				if (mFNFLIEADHP != null && mFNFLIEADHP.JFGMAJNDNND.TryGetValue(11001u, out var value))
				{
					HGMMDLKIBHD dataById4 = LKPKEOCIFAI.ELPMJIAEALO.GetDataById(value);
					for (int j = 0; j < dataById4.BJHIGAPDGBP.Count; j++)
					{
						AMIFOLALMAD dataById5 = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(dataById4.BJHIGAPDGBP[j]);
						if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((uint)dataById5.AKJFLNJEBCF) && (dataById5.MNHAHNPNCGH <= 0 || num >= dataById5.MNHAHNPNCGH) && (dataById5.DPNEGCDHJHI <= 0 || num < dataById5.DPNEGCDHJHI) && GCAKEMCHEPN(dataById5.OINKMJNEJLD, KOKKEMABOMA, eCHJIGODBLP, ref MONHIAFDPBF, ref OHPBGKHMLLJ))
						{
							return true;
						}
					}
				}
			}
		}
		else
		{
			uint num2 = MFDFOIHKJFL.PFMLOCBADPK[0];
			GCAKEMCHEPN(LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(num2).OINKMJNEJLD, KOKKEMABOMA, eCHJIGODBLP, ref MONHIAFDPBF, ref OHPBGKHMLLJ);
		}
		return false;
	}

	public static void EMGGKOJNNNG(OIJFLKHENML DMLAAAJAFLL, List<DLCGAOGPOJO> DGHIOOJCBNJ)
	{
		List<DHINCIELGNC> list = LKPKEOCIFAI.GDHDKJJGHGB.GetList();
		list.Sort((DHINCIELGNC x, DHINCIELGNC y) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
			_ = /*Error near IL_0004: Stack underflow*/| /*Error near IL_0004: Stack underflow*/;
			/*Error near IL_0004: Invalid branch target*/;
		});
		List<DLCGAOGPOJO> list2 = new List<DLCGAOGPOJO>();
		for (int num = 0; num < list.Count; num++)
		{
			DHINCIELGNC dHINCIELGNC = list.get_Item(num);
			if (PMFKKOLKOEO.OMMILDILLLK(dHINCIELGNC))
			{
				if (KAOHGGPGFIB(dHINCIELGNC, DMLAAAJAFLL.IHCHOJFOAAJ, out var MONHIAFDPBF, out var OHPBGKHMLLJ))
				{
					DLCGAOGPOJO item = new DLCGAOGPOJO(JPKBLHJDOAI.MEKONCAOKFG(dHINCIELGNC.LOFOELMBDBM), 0u, null, DMLAAAJAFLL, null);
					item.FDNGKGCIFJB = dHINCIELGNC;
					item.MONHIAFDPBF = MONHIAFDPBF;
					DGHIOOJCBNJ.Add(item);
				}
				else if (OHPBGKHMLLJ)
				{
					DLCGAOGPOJO item2 = new DLCGAOGPOJO(JPKBLHJDOAI.MEKONCAOKFG(dHINCIELGNC.LOFOELMBDBM), 0u, null, DMLAAAJAFLL, null);
					item2.FDNGKGCIFJB = dHINCIELGNC;
					item2.MONHIAFDPBF = MONHIAFDPBF;
					list2.Add(item2);
				}
			}
		}
		int num2 = 13;
		AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(num2);
		List<LDLDDKKCPLH> list3 = new List<LDLDDKKCPLH>();
		foreach (uint item5 in dataById.OINKMJNEJLD)
		{
			list3.Clear();
			foreach (LDLDDKKCPLH item6 in Singleton<OILGONAIODM>.Instance.JAHGMBHBOMN(item5))
			{
				if (BEGBLIJCABO(item6, DMLAAAJAFLL.IHCHOJFOAAJ) && Singleton<OILGONAIODM>.Instance.KLIOFJIOKHK(item6.NDNLKANMBJF()) && item6.AOJLKMGGJCD())
				{
					list3.Add(item6);
				}
			}
			list3.Sort(JFOAGKEHNEL);
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				DLCGAOGPOJO item3 = new DLCGAOGPOJO(list3.get_Item(num3).LOFOELMBDBM, 0u, null, DMLAAAJAFLL, null);
				item3.MMNGDJMEOIC = true;
				item3.MONHIAFDPBF = list3.get_Item(num3);
				DGHIOOJCBNJ.Add(item3);
			}
		}
		using (List<BBIPLPPPFFN>.Enumerator enumerator3 = Singleton<EEDEOLNDCFF>.Instance.JBMMAIFHOCO(8u).GetEnumerator())
		{
			while (enumerator3.MoveNext())
			{
				CJNKPNKCFHK CS_0024_003C_003E8__locals3 = new CJNKPNKCFHK();
				CS_0024_003C_003E8__locals3.item = enumerator3.Current;
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals3.item.CICBJAGANKJ);
				string[] array = dataById2.GEBMKHDCGCH.Split(';');
				if (array.Length > 1 && array[1].EMMANJGGEMM().ContainsKey(DMLAAAJAFLL.IHCHOJFOAAJ))
				{
					DLCGAOGPOJO item4 = new DLCGAOGPOJO(JPKBLHJDOAI.MEKONCAOKFG(dataById2.LOFOELMBDBM), 0u, null, DMLAAAJAFLL, () =>
					{
						AEPAJHMCKDM.PNOONBJFEGM(CS_0024_003C_003E8__locals3.item.CICBJAGANKJ);
					});
					DGHIOOJCBNJ.Add(item4);
				}
			}
		}
		DGHIOOJCBNJ.AddRange(list2);
	}

	private static int JFOAGKEHNEL(LDLDDKKCPLH PLJAMHADNOB, LDLDDKKCPLH EPPPLOIJANL)
	{
		int num = EPPPLOIJANL.OMCJCKLMEGC.CompareTo(PLJAMHADNOB.OMCJCKLMEGC);
		if (num != 0)
		{
			return num;
		}
		int num2 = (PLJAMHADNOB.PICIBPNAGBN() || PLJAMHADNOB.NABCGPPIHOL()).CompareTo(EPPPLOIJANL.PICIBPNAGBN() || EPPPLOIJANL.NABCGPPIHOL());
		if (num2 != 0)
		{
			return num2;
		}
		int num3 = PLJAMHADNOB.HDLBLNMJEIF.CompareTo(EPPPLOIJANL.HDLBLNMJEIF);
		if (num3 != 0)
		{
			return num3;
		}
		return PLJAMHADNOB.IHCHOJFOAAJ.CompareTo(EPPPLOIJANL.IHCHOJFOAAJ);
	}

	public static List<DLCGAOGPOJO> OBLGEOHHOLJ(OIJFLKHENML DMLAAAJAFLL)
	{
		List<DLCGAOGPOJO> list = new List<DLCGAOGPOJO>();
		BBFLJJMCMEC(DMLAAAJAFLL, list);
		MKHNFFKDGNK(DMLAAAJAFLL, list);
		if (DMLAAAJAFLL.KOPKOLPNIKG)
		{
			EMGGKOJNNNG(DMLAAAJAFLL, list);
		}
		return list;
	}

	public static void MKHNFFKDGNK(OIJFLKHENML DMLAAAJAFLL, List<DLCGAOGPOJO> DGHIOOJCBNJ)
	{
		List<uint> list = Singleton<EEDEOLNDCFF>.Instance.IHIKBMAALDO(DMLAAAJAFLL.IHCHOJFOAAJ);
		List<uint> list2 = new List<uint>();
		if (DMLAAAJAFLL.KOPKOLPNIKG)
		{
			Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
			foreach (uint item2 in list)
			{
				EBGLLDNOAOO dataById = LKPKEOCIFAI.HGAJPGMJEGH.GetDataById(item2);
				if (dataById.MLFCLCHOPGI == 0)
				{
					list2.Add(item2);
					continue;
				}
				uint num = Convert.ToUInt32(dataById.EAHFEBDIEJH);
				int num2 = 0;
				if (num != 0)
				{
					num2 = MHCKECCEIAH.DMPNODNJOJC(num, null);
				}
				if (num2 == 0)
				{
					dictionary.set_Item(dataById.MLFCLCHOPGI, item2);
				}
			}
			foreach (KeyValuePair<uint, uint> item3 in dictionary)
			{
				list2.Add(item3.Value);
			}
		}
		else
		{
			foreach (uint item4 in list)
			{
				list2.Add(item4);
			}
		}
		foreach (uint item5 in list2)
		{
			EBGLLDNOAOO dataById2 = LKPKEOCIFAI.HGAJPGMJEGH.GetDataById(item5);
			if (dataById2 != null)
			{
				DLCGAOGPOJO item = new DLCGAOGPOJO(dataById2.FGEANDDHBBM.EFBNCCHMFCE, dataById2.PAPJDGEPNMB, dataById2, DMLAAAJAFLL, null);
				DGHIOOJCBNJ.Add(item);
			}
		}
	}

	public static void BBFLJJMCMEC(OIJFLKHENML DMLAAAJAFLL, List<DLCGAOGPOJO> DGHIOOJCBNJ)
	{
		BILPOGPNFIL CS_0024_003C_003E8__locals4 = new BILPOGPNFIL();
		CS_0024_003C_003E8__locals4.data = DMLAAAJAFLL;
		if (CS_0024_003C_003E8__locals4.data.NALNEPHBGGI.Count > 0)
		{
			DLCGAOGPOJO item = new DLCGAOGPOJO(HOMJKCMHFCE.OEFJKLGKDEC(1075), 0u, null, CS_0024_003C_003E8__locals4.data, () =>
			{
				KHKMBAEBCCK lCHDHKPOFMB = new KHKMBAEBCCK
				{
					OEDJAIAEONJ = CS_0024_003C_003E8__locals4.data
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryComposeDialog, lCHDHKPOFMB);
			});
			DGHIOOJCBNJ.Add(item);
		}
	}

	private static bool BEGBLIJCABO(LDLDDKKCPLH NLFIDFJFIHP, uint KOKKEMABOMA)
	{
		if (NLFIDFJFIHP.MLJBDOFEPOG.FIPMIFJAMLE == EDICJCDNKOF.GiftOptional)
		{
			return NLFIDFJFIHP.MLJBDOFEPOG.AGIAEBKPEIM.EMMANJGGEMM().ContainsKey(KOKKEMABOMA);
		}
		List<MPCAEBJJGFD> list = NLFIDFJFIHP.HNBNOGKEIIL;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).IMJMMNPMIEH == (int)KOKKEMABOMA)
			{
				return true;
			}
		}
		return false;
	}

	private static bool GCAKEMCHEPN(RepeatedField<uint> LPNMLIMHGPE, uint KOKKEMABOMA, List<LDLDDKKCPLH> ECHJIGODBLP, ref LDLDDKKCPLH MONHIAFDPBF, ref bool OHPBGKHMLLJ)
	{
		foreach (uint item in LPNMLIMHGPE)
		{
			ECHJIGODBLP.Clear();
			List<LDLDDKKCPLH> list = Singleton<OILGONAIODM>.Instance.JAHGMBHBOMN(item);
			for (int i = 0; i < list.Count; i++)
			{
				LDLDDKKCPLH lDLDDKKCPLH = list.get_Item(i);
				if (BEGBLIJCABO(lDLDDKKCPLH, KOKKEMABOMA) && Singleton<OILGONAIODM>.Instance.KLIOFJIOKHK(lDLDDKKCPLH.NDNLKANMBJF()) && lDLDDKKCPLH.AOJLKMGGJCD())
				{
					ECHJIGODBLP.Add(lDLDDKKCPLH);
				}
			}
			ECHJIGODBLP.Sort(JFOAGKEHNEL);
			for (int j = 0; j < ECHJIGODBLP.Count; j++)
			{
				MONHIAFDPBF = ECHJIGODBLP.get_Item(j);
				if (ECHJIGODBLP.get_Item(j).NGIAOPAAMNG())
				{
					OHPBGKHMLLJ = true;
					continue;
				}
				return true;
			}
		}
		return false;
	}
}
