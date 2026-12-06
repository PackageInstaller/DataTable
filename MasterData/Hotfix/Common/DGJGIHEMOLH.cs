using System;
using System.Collections.Generic;
using GF2.FixedMath;

internal class DGJGIHEMOLH : ODMCPBIAIGA, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private JJDDFACEDFC LLFPMFNNBDF => MLIILGAIONG.LLFPMFNNBDF;

	public long PKLCMCINIDL(uint JDALNHMGLMJ, uint DGNHDBLDILA)
	{
		AGGEMAPOHCO dataById = LKPKEOCIFAI.OJCNIEEJMPM.GetDataById(JDALNHMGLMJ);
		List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		List<long> list2 = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
		list.Clear();
		MLIILGAIONG.IDHPIPJFOED.NNMAFAKBGFH(list);
		bool flag = true;
		list2.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			KPMGCBPIFBH kPMGCBPIFBH = list.get_Item(i);
			MMLFBPDHPKM AAKDAINNPBB;
			if (!kPMGCBPIFBH.LADOMFNPHAO)
			{
				flag = false;
			}
			else if (kPMGCBPIFBH.CIDMEPDFGNC(out AAKDAINNPBB))
			{
				list2.Add(AAKDAINNPBB.LMPFLIDEMPK.LEFKCKIJGBE);
			}
		}
		bool flag2 = dataById.PGLOLAGJDNH.Count > 0;
		foreach (uint item in dataById.PGLOLAGJDNH)
		{
			if (list2.Contains(item))
			{
				list2.Remove(item);
				continue;
			}
			flag2 = false;
			break;
		}
		global::CBJBMMNFNCJ<List<long>>.ReleaseGlobal(list2);
		global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
		if (flag | flag2)
		{
			return fix64.BGEHJPHGIKO(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(dataById.KCFOOKEPPGM), fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(1), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(DGNHDBLDILA), fix64.EN2))));
		}
		long num = 0L;
		List<NIPANDMMDAJ> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NIPANDMMDAJ>>.BPNNBLKPKGL();
		LLFPMFNNBDF.BAEJOMPABJD(ref PLDNADKNAIA);
		foreach (NIPANDMMDAJ item2 in PLDNADKNAIA)
		{
			if (item2.HLMBOHLBBIN())
			{
				num += item2.LKCPDBKPLDG(PGGJOLMPBDN.TotalDmgWithoutSubfield);
			}
		}
		float pPOHPBNCOJC = CGEMHMDNGBH.JNKBKNIMNED(num, (float)dataById.PJFLHOCADHE * 0.001f);
		long num2 = dataById.BDBKJDEFOMO + CGEMHMDNGBH.CHFJFDPPDAG(pPOHPBNCOJC);
		if (num2 > dataById.NLBEMJNKCEJ)
		{
			num -= dataById.KFAJOIJIEJM;
			pPOHPBNCOJC = CGEMHMDNGBH.JNKBKNIMNED(num, (float)dataById.LPBLGGIGODE * 0.001f);
			num2 = dataById.NLBEMJNKCEJ + CGEMHMDNGBH.OLCCKIFEKOG(CGEMHMDNGBH.CHFJFDPPDAG(pPOHPBNCOJC), (int)dataById.CDEDAPAFMPH);
		}
		num2 = fix64.BGEHJPHGIKO(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(num2), fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(1), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(DGNHDBLDILA), fix64.EN2))));
		num2 = CGEMHMDNGBH.OLCCKIFEKOG((int)num2, (int)dataById.CDEDAPAFMPH);
		global::CBJBMMNFNCJ<List<NIPANDMMDAJ>>.ReleaseGlobal(PLDNADKNAIA);
		return num2;
	}

	public uint ECLOJJGINOM(uint PAPNJOHELJJ)
	{
		uint result = 0u;
		int num = MLIILGAIONG.POKFBKMBPEH.PAPJDGEPNMB;
		if (IMGJCKONECM.EEJDOMEICDN.OGCHGEFJNFI)
		{
			num = 0;
		}
		switch ((IPJEBGDPLAL)num)
		{
		case IPJEBGDPLAL.CashStage:
			result = (uint)CCAELAKNIAE(PAPNJOHELJJ);
			break;
		case IPJEBGDPLAL.WeeklyStage:
		{
			MLCGJJKBHBC mLCGJJKBHBC = PEIMNEINELE.EEJDOMEICDN.MDNOEKHCECD;
			result = (uint)MGMJDBJOABG(mLCGJJKBHBC.GHNDACEBIJM);
			break;
		}
		case IPJEBGDPLAL.InfiniteStage:
			result = (uint)FCAEGBHBLLM(PAPNJOHELJJ);
			break;
		case IPJEBGDPLAL.EventScoreStage:
		{
			uint jFELMEJOBHJ = PEIMNEINELE.EEJDOMEICDN.AGNBDIOBOIB;
			result = (uint)IDFIHDNEEKO(jFELMEJOBHJ);
			break;
		}
		case IPJEBGDPLAL.GuildOutpostStage:
		{
			uint nPHEJKLNCPH2 = PEIMNEINELE.EEJDOMEICDN.MOBOAONGKPB;
			result = (uint)CJDNCGKLABH(nPHEJKLNCPH2);
			break;
		}
		case IPJEBGDPLAL.GuildBossStage:
		{
			uint nPHEJKLNCPH = PEIMNEINELE.EEJDOMEICDN.LKDMCCOBCAC;
			result = (uint)ABCEMAKCEMP(nPHEJKLNCPH);
			break;
		}
		case IPJEBGDPLAL.StakeScoreStage:
			result = JPNGNAMJIPL(PAPNJOHELJJ);
			break;
		case IPJEBGDPLAL.WorldBossStage:
		{
			uint iONJHHBCIAN = PEIMNEINELE.EEJDOMEICDN.HMCBOLNKGCD;
			result = JNIEIKKOGHI(iONJHHBCIAN);
			break;
		}
		case IPJEBGDPLAL.GuildwarBossrushStage:
		{
			uint num2 = PEIMNEINELE.EEJDOMEICDN.NCGJHBNBBIP;
			uint val = PEIMNEINELE.EEJDOMEICDN.CKAPKBFAFDH;
			if (num2 != 0)
			{
				val = Math.Max(0u, val);
				result = (uint)PKLCMCINIDL(num2, val);
			}
			break;
		}
		}
		return result;
	}

	private void DMKJIJPKKJL(string IADPPFAFLEM, List<KeyValuePair<long, LCNDMDNAKNK>> PLDNADKNAIA, ref long PLBJLNMMDCI)
	{
		if (string.IsNullOrEmpty(IADPPFAFLEM))
		{
			return;
		}
		int num = int.Parse(IADPPFAFLEM.Split(FOLNGIKNDAM.DLOCGCPIOLD)[1]);
		string[] array = IADPPFAFLEM.Split(FOLNGIKNDAM.DLOCGCPIOLD)[0].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			uint num2 = uint.Parse(text);
			foreach (KeyValuePair<long, LCNDMDNAKNK> PLDNADKNAIum in PLDNADKNAIA)
			{
				if (PLDNADKNAIum.Value != null && PLDNADKNAIum.Value.MCGAGLHLLPG == num2)
				{
					PLBJLNMMDCI += num;
				}
			}
		}
	}

	public long ABCEMAKCEMP(uint NPHEJKLNCPH)
	{
		BIMHNPFDLLC dataById = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(NPHEJKLNCPH);
		List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		List<long> list2 = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
		list.Clear();
		MLIILGAIONG.IDHPIPJFOED.NNMAFAKBGFH(list);
		bool flag = true;
		list2.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			KPMGCBPIFBH kPMGCBPIFBH = list.get_Item(i);
			MMLFBPDHPKM AAKDAINNPBB;
			if (!kPMGCBPIFBH.LADOMFNPHAO)
			{
				flag = false;
			}
			else if (kPMGCBPIFBH.CIDMEPDFGNC(out AAKDAINNPBB))
			{
				list2.Add(AAKDAINNPBB.LMPFLIDEMPK.LEFKCKIJGBE);
			}
		}
		bool flag2 = dataById.PGLOLAGJDNH.Count > 0;
		foreach (uint item in dataById.PGLOLAGJDNH)
		{
			if (list2.Contains(item))
			{
				list2.Remove(item);
				continue;
			}
			flag2 = false;
			break;
		}
		global::CBJBMMNFNCJ<List<long>>.ReleaseGlobal(list2);
		global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
		if (flag | flag2)
		{
			return dataById.KCFOOKEPPGM;
		}
		long num = 0L;
		List<NIPANDMMDAJ> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NIPANDMMDAJ>>.BPNNBLKPKGL();
		LLFPMFNNBDF.BAEJOMPABJD(ref PLDNADKNAIA);
		foreach (NIPANDMMDAJ item2 in PLDNADKNAIA)
		{
			if (item2.HLMBOHLBBIN())
			{
				num += item2.LKCPDBKPLDG(PGGJOLMPBDN.Damage);
			}
		}
		float pPOHPBNCOJC = CGEMHMDNGBH.JNKBKNIMNED(num, (float)dataById.PJFLHOCADHE * 0.001f);
		long num2 = dataById.BDBKJDEFOMO + CGEMHMDNGBH.CHFJFDPPDAG(pPOHPBNCOJC);
		if (num2 > dataById.NLBEMJNKCEJ)
		{
			num -= 670000;
			pPOHPBNCOJC = CGEMHMDNGBH.JNKBKNIMNED(num, (float)dataById.LPBLGGIGODE * 0.001f);
			num2 = dataById.NLBEMJNKCEJ + CGEMHMDNGBH.OLCCKIFEKOG(CGEMHMDNGBH.CHFJFDPPDAG(pPOHPBNCOJC), (int)dataById.CDEDAPAFMPH);
		}
		num2 = CGEMHMDNGBH.OLCCKIFEKOG((int)num2, (int)dataById.CDEDAPAFMPH);
		global::CBJBMMNFNCJ<List<NIPANDMMDAJ>>.ReleaseGlobal(PLDNADKNAIA);
		return num2;
	}

	public float MGMJDBJOABG(uint AGCAAHLEGIB)
	{
		IFDFNKDPLIN dataById = LKPKEOCIFAI.AMODLBEBBLO.GetDataById(AGCAAHLEGIB);
		long num = 0L;
		List<NIPANDMMDAJ> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NIPANDMMDAJ>>.BPNNBLKPKGL();
		foreach (uint item in dataById.DAJBNJAJBGA)
		{
			LLFPMFNNBDF.IDOCDHOFALO(StageSide.Player2, (int)item, ref PLDNADKNAIA);
		}
		foreach (NIPANDMMDAJ item2 in PLDNADKNAIA)
		{
			num += item2.FBMBIMJPKCH();
		}
		float result = CGEMHMDNGBH.MLFAJAPNCIG(num * dataById.GKHDCEDMCNH);
		global::CBJBMMNFNCJ<List<NIPANDMMDAJ>>.ReleaseGlobal(PLDNADKNAIA);
		return result;
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<KLALMGOHCHB>(ICHKEFEMKFB), MLJAAIOBKGA);
		NABDBLKPDDI();
	}

	protected override void GAPOBKFFBGF(JHIPCCLDIPC MEJAOOLKOLC)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public long IDFIHDNEEKO(uint JFELMEJOBHJ)
	{
		long PLBJLNMMDCI = 0L;
		KANPPIMFNGK dataById = LKPKEOCIFAI.KNKKICKJGDI.GetDataById(JFELMEJOBHJ);
		if (dataById == null)
		{
			PLBJLNMMDCI = 0L;
		}
		uint num = dataById.LIBLKGEACBI;
		BEFANNEEEME dataById2 = LKPKEOCIFAI.ICLIMAPLMGB.GetDataById(num);
		if (dataById2 == null)
		{
			PLBJLNMMDCI = 0L;
		}
		List<KeyValuePair<long, LCNDMDNAKNK>> PLDNADKNAIA = global::CBJBMMNFNCJ<List<KeyValuePair<long, LCNDMDNAKNK>>>.BPNNBLKPKGL();
		LLFPMFNNBDF?.GLKNIPMLGDK(StageSide.Player2, ref PLDNADKNAIA);
		DMKJIJPKKJL(dataById2.CEOICIIJGNG, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.FGJPLGAPHDM, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.ANFBEELJJLL, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.JIDIPGMLNNM, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.LBAMLKGMGGD, PLDNADKNAIA, ref PLBJLNMMDCI);
		return PLBJLNMMDCI;
	}

	public uint JNIEIKKOGHI(uint IONJHHBCIAN)
	{
		long num = 0L;
		List<NIPANDMMDAJ> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NIPANDMMDAJ>>.BPNNBLKPKGL();
		LLFPMFNNBDF.BAEJOMPABJD(ref PLDNADKNAIA);
		foreach (NIPANDMMDAJ item in PLDNADKNAIA)
		{
			if (item.HLMBOHLBBIN())
			{
				num += item.LKCPDBKPLDG(PGGJOLMPBDN.Damage);
			}
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(IONJHHBCIAN);
		if (dataById != null)
		{
			uint.TryParse(dataById.NEFPHCKAMHC, out var result);
			MHJLIKCPLAK dataById2 = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(result);
			float num2 = (float)dataById2.NKJMANAELFI;
			float pDHMIFOADMN = (float)dataById2.FMIOFMADJME;
			uint num3 = (uint)CGEMHMDNGBH.BBENFCPEDII(num2 * CGEMHMDNGBH.JNKBKNIMNED((uint)num, pDHMIFOADMN));
			if (num3 > dataById2.LLAHOBJOHDM)
			{
				long num4 = Math.Max(0L, num - 1000000);
				float num5 = (float)dataById2.KFAFKNKJDLC;
				float pDHMIFOADMN2 = (float)dataById2.PFNDPLAHPLK;
				num3 = dataById2.LLAHOBJOHDM + (uint)CGEMHMDNGBH.BBENFCPEDII(num5 * CGEMHMDNGBH.JNKBKNIMNED(num4, pDHMIFOADMN2));
			}
			return num3;
		}
		return 0u;
	}

	public float FCAEGBHBLLM(uint PAPNJOHELJJ)
	{
		long num = 0L;
		List<NIPANDMMDAJ> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NIPANDMMDAJ>>.BPNNBLKPKGL();
		LLFPMFNNBDF.BAEJOMPABJD(ref PLDNADKNAIA);
		GDAKNBEGIIL dataById = LKPKEOCIFAI.DNABOKFGJIG.GetDataById(PAPNJOHELJJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0f;
		}
		int num2 = 0;
		foreach (NIPANDMMDAJ item in PLDNADKNAIA)
		{
			foreach (PNHLOGNKHNO value in Enum.GetValues(typeof(PNHLOGNKHNO)))
			{
				num2 = (int)item.BLHBBKFHNDK(value);
				switch (value)
				{
				case PNHLOGNKHNO.SingleRestrain:
					num2 = ((num2 > dataById.HOLNFAIIBEC.APJEAGOCGHJ && dataById.HOLNFAIIBEC.APJEAGOCGHJ > 0) ? dataById.HOLNFAIIBEC.APJEAGOCGHJ : num2);
					num += num2 * dataById.HOLNFAIIBEC.PLBJLNMMDCI;
					break;
				case PNHLOGNKHNO.DoubleRestrain:
					num2 = ((num2 > dataById.ECAHBINPCLD.APJEAGOCGHJ && dataById.ECAHBINPCLD.APJEAGOCGHJ > 0) ? dataById.ECAHBINPCLD.APJEAGOCGHJ : num2);
					num += num2 * dataById.ECAHBINPCLD.PLBJLNMMDCI;
					break;
				case PNHLOGNKHNO.AssistSingleRestrain:
					num2 = ((num2 > dataById.OABLANPNOIJ.APJEAGOCGHJ && dataById.OABLANPNOIJ.APJEAGOCGHJ > 0) ? dataById.OABLANPNOIJ.APJEAGOCGHJ : num2);
					num += num2 * dataById.OABLANPNOIJ.PLBJLNMMDCI;
					break;
				case PNHLOGNKHNO.AssistDoubleRestrain:
					num2 = ((num2 > dataById.MBDEJMAIFKA.APJEAGOCGHJ && dataById.MBDEJMAIFKA.APJEAGOCGHJ > 0) ? dataById.MBDEJMAIFKA.APJEAGOCGHJ : num2);
					num += num2 * dataById.MBDEJMAIFKA.PLBJLNMMDCI;
					break;
				case PNHLOGNKHNO.RetaliateSingleRestrain:
					num2 = ((num2 > dataById.BIAJIOFJNEM.APJEAGOCGHJ && dataById.BIAJIOFJNEM.APJEAGOCGHJ > 0) ? dataById.BIAJIOFJNEM.APJEAGOCGHJ : num2);
					num += num2 * dataById.BIAJIOFJNEM.PLBJLNMMDCI;
					break;
				case PNHLOGNKHNO.RetaliateDoubleRestrain:
					num2 = ((num2 > dataById.MDOJHPHNHPM.APJEAGOCGHJ && dataById.MDOJHPHNHPM.APJEAGOCGHJ > 0) ? dataById.MDOJHPHNHPM.APJEAGOCGHJ : num2);
					num += num2 * dataById.MDOJHPHNHPM.PLBJLNMMDCI;
					break;
				case PNHLOGNKHNO.SuppressBreak:
					num2 = ((num2 > dataById.KCDKGCDHCHI.APJEAGOCGHJ && dataById.KCDKGCDHCHI.APJEAGOCGHJ > 0) ? dataById.KCDKGCDHCHI.APJEAGOCGHJ : num2);
					num += num2 * dataById.KCDKGCDHCHI.PLBJLNMMDCI;
					break;
				}
			}
			num += item.DBHKBFHCPOA();
		}
		LLFPMFNNBDF.PLCEBIHBFNM(StageSide.Player2, -1, ref PLDNADKNAIA);
		int num3 = 0;
		foreach (NIPANDMMDAJ item2 in PLDNADKNAIA)
		{
			num3 += item2.LJKKOIIBEEH();
			num2 = (int)item2.GEDCMMCFFFP(PNHLOGNKHNO.SuppressBreak, 2);
			num2 = ((num2 > dataById.KCDKGCDHCHI.APJEAGOCGHJ && dataById.KCDKGCDHCHI.APJEAGOCGHJ > 0) ? dataById.KCDKGCDHCHI.APJEAGOCGHJ : num2);
			num += num2 * dataById.KCDKGCDHCHI.PLBJLNMMDCI;
		}
		num2 = ((num3 > dataById.JEHNCGKBONB.APJEAGOCGHJ && dataById.JEHNCGKBONB.APJEAGOCGHJ > 0) ? dataById.JEHNCGKBONB.APJEAGOCGHJ : num3);
		num += num2 * dataById.JEHNCGKBONB.PLBJLNMMDCI;
		return CGEMHMDNGBH.MLFAJAPNCIG(num);
	}

	public uint JPNGNAMJIPL(uint PAPNJOHELJJ)
	{
		long num = 0L;
		List<NIPANDMMDAJ> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NIPANDMMDAJ>>.BPNNBLKPKGL();
		LLFPMFNNBDF.BAEJOMPABJD(ref PLDNADKNAIA);
		foreach (NIPANDMMDAJ item in PLDNADKNAIA)
		{
			if (item.HLMBOHLBBIN())
			{
				num += item.LKCPDBKPLDG(PGGJOLMPBDN.Damage);
			}
		}
		uint num2 = (uint)num;
		FHBBKBEFOKC dataById = LKPKEOCIFAI.LDJCMOIHKFN.GetDataById(PAPNJOHELJJ);
		float num3 = (float)dataById.PJFLHOCADHE * 0.001f;
		float pDHMIFOADMN = (float)dataById.LPBLGGIGODE * 0.001f;
		return (uint)CGEMHMDNGBH.OLCCKIFEKOG(CGEMHMDNGBH.CHFJFDPPDAG(num3 * CGEMHMDNGBH.JNKBKNIMNED(num2, pDHMIFOADMN)), dataById.CDEDAPAFMPH);
	}

	public long CCAELAKNIAE(uint PAPNJOHELJJ)
	{
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(PAPNJOHELJJ);
		if (dataById.JBHBOPPCCAK.Count == 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC("SimCombatResourceData表数据缺失：" + PAPNJOHELJJ);
		}
		KHBOOABEOGJ dataById2 = LKPKEOCIFAI.OPLCJNEJGDI.GetDataById(dataById.JBHBOPPCCAK[0]);
		long PLBJLNMMDCI = 0L;
		List<KeyValuePair<long, LCNDMDNAKNK>> PLDNADKNAIA = global::CBJBMMNFNCJ<List<KeyValuePair<long, LCNDMDNAKNK>>>.BPNNBLKPKGL();
		LLFPMFNNBDF?.GLKNIPMLGDK(StageSide.Player2, ref PLDNADKNAIA);
		DMKJIJPKKJL(dataById2.CEOICIIJGNG, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.FGJPLGAPHDM, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.ANFBEELJJLL, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.JIDIPGMLNNM, PLDNADKNAIA, ref PLBJLNMMDCI);
		DMKJIJPKKJL(dataById2.LBAMLKGMGGD, PLDNADKNAIA, ref PLBJLNMMDCI);
		global::CBJBMMNFNCJ<List<KeyValuePair<long, LCNDMDNAKNK>>>.ReleaseGlobal(PLDNADKNAIA);
		return PLBJLNMMDCI;
	}

	protected void KDDHKNKGMEJ(in KLALMGOHCHB EPJFEKJEDEI, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in EPJFEKJEDEI.NDLNINNCHLP, MLJAAIOBKGA);
	}

	public long CJDNCGKLABH(uint NPHEJKLNCPH)
	{
		long num = 0L;
		BIMHNPFDLLC dataById = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(NPHEJKLNCPH);
		num += dataById.BDBKJDEFOMO;
		List<KeyValuePair<long, LCNDMDNAKNK>> PLDNADKNAIA = global::CBJBMMNFNCJ<List<KeyValuePair<long, LCNDMDNAKNK>>>.BPNNBLKPKGL();
		LLFPMFNNBDF.GLKNIPMLGDK(StageSide.Player2, ref PLDNADKNAIA);
		foreach (KeyValuePair<long, LCNDMDNAKNK> item in PLDNADKNAIA)
		{
			if (item.Value != null)
			{
				OGHBIGCMADO dataById2 = LKPKEOCIFAI.LFICHBJILBC.GetDataById(item.Value.MCGAGLHLLPG);
				if (dataById2 != null)
				{
					num += dataById2.PLBJLNMMDCI;
				}
			}
		}
		global::CBJBMMNFNCJ<List<KeyValuePair<long, LCNDMDNAKNK>>>.ReleaseGlobal(PLDNADKNAIA);
		return num;
	}

	public KLALMGOHCHB AJKJMCOOAPO(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new KLALMGOHCHB
		{
			NDLNINNCHLP = IKJKMNAEIJM(MLJAAIOBKGA)
		};
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, AJKJMCOOAPO(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= -66)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	protected override void IMPKHLNDLBK(JHIPCCLDIPC MEJAOOLKOLC)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}
}
