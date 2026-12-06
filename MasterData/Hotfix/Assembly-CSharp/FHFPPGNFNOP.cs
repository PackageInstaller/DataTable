using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class FHFPPGNFNOP : Singleton<FHFPPGNFNOP>
{
	public enum DEMCJOKMPDK
	{
		CanProduce,
		IsNotEnough,
		IsLock
	}

	public class FONAHEOKDGL
	{
		[CompilerGenerated]
		private DEMCJOKMPDK FFOFOBKPMKD__BackingField;

		[CompilerGenerated]
		private KCDPLCECJLL IGFACIHNPMN__BackingField;

		public DEMCJOKMPDK BFNMHCFDELN
		{
			[CompilerGenerated]
			get
			{
				return FFOFOBKPMKD__BackingField;
			}
			[CompilerGenerated]
			set
			{
				FFOFOBKPMKD__BackingField = value;
			}
		}

		public KCDPLCECJLL MDOEPDEILIN
		{
			[CompilerGenerated]
			get
			{
				return IGFACIHNPMN__BackingField;
			}
			[CompilerGenerated]
			set
			{
				IGFACIHNPMN__BackingField = value;
			}
		}

		public FONAHEOKDGL()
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
	private sealed class PABAKLDCHLH
	{
		public uint gunId;

		public uint wishId;

		internal void ENODHMLPPEN(int ret)
		{
			if (ret != -1000002)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301080u, gunId, wishId);
			}
		}

		public PABAKLDCHLH()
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
	private bool BHHHGKBKFCM__BackingField;

	[CompilerGenerated]
	private uint HMJJOIGBMMD__BackingField;

	[CompilerGenerated]
	private bool ECAGBKOPNGK__BackingField;

	public bool IMKMLHJMHJP
	{
		[CompilerGenerated]
		get
		{
			return BHHHGKBKFCM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BHHHGKBKFCM__BackingField = value;
		}
	}

	public uint LIEGLGEHAGL
	{
		[CompilerGenerated]
		get
		{
			return HMJJOIGBMMD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HMJJOIGBMMD__BackingField = value;
		}
	}

	public bool OLDEEKGNGNK
	{
		[CompilerGenerated]
		get
		{
			return ECAGBKOPNGK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ECAGBKOPNGK__BackingField = value;
		}
	}

	public void LDGMBMFEGLH(List<ulong> CJNGNFKPNBF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BHMGEHEDGCH bHMGEHEDGCH = new BHMGEHEDGCH();
		bHMGEHEDGCH.AILLJFKNAEJ.Clear();
		foreach (ulong item in CJNGNFKPNBF)
		{
			bHMGEHEDGCH.AILLJFKNAEJ.Add((uint)item);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bHMGEHEDGCH, JJKNCOLEFOO);
	}

	private void LJKFIGOGLCK(PBNIFIOELMI FJIJPJEHALB)
	{
		LIEGLGEHAGL = FJIJPJEHALB.LDGIGHCJCIM;
	}

	public void EMPGKANCPAG(uint CCFNJIAIHMB, uint GLMHFKJLMDP, uint BOKPPOCKPGF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PABAKLDCHLH CS_0024_003C_003E8__locals6 = new PABAKLDCHLH();
		CS_0024_003C_003E8__locals6.gunId = GLMHFKJLMDP;
		CS_0024_003C_003E8__locals6.wishId = BOKPPOCKPGF;
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int ret) =>
		{
			if (ret != -1000002)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301080u, CS_0024_003C_003E8__locals6.gunId, CS_0024_003C_003E8__locals6.wishId);
			}
		}));
		HBKACAKMGGP hBKACAKMGGP = new HBKACAKMGGP();
		hBKACAKMGGP.DHJGDEJOFCP = CCFNJIAIHMB;
		hBKACAKMGGP.OMPKIALFHKL = CS_0024_003C_003E8__locals6.gunId;
		hBKACAKMGGP.DMLJAMJDABL = CS_0024_003C_003E8__locals6.wishId;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hBKACAKMGGP, JJKNCOLEFOO);
	}

	private void OLODIBNJMAA(HIEHCJABBGH FJIJPJEHALB)
	{
		LIEGLGEHAGL = FJIJPJEHALB.LDGIGHCJCIM;
		OLDEEKGNGNK = FJIJPJEHALB.GJNEHOJGGBA.Count > 0;
	}

	public void DLNLJNPDIAD(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PGMEDJHADKH dKMPBDOFJNA = new PGMEDJHADKH();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PGEJPGAMOHM>(AFKDMDMGOAJ.MsgScDarkZoneManufacture, KEHFCIMBIGB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HIEHCJABBGH>(AFKDMDMGOAJ.MsgScDarkZoneWishDismantle, OLODIBNJMAA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PBNIFIOELMI>(AFKDMDMGOAJ.MsgScDarkZoneWishExp, LJKFIGOGLCK);
	}

	public List<FONAHEOKDGL> EELHELDJAJK(uint JPENDNIKAFC = 0u)
	{
		List<FONAHEOKDGL> list = new List<FONAHEOKDGL>();
		for (int i = 0; i < LKPKEOCIFAI.ENDHFHJCKOB.Count; i++)
		{
			KCDPLCECJLL dataByIndex = LKPKEOCIFAI.ENDHFHJCKOB.GetDataByIndex(i);
			if ((JPENDNIKAFC != 0 && JPENDNIKAFC != dataByIndex.GIFEJAGKPIB) || dataByIndex.KKPPGNAGBME == 0)
			{
				continue;
			}
			FONAHEOKDGL fONAHEOKDGL = new FONAHEOKDGL();
			bool flag = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(dataByIndex.IHCHOJFOAAJ, MDNIILLFDAD: false, 0L) <= 0;
			bool flag2 = true;
			foreach (KeyValuePair<uint, uint> item in dataByIndex.GBHHJDCNCLH)
			{
				uint key = item.Key;
				uint value = item.Value;
				if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(key, MDNIILLFDAD: false, 0L) < value)
				{
					flag2 = false;
					break;
				}
			}
			if (flag)
			{
				fONAHEOKDGL.BFNMHCFDELN = DEMCJOKMPDK.IsLock;
			}
			else if (!flag2)
			{
				fONAHEOKDGL.BFNMHCFDELN = DEMCJOKMPDK.IsNotEnough;
			}
			else
			{
				fONAHEOKDGL.BFNMHCFDELN = DEMCJOKMPDK.CanProduce;
			}
			fONAHEOKDGL.MDOEPDEILIN = dataByIndex;
			list.Add(fONAHEOKDGL);
		}
		list.Sort((FONAHEOKDGL a, FONAHEOKDGL b) => (a.BFNMHCFDELN != b.BFNMHCFDELN) ? a.BFNMHCFDELN.CompareTo(b.BFNMHCFDELN) : a.MDOEPDEILIN.IHCHOJFOAAJ.CompareTo(b.MDOEPDEILIN.IHCHOJFOAAJ));
		return list;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PGEJPGAMOHM>(AFKDMDMGOAJ.MsgScDarkZoneManufacture, KEHFCIMBIGB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HIEHCJABBGH>(AFKDMDMGOAJ.MsgScDarkZoneWishDismantle, OLODIBNJMAA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PBNIFIOELMI>(AFKDMDMGOAJ.MsgScDarkZoneWishExp, LJKFIGOGLCK);
	}

	private void KEHFCIMBIGB(PGEJPGAMOHM FJIJPJEHALB)
	{
		IMKMLHJMHJP = false;
		foreach (KeyValuePair<uint, uint> item in FJIJPJEHALB.NAAIFKPFFJN)
		{
			if (HOMJKCMHFCE.OMFPOKKFHHO(item.Key).LLHOLOLDGHL >= 5)
			{
				IMKMLHJMHJP = true;
				break;
			}
		}
	}

	public void HIEEPMPIBJD()
	{
	}
}
