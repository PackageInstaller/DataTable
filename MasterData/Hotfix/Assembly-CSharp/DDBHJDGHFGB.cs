using System;
using System.Collections.Generic;
using GF.DarKov.PlayerLighting;
using UnityEngine;

public sealed class DDBHJDGHFGB
{
	public sealed class HABMOKHGEMH
	{
		public readonly string BJHIGAPDGBP;

		public readonly string HEAKDELLBPK;

		public readonly float KMHNBKJCNOP;

		public readonly List<JPPJGDEMDLF> OMMAAMDGOFC;

		internal HABMOKHGEMH(string IHCHOJFOAAJ, string CDDHFHBBCMD, float HJMKCLFPFAO, List<JPPJGDEMDLF> IKMMIINHKJK)
		{
			BJHIGAPDGBP = IHCHOJFOAAJ;
			HEAKDELLBPK = CDDHFHBBCMD ?? string.Empty;
			KMHNBKJCNOP = HJMKCLFPFAO;
			OMMAAMDGOFC = IKMMIINHKJK;
		}

		public bool IFJABGMAMOB(Vector3 OPADFCOKLIM)
		{
			for (int i = 0; i < OMMAAMDGOFC.Count; i++)
			{
				if (OMMAAMDGOFC.get_Item(i).IFJABGMAMOB(OPADFCOKLIM))
				{
					return true;
				}
			}
			return false;
		}
	}

	public sealed class JPPJGDEMDLF
	{
		public readonly string BJHIGAPDGBP;

		public readonly Vector3 LLNFIDOBHCG;

		public readonly Vector3 OCIPEFDNGOB;

		public readonly Quaternion MBBACMGANGM;

		private readonly Quaternion JADFKIIIKJA;

		internal JPPJGDEMDLF(string IHCHOJFOAAJ, Vector3 OEKBDIEELED, Vector3 MICLJJNHJEA, Quaternion LLKOLAIIBDB)
		{
			BJHIGAPDGBP = IHCHOJFOAAJ;
			LLNFIDOBHCG = OEKBDIEELED;
			OCIPEFDNGOB = MICLJJNHJEA;
			MBBACMGANGM = LLKOLAIIBDB;
			JADFKIIIKJA = Quaternion.Inverse(LLKOLAIIBDB);
		}

		public bool IFJABGMAMOB(Vector3 OPADFCOKLIM)
		{
			Vector3 vector = JADFKIIIKJA * (OPADFCOKLIM - LLNFIDOBHCG);
			Vector3 vector2 = OCIPEFDNGOB * 0.5f;
			if (Mathf.Abs(vector.x) <= vector2.x && Mathf.Abs(vector.y) <= vector2.y)
			{
				return Mathf.Abs(vector.z) <= vector2.z;
			}
			return false;
		}
	}

	public readonly uint GICFPAGICGE;

	public readonly string DMMMCJNEBOB;

	public readonly bool PPHBBFIHKGJ;

	public readonly float CLBJHLMKCFK;

	public readonly float LGLPKNNEANO;

	public readonly List<HABMOKHGEMH> FHEKCGFFFOA = new List<HABMOKHGEMH>();

	public readonly Dictionary<string, HABMOKHGEMH> DDDLDMOAKDO = new Dictionary<string, HABMOKHGEMH>();

	public static bool PFMOKNBCNKK(DarKovPlayerLightingConfig IMJEPJKHLDA, uint LDMFHALCHMD, out DDBHJDGHFGB EEPGILDJNCD, out List<KHPMDILLBII> EKHPKDCJEEC)
	{
		EEPGILDJNCD = null;
		EKHPKDCJEEC = CPLAIBPOMLC.DPDOMOFBFAB(IMJEPJKHLDA, LDMFHALCHMD);
		if (IMJEPJKHLDA == null || !DarKovPlayerLightingConfig.IsSupportedSchemaVersion(IMJEPJKHLDA.schemaVersion) || IMJEPJKHLDA.stageId != LDMFHALCHMD)
		{
			return false;
		}
		EEPGILDJNCD = AAJDMAKJHKF(IMJEPJKHLDA);
		return true;
	}

	private DDBHJDGHFGB(uint PAPNJOHELJJ, string IGCJFEMAFAG, DarKovPlayerLightingShadowSettings ELJLJMIJOHB)
	{
		GICFPAGICGE = PAPNJOHELJJ;
		DMMMCJNEBOB = IGCJFEMAFAG ?? string.Empty;
		PPHBBFIHKGJ = DNIDOBMEHJN(ELJLJMIJOHB?.playerShadowStrength) && DNIDOBMEHJN(ELJLJMIJOHB?.indoorBakedGIShadowStrength);
		CLBJHLMKCFK = (PPHBBFIHKGJ ? ELJLJMIJOHB.playerShadowStrength : 1f);
		LGLPKNNEANO = (PPHBBFIHKGJ ? ELJLJMIJOHB.indoorBakedGIShadowStrength : 0.2f);
	}

