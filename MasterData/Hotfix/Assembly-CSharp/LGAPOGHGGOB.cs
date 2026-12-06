using System.Collections.Generic;
using CommonFrameWork;
using GF2.Battle.Meta;
using GF2.Message;

public class LGAPOGHGGOB
{
	public class MJHDJPDKNID
	{
		private uint MMKAHFPDLBC;

		private uint JGMAGAJHEEK;

		private uint ANCAKOPJDHG;

		private uint HMIMCAAPJAE;

		private uint GOGLMOIIJDC;

		private MOODOJDJEEL HKAKHHBIJJI;

		private int BDKKGBBLDJO;

		private bool KPPACDGPNDH = true;

		private bool JOHFMPFBFBC;

		public uint NCJEBBJBGDG => MMKAHFPDLBC;

		public uint EFICINCBBCD => JGMAGAJHEEK;

		public uint LBGGFINBFDJ => HMIMCAAPJAE;

		public uint LOLLOOADACH => GOGLMOIIJDC;

		public MOODOJDJEEL NNIEGFBCFPB => HKAKHHBIJJI;

		public bool PDJJHHLJBEH => JOHFMPFBFBC;

		public bool KELAGKMBLLE => JGMAGAJHEEK + GOGLMOIIJDC >= ANCAKOPJDHG;

