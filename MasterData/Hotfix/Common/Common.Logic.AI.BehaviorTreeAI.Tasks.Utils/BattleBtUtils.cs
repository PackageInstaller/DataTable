using System.Collections.Generic;
using System.Threading;
using GF2.Battle.Meta;
using GF2.FixedMath;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;

internal static class BattleBtUtils
{
	public struct FindTargetArguments
	{
		public CGDNCFOLPIG AbilityMould;

		public PJMCJFAEDFP GridMap;

		public INNEPKDCCGK Context;

		public PFCALOHBMDJ CastData;

		public NCNLJOAEJGK CurrentPoint;

		public uint MoveGridId;

		public KPMGCBPIFBH TargetObject;

		public AKMOPIFGKBB BattleTarget;

		public MADPBOMAJEK SkillRangeShape;
	}

	private static readonly ThreadLocal<List<EKCFANBOHEA>> CacheCoverInfos = new ThreadLocal<List<EKCFANBOHEA>>(() => new List<EKCFANBOHEA>());

	private static readonly ThreadLocal<List<uint>> OccupyGridCache = new ThreadLocal<List<uint>>(() => new List<uint>(4));

	private static readonly ThreadLocal<Dictionary<uint, (uint, uint)>> PartSkillParseCache = new ThreadLocal<Dictionary<uint, (uint, uint)>>(() => new Dictionary<uint, (uint, uint)>());