	private static bool DNIDOBMEHJN(float? IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH.HasValue && !float.IsNaN(IMBDBDFDNLH.Value) && !float.IsInfinity(IMBDBDFDNLH.Value) && IMBDBDFDNLH.Value >= 0f)
		{
			return IMBDBDFDNLH.Value <= 1f;
		}
		return false;
	}

	public static bool AOIDHLMJAPP(DarKovPlayerLightingConfig IMJEPJKHLDA, string ALLPIJAAKPC, out DDBHJDGHFGB EEPGILDJNCD, out List<KHPMDILLBII> EKHPKDCJEEC)
	{
		EEPGILDJNCD = null;
		EKHPKDCJEEC = CPLAIBPOMLC.PDEGLHNPKNJ(IMJEPJKHLDA, ALLPIJAAKPC);
		if (IMJEPJKHLDA == null || !DarKovPlayerLightingConfig.IsSupportedSchemaVersion(IMJEPJKHLDA.schemaVersion) || !IHICMKFGLID.BBANAEOCGGG(ALLPIJAAKPC, out var _) || !string.Equals(IMJEPJKHLDA.sceneName, ALLPIJAAKPC, StringComparison.Ordinal))
		{
			return false;
		}
		EEPGILDJNCD = AAJDMAKJHKF(IMJEPJKHLDA);
		return true;
	}

	private static Vector3 DABFGEAIMIC(DarKovPlayerLightingFloat3 IMBDBDFDNLH)
	{
		return new Vector3(IMBDBDFDNLH.x, IMBDBDFDNLH.y, IMBDBDFDNLH.z);
	}

	public HABMOKHGEMH NFJGFMHPGCK(Vector3 OPADFCOKLIM, string BEPJLBIHMAF)
	{
		HABMOKHGEMH hABMOKHGEMH = PLJMIAOMFKL(BEPJLBIHMAF);
		if (hABMOKHGEMH != null && hABMOKHGEMH.IFJABGMAMOB(OPADFCOKLIM))
		{
			return hABMOKHGEMH;
		}
		for (int i = 0; i < FHEKCGFFFOA.Count; i++)
		{
			HABMOKHGEMH hABMOKHGEMH2 = FHEKCGFFFOA.get_Item(i);
			if (hABMOKHGEMH2.IFJABGMAMOB(OPADFCOKLIM))
			{
				return hABMOKHGEMH2;
			}
		}
		return null;
	}

	public HABMOKHGEMH PLJMIAOMFKL(string IHCHOJFOAAJ)
	{
		if (string.IsNullOrEmpty(IHCHOJFOAAJ))
		{
			return null;
		}
		DDDLDMOAKDO.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	private static DDBHJDGHFGB AAJDMAKJHKF(DarKovPlayerLightingConfig IMJEPJKHLDA)
	{
		IMJEPJKHLDA.EnsureDefaults();
		DDBHJDGHFGB dDBHJDGHFGB = new DDBHJDGHFGB(IMJEPJKHLDA.stageId, IMJEPJKHLDA.sceneName, IMJEPJKHLDA.shadowSettings);
		for (int i = 0; i < IMJEPJKHLDA.indoorRegions.Count; i++)
		{
			if (CJAMJCMDIHJ(IMJEPJKHLDA.indoorRegions.get_Item(i), out var OFFJPDGKNDL) && !dDBHJDGHFGB.DDDLDMOAKDO.ContainsKey(OFFJPDGKNDL.BJHIGAPDGBP))
			{
				dDBHJDGHFGB.FHEKCGFFFOA.Add(OFFJPDGKNDL);
				dDBHJDGHFGB.DDDLDMOAKDO.Add(OFFJPDGKNDL.BJHIGAPDGBP, OFFJPDGKNDL);
			}
		}
		return dDBHJDGHFGB;
	}

	private static bool CJAMJCMDIHJ(DarKovPlayerLightingRegionConfig IMJEPJKHLDA, out HABMOKHGEMH OFFJPDGKNDL)
	{
		OFFJPDGKNDL = null;
		if (IMJEPJKHLDA == null || string.IsNullOrWhiteSpace(IMJEPJKHLDA.id) || IMJEPJKHLDA.transitionTime < 0f || IMJEPJKHLDA.boxes == null)
		{
			return false;
		}
		List<JPPJGDEMDLF> list = new List<JPPJGDEMDLF>();
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < IMJEPJKHLDA.boxes.Count; i++)
		{
			DarKovPlayerLightingBoxConfig darKovPlayerLightingBoxConfig = IMJEPJKHLDA.boxes.get_Item(i);
			if (darKovPlayerLightingBoxConfig != null && !string.IsNullOrWhiteSpace(darKovPlayerLightingBoxConfig.id) && hashSet.Add(darKovPlayerLightingBoxConfig.id) && !(darKovPlayerLightingBoxConfig.size.x <= 0f) && !(darKovPlayerLightingBoxConfig.size.y <= 0f) && !(darKovPlayerLightingBoxConfig.size.z <= 0f))
			{
				list.Add(new JPPJGDEMDLF(darKovPlayerLightingBoxConfig.id, DABFGEAIMIC(darKovPlayerLightingBoxConfig.center), DABFGEAIMIC(darKovPlayerLightingBoxConfig.size), Quaternion.Euler(DABFGEAIMIC(darKovPlayerLightingBoxConfig.rotationEuler))));
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		OFFJPDGKNDL = new HABMOKHGEMH(IMJEPJKHLDA.id, IMJEPJKHLDA.displayName, IMJEPJKHLDA.transitionTime, list);
		return true;
	}
}