		public void JGELFPBBMKF(uint MNIKPBIBMLA, bool GIBBOOPGKKK = true)
		{
			uint num = MNIKPBIBMLA;
			if (num + JGMAGAJHEEK >= ANCAKOPJDHG)
			{
				num = ANCAKOPJDHG - JGMAGAJHEEK;
			}
			if (MNIKPBIBMLA > HMIMCAAPJAE && GOGLMOIIJDC + JGMAGAJHEEK < ANCAKOPJDHG)
			{
				KPPACDGPNDH = false;
			}
			GOGLMOIIJDC = num;
			if (((JGMAGAJHEEK + HMIMCAAPJAE <= ANCAKOPJDHG) & GIBBOOPGKKK) && !KPPACDGPNDH)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101201u, this);
				KPPACDGPNDH = true;
			}
			HMIMCAAPJAE = MNIKPBIBMLA;
			if (!GIBBOOPGKKK)
			{
				JOHFMPFBFBC = false;
				HMBPLJKMCDB();
			}
		}

		public void HMBPLJKMCDB()
		{
			if (JGMAGAJHEEK + GOGLMOIIJDC >= ANCAKOPJDHG)
			{
				JOHFMPFBFBC = true;
			}
		}

		public void LPGHBBNLIFA(uint IKNKJODOIIB, uint NNCCABNHDEN)
		{
			JGMAGAJHEEK = IKNKJODOIIB;
			ANCAKOPJDHG = NNCCABNHDEN;
			if (JGMAGAJHEEK >= ANCAKOPJDHG)
			{
				JOHFMPFBFBC = true;
			}
		}

		public MJHDJPDKNID(uint HNPMAKOFEGO)
		{
			MMKAHFPDLBC = HNPMAKOFEGO;
			HKAKHHBIJJI = LKPKEOCIFAI.JCNDBCDOOBC.GetDataById(HNPMAKOFEGO);
		}
	}

	private Dictionary<uint, MJHDJPDKNID> OGDCCOLBLBF = new Dictionary<uint, MJHDJPDKNID>();

	private List<AMPKFGEEPJM> PLDNADKNAIA = new List<AMPKFGEEPJM>(20);

	public Dictionary<uint, MJHDJPDKNID> KMCHLPCHFAC => OGDCCOLBLBF;

	public void GCOIBHGFMOC()
	{
		OGDCCOLBLBF?.Clear();
		OGDCCOLBLBF = null;
		PLDNADKNAIA?.Clear();
		PLDNADKNAIA = null;
	}

	public void CCECCAJHDDJ(bool GIBBOOPGKKK = true)
	{
		if (OGDCCOLBLBF == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, MJHDJPDKNID> item in OGDCCOLBLBF)
		{
			MPLABPFOBJK(item.Value, GIBBOOPGKKK);
		}
	}

	private int OAGGPJPNAIN(AMPKFGEEPJM BPKEFJPENKB, int MALFKEDNFOP, int NDNPCHBCIEB, int ECPLMNIMDGH)
	{
		int num = 0;
		if (NDNPCHBCIEB == 1 || NDNPCHBCIEB < 0)
		{
			if (MALFKEDNFOP < 0)
			{
				num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.SingleRestrain, ECPLMNIMDGH);
				num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.DoubleRestrain, ECPLMNIMDGH);
			}
			else
			{
				switch (MALFKEDNFOP)
				{
				case 1:
					num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.SingleRestrain, ECPLMNIMDGH);
					break;
				case 2:
					num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.DoubleRestrain, ECPLMNIMDGH);
					break;
				}
			}
		}
		if (NDNPCHBCIEB == 2 || NDNPCHBCIEB < 0)
		{
			if (MALFKEDNFOP < 0)
			{
				num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.AssistSingleRestrain, ECPLMNIMDGH);
				num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.AssistDoubleRestrain, ECPLMNIMDGH);
			}
			else
			{
				switch (MALFKEDNFOP)
				{
				case 1:
					num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.AssistSingleRestrain, ECPLMNIMDGH);
					break;
				case 2:
					num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.AssistDoubleRestrain, ECPLMNIMDGH);
					break;
				}
			}
		}
		if (NDNPCHBCIEB == 3 || NDNPCHBCIEB < 0)
		{
			if (MALFKEDNFOP < 0)
			{
				num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.RetaliateSingleRestrain, ECPLMNIMDGH);
				num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.RetaliateDoubleRestrain, ECPLMNIMDGH);
			}
			else
			{
				switch (MALFKEDNFOP)
				{
				case 1:
					num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.RetaliateSingleRestrain, ECPLMNIMDGH);
					break;
				case 2:
					num += (int)BPKEFJPENKB.GEDCMMCFFFP(PNHLOGNKHNO.RetaliateDoubleRestrain, ECPLMNIMDGH);
					break;
				}
			}
		}
		return num;
	}

	private int JEOPHEOMMAL(AMPKFGEEPJM BPKEFJPENKB, int MALFKEDNFOP, int NDNPCHBCIEB)
	{
		int num = 0;
		if (NDNPCHBCIEB == 1 || NDNPCHBCIEB < 0)
		{
			if (MALFKEDNFOP < 0)
			{
				num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.SingleRestrain);
				num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.DoubleRestrain);
			}
			else
			{
				switch (MALFKEDNFOP)
				{
				case 1:
					num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.SingleRestrain);
					break;
				case 2:
					num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.DoubleRestrain);
					break;
				}
			}
		}
		if (NDNPCHBCIEB == 2 || NDNPCHBCIEB < 0)
		{
			if (MALFKEDNFOP < 0)
			{
				num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.AssistSingleRestrain);
				num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.AssistDoubleRestrain);
			}
			else
			{
				switch (MALFKEDNFOP)
				{
				case 1:
					num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.AssistSingleRestrain);
					break;
				case 2:
					num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.AssistDoubleRestrain);
					break;
				}
			}
		}
		if (NDNPCHBCIEB == 3 || NDNPCHBCIEB < 0)
		{
			if (MALFKEDNFOP < 0)
			{
				num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.RetaliateSingleRestrain);
				num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.RetaliateDoubleRestrain);
			}
			else
			{
				switch (MALFKEDNFOP)
				{
				case 1:
					num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.RetaliateSingleRestrain);
					break;
				case 2:
					num += (int)BPKEFJPENKB.BLHBBKFHNDK(PNHLOGNKHNO.RetaliateDoubleRestrain);
					break;
				}
			}
		}
		return num;
	}

	public LGAPOGHGGOB(uint GHAONLKPBGJ)
	{
		LIGJMEELLJJ dataById = LKPKEOCIFAI.CAKJJCLJCAF.GetDataById(GHAONLKPBGJ);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			MOODOJDJEEL dataById2 = LKPKEOCIFAI.JCNDBCDOOBC.GetDataById(item);
			if (dataById2 == null)
			{
				continue;
			}
			MJHDJPDKNID mJHDJPDKNID = new MJHDJPDKNID(item);
			uint num = 0u;
			if (Singleton<JMFPODHBGBC>.Instance.IGFFJOFLBKP.TryGetValue(GHAONLKPBGJ, out var value))
			{
				foreach (KeyValuePair<uint, uint> item2 in FDHLAHEOKPN.NMOEJPCPDPL(GHAONLKPBGJ, value))
				{
					if (item2.Key == item)
					{
						num += item2.Value;
					}
				}
			}
			if (Singleton<JMFPODHBGBC>.Instance.NGCDHCNEDAN.TryGetValue(GHAONLKPBGJ, out var value2))
			{
				foreach (KeyValuePair<uint, uint> item3 in FDHLAHEOKPN.NMOEJPCPDPL(GHAONLKPBGJ, value2))
				{
					if (item3.Key == item)
					{
						num += item3.Value;
					}
				}
			}
			num += Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, item);
			uint nNCCABNHDEN = dataById2.JANBCAGKDBA;
			mJHDJPDKNID.LPGHBBNLIFA(num, nNCCABNHDEN);
			if (!OGDCCOLBLBF.ContainsKey(item))
			{
				OGDCCOLBLBF.Add(item, mJHDJPDKNID);
			}
		}
	}

	private int LIIHKFKGCNO(AMPKFGEEPJM BPKEFJPENKB, int MALFKEDNFOP, int GHGDEOFEAOF)
	{
		return 0;
	}

	private int MJHPCFELFBP(AMPKFGEEPJM BPKEFJPENKB, int MALFKEDNFOP, int NDNPCHBCIEB, int CCHKHABFNNM)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void MPLABPFOBJK(MJHDJPDKNID OMHKNCEOJCI, bool GIBBOOPGKKK = true)
	{
		if (OMHKNCEOJCI == null || OMHKNCEOJCI.NNIEGFBCFPB == null)
		{
			return;
		}
		IDOKMKAAFBL iDOKMKAAFBL = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<IDOKMKAAFBL>();
		MOODOJDJEEL mOODOJDJEEL = OMHKNCEOJCI.NNIEGFBCFPB;
		long num = 0L;
		PLDNADKNAIA.Clear();
		switch (mOODOJDJEEL.CIBOJMJBJNJ)
		{
		case 973u:
			if (mOODOJDJEEL.NMILCOEHABC < 0)
			{
				iDOKMKAAFBL.CIJKMGCPJOM(ref PLDNADKNAIA);
			}
			else
			{
				iDOKMKAAFBL.CINJEPBAFLN(StageSide.Player1, mOODOJDJEEL.NMILCOEHABC, ref PLDNADKNAIA);
			}
			foreach (AMPKFGEEPJM pLDNADKNAIum in PLDNADKNAIA)
			{
				num += JEOPHEOMMAL(pLDNADKNAIum, mOODOJDJEEL.GGJKEBCKKLP, mOODOJDJEEL.DOFMPDKOKCL);
			}
			break;
		case 974u:
			if (mOODOJDJEEL.NMILCOEHABC < 0)
			{
				iDOKMKAAFBL.CIJKMGCPJOM(ref PLDNADKNAIA);
			}
			else
			{
				iDOKMKAAFBL.PLCEBIHBFNM(StageSide.Player1, mOODOJDJEEL.NMILCOEHABC, ref PLDNADKNAIA);
			}
			foreach (AMPKFGEEPJM pLDNADKNAIum2 in PLDNADKNAIA)
			{
				num += JEOPHEOMMAL(pLDNADKNAIum2, mOODOJDJEEL.GGJKEBCKKLP, mOODOJDJEEL.DOFMPDKOKCL);
			}
			break;
		case 975u:
			iDOKMKAAFBL.CIJKMGCPJOM(ref PLDNADKNAIA);
			foreach (AMPKFGEEPJM pLDNADKNAIum3 in PLDNADKNAIA)
			{
				num += MJHPCFELFBP(pLDNADKNAIum3, mOODOJDJEEL.GGJKEBCKKLP, mOODOJDJEEL.DOFMPDKOKCL, mOODOJDJEEL.NMILCOEHABC);
			}
			break;
		case 976u:
			iDOKMKAAFBL.CIJKMGCPJOM(ref PLDNADKNAIA);
			foreach (AMPKFGEEPJM pLDNADKNAIum4 in PLDNADKNAIA)
			{
				num += OAGGPJPNAIN(pLDNADKNAIum4, mOODOJDJEEL.GGJKEBCKKLP, mOODOJDJEEL.DOFMPDKOKCL, mOODOJDJEEL.NMILCOEHABC);
			}
			break;
		case 977u:
			iDOKMKAAFBL.CIJKMGCPJOM(ref PLDNADKNAIA);
			foreach (AMPKFGEEPJM pLDNADKNAIum5 in PLDNADKNAIA)
			{
				num += pLDNADKNAIum5.BLHBBKFHNDK(PNHLOGNKHNO.SuppressBreak);
			}
			iDOKMKAAFBL.PLCEBIHBFNM(StageSide.Player2, -1, ref PLDNADKNAIA);
			foreach (AMPKFGEEPJM pLDNADKNAIum6 in PLDNADKNAIA)
			{
				num += (int)pLDNADKNAIum6.GEDCMMCFFFP(PNHLOGNKHNO.SuppressBreak, 2);
			}
			break;
		case 978u:
			iDOKMKAAFBL.PLCEBIHBFNM(StageSide.Player2, -1, ref PLDNADKNAIA);
			foreach (AMPKFGEEPJM pLDNADKNAIum7 in PLDNADKNAIA)
			{
				if (Unique.OJIMMBOMDAN(pLDNADKNAIum7.IEBJBCIMBDM) == FEEBKCEFLHH.eEnemy)
				{
					KIGIFPPMDJM dataById3 = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(pLDNADKNAIum7.MCGAGLHLLPG);
					if ((dataById3 != null && dataById3.BJHIGAPDGBP == mOODOJDJEEL.NMILCOEHABC) || mOODOJDJEEL.NMILCOEHABC < 0)
					{
						num += (pLDNADKNAIum7.JLDBPOCKAKE() ? 1 : 0);
					}
				}
			}
			break;
		case 979u:
			iDOKMKAAFBL.CIJKMGCPJOM(ref PLDNADKNAIA);
			foreach (AMPKFGEEPJM pLDNADKNAIum8 in PLDNADKNAIA)
			{
				num += LIIHKFKGCNO(pLDNADKNAIum8, mOODOJDJEEL.GGJKEBCKKLP, mOODOJDJEEL.NMILCOEHABC);
			}
			break;
		case 980u:
		{
			bool flag = false;
			iDOKMKAAFBL.PLCEBIHBFNM(StageSide.Player2, -1, ref PLDNADKNAIA);
			foreach (AMPKFGEEPJM pLDNADKNAIum9 in PLDNADKNAIA)
			{
				if (Unique.OJIMMBOMDAN(pLDNADKNAIum9.IEBJBCIMBDM) != FEEBKCEFLHH.eEnemy)
				{
					continue;
				}
				KIGIFPPMDJM dataById2 = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(pLDNADKNAIum9.MCGAGLHLLPG);
				if (dataById2 != null && dataById2.IILPPJKCLIO == 3)
				{
					if (pLDNADKNAIum9.NFPLDLJMAEN() < mOODOJDJEEL.NMILCOEHABC)
					{
						flag = false;
						break;
					}
					flag = true;
				}
			}
			if (flag)
			{
				num++;
			}
			break;
		}
		case 981u:
			iDOKMKAAFBL.PLCEBIHBFNM(StageSide.Player2, -1, ref PLDNADKNAIA);
			foreach (AMPKFGEEPJM pLDNADKNAIum10 in PLDNADKNAIA)
			{
				if (Unique.OJIMMBOMDAN(pLDNADKNAIum10.IEBJBCIMBDM) == FEEBKCEFLHH.eEnemy)
				{
					KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(pLDNADKNAIum10.MCGAGLHLLPG);
					if (dataById != null && dataById.IILPPJKCLIO == 3 && pLDNADKNAIum10.FBMBIMJPKCH() * 100 > pLDNADKNAIum10.BOLNHJPCGLC * mOODOJDJEEL.NMILCOEHABC)
					{
						num++;
					}
				}
			}
			break;
		case 982u:
		{
			uint num3 = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.OFPNIJOJJPE;
			int num4 = Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH;
			if (num3 - num4 >= mOODOJDJEEL.GGJKEBCKKLP)
			{
				num++;
			}
			break;
		}
		case 983u:
		{
			List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
			int num8 = 0;
			foreach (HCMEGELGGDA item in list)
			{
				if (item.CMDCHMKIDID && !item.OEDGKBKECOE)
				{
					num8++;
				}
			}
			if (num8 >= mOODOJDJEEL.GGJKEBCKKLP)
			{
				num++;
			}
			global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
			break;
		}
		case 984u:
		{
			iDOKMKAAFBL.PLCEBIHBFNM(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, -1, ref PLDNADKNAIA);
			int num7 = 0;
			foreach (AMPKFGEEPJM pLDNADKNAIum11 in PLDNADKNAIA)
			{
				if (pLDNADKNAIum11.LGOLGBBMJHD)
				{
					num7++;
				}
			}
			if (num7 >= mOODOJDJEEL.GGJKEBCKKLP)
			{
				num++;
			}
			break;
		}
		case 985u:
		{
			int num5 = Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH;
			int num6 = iDOKMKAAFBL.NGIMHDLHBAC().IPLDLONALHG;
			if (num6 >= 0 && num5 - num6 >= mOODOJDJEEL.GGJKEBCKKLP + 1)
			{
				num++;
			}
			break;
		}
		case 986u:
			if (iDOKMKAAFBL.NGIMHDLHBAC().HMPBNEAMBBL >= mOODOJDJEEL.GGJKEBCKKLP)
			{
				num++;
			}
			break;
		case 987u:
		{
			Dictionary<int, int> dictionary = global::CBJBMMNFNCJ<Dictionary<int, int>>.BPNNBLKPKGL();
			dictionary.Clear();
			iDOKMKAAFBL.PLCEBIHBFNM(StageSide.Player2, -1, ref PLDNADKNAIA);
			foreach (AMPKFGEEPJM pLDNADKNAIum12 in PLDNADKNAIA)
			{
				if (Unique.OJIMMBOMDAN(pLDNADKNAIum12.IEBJBCIMBDM) != FEEBKCEFLHH.eEnemy)
				{
					continue;
				}
				int num2 = pLDNADKNAIum12.BHPLLLDCHPB;
				if (pLDNADKNAIum12.JLDBPOCKAKE() && num2 >= 0)
				{
					if (dictionary.TryGetValue(num2, out var _))
					{
						dictionary.get_Item(num2)++;
					}
					else
					{
						dictionary.set_Item(num2, 1);
					}
				}
			}
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				if (item2.Value >= mOODOJDJEEL.GGJKEBCKKLP)
				{
					num++;
				}
			}
			global::CBJBMMNFNCJ<Dictionary<int, int>>.ReleaseGlobal(dictionary);
			break;
		}
		}
		OMHKNCEOJCI.JGELFPBBMKF((uint)num, GIBBOOPGKKK);
	}
}
