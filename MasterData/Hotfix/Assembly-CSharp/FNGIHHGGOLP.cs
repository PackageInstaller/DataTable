using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class FNGIHHGGOLP : MKIHAIJBCMN
{
	private struct DOBPIKCHDOF
	{
		public PPDGGNGPJBN AEIHLNILLBN;

		public string CDJKJBGIPGF;

		public List<PBABGDFGAPJ> GEACBLOBKKE;
	}

	private enum PPDGGNGPJBN
	{
		General,
		Dedicated,
		Love
	}

	[CompilerGenerated]
	private sealed class BAOHNLFIGJJ
	{
		public FNGIHHGGOLP _003C_003E4__this;

		public PBABGDFGAPJ data;

		public BAOHNLFIGJJ()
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

		internal void JHOJBHIFGDG(MJHJCPICCOD t)
		{
			_003C_003E4__this.CIKOMNEDFOD.GFCKKOMNKPG().JPANKDHIAHP(data.HMGLJLNFOOC, LHEOOIKCGKN: true);
			_003C_003E4__this.EKPOIBLAHKO = data.HMGLJLNFOOC;
			_003C_003E4__this.CIKOMNEDFOD.CKAPEIBOKFN();
		}
	}

	private ComScreenItemV2 DEHEFBAMMLN;

	private List<PBABGDFGAPJ> MOLLBAIAKEA = new List<PBABGDFGAPJ>();

	private List<DOBPIKCHDOF> BLFECFJJOIE = new List<DOBPIKCHDOF>();

	private ulong EKPOIBLAHKO;

	private int GAMMHBBHNKK(int NEGDFCHNILB, NOADNCDGBHJ DPJHOCMNFMF)
	{
		DOBPIKCHDOF dOBPIKCHDOF = BLFECFJJOIE.get_Item(NEGDFCHNILB);
		DPJHOCMNFMF.CMDIIBBNADP(dOBPIKCHDOF.CDJKJBGIPGF, APCFNMEIDEM.EJOJKKDOKFI("Icon_Repository_Item"));
		DPJHOCMNFMF.MOBMOGAPLJK(dOBPIKCHDOF.GEACBLOBKKE.Count);
		return dOBPIKCHDOF.GEACBLOBKKE.Count;
	}

	private void KDMCPMIPHJK()
	{
		HLJGLJDHNLF(FHIFHDJKKFP: true);
	}

	private void FMBDAPKBEON(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CIKOMNEDFOD.CKAPEIBOKFN();
	}

	private void LPMMJJIGAKD()
	{
		MOLLBAIAKEA.Clear();
		if (DEHEFBAMMLN.FNOOFEDENDP() is List<PBABGDFGAPJ> collection)
		{
			MOLLBAIAKEA.AddRange(collection);
		}
	}

	protected override void MHEEICBDOEE()
	{
	}

	protected override void OHFINPJHGHO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(29025u, FMBDAPKBEON);
		CIKOMNEDFOD.JNJGCDGMFLM(GAMMHBBHNKK);
		CIKOMNEDFOD.GECLDGFHCHI(AGBADLGEEIJ);
		List<PBABGDFGAPJ> jPFCMHEDDEJ = Singleton<IPOOJMGOLIE>.Instance.BGMHHKNBEPM();
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.OGOECDNKFLP(CIKOMNEDFOD.ADOAMOFNPGJ(), jPFCMHEDDEJ, KDMCPMIPHJK);
		DEHEFBAMMLN.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		CIKOMNEDFOD.EKPIHELLMDC();
		HLJGLJDHNLF();
	}

	protected override void CBNHIAGIGNK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(29025u, FMBDAPKBEON);
		CIKOMNEDFOD.KBGGNFGDKCJ(null);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: false);
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
			DEHEFBAMMLN = null;
		}
	}

	protected override void CGECMKLPJAO()
	{
		HLJGLJDHNLF();
	}

	private void AGBADLGEEIJ(int NEGDFCHNILB, int FBLOLLOFEGM, MJHJCPICCOD OIAPNLFMIFI)
	{
		BAOHNLFIGJJ CS_0024_003C_003E8__locals9 = new BAOHNLFIGJJ();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.data = BLFECFJJOIE.get_Item(NEGDFCHNILB).GEACBLOBKKE.get_Item(FBLOLLOFEGM);
		OIAPNLFMIFI.OCDANNKKACN(CS_0024_003C_003E8__locals9.data, null);
		OIAPNLFMIFI.PPCLPDHBEPJ((MJHJCPICCOD t) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.CIKOMNEDFOD.GFCKKOMNKPG().JPANKDHIAHP(CS_0024_003C_003E8__locals9.data.HMGLJLNFOOC, LHEOOIKCGKN: true);
			CS_0024_003C_003E8__locals9._003C_003E4__this.EKPOIBLAHKO = CS_0024_003C_003E8__locals9.data.HMGLJLNFOOC;
			CS_0024_003C_003E8__locals9._003C_003E4__this.CIKOMNEDFOD.CKAPEIBOKFN();
		});
		OIAPNLFMIFI.KAEKFEPMOGF(CS_0024_003C_003E8__locals9.data.HMGLJLNFOOC == EKPOIBLAHKO);
	}

	private void HLJGLJDHNLF(bool FHIFHDJKKFP = false)
	{
		LPMMJJIGAKD();
		BLFECFJJOIE.Clear();
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		List<PBABGDFGAPJ> list2 = new List<PBABGDFGAPJ>();
		List<PBABGDFGAPJ> list3 = new List<PBABGDFGAPJ>();
		int num = -1;
		for (int i = 0; i < MOLLBAIAKEA.Count; i++)
		{
			PBABGDFGAPJ pBABGDFGAPJ = MOLLBAIAKEA.get_Item(i);
			if (pBABGDFGAPJ.GBPEAPADEMG.KJIHEGPIOPH == 4)
			{
				list3.Add(pBABGDFGAPJ);
			}
			else if (pBABGDFGAPJ.GBPEAPADEMG.KJIHEGPIOPH == 2 && pBABGDFGAPJ.GBPEAPADEMG.OONPJKNBDIN == 1)
			{
				list2.Add(pBABGDFGAPJ);
			}
			else if (pBABGDFGAPJ.GBPEAPADEMG.KJIHEGPIOPH == 2 && pBABGDFGAPJ.GBPEAPADEMG.OONPJKNBDIN == 2)
			{
				list.Add(pBABGDFGAPJ);
			}
			if (EKPOIBLAHKO == pBABGDFGAPJ.HMGLJLNFOOC)
			{
				num = i;
			}
		}
		FHIFHDJKKFP |= num > 0;
		if (list.Count > 0)
		{
			BLFECFJJOIE.Add(new DOBPIKCHDOF
			{
				AEIHLNILLBN = PPDGGNGPJBN.General,
				CDJKJBGIPGF = HOMJKCMHFCE.OEFJKLGKDEC(592016),
				GEACBLOBKKE = list
			});
		}
		if (list2.Count > 0)
		{
			BLFECFJJOIE.Add(new DOBPIKCHDOF
			{
				AEIHLNILLBN = PPDGGNGPJBN.Dedicated,
				CDJKJBGIPGF = HOMJKCMHFCE.OEFJKLGKDEC(592015),
				GEACBLOBKKE = list2
			});
		}
		if (list3.Count > 0)
		{
			BLFECFJJOIE.Add(new DOBPIKCHDOF
			{
				AEIHLNILLBN = PPDGGNGPJBN.Love,
				CDJKJBGIPGF = HOMJKCMHFCE.OEFJKLGKDEC(592047),
				GEACBLOBKKE = list3
			});
		}
		if (BLFECFJJOIE.Count > 0)
		{
			CIKOMNEDFOD.CNKLBGJDCPN(JCKLKPMBLED: false);
			if (FHIFHDJKKFP)
			{
				EKPOIBLAHKO = BLFECFJJOIE.get_Item(0).GEACBLOBKKE.get_Item(0).HMGLJLNFOOC;
			}
		}
		else
		{
			CIKOMNEDFOD.CNKLBGJDCPN(JCKLKPMBLED: true);
		}
		CIKOMNEDFOD.DBBCEGIMGNE(BLFECFJJOIE.Count <= 0);
		CIKOMNEDFOD.OPDKBOJEANJ(BLFECFJJOIE.Count);
		if (FHIFHDJKKFP)
		{
			CIKOMNEDFOD.HBEEEGLLFAN(0);
		}
		CIKOMNEDFOD.GFCKKOMNKPG().JPANKDHIAHP(EKPOIBLAHKO, LHEOOIKCGKN: true);
	}
}
