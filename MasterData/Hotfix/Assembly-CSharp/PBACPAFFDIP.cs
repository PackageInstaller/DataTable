using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class PBACPAFFDIP : BGGABENBCNN
{
	[CompilerGenerated]
	private sealed class KDDKJHNKKAB
	{
		public int ret;

		public PBACPAFFDIP _003C_003E4__this;

		internal void AMIPKMHAECO()
		{
			if (Singleton<FHFPPGNFNOP>.Instance.OLDEEKGNGNK)
			{
				if (ret == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
					{
						_003C_003E4__this.BIKJMMJLBPL();
						_003C_003E4__this.HLJGLJDHNLF();
						_003C_003E4__this.CIKOMNEDFOD.NOPDLKLEFGP();
					}));
				}
			}
			else
			{
				_003C_003E4__this.BIKJMMJLBPL();
				_003C_003E4__this.HLJGLJDHNLF();
				_003C_003E4__this.CIKOMNEDFOD.NOPDLKLEFGP();
			}
		}

		public KDDKJHNKKAB()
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

	private ComScreenItemV2RepositoryDecomposeWeaponPart DEHEFBAMMLN;

	private List<PACDLCIAFCK> MOLLBAIAKEA = new List<PACDLCIAFCK>();

	private ulong EKPOIBLAHKO;

	private HashSet<ulong> FENDNNEPMOB = new HashSet<ulong>();

	public Dictionary<ulong, uint> BBGCAMEDMMN = new Dictionary<ulong, uint>();

	public Dictionary<uint, uint> EOHHFANOCMP = new Dictionary<uint, uint>();

	public List<CELIGHEOLLK> IJFDDIHHJAI = new List<CELIGHEOLLK>();

	public override void IJMKHKEKHMP()
	{
		EKPOIBLAHKO = 0uL;
		CIKOMNEDFOD.GFCKKOMNKPG().BLHNOFOBAHK(EKPOIBLAHKO, NHBOGKAPOLN: true, NCLIFGJMABN.HMPIAHGAOHN());
		FENDNNEPMOB.Clear();
		GMKMMHEHNEO();
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	public override void IAECACHJLLL()
	{
		int count = FENDNNEPMOB.Count;
		for (int i = 0; i < MOLLBAIAKEA.Count; i++)
		{
			PACDLCIAFCK pACDLCIAFCK = MOLLBAIAKEA.get_Item(i);
			if (FENDNNEPMOB.Count >= CIKOMNEDFOD.DKGOJOBGHMO())
			{
				break;
			}
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(pACDLCIAFCK.CCHKHABFNNM);
			if (!pACDLCIAFCK.OCPCPAPOHFG && !pACDLCIAFCK.NLDLOIGPKAB() && oIJFLKHENML.LLHOLOLDGHL <= DEHEFBAMMLN.SortId && !FENDNNEPMOB.Contains(pACDLCIAFCK.IHCHOJFOAAJ))
			{
				FENDNNEPMOB.Add(pACDLCIAFCK.IHCHOJFOAAJ);
			}
		}
		GMKMMHEHNEO();
		CIKOMNEDFOD.IBOGEKPICKM();
		if (FENDNNEPMOB.Count == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1094));
		}
		else if (count == FENDNNEPMOB.Count && count != CIKOMNEDFOD.DKGOJOBGHMO())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1107));
		}
		else if (count == FENDNNEPMOB.Count && count == CIKOMNEDFOD.DKGOJOBGHMO())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1106));
		}
		else
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(220077));
		}
	}

	private void BIKJMMJLBPL()
	{
		MOLLBAIAKEA.Clear();
		List<PACDLCIAFCK> mHFAMHJOIEO = Singleton<IDIKFEAIMIJ>.Instance.MJFCICCOCEB();
		mHFAMHJOIEO = Singleton<IDIKFEAIMIJ>.Instance.BOAGIFNEPBF(mHFAMHJOIEO);
		for (int num = mHFAMHJOIEO.Count - 1; num >= 0; num--)
		{
			OIJFLKHENML oIJFLKHENML = mHFAMHJOIEO.get_Item(num).HLBEMDFFEFE;
			if (oIJFLKHENML != null && oIJFLKHENML.OAEOELPJMJF.Count > 0 && mHFAMHJOIEO.get_Item(num).OHGOENDCKKI == 0L && !mHFAMHJOIEO.get_Item(num).BFLCGMOAKKP)
			{
				MOLLBAIAKEA.Add(mHFAMHJOIEO.get_Item(num));
			}
		}
		OCFLIPMAELD();
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.ELJBEGGFCNM(MOLLBAIAKEA);
		}
	}

	private void OCFLIPMAELD()
	{
		BBGCAMEDMMN.Clear();
		for (int i = 0; i < MOLLBAIAKEA.Count; i++)
		{
			BBGCAMEDMMN.Add(MOLLBAIAKEA.get_Item(i).IHCHOJFOAAJ, MOLLBAIAKEA.get_Item(i).LHOGHHCIHGC());
		}
	}

	[CompilerGenerated]
	private void PIAHDPCCHPF(MJHJCPICCOD ANDADMGLADH, object LOCOPFKAMLB)
	{
		CFHIPHDPNFF(ANDADMGLADH);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, MJHJCPICCOD OIAPNLFMIFI)
	{
		PACDLCIAFCK pACDLCIAFCK = MOLLBAIAKEA.get_Item(JFDBEBMJNEE);
		OIAPNLFMIFI.EDBLIIGIEDE(pACDLCIAFCK, FEGCIFHONOH: true, (MJHJCPICCOD ANDADMGLADH, object LOCOPFKAMLB) =>
		{
			CFHIPHDPNFF(ANDADMGLADH);
		}, JFDBEBMJNEE);
		OIAPNLFMIFI.KAEKFEPMOGF(EKPOIBLAHKO == pACDLCIAFCK.IHCHOJFOAAJ);
		OIAPNLFMIFI.NKKEJDKGIKJ(FENDNNEPMOB.Contains(pACDLCIAFCK.IHCHOJFOAAJ));
	}

	private void HLJGLJDHNLF()
	{
		MOLLBAIAKEA = DEHEFBAMMLN.FNOOFEDENDP() as List<PACDLCIAFCK>;
		FENDNNEPMOB.Clear();
		GMKMMHEHNEO();
		EKPOIBLAHKO = 0uL;
		CIKOMNEDFOD.CNKLBGJDCPN(MOLLBAIAKEA.Count <= 0);
		CIKOMNEDFOD.FALEJHDBIMD(MOLLBAIAKEA.Count);
		CIKOMNEDFOD.KIPOFDBFIPE(0);
		CIKOMNEDFOD.GFCKKOMNKPG().BLHNOFOBAHK(EKPOIBLAHKO, NHBOGKAPOLN: true, NCLIFGJMABN.HMPIAHGAOHN());
		CIKOMNEDFOD.ANMEMMOFLPD(MOLLBAIAKEA.Count, BNGMAKOMKFF.LLICKODCKHF);
	}

	[CompilerGenerated]
	private void JGIJKEGFBBM(int FBALCCPOKGO)
	{
		KDDKJHNKKAB kDDKJHNKKAB = new KDDKJHNKKAB();
		kDDKJHNKKAB._003C_003E4__this = this;
		kDDKJHNKKAB.ret = FBALCCPOKGO;
		CIKOMNEDFOD.PLAPFFNJHNB = true;
		Action lCHDHKPOFMB = () =>
		{
			if (Singleton<FHFPPGNFNOP>.Instance.OLDEEKGNGNK)
			{
				if (kDDKJHNKKAB.ret == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
					{
						kDDKJHNKKAB._003C_003E4__this.BIKJMMJLBPL();
						kDDKJHNKKAB._003C_003E4__this.HLJGLJDHNLF();
						kDDKJHNKKAB._003C_003E4__this.CIKOMNEDFOD.NOPDLKLEFGP();
					}));
				}
			}
			else
			{
				kDDKJHNKKAB._003C_003E4__this.BIKJMMJLBPL();
				kDDKJHNKKAB._003C_003E4__this.HLJGLJDHNLF();
				kDDKJHNKKAB._003C_003E4__this.CIKOMNEDFOD.NOPDLKLEFGP();
			}
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryDecomposingDialog, lCHDHKPOFMB);
	}

	protected override void MHEEICBDOEE()
	{
	}

	private void GMKMMHEHNEO()
	{
		EOHHFANOCMP.Clear();
		foreach (ulong item in FENDNNEPMOB)
		{
			PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(item);
			BKJPKCHIDKA dataById = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(pACDLCIAFCK.CCHKHABFNNM);
			DJOBJEPIONA dataById2 = LKPKEOCIFAI.CMCNJMOHNEO.GetDataById(dataById.LLHOLOLDGHL, ignoreEmpty: true);
			if (dataById2 == null)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item2 in dataById2.GAOFBGHAKLE)
			{
				if (EOHHFANOCMP.ContainsKey(item2.Key))
				{
					EOHHFANOCMP.set_Item(item2.Key, EOHHFANOCMP.get_Item(item2.Key) + item2.Value);
				}
				else
				{
					EOHHFANOCMP.Add(item2.Key, item2.Value);
				}
			}
		}
		CIKOMNEDFOD.IPJPAEIELIM(FENDNNEPMOB.Count, EOHHFANOCMP);
	}

	private uint DHBEIPNIBGM()
	{
		uint num = 0u;
		foreach (ulong item in FENDNNEPMOB)
		{
			if (BBGCAMEDMMN.TryGetValue(item, out var value))
			{
				num += value;
			}
		}
		return num;
	}

	protected override void OHFINPJHGHO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(29022u, FMBDAPKBEON);
		CIKOMNEDFOD.CJLKJEBECDC();
		CIKOMNEDFOD.KBGGNFGDKCJ(IBKHNIKNMJB);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		IJFDDIHHJAI.Clear();
		IJFDDIHHJAI.Add(new CELIGHEOLLK
		{
			BJHIGAPDGBP = 3,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(1087)
		});
		IJFDDIHHJAI.Add(new CELIGHEOLLK
		{
			BJHIGAPDGBP = 4,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(1088)
		});
		IJFDDIHHJAI.Add(new CELIGHEOLLK
		{
			BJHIGAPDGBP = 5,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(1089)
		});
		DEHEFBAMMLN = CIKOMNEDFOD.KBMPLFLNJAG<ComScreenItemV2RepositoryDecomposeWeaponPart>(MOLLBAIAKEA, () =>
		{
			if (DEHEFBAMMLN != null)
			{
				MOLLBAIAKEA = DEHEFBAMMLN.FNOOFEDENDP() as List<PACDLCIAFCK>;
				HLJGLJDHNLF();
			}
		}, IJFDDIHHJAI, EMOIPPNLMFM: true);
		DEHEFBAMMLN.AFCBDPIKLJJ = true;
		DEHEFBAMMLN.mBtn_TypeScreen.EJIOKCJNFOL(JMIBAFKJDJF: true);
		DEHEFBAMMLN.JDHALOAOEBD(CIKOMNEDFOD.ELKHLHOIGHF(), CIKOMNEDFOD.MNHFMPELOLK());
		BIKJMMJLBPL();
		HLJGLJDHNLF();
	}

	public override void GKNNKFOHCAP()
	{
		List<ulong> list = new List<ulong>();
		list.AddRange(FENDNNEPMOB);
		Singleton<FHFPPGNFNOP>.Instance.LDGMBMFEGLH(list, (int FBALCCPOKGO) =>
		{
			KDDKJHNKKAB kDDKJHNKKAB = new KDDKJHNKKAB();
			kDDKJHNKKAB._003C_003E4__this = this;
			kDDKJHNKKAB.ret = FBALCCPOKGO;
			CIKOMNEDFOD.PLAPFFNJHNB = true;
			Action lCHDHKPOFMB = () =>
			{
				if (Singleton<FHFPPGNFNOP>.Instance.OLDEEKGNGNK)
				{
					if (kDDKJHNKKAB.ret == -1000001)
					{
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
						{
							kDDKJHNKKAB._003C_003E4__this.BIKJMMJLBPL();
							kDDKJHNKKAB._003C_003E4__this.HLJGLJDHNLF();
							kDDKJHNKKAB._003C_003E4__this.CIKOMNEDFOD.NOPDLKLEFGP();
						}));
					}
				}
				else
				{
					kDDKJHNKKAB._003C_003E4__this.BIKJMMJLBPL();
					kDDKJHNKKAB._003C_003E4__this.HLJGLJDHNLF();
					kDDKJHNKKAB._003C_003E4__this.CIKOMNEDFOD.NOPDLKLEFGP();
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryDecomposingDialog, lCHDHKPOFMB);
		});
	}

	private void CFHIPHDPNFF(MJHJCPICCOD OIAPNLFMIFI)
	{
		EKPOIBLAHKO = OIAPNLFMIFI.NPBNOKNJCDI.IHCHOJFOAAJ;
		CIKOMNEDFOD.GFCKKOMNKPG().BLHNOFOBAHK(EKPOIBLAHKO, NHBOGKAPOLN: true, NCLIFGJMABN.HMPIAHGAOHN());
		if (!OIAPNLFMIFI.NPBNOKNJCDI.OCPCPAPOHFG)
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
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1096));
		}
		CIKOMNEDFOD.IBOGEKPICKM();
	}

	[CompilerGenerated]
	private void HGNJLMIBNDO()
	{
		BIKJMMJLBPL();
		HLJGLJDHNLF();
		CIKOMNEDFOD.NOPDLKLEFGP();
	}

	[CompilerGenerated]
	private void DLDHDACHJAG()
	{
		if (DEHEFBAMMLN != null)
		{
			MOLLBAIAKEA = DEHEFBAMMLN.FNOOFEDENDP() as List<PACDLCIAFCK>;
			HLJGLJDHNLF();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(29022u, FMBDAPKBEON);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: false);
		CIKOMNEDFOD.KBGGNFGDKCJ(null);
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
			DEHEFBAMMLN = null;
		}
	}

	private void FMBDAPKBEON(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint num = (uint)IHIJNGMLPPK.NGKDJOAJPGD;
		if (FENDNNEPMOB.Contains(num))
		{
			FENDNNEPMOB.Remove(num);
			GMKMMHEHNEO();
		}
		CIKOMNEDFOD.IBOGEKPICKM();
	}
}