	public static void GetRoleAllSkillList(KPMGCBPIFBH role, List<uint> skillList)
	{
		if (role == null || skillList == null || !role.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB))
		{
			return;
		}
		skillList.Clear();
		IReadOnlyList<CGDNCFOLPIG> readOnlyList = AAKDAINNPBB.EPBFGENJKFI;
		skillList.Capacity = CGEMHMDNGBH.ECFJNJHLJDG(readOnlyList.Count / 2, skillList.Capacity);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			CGDNCFOLPIG cGDNCFOLPIG = readOnlyList.get_Item(i);
			if (!skillList.Contains(cGDNCFOLPIG.OHJJNCNJCCN.IHCHOJFOAAJ) && cGDNCFOLPIG.ECEIJDOKKNF())
			{
				skillList.Add(cGDNCFOLPIG.OHJJNCNJCCN.IHCHOJFOAAJ);
			}
		}
	}

	public static bool GetShieldAndDefend(PJMCJFAEDFP gridMap, HCEJBJJELAC coverQuery, NCNLJOAEJGK target, NCNLJOAEJGK attacker, List<EKCFANBOHEA> coverInfos = null)
	{
		coverInfos = coverInfos ?? CacheCoverInfos.Value;
		coverInfos.Clear();
		bool result = false;
		if (OEOECJDKKGM.NAGNADMGHLN(gridMap, coverQuery, target, attacker, coverInfos))
		{
			foreach (EKCFANBOHEA coverInfo in coverInfos)
			{
				if (coverInfo.DEEMCNEINFB != 0)
				{
					result = true;
					break;
				}
			}
		}
		CacheCoverInfos.Value.Clear();
		return result;
	}

	public static uint GetGroupId(KPMGCBPIFBH obj)
	{
		if (obj != null && obj.CIDMEPDFGNC(out PBDEFIFFGPG AAKDAINNPBB))
		{
			return (uint)AAKDAINNPBB.NIGNAOPNOIE;
		}
		return 0u;
	}

	public static void GetGridsInSkillRangeAndInBound(JHIPCCLDIPC battleField, CGDNCFOLPIG abilityMould, NCNLJOAEJGK center, fix64 degree, ref List<NCNLJOAEJGK> result, int occupySize, bool ignoreLayer = true)
	{
		NLFNBAOCONH nLFNBAOCONH = battleField.BMEPLLHOOAJ;
		HCEJBJJELAC hCEJBJJELAC = battleField.GPOKKJPMEGB.BONJLMMGMMJ;
		GetGridsInSkillRange(nLFNBAOCONH, hCEJBJJELAC, abilityMould, center, degree, ref result, occupySize, ignoreLayer);
		HOOKCBGHHLC hOOKCBGHHLC = abilityMould?.OHJJNCNJCCN;
		if (hOOKCBGHHLC != null && hOOKCBGHHLC.AHMOMJHBDLN)
		{
			for (int num = result.Count - 1; num >= 0; num--)
			{
				NCNLJOAEJGK nCNLJOAEJGK = result.get_Item(num);
				if (!nLFNBAOCONH.BJLHJLFKMMM(nCNLJOAEJGK) || hCEJBJJELAC.MCFGFBNCNHD(nCNLJOAEJGK.GPNEDNDNELJ))
				{
					result.RemoveAt(num);
				}
			}
		}
		else
		{
			for (int num2 = result.Count - 1; num2 >= 0; num2--)
			{
				NCNLJOAEJGK nCNLJOAEJGK2 = result.get_Item(num2);
				if (!nLFNBAOCONH.BJLHJLFKMMM(nCNLJOAEJGK2) || nCNLJOAEJGK2.AFLEEEPAHJC || hCEJBJJELAC.IELDPCDONIK(nCNLJOAEJGK2.GPNEDNDNELJ))
				{
					result.RemoveAt(num2);
				}
			}
		}
		FilterSkillRangeForMagicField(battleField, abilityMould, result);
	}

	public static void GetGridsInSkillRange(PJMCJFAEDFP mapOwner, HCEJBJJELAC coverQuery, CGDNCFOLPIG abilityMould, NCNLJOAEJGK center, fix64 degree, ref List<NCNLJOAEJGK> result, int occupySize, bool ignoreLayer)
	{
		if (abilityMould == null || center == null)
		{
			return;
		}
		if (abilityMould.OHJJNCNJCCN.AHMOMJHBDLN)
		{
			if (mapOwner == null)
			{
				return;
			}
			(KAJPBNMHECA, KAJPBNMHECA, KAJPBNMHECA, KAJPBNMHECA) tuple = CNCNIMPHOAM.OCCIDCPCFOK(mapOwner, coverQuery, center, (int)abilityMould.OHJJNCNJCCN.LIPANHMCNAN, occupySize);
			if (tuple.Item1.KMJFHKHIHJC)
			{
				result.Add(mapOwner.EFNOKNLJFLE(tuple.Item1.BMIIGAFHLBN));
			}
			if (tuple.Item2.KMJFHKHIHJC)
			{
				result.Add(mapOwner.EFNOKNLJFLE(tuple.Item2.BMIIGAFHLBN));
			}
			if (tuple.Item3.KMJFHKHIHJC)
			{
				result.Add(mapOwner.EFNOKNLJFLE(tuple.Item3.BMIIGAFHLBN));
			}
			if (tuple.Item4.KMJFHKHIHJC)
			{
				result.Add(mapOwner.EFNOKNLJFLE(tuple.Item4.BMIIGAFHLBN));
			}
		}
		else if (abilityMould.OHJJNCNJCCN.GFNLOHAAFDH.Count != 0)
		{
			GetAdditionSkillGrids(mapOwner, center, degree, abilityMould, result, ignoreLayer);
		}
		else
		{
			CNCNIMPHOAM.OLKDKINAABA(mapOwner, center, degree, abilityMould.HIMNGKNIIBB(), ref result, null, (CNCNIMPHOAM.KIODIPANMDI?)null);
		}
		if (ignoreLayer || abilityMould.OHJJNCNJCCN.LIPANHMCNAN != 0)
		{
			return;
		}
		for (int num = result.Count - 1; num > -1; num--)
		{
			if (result.get_Item(num).BEKHOLNEJPB != center.BEKHOLNEJPB)
			{
				result.RemoveAt(num);
			}
		}
	}

	private static void GetAdditionSkillGrids(PJMCJFAEDFP mapOwner, NCNLJOAEJGK center, fix64 degree, CGDNCFOLPIG abilityMould, List<NCNLJOAEJGK> result, bool ignoreLayer)
	{
		List<NCNLJOAEJGK> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		CNCNIMPHOAM.OLKDKINAABA(mapOwner, center, degree, abilityMould.HIMNGKNIIBB(), ref PLDNADKNAIA, null, (CNCNIMPHOAM.KIODIPANMDI?)null);
		Unique dKHAJKOJBHF = abilityMould.CHOJAILHNIJ.LHDLJFHBFHA;
		foreach (NCNLJOAEJGK item in PLDNADKNAIA)
		{
			KPMGCBPIFBH kPMGCBPIFBH = abilityMould.CHOJAILHNIJ.EDAKGPGPHHA.IDHPIPJFOED.NIBCMJCLHFA(item);
			if (kPMGCBPIFBH != null && !Unique.DPCKPIFHMEG(kPMGCBPIFBH.LHDLJFHBFHA, dKHAJKOJBHF) && CNCNIMPHOAM.MHNHBJJAJEH(kPMGCBPIFBH, abilityMould.OHJJNCNJCCN.GFNLOHAAFDH))
			{
				NCNLJOAEJGK referGrid = CNCNIMPHOAM.EHPEGFOECKA(kPMGCBPIFBH, abilityMould.CHOJAILHNIJ, center);
				AppendAdditionGridsFromRefer(mapOwner, referGrid, center, abilityMould, ignoreLayer, list, result);
			}
		}
		if (CNCNIMPHOAM.MHNHBJJAJEH(abilityMould.CHOJAILHNIJ, abilityMould.OHJJNCNJCCN.GFNLOHAAFDH))
		{
			AppendAdditionGridsFromRefer(mapOwner, center, center, abilityMould, ignoreLayer, list, result);
		}
		JNIOMFNJBID.EJCOJJOOHFG(PLDNADKNAIA);
		JNIOMFNJBID.EJCOJJOOHFG(list);
	}

	private static void AppendAdditionGridsFromRefer(PJMCJFAEDFP mapOwner, NCNLJOAEJGK referGrid, NCNLJOAEJGK center, CGDNCFOLPIG abilityMould, bool ignoreLayer, List<NCNLJOAEJGK> tempGrids, List<NCNLJOAEJGK> result)
	{
		CNCNIMPHOAM.OLKDKINAABA(mapOwner, referGrid, fix64.MEKONCAOKFG(0), in abilityMould.OHJJNCNJCCN.PFHJFKCBPHG, ref tempGrids, null, (CNCNIMPHOAM.KIODIPANMDI?)null);
		bool flag = ignoreLayer || 1 == abilityMould.OHJJNCNJCCN.LIPANHMCNAN;
		for (int num = tempGrids.Count - 1; num > -1; num--)
		{
			if (flag && tempGrids.get_Item(num).BEKHOLNEJPB != center.BEKHOLNEJPB)
			{
				tempGrids.RemoveAt(num);
			}
			else
			{
				result.Add(tempGrids.get_Item(num));
			}
		}
	}

	public static void FilterSkillRangeForMagicField(JHIPCCLDIPC battleField, CGDNCFOLPIG abilityMould, List<NCNLJOAEJGK> skillRange)
	{
		HOOKCBGHHLC hOOKCBGHHLC = abilityMould.OHJJNCNJCCN;
		if (hOOKCBGHHLC == null || !hOOKCBGHHLC.BHOANNJHGPA.LFHBHANKHEE || !hOOKCBGHHLC.BHOANNJHGPA.MCIPCMNMFCA.HasValue)
		{
			return;
		}
		NCBBBAPIJOB nCBBBAPIJOB = battleField.FPJLEKNLJGA;
		KJODILHPHNG cellSelectInfo = hOOKCBGHHLC.BHOANNJHGPA.MCIPCMNMFCA.Value;
		List<FIAGOEOCIMH> list = global::CBJBMMNFNCJ<List<FIAGOEOCIMH>>.BPNNBLKPKGL();
		for (int num = skillRange.Count - 1; num >= 0; num--)
		{
			NCNLJOAEJGK nCNLJOAEJGK = skillRange.get_Item(num);
			list.Clear();
			nCBBBAPIJOB.ILGCKDEJLMF(nCNLJOAEJGK.GPNEDNDNELJ, list);
			bool flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				if (flag)
				{
					break;
				}
				flag = CheckCellValid(list.get_Item(i), in cellSelectInfo);
			}
			if (!flag)
			{
				skillRange.RemoveAt(num);
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
	}

	private static bool CheckCellValid(in FIAGOEOCIMH cellModule, in KJODILHPHNG cellSelectInfo)
	{
		if (cellSelectInfo.ACICCCDGLIF())
		{
			return true;
		}
		foreach (int item in cellSelectInfo.FGIHGMPLHCM)
		{
			if (item == cellModule.HCLBCJJABAJ)
			{
				return true;
			}
		}
		foreach (uint item2 in cellSelectInfo.HFJDGJKAABE)
		{
			if ((cellModule.BGNGHDPGLFL & item2) == item2)
			{
				return true;
			}
		}
		return false;
	}

	public static void AbilityFindTarget(ref FindTargetArguments inputArgs, List<AKMOPIFGKBB> targets, List<COPEJOGGFMH> effectSettlements)
	{
		List<uint> value = OccupyGridCache.Value;
		value.Clear();
		targets.Clear();
		KKKHLGEPPEJ pGOMGCJDPLJ = KKKHLGEPPEJ.None;
		if (inputArgs.BattleTarget.NLCEOGLCJCH == KJJGJOKJEMG.eGrid)
		{
			value.Add((uint)inputArgs.BattleTarget.BJHIGAPDGBP);
		}
		else
		{
			KPMGCBPIFBH targetObject = inputArgs.TargetObject;
			if (targetObject == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("FindTargetArguments.TargetObjectInternal is null");
				return;
			}
			pGOMGCJDPLJ = targetObject.JJFJOECBHPM;
			NCNLJOAEJGK ePDAFDOFMNA = targetObject.BHHDFGNPJGE;
			uint mICLJJNHJEA = targetObject.AENAHKGIEBP;
			OEOECJDKKGM.NLIHLIECCCH(ePDAFDOFMNA, mICLJJNHJEA, value);
		}
		JHIPCCLDIPC jHIPCCLDIPC = (JHIPCCLDIPC)inputArgs.Context.EDAKGPGPHHA;
		HCEJBJJELAC iODBNOAGLBD = inputArgs.Context.NKGFNBPBCGI<HCEJBJJELAC>();
		uint hBHKMDAIGDL = CNCNIMPHOAM.KPKBENKAJMD(inputArgs.GridMap, iODBNOAGLBD, jHIPCCLDIPC.GCHKIALMBPP, jHIPCCLDIPC.IDHPIPJFOED.HOGCGOBDGCH, inputArgs.CastData, value, pGOMGCJDPLJ, inputArgs.AbilityMould.OHJJNCNJCCN, inputArgs.CurrentPoint, inputArgs.SkillRangeShape, StageSide.NAN, inputArgs.AbilityMould, JHEMHIPNCMC: true, (PLAPAAOAAGG?)null)?.GPNEDNDNELJ ?? inputArgs.MoveGridId;
		PHFDIKEIGAG LOEHBICNKLO = jHIPCCLDIPC.CPDNCBEBIHJ.HKHLBCEAOPP(inputArgs.AbilityMould.PNLNNEAOHFK, inputArgs.AbilityMould.OHJJNCNJCCN.BJHIGAPDGBP, IEIOMBOBBJB: false);
		LOEHBICNKLO.HBHKMDAIGDL = hBHKMDAIGDL;
		LOEHBICNKLO.LIFDJHMDDOM = inputArgs.BattleTarget;
		LOEHBICNKLO.HJPHKMOCNFH = inputArgs.BattleTarget.KBNJAIBEBMC(jHIPCCLDIPC);
		LOEHBICNKLO.IINLDHGMHLF = inputArgs.MoveGridId;
		LOEHBICNKLO.AOLNEMEDBHL.PIEMDGAANNC = inputArgs.AbilityMould.OHJJNCNJCCN.BJHIGAPDGBP;
		jHIPCCLDIPC.AGPDMHOLDNP.HFFJNANHJNL.NHPIJJBGBCP(LOEHBICNKLO, LOEHBICNKLO.FNNMJEHOMDN.FANONNGJEPP, LOEHBICNKLO.FNNMJEHOMDN.JCIGIJMDBLA);
		LOEHBICNKLO.DIKLPLCILFH(jHIPCCLDIPC);
		if (effectSettlements != null)
		{
			List<COPEJOGGFMH> list = global::CBJBMMNFNCJ<List<COPEJOGGFMH>>.BPNNBLKPKGL();
			List<BOMJLJFMICM> list2 = global::CBJBMMNFNCJ<List<BOMJLJFMICM>>.BPNNBLKPKGL();
			if (LOEHBICNKLO.AMINFGHOFIJ == 0)
			{
				HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(LOEHBICNKLO.NKFBKHOICID);
				jHIPCCLDIPC.AGPDMHOLDNP.HPANDIGOHJI(LOEHBICNKLO, dataById, LOEHBICNKLO.FNNMJEHOMDN.FANONNGJEPP, list2);
				jHIPCCLDIPC.CPDNCBEBIHJ.KIKALFCHKMB(LOEHBICNKLO, list2, LOEHBICNKLO.FNNMJEHOMDN.FANONNGJEPP, list);
				effectSettlements.AddRange(list);
				list.Clear();
			}
			foreach (KeyValuePair<uint, List<AKMOPIFGKBB>> item in LOEHBICNKLO.FNNMJEHOMDN.JCIGIJMDBLA)
			{
				HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item.Key);
				jHIPCCLDIPC.AGPDMHOLDNP.HPANDIGOHJI(LOEHBICNKLO, dataById2, item.Value, list2);
				jHIPCCLDIPC.CPDNCBEBIHJ.KIKALFCHKMB(LOEHBICNKLO, list2, item.Value, list);
				effectSettlements.AddRange(list);
				list.Clear();
			}
			global::CBJBMMNFNCJ<List<COPEJOGGFMH>>.ReleaseGlobal(list);
			global::CBJBMMNFNCJ<List<BOMJLJFMICM>>.ReleaseGlobal(list2);
			foreach (COPEJOGGFMH effectSettlement in effectSettlements)
			{
				if (effectSettlement.NLCEOGLCJCH == PJMGLJMCBAL.Hurt && effectSettlement is DCFHAJBMBJA dCFHAJBMBJA && dCFHAJBMBJA.CJFMKBOELMI.Type != 20 && dCFHAJBMBJA.CJFMKBOELMI.Type != 18)
				{
					jHIPCCLDIPC.DBMDAJPLIDH.HDKJIMPPDBB(dCFHAJBMBJA, in dCFHAJBMBJA.PAENCELONOA, out dCFHAJBMBJA.LBFLOBJIMOK, true, DNANOIINABO.AI);
				}
			}
		}
		LOEHBICNKLO.FNNMJEHOMDN.KJPHNKEFGAP();
		targets.AddRange(LOEHBICNKLO.FNNMJEHOMDN.CPKAEMIMMKK);
		jHIPCCLDIPC.CPDNCBEBIHJ.OCNLNJKOGBL(ref LOEHBICNKLO);
	}

	public static (uint, uint, KPMGCBPIFBH) ParseResultForPartUseSkill(KPMGCBPIFBH mouldOwner, CGDNCFOLPIG mould)
	{
		if (mould != null && mouldOwner != null && mouldOwner.CIDMEPDFGNC(out KLKCECHCDCL multiPartComponent))
		{
			Dictionary<uint, (uint, uint)> value = PartSkillParseCache.Value;
			if (value.TryGetValue(mould.OHJJNCNJCCN.BJHIGAPDGBP, out var value2))
			{
				return (value2.Item1, value2.Item2, GetBodyPart(value2.Item1));
			}
			string[] array = mould.OHJJNCNJCCN.PLDNADKNAIA.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array2.Length > 2 && array2[0].CDDOOMEOCPC<PJMGLJMCBAL>() == PJMGLJMCBAL.PartCastSkill && uint.TryParse(array2[1], out var result) && uint.TryParse(array2[2], out var result2))
				{
					value2 = (result, result2);
					value.set_Item(mould.OHJJNCNJCCN.BJHIGAPDGBP, value2);
					return (value2.Item1, value2.Item2, GetBodyPart(result));
				}
			}
		}
		return (0u, 0u, null);
		KPMGCBPIFBH GetBodyPart(uint partCfgId)
		{
			NMMLEKNMOPP nMMLEKNMOPP = mouldOwner.EDAKGPGPHHA.IDHPIPJFOED;
			PLBNAOKGGIO pLBNAOKGGIO = mouldOwner.EDAKGPGPHHA.CMLPDFGKBBN;
			foreach (Unique item in multiPartComponent.BONNJGHCNBD)
			{
				KPMGCBPIFBH kPMGCBPIFBH = nMMLEKNMOPP.DNBBMBFIJIP(item);
				if (kPMGCBPIFBH != null && kPMGCBPIFBH.CIDMEPDFGNC(out EFCPCOHNMBL AAKDAINNPBB) && !pLBNAOKGGIO.FJFFHAJDAIM(kPMGCBPIFBH) && AAKDAINNPBB.LAKPIFHEBAD.IHCHOJFOAAJ == partCfgId)
				{
					return kPMGCBPIFBH;
				}
			}
			return null;
		}
	}
}
