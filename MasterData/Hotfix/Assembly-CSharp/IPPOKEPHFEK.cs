using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class IPPOKEPHFEK : BGGABENBCNN
{
	[CompilerGenerated]
	private sealed class FMLHHPMAIAN
	{
		public IPPOKEPHFEK _003C_003E4__this;

		public List<uint> itemIds;

		public Action _003C_003E9__1;

		public FMLHHPMAIAN()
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

		internal void ACCHAGBFPGE(int o)
		{
			if (o != -1000001)
			{
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
			{
				_003C_003E4__this.FENDNNEPMOB.Clear();
				_003C_003E4__this.CEKCHDFLCKG();
				_003C_003E4__this.EIFPACBHJNL();
			}));
			foreach (uint item in itemIds)
			{
				Singleton<IPOOJMGOLIE>.Instance.EMICGEFAFPE(item);
			}
		}

		internal void EBPMJOINBIH()
		{
			_003C_003E4__this.FENDNNEPMOB.Clear();
			_003C_003E4__this.CEKCHDFLCKG();
			_003C_003E4__this.EIFPACBHJNL();
		}
	}

	private ComScreenItemV2RepositoryDecomposePublicSkillPart DEHEFBAMMLN;

	private List<PBABGDFGAPJ> MOLLBAIAKEA = new List<PBABGDFGAPJ>();

	private ulong EKPOIBLAHKO;

	private HashSet<ulong> FENDNNEPMOB = new HashSet<ulong>();

	public Dictionary<uint, uint> EOHHFANOCMP = new Dictionary<uint, uint>();

	public List<CELIGHEOLLK> IJFDDIHHJAI = new List<CELIGHEOLLK>();

	private void IBKHNIKNMJB(int JFDBEBMJNEE, MJHJCPICCOD OIAPNLFMIFI)
	{
		PBABGDFGAPJ pBABGDFGAPJ = MOLLBAIAKEA.get_Item(JFDBEBMJNEE);
		OIAPNLFMIFI.OCDANNKKACN(pBABGDFGAPJ, null);
		OIAPNLFMIFI.PPCLPDHBEPJ(CFHIPHDPNFF);
		OIAPNLFMIFI.KAEKFEPMOGF(pBABGDFGAPJ.HMGLJLNFOOC == EKPOIBLAHKO);
		OIAPNLFMIFI.NKKEJDKGIKJ(FENDNNEPMOB.Contains(pBABGDFGAPJ.HMGLJLNFOOC));
	}

	public override void IJMKHKEKHMP()
	{
		EKPOIBLAHKO = 0uL;
		CIKOMNEDFOD.GFCKKOMNKPG().BLHNOFOBAHK(EKPOIBLAHKO, NHBOGKAPOLN: true);
		FENDNNEPMOB.Clear();
		GMKMMHEHNEO();
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	private string MEFGLENPNIL()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return $"Decompose_Public_Skill_{dateTime.Year}_{dateTime.Month}_{dateTime.Day}";
	}

	private void CEKCHDFLCKG()
	{
		MOLLBAIAKEA.Clear();
		foreach (PBABGDFGAPJ item in Singleton<IPOOJMGOLIE>.Instance.BGMHHKNBEPM())
		{
			bool flag = DMAIBPDOCDD.PLFEPCEOJHB.DNBGFMOFDLF(item.HMGLJLNFOOC) || DMAIBPDOCDD.PLFEPCEOJHB.CJBIHMHCBMB(item.HMGLJLNFOOC);
			if (item.GBPEAPADEMG.NDGBMHBDEJO == 1 && item.EINHMLNLKGM == 0 && !flag)
			{
				MOLLBAIAKEA.Add(item);
			}
		}
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.ELJBEGGFCNM(MOLLBAIAKEA);
			DEHEFBAMMLN.LGCNDICBEGJ();
			MOLLBAIAKEA = DEHEFBAMMLN.FNOOFEDENDP() as List<PBABGDFGAPJ>;
		}
	}

	public List<List<List<uint>>> ABADEGFOPLF(string NJLELAOLJLP)
	{
		List<List<List<uint>>> list = new List<List<List<uint>>>();
		if (string.IsNullOrWhiteSpace(NJLELAOLJLP))
		{
			return list;
		}
		string[] array = NJLELAOLJLP.TrimEnd(';').Split(';');
		foreach (string text in array)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			List<List<uint>> list2 = new List<List<uint>>();
			string[] array2 = text.Split(',');
			for (int j = 0; j < array2.Length; j++)
			{
				string[] array3 = array2[j].Split(':');
				if (array3.Length == 2 && uint.TryParse(array3[0], out var result) && uint.TryParse(array3[1], out var result2))
				{
					list2.Add(new List<uint> { result, result2 });
				}
			}
			list.Add(list2);
		}
		return list;
	}

	protected override void CBNHIAGIGNK()
	{
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: false);
		CIKOMNEDFOD.KBGGNFGDKCJ(null);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29025u, FMBDAPKBEON);
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
			DEHEFBAMMLN = null;
		}
	}

	protected override void OHFINPJHGHO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(29025u, FMBDAPKBEON);
		CIKOMNEDFOD.CJLKJEBECDC();
		CIKOMNEDFOD.KBGGNFGDKCJ(IBKHNIKNMJB);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		CEKCHDFLCKG();
		DEHEFBAMMLN = CIKOMNEDFOD.KBMPLFLNJAG<ComScreenItemV2RepositoryDecomposePublicSkillPart>(MOLLBAIAKEA, EIFPACBHJNL, null, EMOIPPNLMFM: true);
		DEHEFBAMMLN.mBtn_TypeScreen.EJIOKCJNFOL(JMIBAFKJDJF: true);
		DEHEFBAMMLN.IsDown = false;
		DEHEFBAMMLN.ELJBEGGFCNM(MOLLBAIAKEA);
		DEHEFBAMMLN.LGCNDICBEGJ();
		EIFPACBHJNL();
	}

	private void FMBDAPKBEON(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ulong item = (ulong)IHIJNGMLPPK.NGKDJOAJPGD;
		if (FENDNNEPMOB.Contains(item))
		{
			FENDNNEPMOB.Remove(item);
			GMKMMHEHNEO();
		}
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	private void ADNKPOGCGNO()
	{
		FMLHHPMAIAN CS_0024_003C_003E8__locals7 = new FMLHHPMAIAN();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.itemIds = new List<uint>();
		foreach (ulong item in FENDNNEPMOB)
		{
			PBABGDFGAPJ pBABGDFGAPJ = Singleton<IPOOJMGOLIE>.Instance.HDMNIKBALDO(item);
			if (pBABGDFGAPJ != null)
			{
				CS_0024_003C_003E8__locals7.itemIds.Add(pBABGDFGAPJ.KOKKEMABOMA);
			}
		}
		Singleton<IPOOJMGOLIE>.Instance.OJHGDJMCBLI(FENDNNEPMOB, (int o) =>
		{
			if (o == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.FENDNNEPMOB.Clear();
					CS_0024_003C_003E8__locals7._003C_003E4__this.CEKCHDFLCKG();
					CS_0024_003C_003E8__locals7._003C_003E4__this.EIFPACBHJNL();
				}));
				foreach (uint item2 in CS_0024_003C_003E8__locals7.itemIds)
				{
					Singleton<IPOOJMGOLIE>.Instance.EMICGEFAFPE(item2);
				}
			}
		});
	}

	private void GMKMMHEHNEO()
	{
		EOHHFANOCMP.Clear();
		foreach (ulong item in FENDNNEPMOB)
		{
			PBABGDFGAPJ pBABGDFGAPJ = Singleton<IPOOJMGOLIE>.Instance.CEOCDAPKNGM(item);
			foreach (KeyValuePair<uint, uint> item2 in pBABGDFGAPJ.PLFBHDDCCFG.OAEOELPJMJF)
			{
				OCOMOELLLLF(item2.Key, item2.Value, ref EOHHFANOCMP);
			}
			int index = pBABGDFGAPJ.PLFBHDDCCFG.LLHOLOLDGHL;
			foreach (PBABGDFGAPJ.LFILCKEGNGK item3 in pBABGDFGAPJ.KFPPJIJGNHI)
			{
				HLODHFBHJKL dataById = LKPKEOCIFAI.KGKNLGAGOEE.GetDataById(item3.IHCHOJFOAAJ);
				foreach (List<uint> item4 in ABADEGFOPLF(dataById.CKHLCHPFDEM).get_Item(index) ?? new List<List<uint>>())
				{
					OCOMOELLLLF(item4.get_Item(0), item4.get_Item(1), ref EOHHFANOCMP);
				}
			}
			foreach (PBABGDFGAPJ.LFILCKEGNGK item5 in pBABGDFGAPJ.KFPPJIJGNHI)
			{
				HLODHFBHJKL dataById2 = LKPKEOCIFAI.KGKNLGAGOEE.GetDataById(item5.IHCHOJFOAAJ);
				foreach (uint item6 in LKPKEOCIFAI.JINPMAJNEJA.GetDataById(dataById2.FIFDALEFCLO).BJHIGAPDGBP)
				{
					LKFJEDAGBEJ dataById3 = LKPKEOCIFAI.AHGBAOHHEPO.GetDataById(item6);
					if (dataById3.JJDBINEHHEK <= item5.JPFLBHOMKFA || dataById3.JJDBINEHHEK > item5.JJDBINEHHEK)
					{
						continue;
					}
					string[] array = dataById3.KDCGHOIKIOE.Split(',');
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split(':');
						if (array2.Length == 2)
						{
							OCOMOELLLLF(array2[0].KBPCOLMMOPB(), array2[1].KBPCOLMMOPB(), ref EOHHFANOCMP);
						}
					}
				}
			}
		}
		CIKOMNEDFOD.IPJPAEIELIM(FENDNNEPMOB.Count, EOHHFANOCMP);
	}

	private void CFHIPHDPNFF(MJHJCPICCOD OIAPNLFMIFI)
	{
		EKPOIBLAHKO = OIAPNLFMIFI.JNFHKNADJIA.HMGLJLNFOOC;
		CIKOMNEDFOD.GFCKKOMNKPG().JPANKDHIAHP(EKPOIBLAHKO, LHEOOIKCGKN: false, NCLIFGJMABN.HMPIAHGAOHN());
		if (!OIAPNLFMIFI.JNFHKNADJIA.INKLLJLDMCA)
		{
			if (FENDNNEPMOB.Contains(EKPOIBLAHKO))
			{
				FENDNNEPMOB.Remove(EKPOIBLAHKO);
			}
			else if (FENDNNEPMOB.Count < CIKOMNEDFOD.DKGOJOBGHMO())
			{
				FENDNNEPMOB.Add(EKPOIBLAHKO);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1106));
			}
			GMKMMHEHNEO();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(592068));
		}
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	private void EIKPCKDDJJE()
	{
		PGCDLFJOLEL.JLMFMPLFJFL(MEFGLENPNIL(), 1);
	}

	private bool CPPNAIMLFBC()
	{
		foreach (ulong item in FENDNNEPMOB)
		{
			if (Singleton<IPOOJMGOLIE>.Instance.CEOCDAPKNGM(item).PLFBHDDCCFG.LLHOLOLDGHL >= 4)
			{
				return PGCDLFJOLEL.OOCOIBFDPPE(MEFGLENPNIL()) == 0;
			}
		}
		return false;
	}

	private void OCOMOELLLLF(uint KOKKEMABOMA, uint KKNJLNOCKJM, ref Dictionary<uint, uint> LONPKIPOFEB)
	{
		if (KOKKEMABOMA != 0 && KKNJLNOCKJM != 0)
		{
			if (LONPKIPOFEB.ContainsKey(KOKKEMABOMA))
			{
				LONPKIPOFEB.set_Item(KOKKEMABOMA, LONPKIPOFEB.get_Item(KOKKEMABOMA) + KKNJLNOCKJM);
			}
			else
			{
				LONPKIPOFEB.Add(KOKKEMABOMA, KKNJLNOCKJM);
			}
		}
	}

	public override void GKNNKFOHCAP()
	{
		if (CPPNAIMLFBC())
		{
			JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(592070), "", ADNKPOGCGNO, null, EIEFPGOLEPL: true, "", 64, KOOODOBOGBA.OFPKOLFGBEM.Default, null, EIKPCKDDJJE);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
		}
		else
		{
			ADNKPOGCGNO();
		}
	}

	protected override void MHEEICBDOEE()
	{
	}

	private void EIFPACBHJNL()
	{
		if (DEHEFBAMMLN != null)
		{
			MOLLBAIAKEA = DEHEFBAMMLN.FNOOFEDENDP() as List<PBABGDFGAPJ>;
			EKPOIBLAHKO = 0uL;
			CIKOMNEDFOD.CNKLBGJDCPN(MOLLBAIAKEA.Count <= 0);
			FENDNNEPMOB.Clear();
			GMKMMHEHNEO();
			CIKOMNEDFOD.FALEJHDBIMD(MOLLBAIAKEA.Count);
			CIKOMNEDFOD.KIPOFDBFIPE(0);
			CIKOMNEDFOD.GFCKKOMNKPG().JPANKDHIAHP(EKPOIBLAHKO, LHEOOIKCGKN: false, NCLIFGJMABN.HMPIAHGAOHN());
		}
	}

	public override void IAECACHJLLL()
	{
		ComScreenItemV2RepositoryDecomposePublicSkillPart.MFHOKOIMLJN sortId = (ComScreenItemV2RepositoryDecomposePublicSkillPart.MFHOKOIMLJN)DEHEFBAMMLN.SortId;
		int num = 5;
		switch (sortId)
		{
		case ComScreenItemV2RepositoryDecomposePublicSkillPart.MFHOKOIMLJN.Rank1:
			num = 3;
			break;
		case ComScreenItemV2RepositoryDecomposePublicSkillPart.MFHOKOIMLJN.Rank2:
			num = 4;
			break;
		}
		for (int i = 0; i < MOLLBAIAKEA.Count; i++)
		{
			if (FENDNNEPMOB.Count >= CIKOMNEDFOD.DKGOJOBGHMO())
			{
				break;
			}
			if (!MOLLBAIAKEA.get_Item(i).INKLLJLDMCA && MOLLBAIAKEA.get_Item(i).PLFBHDDCCFG.IILPPJKCLIO <= num && !FENDNNEPMOB.Contains(MOLLBAIAKEA.get_Item(i).HMGLJLNFOOC))
			{
				FENDNNEPMOB.Add(MOLLBAIAKEA.get_Item(i).HMGLJLNFOOC);
			}
		}
		if (FENDNNEPMOB.Count != 0)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(220077));
			GMKMMHEHNEO();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1094));
		}
		GMKMMHEHNEO();
		CIKOMNEDFOD.IBOGEKPICKM();
	}
}
