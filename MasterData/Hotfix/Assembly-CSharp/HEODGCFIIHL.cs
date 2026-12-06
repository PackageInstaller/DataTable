using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public static class HEODGCFIIHL
{
	public static bool JLJOLABANJN(uint BELEJMIPJMO, out NOIBENINIII DKCCIKDMMLJ)
	{
		DKCCIKDMMLJ = ((BELEJMIPJMO == 0) ? null : DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(BELEJMIPJMO));
		return DKCCIKDMMLJ != null;
	}

	private static bool BINOPALHLCI(NOIBENINIII DKCCIKDMMLJ)
	{
		if (DKCCIKDMMLJ != null)
		{
			return PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL == DKCCIKDMMLJ;
		}
		return false;
	}

	private static string CGEPKPDAPIO(NOIBENINIII DKCCIKDMMLJ)
	{
		if (DKCCIKDMMLJ?.EFNIKCHMADF == null)
		{
			return "?";
		}
		if (DKCCIKDMMLJ.EFNIKCHMADF.LADOMFNPHAO)
		{
			return "Dead";
		}
		if (!DKCCIKDMMLJ.EFNIKCHMADF.ADDGHOKHADA)
		{
			return "Alive";
		}
		return "Dying";
	}

	public static bool JLJOLABANJN(uint BELEJMIPJMO, out NOIBENINIII DKCCIKDMMLJ, out string PGJKIKKCAPJ)
	{
		if (DMAIBPDOCDD.DDIEJIKCEEN == null)
		{
			DKCCIKDMMLJ = null;
			PGJKIKKCAPJ = "DarKovEntityManager 未初始化";
			return false;
		}
		if (BELEJMIPJMO == 0)
		{
			DKCCIKDMMLJ = null;
			PGJKIKKCAPJ = "未选择目标实体";
			return false;
		}
		DKCCIKDMMLJ = DMAIBPDOCDD.DDIEJIKCEEN.FCADPJACLIC(BELEJMIPJMO);
		if (DKCCIKDMMLJ == null)
		{
			PGJKIKKCAPJ = $"未找到 InstanceId={BELEJMIPJMO} 的实体";
			return false;
		}
		PGJKIKKCAPJ = null;
		return true;
	}

	public static ValueDropdownList<uint> IGKDFJBJCOP(params GAOIAFMJJNA[] PIKEJKENHCD)
	{
		FPHGDKJCODL fPHGDKJCODL = new FPHGDKJCODL(DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.COAJIAIFHLN.NNIKPDKALCI ?? Vector3.zero, Vector3.zero, 20f);
		return IGKDFJBJCOP(PIKEJKENHCD, true, fPHGDKJCODL);
	}

	public static string PPMBKDKNEHO(NOIBENINIII DKCCIKDMMLJ)
	{
		if (DKCCIKDMMLJ == null)
		{
			return "<null>";
		}
		string text = CGEPKPDAPIO(DKCCIKDMMLJ);
		switch (DKCCIKDMMLJ.EOOGFICNNAN)
		{
		case GAOIAFMJJNA.UnitCharacter:
			if (!BINOPALHLCI(DKCCIKDMMLJ))
			{
				return $"[角色] Inst={DKCCIKDMMLJ.DECAHODEMEC}  Uid={DKCCIKDMMLJ.EJNJEKKMDMC}  {text}";
			}
			return $"[主控角色] Inst={DKCCIKDMMLJ.DECAHODEMEC}  Uid={DKCCIKDMMLJ.EJNJEKKMDMC}  {text}";
		case GAOIAFMJJNA.EnemyEntity:
			return $"[怪物] Inst={DKCCIKDMMLJ.DECAHODEMEC}  Uid={DKCCIKDMMLJ.EJNJEKKMDMC}  EnemyId={IEBBCOKMLEL(DKCCIKDMMLJ)}  {text}";
		default:
			return $"[{DKCCIKDMMLJ.EOOGFICNNAN}] Inst={DKCCIKDMMLJ.DECAHODEMEC}  Uid={DKCCIKDMMLJ.EJNJEKKMDMC}  {text}";
		}
	}

	private static string IEBBCOKMLEL(NOIBENINIII DKCCIKDMMLJ)
	{
		if (DKCCIKDMMLJ?.LCJGEJKPIFD == null)
		{
			return "?";
		}
		string text = DKCCIKDMMLJ.LCJGEJKPIFD.AKFBPHIKGDJ?.LOFOELMBDBM?.EFBNCCHMFCE;
		if (!string.IsNullOrEmpty(text))
		{
			return $"{DKCCIKDMMLJ.LCJGEJKPIFD.GIBDKHGPEMH}/{text}";
		}
		return DKCCIKDMMLJ.LCJGEJKPIFD.GIBDKHGPEMH.ToString();
	}

	private static void BMPKAKBFHEN(ValueDropdownList<uint> NJABPDAJKEF, HashSet<uint> KKFCICOOMHN)
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII != null && KKFCICOOMHN.Add(nOIBENINIII.DECAHODEMEC))
		{
			NJABPDAJKEF.Add(PPMBKDKNEHO(nOIBENINIII), nOIBENINIII.DECAHODEMEC);
		}
	}

	public static ValueDropdownList<uint> IGKDFJBJCOP(IEnumerable<GAOIAFMJJNA> PIKEJKENHCD, bool KJMPGKEKPBK, params OEKIFGPLMFM[] DDKAEDKALOB)
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null)
		{
			return valueDropdownList;
		}
		HashSet<uint> kKFCICOOMHN = new HashSet<uint>();
		if (KJMPGKEKPBK)
		{
			BMPKAKBFHEN(valueDropdownList, kKFCICOOMHN);
		}
		if (PIKEJKENHCD == null)
		{
			PIKEJKENHCD = new GAOIAFMJJNA[2]
			{
				GAOIAFMJJNA.UnitCharacter,
				GAOIAFMJJNA.EnemyEntity
			};
		}
		ICollection<GAOIAFMJJNA> collection = (PIKEJKENHCD as ICollection<GAOIAFMJJNA>) ?? new List<GAOIAFMJJNA>(PIKEJKENHCD);
		if (collection.Count == 0)
		{
			collection = new List<GAOIAFMJJNA>
			{
				GAOIAFMJJNA.UnitCharacter,
				GAOIAFMJJNA.EnemyEntity
			};
		}
		List<NOIBENINIII> PLDNADKNAIA = new List<NOIBENINIII>();
		foreach (GAOIAFMJJNA item in collection)
		{
			PLDNADKNAIA.Clear();
			gMHPHGGHCAL.LKOGPJGLDIF(item, ref PLDNADKNAIA, DDKAEDKALOB);
			NMKNINDIBCJ(valueDropdownList, PLDNADKNAIA, kKFCICOOMHN);
		}
		return valueDropdownList;
	}

	private static void NMKNINDIBCJ(ValueDropdownList<uint> NJABPDAJKEF, List<NOIBENINIII> HAPEJGEOKCN, HashSet<uint> KKFCICOOMHN)
	{
		if (HAPEJGEOKCN == null)
		{
			return;
		}
		foreach (NOIBENINIII item in HAPEJGEOKCN)
		{
			if (item != null && KKFCICOOMHN.Add(item.DECAHODEMEC))
			{
				NJABPDAJKEF.Add(PPMBKDKNEHO(item), item.DECAHODEMEC);
			}
		}
	}

	public static string LCIMILLLHCL(NOIBENINIII DKCCIKDMMLJ)
	{
		if (DKCCIKDMMLJ != null)
		{
			return $"[{DKCCIKDMMLJ.EOOGFICNNAN}] InstanceId={DKCCIKDMMLJ.DECAHODEMEC} Uid={DKCCIKDMMLJ.EJNJEKKMDMC}";
		}
		return "未选择";
	}
}
