using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;
using UnityEngine;

public static class KOBEGALEFEO
{
	[Serializable]
	public class ImpactParams
	{
		public bool isRollOverCover;

		public KKKHLGEPPEJ idleMode;

		public bool isPassive;

		public NCNLJOAEJGK source;

		public NCNLJOAEJGK target;

		public StageSide sideFilter;

		public NCNLJOAEJGK selfGrid;

		public uint occupySize;

		public long selfRoleId;

		public ImpactParams()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	public enum JOLLJJFFMLM
	{
		None,
		Cover,
		Role,
		Impassable,
		Fall,
		Abyss
	}

	public enum EMMHKKMHFGC
	{
		Pass,
		NoPass,
		NoStand
	}

	[Serializable]
	public class Result : MHENBDMLMAE
	{
		public uint stopGrid;

		public uint fallGrid;

		public List<EKCFANBOHEA> hitCovers;

		public Vector3 hitPoint;

		public long hitRole;

		public List<long> throughRoles;

		public JOLLJJFFMLM hitType;

		public uint finalGrid
		{
			get
			{
				if (hitType != JOLLJJFFMLM.Fall)
				{
					return stopGrid;
				}
				return fallGrid;
			}
		}

		public Result()
		{
			hitCovers = new List<EKCFANBOHEA>();
			throughRoles = new List<long>();
		}

		public void Clear()
		{
			stopGrid = 0u;
			fallGrid = 0u;
			hitCovers?.Clear();
			hitPoint = Vector3.zero;
			hitRole = 0L;
			throughRoles?.Clear();
			hitType = JOLLJJFFMLM.None;
		}
	}

	[Serializable]
	public class ImpactResult : MHENBDMLMAE, AGJJAJMOEEO, ADBLGNPIBCJ
	{
		public uint StopGrid;

		public uint FallGrid;

		public EKCFANBOHEA HitCover;

		public List<EKCFANBOHEA> HitCovers;

		public long HitRole;

		public List<long> HitRoles;

		public List<long> ThroughRoles;

		public JOLLJJFFMLM HitType;

		public Vector3 Direction;

		public Vector3 HitPoint;

		public uint FinalGrid
		{
			get
			{
				if (HitType != JOLLJJFFMLM.Fall && HitType != JOLLJJFFMLM.Abyss)
				{
					return StopGrid;
				}
				return FallGrid;
			}
		}

		public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
		{
			StopGrid = 0u;
			FallGrid = 0u;
			HNHBCCDGDDP.CNCPCIANMPM<List<EKCFANBOHEA>, EKCFANBOHEA>(HitCovers);
			HitCovers = null;
			HitRole = 0L;
			HNHBCCDGDDP.CNCPCIANMPM<List<long>, long>(HitRoles);
			HitRoles = null;
			HNHBCCDGDDP.CNCPCIANMPM<List<long>, long>(ThroughRoles);
			ThroughRoles = null;
			HitType = JOLLJJFFMLM.None;
			Direction = default;
			HitPoint = default;
		}

		public void Clear()
		{
			StopGrid = 0u;
			FallGrid = 0u;
			HitRole = 0L;
			ThroughRoles?.Clear();
			HitRoles?.Clear();
			HitCovers?.Clear();
			HitType = JOLLJJFFMLM.None;
			Direction = Vector3.forward;
		}

		public PNJFAIFMKJE NCNAGCFOLJH(EEOOCJKKFLF MLJAAIOBKGA)
		{
			return new PNJFAIFMKJE
			{
				JPEMOBGHGEJ = StopGrid,
				PIHMBEGGOHB = FallGrid,
				BJJBPFCEBKP = MLJAAIOBKGA.DCNPFJFDNCK(HitCover),
				CFBAAHGPDAL = MLJAAIOBKGA.JFMHLCOKBOA(HitCovers),
				PEHDAJOKEDD = HitRole,
				KEFAMKELDPF = MLJAAIOBKGA.JFMHLCOKBOA(HitRoles),
				GLKLEFGAELL = MLJAAIOBKGA.JFMHLCOKBOA(ThroughRoles),
				NEOMHGFGIGK = (int)HitType,
				NLNIOFKGBOH = Direction,
				IGNBLLBFLNL = HitPoint
			};
		}

		public ImpactResult()
		{
			ThroughRoles = new List<long>();
			HitRoles = new List<long>();
			HitCovers = new List<EKCFANBOHEA>();
		}

		public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
		{
			KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<PNJFAIFMKJE>(ICHKEFEMKFB), MLJAAIOBKGA);
		}

		public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
		{
			OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
			if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
			{
				MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
				MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, NCNAGCFOLJH(MLJAAIOBKGA));
				MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
			}
		}

		protected void KDDHKNKGMEJ(in PNJFAIFMKJE KCPGEGBHINE, EEOOCJKKFLF MLJAAIOBKGA)
		{
			StopGrid = KCPGEGBHINE.JPEMOBGHGEJ;
			FallGrid = KCPGEGBHINE.PIHMBEGGOHB;
			HitCover = MLJAAIOBKGA.DIIELFEDCEA<EKCFANBOHEA>(KCPGEGBHINE.BJJBPFCEBKP);
			List<EKCFANBOHEA> hitCovers = MLJAAIOBKGA.HMAHCAJJIFG<List<EKCFANBOHEA>, EKCFANBOHEA>(KCPGEGBHINE.CFBAAHGPDAL);
			HitCovers = hitCovers;
			HitRole = KCPGEGBHINE.PEHDAJOKEDD;
			List<long> hitRoles = MLJAAIOBKGA.HMAHCAJJIFG<List<long>, long>(KCPGEGBHINE.KEFAMKELDPF);
			HitRoles = hitRoles;
			List<long> throughRoles = MLJAAIOBKGA.HMAHCAJJIFG<List<long>, long>(KCPGEGBHINE.GLKLEFGAELL);
			ThroughRoles = throughRoles;
			HitType = (JOLLJJFFMLM)KCPGEGBHINE.NEOMHGFGIGK;
			Direction = KCPGEGBHINE.NLNIOFKGBOH;
			HitPoint = KCPGEGBHINE.IGNBLLBFLNL;
		}
	}

	private struct MLOBMBCILLB
	{
		public long FDJILAAJAHE;

		public float EOPLFIIMLDH;
	}

	[Serializable]
	public class Params
	{
		public bool highCover;

		public bool halfCover;

		public bool edgeCover;

		public bool centerCover;

		public int impactForce;

		public fix64 width;

		public int highLandFallOffset;

		public NCNLJOAEJGK source;

		public NCNLJOAEJGK target;

		public StageSide sideFilter;

		public Params()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	public struct PNJFAIFMKJE
	{
		public uint JPEMOBGHGEJ;

		public uint PIHMBEGGOHB;

		public OGLGGHCHOLG BJJBPFCEBKP;

		public OGLGGHCHOLG CFBAAHGPDAL;

		public long PEHDAJOKEDD;

		public OGLGGHCHOLG KEFAMKELDPF;

		public OGLGGHCHOLG GLKLEFGAELL;

		public int NEOMHGFGIGK;

		public Vector3 NLNIOFKGBOH;

		public Vector3 IGNBLLBFLNL;
	}

	[CompilerGenerated]
	private sealed class CKAJEJDIFFM
	{
		public Params collisionParams;

		public int DX;

		public int DY;

		public CKAJEJDIFFM()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		internal int CHHMHBINPKL(NCNLJOAEJGK gridA, NCNLJOAEJGK gridB)
		{
			int num = gridA.HMAFMFPMMAA - collisionParams.source.HMAFMFPMMAA;
			int num2 = gridA.PDJKLHDPGMC - collisionParams.source.PDJKLHDPGMC;
			int num3 = gridB.HMAFMFPMMAA - collisionParams.source.HMAFMFPMMAA;
			int num4 = gridB.PDJKLHDPGMC - collisionParams.source.PDJKLHDPGMC;
			return (num * DX + num2 * DY).CompareTo(num3 * DX + num4 * DY);
		}
	}

	private static List<Vector2Int> ANAEOALPGBO = new List<Vector2Int>
	{
		new Vector2Int(-1, 1),
		new Vector2Int(1, 1),
		new Vector2Int(1, -1),
		new Vector2Int(-1, -1)
	};

	private static List<PHIKKEPADGA> DJOFNLICPGI = new List<PHIKKEPADGA>
	{
		PHIKKEPADGA.eUp,
		PHIKKEPADGA.eRight,
		PHIKKEPADGA.eDown,
		PHIKKEPADGA.eLeft
	};

	[ThreadStatic]
	private static List<Vector3> LCBGNDHAOFC;

	[ThreadStatic]
	private static List<MLOBMBCILLB> FJNFLOBPGLA;

	public static Dictionary<uint, EMMHKKMHFGC> JKAJKLPHBIF = new Dictionary<uint, EMMHKKMHFGC>();

	public static void HGLNIKEDBPL(NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK IEELGIJIDAL, int DAEOFHFNLCE, List<NCNLJOAEJGK> CJGGMGEDAPJ, PJMCJFAEDFP PGBOJOIBNEE)
	{
		int num = IEELGIJIDAL.HMAFMFPMMAA - IMJEPJKHLDA.HMAFMFPMMAA;
		int value = IEELGIJIDAL.PDJKLHDPGMC - IMJEPJKHLDA.PDJKLHDPGMC;
		if (DAEOFHFNLCE == 1)
		{
			int num2 = IMJEPJKHLDA.HMAFMFPMMAA;
			int num3 = IMJEPJKHLDA.PDJKLHDPGMC;
			NCNLJOAEJGK nCNLJOAEJGK = IMJEPJKHLDA;
			num = Math.Sign(num);
			value = Math.Sign(value);
			while (nCNLJOAEJGK.GPNEDNDNELJ != IEELGIJIDAL.GPNEDNDNELJ)
			{
				CJGGMGEDAPJ.Add(nCNLJOAEJGK);
				num2 += num;
				num3 += value;
				if (num2 < PGBOJOIBNEE.OCOKJBLDFFD || num2 > PGBOJOIBNEE.KCEBGBAJOJJ || num3 < PGBOJOIBNEE.BEMNKOPKJAG || num3 > PGBOJOIBNEE.AFLNLPINBHC)
				{
					return;
				}
				nCNLJOAEJGK = PGBOJOIBNEE.KOABAJHAPNJ((ushort)num2, (ushort)num3);
			}
			CJGGMGEDAPJ.Add(IEELGIJIDAL);
		}
		else
		{
			if (DAEOFHFNLCE <= 1)
			{
				return;
			}
			int num4 = (DAEOFHFNLCE - 1) / 2;
			if (num == 0)
			{
				int num5 = Math.Sign(value);
				int num6 = Math.Abs(value) + num4 + 1;
				int num7 = IMJEPJKHLDA.PDJKLHDPGMC;
				for (int i = 0; i < num6; i++)
				{
					for (int j = IMJEPJKHLDA.HMAFMFPMMAA - num4; j <= IMJEPJKHLDA.HMAFMFPMMAA + num4; j++)
					{
						if (j >= PGBOJOIBNEE.OCOKJBLDFFD && j <= PGBOJOIBNEE.KCEBGBAJOJJ && num7 >= PGBOJOIBNEE.BEMNKOPKJAG && num7 <= PGBOJOIBNEE.AFLNLPINBHC)
						{
							CJGGMGEDAPJ.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)j, (ushort)num7));
						}
					}
					num7 += num5;
				}
				return;
			}
			int num8 = Math.Sign(num);
			int num9 = Math.Abs(num) + num4 + 1;
			int num10 = IMJEPJKHLDA.HMAFMFPMMAA;
			for (int k = 0; k < num9; k++)
			{
				for (int l = IMJEPJKHLDA.PDJKLHDPGMC - num4; l <= IMJEPJKHLDA.PDJKLHDPGMC + num4; l++)
				{
					if (num10 >= PGBOJOIBNEE.OCOKJBLDFFD && num10 <= PGBOJOIBNEE.KCEBGBAJOJJ && l >= PGBOJOIBNEE.BEMNKOPKJAG && l <= PGBOJOIBNEE.AFLNLPINBHC)
					{
						CJGGMGEDAPJ.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)num10, (ushort)l));
					}
				}
				num10 += num8;
			}
		}
	}

	public static ImpactResult KEGHGPMDPPJ(INNEPKDCCGK LBAGFFMFJLC, ImpactParams GHFCMFIPHNP, PJMCJFAEDFP PGBOJOIBNEE, HCEJBJJELAC IODBNOAGLBD, OCLKAEDMMAH DBIAIFGFHBD, ImpactResult PLDNADKNAIA = null)
	{
		PLDNADKNAIA = PNCKLKMPFHJ(PLDNADKNAIA);
		NCNLJOAEJGK source = GHFCMFIPHNP.source;
		NCNLJOAEJGK target = GHFCMFIPHNP.target;
		Vector3 vector = target.DNDDFBCEICN - source.DNDDFBCEICN;
		vector.y = 0f;
		vector = vector.normalized;
		PLDNADKNAIA.Direction.x = vector.x;
		PLDNADKNAIA.Direction.y = vector.y;
		PLDNADKNAIA.Direction.z = vector.z;
		if (source.GPNEDNDNELJ == target.GPNEDNDNELJ)
		{
			PLDNADKNAIA.HitType = JOLLJJFFMLM.None;
			PLDNADKNAIA.StopGrid = source.GPNEDNDNELJ;
			return PLDNADKNAIA;
		}
		int num = target.HMAFMFPMMAA - source.HMAFMFPMMAA;
		int num2 = target.PDJKLHDPGMC - source.PDJKLHDPGMC;
		if (num != 0 && num2 != 0)
		{
			throw new Exception($"位移终点不合法，只支持四方向位移，source = {source} target = {target}");
		}
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		HGLNIKEDBPL(source, target, 1, list, PGBOJOIBNEE);
		PHIKKEPADGA pHIKKEPADGA = MCDCBIMBGOG(num, num2);
		PHIKKEPADGA gFPFGILAIAC = MCDCBIMBGOG(-num, -num2);
		PLDNADKNAIA.StopGrid = target.GPNEDNDNELJ;
		int num3 = list.Count - 1;
		PNPHCOMDJDL pNPHCOMDJDL = PNPHCOMDJDL.eMove;
		if (GHFCMFIPHNP.isRollOverCover)
		{
			pNPHCOMDJDL |= PNPHCOMDJDL.eRunOver;
		}
		if (GHFCMFIPHNP.occupySize > 1)
		{
			PLDNADKNAIA = LDLMPMNEKJO(LBAGFFMFJLC, IODBNOAGLBD, PLDNADKNAIA, GHFCMFIPHNP, list, (int)GHFCMFIPHNP.occupySize, PGBOJOIBNEE, pHIKKEPADGA, gFPFGILAIAC, DBIAIFGFHBD, pNPHCOMDJDL);
			global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
			return PLDNADKNAIA;
		}
		if (list.Count > 1 && IODBNOAGLBD.KBIKDFPICMO(list.get_Item(1).GPNEDNDNELJ, pHIKKEPADGA, out var PDDNCBMGJHJ) && !OEOECJDKKGM.MGOIJPMOFMF(PDDNCBMGJHJ.MJKKDIJGFNA, pNPHCOMDJDL))
		{
			PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
			PLDNADKNAIA.HitCover = PDDNCBMGJHJ;
			num3 = 0;
			PLDNADKNAIA.StopGrid = source.GPNEDNDNELJ;
		}
		if (PLDNADKNAIA.HitType == JOLLJJFFMLM.None)
		{
			for (int i = 1; i < list.Count; i++)
			{
				NCNLJOAEJGK aHPBDLGGLLM = list.get_Item(i);
				PLDNADKNAIA = ABDNJIIHLJO(LBAGFFMFJLC, PGBOJOIBNEE, IODBNOAGLBD, PLDNADKNAIA, GHFCMFIPHNP, source, aHPBDLGGLLM, pHIKKEPADGA, gFPFGILAIAC, DBIAIFGFHBD, pNPHCOMDJDL, NFKODNOMJIH: false);
				if (PLDNADKNAIA.HitType != JOLLJJFFMLM.None)
				{
					num3 = i - 1;
					PLDNADKNAIA.StopGrid = list.get_Item(num3).GPNEDNDNELJ;
					break;
				}
			}
		}
		if (PLDNADKNAIA.HitType != JOLLJJFFMLM.Fall && PLDNADKNAIA.HitType != JOLLJJFFMLM.Abyss)
		{
			long num4 = 0L;
			uint num5 = PLDNADKNAIA.StopGrid;
			for (int num6 = num3; num6 >= 0; num6--)
			{
				NCNLJOAEJGK nCNLJOAEJGK = list.get_Item(num6);
				if (num6 == 0)
				{
					num5 = nCNLJOAEJGK.GPNEDNDNELJ;
					break;
				}
				if (DBIAIFGFHBD.BEPLNHDONMN(nCNLJOAEJGK.GPNEDNDNELJ, FJHCEGBHBJM: true))
				{
					num4 = DBIAIFGFHBD.HIHGMJKGBID(nCNLJOAEJGK.GPNEDNDNELJ, FJHCEGBHBJM: true);
					PLDNADKNAIA.ThroughRoles.Remove(num4);
				}
				else
				{
					if (!DBIAIFGFHBD.MFLECJCIEJM(nCNLJOAEJGK.GPNEDNDNELJ, FJHCEGBHBJM: true) && !OEOECJDKKGM.OGFDACPGMLG(IODBNOAGLBD, nCNLJOAEJGK, GHFCMFIPHNP.idleMode, GHFCMFIPHNP.isPassive))
					{
						num5 = nCNLJOAEJGK.GPNEDNDNELJ;
						break;
					}
					num4 = 0L;
				}
			}
			if (num5 != PLDNADKNAIA.StopGrid)
			{
				PLDNADKNAIA.HitCover = null;
				PLDNADKNAIA.StopGrid = num5;
				if (num4 > 0)
				{
					PLDNADKNAIA.HitType = JOLLJJFFMLM.Role;
					PLDNADKNAIA.HitRole = num4;
				}
				else
				{
					PLDNADKNAIA.HitType = JOLLJJFFMLM.Impassable;
				}
			}
		}
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
		if (PLDNADKNAIA.HitRole != 0L)
		{
			PLDNADKNAIA.HitRoles.Add(PLDNADKNAIA.HitRole);
		}
		if (PLDNADKNAIA.HitCover != null)
		{
			PLDNADKNAIA.HitCovers.Add(PLDNADKNAIA.HitCover);
		}
		return PLDNADKNAIA;
	}

	public static EMMHKKMHFGC CJOKCGHBPOE(INNEPKDCCGK LBAGFFMFJLC, HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK AJALEGBMBOO, int DAEOFHFNLCE, PJMCJFAEDFP PGBOJOIBNEE, ImpactResult PLDNADKNAIA, ImpactParams GHFCMFIPHNP, PHIKKEPADGA BOLKHDBFMBJ, PHIKKEPADGA GFPFGILAIAC, OCLKAEDMMAH DBIAIFGFHBD, PNPHCOMDJDL HBBAIIADKGD)
	{
		int num = (DAEOFHFNLCE - 1) / 2;
		int num2 = AJALEGBMBOO.HMAFMFPMMAA - num;
		int num3 = num2 + DAEOFHFNLCE;
		int num4 = AJALEGBMBOO.PDJKLHDPGMC - num;
		int num5 = num4 + DAEOFHFNLCE;
		EMMHKKMHFGC value = EMMHKKMHFGC.Pass;
		EMMHKKMHFGC result = EMMHKKMHFGC.Pass;
		for (ushort num6 = (ushort)num2; num6 < num3; num6++)
		{
			for (ushort num7 = (ushort)num4; num7 < num5; num7++)
			{
				uint num8 = OEOECJDKKGM.OOMJHFMKNCA(num6, num7);
				if (JKAJKLPHBIF.TryGetValue(num8, out value))
				{
					switch (value)
					{
					case EMMHKKMHFGC.NoPass:
						return EMMHKKMHFGC.NoPass;
					case EMMHKKMHFGC.NoStand:
						result = EMMHKKMHFGC.NoStand;
						break;
					}
				}
				else
				{
					if (num6 < PGBOJOIBNEE.OCOKJBLDFFD || num6 > PGBOJOIBNEE.KCEBGBAJOJJ || num7 < PGBOJOIBNEE.BEMNKOPKJAG || num7 > PGBOJOIBNEE.AFLNLPINBHC)
					{
						JKAJKLPHBIF.set_Item(num8, EMMHKKMHFGC.NoPass);
						return EMMHKKMHFGC.NoPass;
					}
					NCNLJOAEJGK aHPBDLGGLLM = PGBOJOIBNEE.EFNOKNLJFLE(num8);
					bool nFKODNOMJIH = (num6 > num2 && num6 < num3 - 1) || (num7 > num4 && num7 < num5 - 1);
					PLDNADKNAIA = ABDNJIIHLJO(LBAGFFMFJLC, PGBOJOIBNEE, IODBNOAGLBD, PLDNADKNAIA, GHFCMFIPHNP, GHFCMFIPHNP.source, aHPBDLGGLLM, BOLKHDBFMBJ, GFPFGILAIAC, DBIAIFGFHBD, HBBAIIADKGD, nFKODNOMJIH);
					value = ((PLDNADKNAIA.HitType == JOLLJJFFMLM.Role || PLDNADKNAIA.HitType == JOLLJJFFMLM.Cover || PLDNADKNAIA.HitType == JOLLJJFFMLM.Impassable) ? EMMHKKMHFGC.NoPass : ((PLDNADKNAIA.HitType == JOLLJJFFMLM.Abyss || PLDNADKNAIA.HitType == JOLLJJFFMLM.Fall || PLDNADKNAIA.ThroughRoles.Count > 0) ? EMMHKKMHFGC.NoStand : EMMHKKMHFGC.Pass));
					JKAJKLPHBIF.set_Item(num8, value);
					switch (value)
					{
					case EMMHKKMHFGC.NoPass:
						return EMMHKKMHFGC.NoPass;
					case EMMHKKMHFGC.NoStand:
						result = EMMHKKMHFGC.NoStand;
						break;
					}
				}
			}
		}
		return result;
	}

	private static bool MHCHCMIEPFB(EKCFANBOHEA KOEGEALHCLK, Params GHFCMFIPHNP)
	{
		if (KOEGEALHCLK.FLCALEBFJAH && !GHFCMFIPHNP.halfCover)
		{
			return false;
		}
		if (KOEGEALHCLK.COOBGELKIEI && !GHFCMFIPHNP.highCover)
		{
			return false;
		}
		return true;
	}

	public static ImpactResult PHMPHJGBCHI(ImpactParams GHFCMFIPHNP, PJMCJFAEDFP PGBOJOIBNEE, HCEJBJJELAC IODBNOAGLBD, OCLKAEDMMAH DBIAIFGFHBD, ImpactResult PLDNADKNAIA = null)
	{
		PLDNADKNAIA = PNCKLKMPFHJ(PLDNADKNAIA);
		NCNLJOAEJGK source = GHFCMFIPHNP.source;
		NCNLJOAEJGK target = GHFCMFIPHNP.target;
		Vector3 vector = target.DNDDFBCEICN - source.DNDDFBCEICN;
		vector.y = 0f;
		vector = vector.normalized;
		PLDNADKNAIA.Direction.x = vector.x;
		PLDNADKNAIA.Direction.y = vector.y;
		PLDNADKNAIA.Direction.z = vector.z;
		if (source.GPNEDNDNELJ == target.GPNEDNDNELJ)
		{
			PLDNADKNAIA.HitType = JOLLJJFFMLM.None;
			PLDNADKNAIA.StopGrid = source.GPNEDNDNELJ;
			return PLDNADKNAIA;
		}
		int num = target.HMAFMFPMMAA - source.HMAFMFPMMAA;
		int num2 = target.PDJKLHDPGMC - source.PDJKLHDPGMC;
		if (num != 0 && num2 != 0)
		{
			throw new Exception($"位移终点不合法，只支持四方向位移，source = {source} target = {target}");
		}
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		HGLNIKEDBPL(source, target, 1, list, PGBOJOIBNEE);
		for (int num3 = list.Count - 1; num3 >= 0; num3--)
		{
			if (num3 == 0)
			{
				PLDNADKNAIA.StopGrid = list.get_Item(num3).GPNEDNDNELJ;
				PLDNADKNAIA = KJFBKFFEHOJ(PGBOJOIBNEE, IODBNOAGLBD, DBIAIFGFHBD, PLDNADKNAIA, list.get_Item(1), source);
				break;
			}
			if (PGBOJOIBNEE.BJLHJLFKMMM(list.get_Item(num3)) && !list.get_Item(num3).LJENIPPOOHC && !IODBNOAGLBD.IELDPCDONIK(list.get_Item(num3).GPNEDNDNELJ) && PGBOJOIBNEE.NDINPIDCIKK(list.get_Item(num3)) && !list.get_Item(num3).AFLEEEPAHJC && ((!DBIAIFGFHBD.MFLECJCIEJM(list.get_Item(num3).GPNEDNDNELJ, FJHCEGBHBJM: true) && !DBIAIFGFHBD.BEPLNHDONMN(list.get_Item(num3).GPNEDNDNELJ, FJHCEGBHBJM: true)) || object.Equals(GHFCMFIPHNP.selfGrid, list.get_Item(num3))) && list.get_Item(num3).HIIPEIBDAAI(source))
			{
				PLDNADKNAIA.StopGrid = list.get_Item(num3).GPNEDNDNELJ;
				if (num3 != list.Count - 1)
				{
					PLDNADKNAIA = KJFBKFFEHOJ(PGBOJOIBNEE, IODBNOAGLBD, DBIAIFGFHBD, PLDNADKNAIA, list.get_Item(num3 + 1), source);
				}
				break;
			}
		}
		return PLDNADKNAIA;
	}

	private static bool FNKMPMKPNMI(float MDLJCPCEJCM, float JNMGEKPDOCF, float DMDHHKAKIGL, float MICLJJNHJEA, Vector3 IMJEPJKHLDA, Vector3 ACCPPFCJFKG, List<Vector3> FMDDONDECMJ, out Vector3 CDDENBGIPKG, out float IDDELLLEMNI)
	{
		float num = MICLJJNHJEA * 0.5f;
		float x = MDLJCPCEJCM - num;
		float x2 = MDLJCPCEJCM + num;
		float y = DMDHHKAKIGL + num;
		float y2 = DMDHHKAKIGL - num;
		Vector2[] array = new Vector2[4]
		{
			new Vector2(x, y2),
			new Vector2(x2, y2),
			new Vector2(x2, y),
			new Vector2(x, y)
		};
		bool[] array2 = new bool[4];
		for (int i = 0; i < 4; i++)
		{
			array2[i] = GLOHNDDICHG.HIOOBCPCLOH(array[i].x, array[i].y, FMDDONDECMJ);
		}
		bool result = false;
		IDDELLLEMNI = float.MaxValue;
		CDDENBGIPKG = Vector3.zero;
		Vector3 CDDENBGIPKG2 = Vector3.zero;
		for (int j = 0; j < 4; j++)
		{
			int num2 = (j + 1) % 4;
			Vector2 vector = array[j];
			Vector2 vector2 = array[num2];
			if (ELJJLIHCMAN(array2[j], array2[num2], vector.x, vector.y, vector2.x, vector2.y, JNMGEKPDOCF, IMJEPJKHLDA, ACCPPFCJFKG, FMDDONDECMJ, out CDDENBGIPKG2, out var IDDELLLEMNI2))
			{
				result = true;
				if (IDDELLLEMNI2 < IDDELLLEMNI)
				{
					IDDELLLEMNI = IDDELLLEMNI2;
					CDDENBGIPKG = CDDENBGIPKG2;
				}
			}
		}
		return result;
	}

	public static ImpactResult LDLMPMNEKJO(INNEPKDCCGK LBAGFFMFJLC, HCEJBJJELAC IODBNOAGLBD, ImpactResult PLDNADKNAIA, ImpactParams GHFCMFIPHNP, List<NCNLJOAEJGK> CJGGMGEDAPJ, int DAEOFHFNLCE, PJMCJFAEDFP PGBOJOIBNEE, PHIKKEPADGA BOLKHDBFMBJ, PHIKKEPADGA GFPFGILAIAC, OCLKAEDMMAH DBIAIFGFHBD, PNPHCOMDJDL HBBAIIADKGD)
	{
		JKAJKLPHBIF.Clear();
		NCNLJOAEJGK source = GHFCMFIPHNP.source;
		NCNLJOAEJGK nCNLJOAEJGK = source;
		int num = 0;
		for (int i = 1; i < CJGGMGEDAPJ.Count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK2 = CJGGMGEDAPJ.get_Item(i);
			switch (CJOKCGHBPOE(LBAGFFMFJLC, IODBNOAGLBD, nCNLJOAEJGK2, DAEOFHFNLCE, PGBOJOIBNEE, PLDNADKNAIA, GHFCMFIPHNP, BOLKHDBFMBJ, GFPFGILAIAC, DBIAIFGFHBD, HBBAIIADKGD))
			{
			case EMMHKKMHFGC.Pass:
				num = i;
				nCNLJOAEJGK = nCNLJOAEJGK2;
				continue;
			default:
				continue;
			case EMMHKKMHFGC.NoPass:
				break;
			}
			break;
		}
		if (PLDNADKNAIA.HitCovers == null)
		{
			PLDNADKNAIA.HitCovers = new List<EKCFANBOHEA>();
		}
		if (PLDNADKNAIA.HitRoles == null)
		{
			PLDNADKNAIA.HitRoles = new List<long>();
		}
		if (num + 1 < CJGGMGEDAPJ.Count)
		{
			NCNLJOAEJGK nCNLJOAEJGK3 = CJGGMGEDAPJ.get_Item(num + 1);
			int num2 = nCNLJOAEJGK3.HMAFMFPMMAA - nCNLJOAEJGK.HMAFMFPMMAA;
			int num3 = nCNLJOAEJGK3.PDJKLHDPGMC - nCNLJOAEJGK.PDJKLHDPGMC;
			int num4 = (DAEOFHFNLCE - 1) / 2;
			int num5 = nCNLJOAEJGK.HMAFMFPMMAA - num4;
			int num6 = num5 + DAEOFHFNLCE;
			int num7 = nCNLJOAEJGK.PDJKLHDPGMC - num4;
			int num8 = num7 + DAEOFHFNLCE;
			for (ushort num9 = (ushort)num5; num9 < num6; num9++)
			{
				for (ushort num10 = (ushort)num7; num10 < num8; num10++)
				{
					int num11 = num9 + num2;
					int num12 = num10 + num3;
					if (num11 < num5 || num11 >= num6 || num12 < num7 || num12 >= num8)
					{
						uint num13 = OEOECJDKKGM.OOMJHFMKNCA((ushort)num11, (ushort)num12);
						if (!JKAJKLPHBIF.TryGetValue(num13, out var value) || value != EMMHKKMHFGC.Pass)
						{
							bool nFKODNOMJIH = (num11 > num5 && num11 < num6 - 1) || (num12 > num7 && num12 < num8 - 1);
							PLDNADKNAIA = ABDNJIIHLJO(LBAGFFMFJLC, PGBOJOIBNEE, IODBNOAGLBD, PLDNADKNAIA, GHFCMFIPHNP, nCNLJOAEJGK, PGBOJOIBNEE.EFNOKNLJFLE(num13), BOLKHDBFMBJ, GFPFGILAIAC, DBIAIFGFHBD, HBBAIIADKGD, nFKODNOMJIH);
							if (PLDNADKNAIA.HitType == JOLLJJFFMLM.Cover)
							{
								PLDNADKNAIA.HitCovers.Add(PLDNADKNAIA.HitCover);
							}
							else if (PLDNADKNAIA.HitType == JOLLJJFFMLM.Role)
							{
								PLDNADKNAIA.HitRoles.Add(PLDNADKNAIA.HitRole);
							}
						}
					}
				}
			}
		}
		PLDNADKNAIA.ThroughRoles.Clear();
		if (num > 0)
		{
			int num14 = (DAEOFHFNLCE - 1) / 2;
			int num15 = Math.Min(source.HMAFMFPMMAA, nCNLJOAEJGK.HMAFMFPMMAA) - num14;
			int num16 = Math.Max(source.HMAFMFPMMAA, nCNLJOAEJGK.HMAFMFPMMAA) - num14 + DAEOFHFNLCE;
			int num17 = Math.Min(source.PDJKLHDPGMC, nCNLJOAEJGK.PDJKLHDPGMC) - num14;
			int num18 = Math.Max(source.PDJKLHDPGMC, nCNLJOAEJGK.PDJKLHDPGMC) - num14 + DAEOFHFNLCE;
			for (ushort num19 = (ushort)num15; num19 < num16; num19++)
			{
				for (ushort num20 = (ushort)num17; num20 < num18; num20++)
				{
					uint aDGAEJOCILH = OEOECJDKKGM.OOMJHFMKNCA(num19, num20);
					if (DBIAIFGFHBD.BEPLNHDONMN(aDGAEJOCILH, FJHCEGBHBJM: true))
					{
						long num21 = DBIAIFGFHBD.HIHGMJKGBID(aDGAEJOCILH, FJHCEGBHBJM: true);
						if (num21 != GHFCMFIPHNP.selfRoleId && !PLDNADKNAIA.ThroughRoles.Contains(num21))
						{
							PLDNADKNAIA.ThroughRoles.Add(num21);
						}
					}
				}
			}
		}
		if (PLDNADKNAIA.HitCovers.Count > 0)
		{
			PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
		}
		else if (PLDNADKNAIA.HitRoles.Count > 0)
		{
			PLDNADKNAIA.HitType = JOLLJJFFMLM.Role;
		}
		PLDNADKNAIA.FallGrid = 0u;
		PLDNADKNAIA.StopGrid = nCNLJOAEJGK.GPNEDNDNELJ;
		return PLDNADKNAIA;
	}

	public static ImpactResult LMNOKPKHPKN(Params GHFCMFIPHNP, PJMCJFAEDFP PGBOJOIBNEE, HCEJBJJELAC IODBNOAGLBD, FAJMCJKBDIM KKOLLPKGODG, OCLKAEDMMAH DBIAIFGFHBD, ImpactResult PLDNADKNAIA = null)
	{
		CKAJEJDIFFM CS_0024_003C_003E8__locals46 = new CKAJEJDIFFM();
		CS_0024_003C_003E8__locals46.collisionParams = GHFCMFIPHNP;
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<NCNLJOAEJGK> list2 = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		if (LCBGNDHAOFC == null)
		{
			LCBGNDHAOFC = new List<Vector3>(4);
		}
		else
		{
			LCBGNDHAOFC.Clear();
		}
		if (FJNFLOBPGLA == null)
		{
			FJNFLOBPGLA = new List<MLOBMBCILLB>();
		}
		else
		{
			FJNFLOBPGLA.Clear();
		}
		PLDNADKNAIA = PNCKLKMPFHJ(PLDNADKNAIA);
		OEOECJDKKGM.NMINEMCPNMM(CS_0024_003C_003E8__locals46.collisionParams.source.DNDDFBCEICN, CS_0024_003C_003E8__locals46.collisionParams.target.DNDDFBCEICN, CS_0024_003C_003E8__locals46.collisionParams.width, PGBOJOIBNEE, list, LCBGNDHAOFC);
		CS_0024_003C_003E8__locals46.DX = CS_0024_003C_003E8__locals46.collisionParams.target.HMAFMFPMMAA - CS_0024_003C_003E8__locals46.collisionParams.source.HMAFMFPMMAA;
		CS_0024_003C_003E8__locals46.DY = CS_0024_003C_003E8__locals46.collisionParams.target.PDJKLHDPGMC - CS_0024_003C_003E8__locals46.collisionParams.source.PDJKLHDPGMC;
		BOEOHOCBNND.BMFMGKKPNFG(list, (NCNLJOAEJGK gridA, NCNLJOAEJGK gridB) =>
		{
			int num7 = gridA.HMAFMFPMMAA - CS_0024_003C_003E8__locals46.collisionParams.source.HMAFMFPMMAA;
			int num8 = gridA.PDJKLHDPGMC - CS_0024_003C_003E8__locals46.collisionParams.source.PDJKLHDPGMC;
			int num9 = gridB.HMAFMFPMMAA - CS_0024_003C_003E8__locals46.collisionParams.source.HMAFMFPMMAA;
			int num10 = gridB.PDJKLHDPGMC - CS_0024_003C_003E8__locals46.collisionParams.source.PDJKLHDPGMC;
			return (num7 * CS_0024_003C_003E8__locals46.DX + num8 * CS_0024_003C_003E8__locals46.DY).CompareTo(num9 * CS_0024_003C_003E8__locals46.DX + num10 * CS_0024_003C_003E8__locals46.DY);
		});
		Vector3 vector = CS_0024_003C_003E8__locals46.collisionParams.target.DNDDFBCEICN - CS_0024_003C_003E8__locals46.collisionParams.source.DNDDFBCEICN;
		vector.y = 0f;
		vector = vector.normalized;
		float num = fix64.KPIDMNAKHIJ(OEOECJDKKGM.LCHIKOHPDMJ);
		float num2 = float.MaxValue;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = list.get_Item(num3);
			Vector3 vector2 = nCNLJOAEJGK.DNDDFBCEICN;
			if ((vector2.x - CS_0024_003C_003E8__locals46.collisionParams.source.DNDDFBCEICN.x) * vector.x + (vector2.z - CS_0024_003C_003E8__locals46.collisionParams.source.DNDDFBCEICN.z) * vector.z - num > num2)
			{
				continue;
			}
			if (nCNLJOAEJGK.PPOPJHJABOH || !PGBOJOIBNEE.BJLHJLFKMMM(nCNLJOAEJGK))
			{
				if (FNKMPMKPNMI(vector2.x, vector2.y, vector2.z, 1.7099999f, CS_0024_003C_003E8__locals46.collisionParams.source.DNDDFBCEICN, vector, LCBGNDHAOFC, out var CDDENBGIPKG, out var IDDELLLEMNI) && IDDELLLEMNI < num2)
				{
					num2 = IDDELLLEMNI;
					PLDNADKNAIA.HitPoint = CDDENBGIPKG;
					PLDNADKNAIA.HitType = JOLLJJFFMLM.Impassable;
				}
				continue;
			}
			if (!nCNLJOAEJGK.HIIPEIBDAAI(CS_0024_003C_003E8__locals46.collisionParams.source))
			{
				if (FNKMPMKPNMI(vector2.x, vector2.y, vector2.z, 1.7099999f, CS_0024_003C_003E8__locals46.collisionParams.source.DNDDFBCEICN, vector, LCBGNDHAOFC, out var CDDENBGIPKG2, out var IDDELLLEMNI2) && IDDELLLEMNI2 < num2)
				{
					num2 = IDDELLLEMNI2;
					PLDNADKNAIA.HitPoint = CDDENBGIPKG2;
					if (CS_0024_003C_003E8__locals46.collisionParams.source.BEKHOLNEJPB)
					{
						PLDNADKNAIA.HitType = JOLLJJFFMLM.Fall;
						continue;
					}
					PLDNADKNAIA.HitCovers.Clear();
					PLDNADKNAIA.HitCovers.Add(IODBNOAGLBD.HEONOLNPPJC(nCNLJOAEJGK.GPNEDNDNELJ, nCNLJOAEJGK.KEDPPBJMCCL));
					PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
				}
				continue;
			}
			if (IODBNOAGLBD.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ))
			{
				if (CS_0024_003C_003E8__locals46.collisionParams.centerCover && IODBNOAGLBD.PNHJJGEINKO(nCNLJOAEJGK.GPNEDNDNELJ, out var PDDNCBMGJHJ) && MHCHCMIEPFB(PDDNCBMGJHJ, CS_0024_003C_003E8__locals46.collisionParams) && FNKMPMKPNMI(vector2.x, vector2.y, vector2.z, 1.7099999f, CS_0024_003C_003E8__locals46.collisionParams.source.DNDDFBCEICN, vector, LCBGNDHAOFC, out var CDDENBGIPKG3, out var IDDELLLEMNI3) && IDDELLLEMNI3 < num2)
				{
					num2 = IDDELLLEMNI3;
					PLDNADKNAIA.HitPoint = CDDENBGIPKG3;
					PLDNADKNAIA.HitCovers.Clear();
					PLDNADKNAIA.HitCovers.Add(PDDNCBMGJHJ);
					PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
				}
				continue;
			}
			bool flag = false;
			if (IODBNOAGLBD.PPPNJMKFDJB(nCNLJOAEJGK.GPNEDNDNELJ) && CS_0024_003C_003E8__locals46.collisionParams.edgeCover)
			{
				for (int num4 = 0; num4 < 4; num4++)
				{
					if (!IODBNOAGLBD.KBIKDFPICMO(nCNLJOAEJGK.GPNEDNDNELJ, DJOFNLICPGI.get_Item(num4), out var PDDNCBMGJHJ2) || PDDNCBMGJHJ2 == null || !nCNLJOAEJGK.HIIPEIBDAAI(fix64.MEKONCAOKFG(PDDNCBMGJHJ2.BEGGJMADLDC.y)) || !CS_0024_003C_003E8__locals46.collisionParams.edgeCover || !MHCHCMIEPFB(PDDNCBMGJHJ2, CS_0024_003C_003E8__locals46.collisionParams))
					{
						continue;
					}
					Vector3 vector3 = nCNLJOAEJGK.DNDDFBCEICN + new Vector3(num * (float)ANAEOALPGBO.get_Item(num4).x, 0f, num * (float)ANAEOALPGBO.get_Item(num4).y);
					int index = (num4 + 1) % 4;
					Vector3 vector4 = nCNLJOAEJGK.DNDDFBCEICN + new Vector3(num * (float)ANAEOALPGBO.get_Item(index).x, 0f, num * (float)ANAEOALPGBO.get_Item(index).y);
					if (ELJJLIHCMAN(vector3.x, vector3.z, vector4.x, vector4.z, vector2.y, CS_0024_003C_003E8__locals46.collisionParams.source.DNDDFBCEICN, vector, LCBGNDHAOFC, out var CDDENBGIPKG4, out var IDDELLLEMNI4) && ((flag && IDDELLLEMNI4 < num2 + 0.001f) || (!flag && IDDELLLEMNI4 < num2)))
					{
						PLDNADKNAIA.HitPoint = CDDENBGIPKG4;
						if (!flag || IDDELLLEMNI4 < num2 - 0.001f)
						{
							flag = true;
							PLDNADKNAIA.HitCovers.Clear();
						}
						num2 = IDDELLLEMNI4;
						PLDNADKNAIA.HitCovers.Add(PDDNCBMGJHJ2);
						PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
					}
				}
			}
			if (nCNLJOAEJGK.GPNEDNDNELJ != CS_0024_003C_003E8__locals46.collisionParams.source.GPNEDNDNELJ && DBIAIFGFHBD.LMGDJNALIML(nCNLJOAEJGK.GPNEDNDNELJ, CS_0024_003C_003E8__locals46.collisionParams.sideFilter, IBCCCKFAFJG: true))
			{
				if (!FNKMPMKPNMI(vector2.x, vector2.y, vector2.z, 1.6199999f, CS_0024_003C_003E8__locals46.collisionParams.source.DNDDFBCEICN, vector, LCBGNDHAOFC, out var CDDENBGIPKG5, out var IDDELLLEMNI5))
				{
					continue;
				}
				long num5 = DBIAIFGFHBD.HIHGMJKGBID(nCNLJOAEJGK.GPNEDNDNELJ, FJHCEGBHBJM: true);
				LLFPNOOFPJE lLFPNOOFPJE = KKOLLPKGODG.DGAMOHFHBEJ(num5);
				if (IDDELLLEMNI5 < num2)
				{
					if (CS_0024_003C_003E8__locals46.collisionParams.impactForce >= lLFPNOOFPJE.OIHOGHDOJED)
					{
						FJNFLOBPGLA.Add(new MLOBMBCILLB
						{
							FDJILAAJAHE = num5,
							EOPLFIIMLDH = IDDELLLEMNI5
						});
					}
					else
					{
						num2 = IDDELLLEMNI5;
						PLDNADKNAIA.HitPoint = CDDENBGIPKG5;
						PLDNADKNAIA.HitType = JOLLJJFFMLM.Role;
						PLDNADKNAIA.HitRole = num5;
					}
				}
			}
			else if (!flag)
			{
				list2.Add(nCNLJOAEJGK);
			}
		}
		for (int num6 = 0; num6 < FJNFLOBPGLA.Count; num6++)
		{
			if (FJNFLOBPGLA.get_Item(num6).EOPLFIIMLDH < num2)
			{
				PLDNADKNAIA.ThroughRoles.Add(FJNFLOBPGLA.get_Item(num6).FDJILAAJAHE);
			}
		}
		if (PLDNADKNAIA.HitType != JOLLJJFFMLM.None)
		{
			if (PLDNADKNAIA.HitType != JOLLJJFFMLM.Cover)
			{
				PLDNADKNAIA.HitCovers.Clear();
			}
			if (PLDNADKNAIA.HitType != JOLLJJFFMLM.Role)
			{
				PLDNADKNAIA.HitRole = 0L;
			}
			if (PLDNADKNAIA.HitType != JOLLJJFFMLM.Fall)
			{
				PLDNADKNAIA.FallGrid = 0u;
			}
			Vector3 aMPIPOKGFDG = PLDNADKNAIA.HitPoint - vector * (num * 0.9f);
			NCNLJOAEJGK nCNLJOAEJGK2 = DLLDIMKPDLO(CS_0024_003C_003E8__locals46.collisionParams.source, PGBOJOIBNEE.HENIFNGPLIL(aMPIPOKGFDG), list2, DBIAIFGFHBD);
			PLDNADKNAIA.StopGrid = nCNLJOAEJGK2.GPNEDNDNELJ;
			if (PLDNADKNAIA.HitType == JOLLJJFFMLM.Fall)
			{
				if (CS_0024_003C_003E8__locals46.collisionParams.highLandFallOffset == 0)
				{
					PLDNADKNAIA.FallGrid = 0u;
					PLDNADKNAIA.HitType = JOLLJJFFMLM.Impassable;
				}
				else
				{
					NCNLJOAEJGK iEELGIJIDAL = CS_0024_003C_003E8__locals46.collisionParams.target;
					if (CS_0024_003C_003E8__locals46.collisionParams.highLandFallOffset > 0)
					{
						iEELGIJIDAL = PGBOJOIBNEE.HENIFNGPLIL(nCNLJOAEJGK2.DNDDFBCEICN + vector * ((float)CS_0024_003C_003E8__locals46.collisionParams.highLandFallOffset * 0.01f));
					}
					iEELGIJIDAL = MGKJJGPIPLO(PGBOJOIBNEE, IODBNOAGLBD, nCNLJOAEJGK2, iEELGIJIDAL, vector, DBIAIFGFHBD);
					if (iEELGIJIDAL != null)
					{
						PLDNADKNAIA.FallGrid = iEELGIJIDAL.GPNEDNDNELJ;
					}
					else
					{
						PLDNADKNAIA.FallGrid = 0u;
						PLDNADKNAIA.HitType = JOLLJJFFMLM.Impassable;
					}
				}
			}
			OFMLDOJIIKK(PLDNADKNAIA, CS_0024_003C_003E8__locals46.collisionParams, KKOLLPKGODG);
			global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
			global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list2);
			return PLDNADKNAIA;
		}
		NCNLJOAEJGK nCNLJOAEJGK3 = DLLDIMKPDLO(CS_0024_003C_003E8__locals46.collisionParams.source, CS_0024_003C_003E8__locals46.collisionParams.target, list2, DBIAIFGFHBD);
		PLDNADKNAIA.StopGrid = nCNLJOAEJGK3.GPNEDNDNELJ;
		OFMLDOJIIKK(PLDNADKNAIA, CS_0024_003C_003E8__locals46.collisionParams, KKOLLPKGODG);
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list2);
		return PLDNADKNAIA;
	}

	private static void OFMLDOJIIKK(ImpactResult PLDNADKNAIA, Params GHFCMFIPHNP, FAJMCJKBDIM ICIFLLIKMHP)
	{
		if (PLDNADKNAIA.HitType == JOLLJJFFMLM.Fall || PLDNADKNAIA.StopGrid == GHFCMFIPHNP.target.GPNEDNDNELJ || PLDNADKNAIA.ThroughRoles.Count <= 0)
		{
			return;
		}
		int num = GHFCMFIPHNP.target.HMAFMFPMMAA - GHFCMFIPHNP.source.HMAFMFPMMAA;
		int num2 = GHFCMFIPHNP.target.PDJKLHDPGMC - GHFCMFIPHNP.source.PDJKLHDPGMC;
		ushort num3 = OEOECJDKKGM.PNLPOAPCPPF(PLDNADKNAIA.StopGrid);
		ushort num4 = OEOECJDKKGM.MGPCLHCKCHA(PLDNADKNAIA.StopGrid);
		int num5 = num3 - GHFCMFIPHNP.source.HMAFMFPMMAA;
		int num6 = num4 - GHFCMFIPHNP.source.PDJKLHDPGMC;
		int num7 = num5 * num + num6 * num2;
		int num8 = int.MaxValue;
		if (PLDNADKNAIA.HitType == JOLLJJFFMLM.Role)
		{
			LLFPNOOFPJE lLFPNOOFPJE = ICIFLLIKMHP.DGAMOHFHBEJ(PLDNADKNAIA.HitRole);
			int num9 = lLFPNOOFPJE.BHHDFGNPJGE.HMAFMFPMMAA - GHFCMFIPHNP.source.HMAFMFPMMAA;
			int num10 = lLFPNOOFPJE.BHHDFGNPJGE.PDJKLHDPGMC - GHFCMFIPHNP.source.PDJKLHDPGMC;
			num8 = num9 * num + num10 * num2;
		}
		for (int num11 = PLDNADKNAIA.ThroughRoles.Count - 1; num11 >= 0; num11--)
		{
			LLFPNOOFPJE lLFPNOOFPJE2 = ICIFLLIKMHP.DGAMOHFHBEJ(PLDNADKNAIA.ThroughRoles.get_Item(num11));
			int num12 = lLFPNOOFPJE2.BHHDFGNPJGE.HMAFMFPMMAA - GHFCMFIPHNP.source.HMAFMFPMMAA;
			int num13 = lLFPNOOFPJE2.BHHDFGNPJGE.PDJKLHDPGMC - GHFCMFIPHNP.source.PDJKLHDPGMC;
			int num14 = num12 * num + num13 * num2;
			if (num14 >= num7)
			{
				if (Math.Abs(lLFPNOOFPJE2.BHHDFGNPJGE.HMAFMFPMMAA - num3) <= 1 && Math.Abs(lLFPNOOFPJE2.BHHDFGNPJGE.PDJKLHDPGMC - num4) <= 1 && num14 < num8)
				{
					num8 = num14;
					PLDNADKNAIA.HitType = JOLLJJFFMLM.Role;
					PLDNADKNAIA.HitCovers.Clear();
					PLDNADKNAIA.HitRole = lLFPNOOFPJE2.GPNEDNDNELJ;
				}
				PLDNADKNAIA.ThroughRoles.RemoveAt(num11);
			}
		}
	}

	private static ImpactResult KJFBKFFEHOJ(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, OCLKAEDMMAH DBIAIFGFHBD, ImpactResult PLDNADKNAIA, NCNLJOAEJGK NBFCCOJHGKC, NCNLJOAEJGK IMJEPJKHLDA)
	{
		EKCFANBOHEA PDDNCBMGJHJ;
		if (DBIAIFGFHBD.BEPLNHDONMN(NBFCCOJHGKC.GPNEDNDNELJ, FJHCEGBHBJM: true))
		{
			PLDNADKNAIA.HitRole = DBIAIFGFHBD.HIHGMJKGBID(NBFCCOJHGKC.GPNEDNDNELJ, FJHCEGBHBJM: true);
			PLDNADKNAIA.HitType = JOLLJJFFMLM.Role;
		}
		else if (IODBNOAGLBD.PNHJJGEINKO(NBFCCOJHGKC.GPNEDNDNELJ, out PDDNCBMGJHJ))
		{
			PLDNADKNAIA.HitCover = PDDNCBMGJHJ;
			PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
		}
		else if (!NBFCCOJHGKC.HIIPEIBDAAI(IMJEPJKHLDA))
		{
			PLDNADKNAIA.HitCover = IODBNOAGLBD.HEONOLNPPJC(NBFCCOJHGKC.GPNEDNDNELJ, NBFCCOJHGKC.KEDPPBJMCCL);
			PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
		}
		else if (!MCFCFONAKIL.BJLHJLFKMMM(NBFCCOJHGKC) || NBFCCOJHGKC.LJENIPPOOHC || DBIAIFGFHBD.MFLECJCIEJM(NBFCCOJHGKC.GPNEDNDNELJ, FJHCEGBHBJM: true))
		{
			PLDNADKNAIA.HitType = JOLLJJFFMLM.Impassable;
		}
		return PLDNADKNAIA;
	}

	public static PHIKKEPADGA MCDCBIMBGOG(int GHPNBMEBIJD, int PKNACLIIGBC)
	{
		if (PKNACLIIGBC > 0)
		{
			return PHIKKEPADGA.eDown;
		}
		if (PKNACLIIGBC < 0)
		{
			return PHIKKEPADGA.eUp;
		}
		if (GHPNBMEBIJD > 0)
		{
			return PHIKKEPADGA.eLeft;
		}
		if (GHPNBMEBIJD < 0)
		{
			return PHIKKEPADGA.eRight;
		}
		throw new Exception($"预期外情况，请确保移动方向是标准四方向！ dx = {GHPNBMEBIJD} dy = {PKNACLIIGBC}");
	}

	public static ImpactResult ABDNJIIHLJO(INNEPKDCCGK LBAGFFMFJLC, PJMCJFAEDFP PGBOJOIBNEE, HCEJBJJELAC IODBNOAGLBD, ImpactResult PLDNADKNAIA, ImpactParams GHFCMFIPHNP, NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK AHPBDLGGLLM, PHIKKEPADGA BOLKHDBFMBJ, PHIKKEPADGA GFPFGILAIAC, OCLKAEDMMAH DBIAIFGFHBD, PNPHCOMDJDL HBBAIIADKGD, bool NFKODNOMJIH)
	{
		PLDNADKNAIA.HitType = JOLLJJFFMLM.None;
		EKCFANBOHEA PDDNCBMGJHJ3;
		EKCFANBOHEA PDDNCBMGJHJ4;
		if (AHPBDLGGLLM.LJENIPPOOHC)
		{
			NCNLJOAEJGK nCNLJOAEJGK = PGBOJOIBNEE.BOGCIJHBKPK(AHPBDLGGLLM, BOLKHDBFMBJ);
			if (nCNLJOAEJGK != null && !nCNLJOAEJGK.LJENIPPOOHC && PLDNADKNAIA.HitType == JOLLJJFFMLM.None && IODBNOAGLBD.KBIKDFPICMO(nCNLJOAEJGK.GPNEDNDNELJ, GFPFGILAIAC, out var PDDNCBMGJHJ) && !OEOECJDKKGM.MGOIJPMOFMF(PDDNCBMGJHJ.MJKKDIJGFNA, HBBAIIADKGD))
			{
				PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
				PLDNADKNAIA.HitCover = PDDNCBMGJHJ;
			}
			if (PLDNADKNAIA.HitType == JOLLJJFFMLM.None)
			{
				PLDNADKNAIA.HitType = JOLLJJFFMLM.Abyss;
				PLDNADKNAIA.FallGrid = AHPBDLGGLLM.GPNEDNDNELJ;
			}
		}
		else if (AHPBDLGGLLM.PPOPJHJABOH || !PGBOJOIBNEE.BJLHJLFKMMM(AHPBDLGGLLM) || (DBIAIFGFHBD.MFLECJCIEJM(AHPBDLGGLLM.GPNEDNDNELJ, FJHCEGBHBJM: true) && !DBIAIFGFHBD.BEPLNHDONMN(AHPBDLGGLLM.GPNEDNDNELJ, FJHCEGBHBJM: true)) || !OEOECJDKKGM.MGOIJPMOFMF(AHPBDLGGLLM.MJKKDIJGFNA, HBBAIIADKGD))
		{
			PLDNADKNAIA.HitType = JOLLJJFFMLM.Impassable;
		}
		else if (!AHPBDLGGLLM.HIIPEIBDAAI(IMJEPJKHLDA))
		{
			if (IMJEPJKHLDA.BEKHOLNEJPB)
			{
				NCNLJOAEJGK nCNLJOAEJGK2 = PGBOJOIBNEE.BOGCIJHBKPK(AHPBDLGGLLM, BOLKHDBFMBJ);
				if (nCNLJOAEJGK2 != null && !AHPBDLGGLLM.HIIPEIBDAAI(nCNLJOAEJGK2) && nCNLJOAEJGK2.BEKHOLNEJPB)
				{
					PHIKKEPADGA jHFANBOIACB = MPMJDLLINMA(BOLKHDBFMBJ);
					if (IODBNOAGLBD.KBIKDFPICMO(nCNLJOAEJGK2.GPNEDNDNELJ, jHFANBOIACB, out var PDDNCBMGJHJ2) && !OEOECJDKKGM.MGOIJPMOFMF(PDDNCBMGJHJ2.MJKKDIJGFNA, HBBAIIADKGD))
					{
						PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
						PLDNADKNAIA.HitCover = PDDNCBMGJHJ2;
					}
					else if (DBIAIFGFHBD.MFLECJCIEJM(AHPBDLGGLLM.GPNEDNDNELJ, FJHCEGBHBJM: true) || IODBNOAGLBD.IELDPCDONIK(AHPBDLGGLLM.GPNEDNDNELJ) || OEOECJDKKGM.OGFDACPGMLG(IODBNOAGLBD, AHPBDLGGLLM, GHFCMFIPHNP.idleMode, GHFCMFIPHNP.isPassive))
					{
						PLDNADKNAIA.HitType = JOLLJJFFMLM.Impassable;
					}
					else
					{
						PLDNADKNAIA.HitType = (AHPBDLGGLLM.LJENIPPOOHC ? JOLLJJFFMLM.Abyss : JOLLJJFFMLM.Fall);
						PLDNADKNAIA.FallGrid = AHPBDLGGLLM.GPNEDNDNELJ;
					}
				}
				else if (DBIAIFGFHBD.MFLECJCIEJM(AHPBDLGGLLM.GPNEDNDNELJ, FJHCEGBHBJM: true) || IODBNOAGLBD.IELDPCDONIK(AHPBDLGGLLM.GPNEDNDNELJ) || OEOECJDKKGM.OGFDACPGMLG(IODBNOAGLBD, AHPBDLGGLLM, GHFCMFIPHNP.idleMode, GHFCMFIPHNP.isPassive))
				{
					PLDNADKNAIA.HitType = JOLLJJFFMLM.Impassable;
				}
				else
				{
					PLDNADKNAIA.HitType = (AHPBDLGGLLM.LJENIPPOOHC ? JOLLJJFFMLM.Abyss : JOLLJJFFMLM.Fall);
					PLDNADKNAIA.FallGrid = AHPBDLGGLLM.GPNEDNDNELJ;
				}
			}
			else
			{
				PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
				PLDNADKNAIA.HitCover = IODBNOAGLBD.HEONOLNPPJC(AHPBDLGGLLM.GPNEDNDNELJ, AHPBDLGGLLM.KEDPPBJMCCL);
			}
		}
		else if (IODBNOAGLBD.PNHJJGEINKO(AHPBDLGGLLM.GPNEDNDNELJ, out PDDNCBMGJHJ3))
		{
			if (!OEOECJDKKGM.MGOIJPMOFMF(PDDNCBMGJHJ3.MJKKDIJGFNA, PNPHCOMDJDL.eMove))
			{
				PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
				PLDNADKNAIA.HitCover = PDDNCBMGJHJ3;
			}
		}
		else if (IODBNOAGLBD.KBIKDFPICMO(AHPBDLGGLLM.GPNEDNDNELJ, BOLKHDBFMBJ, out PDDNCBMGJHJ4))
		{
			if (!OEOECJDKKGM.MGOIJPMOFMF(PDDNCBMGJHJ4.MJKKDIJGFNA, HBBAIIADKGD))
			{
				PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
				PLDNADKNAIA.HitCover = PDDNCBMGJHJ4;
			}
		}
		else if (NFKODNOMJIH)
		{
			List<EKCFANBOHEA> list = new List<EKCFANBOHEA>();
			IODBNOAGLBD.NOALNHBLECI(AHPBDLGGLLM.GPNEDNDNELJ, list);
			if (list.Count > 0)
			{
				PLDNADKNAIA.HitType = JOLLJJFFMLM.Cover;
				PLDNADKNAIA.HitCover = list.get_Item(0);
			}
		}
		if (PLDNADKNAIA.HitType == JOLLJJFFMLM.None && DBIAIFGFHBD.BEPLNHDONMN(AHPBDLGGLLM.GPNEDNDNELJ, FJHCEGBHBJM: true))
		{
			long num = DBIAIFGFHBD.HIHGMJKGBID(AHPBDLGGLLM.GPNEDNDNELJ, FJHCEGBHBJM: true);
			FHFLFCAJMLJ fHFLFCAJMLJ = LBAGFFMFJLC.NKGFNBPBCGI<FHFLFCAJMLJ>();
			JGLEJONPJJG jGLEJONPJJG;
			if (num != GHFCMFIPHNP.selfRoleId && num != 0L && (fHFLFCAJMLJ == null || ((jGLEJONPJJG = fHFLFCAJMLJ.KAGCIGNCNAO(AHPBDLGGLLM)) != null && jGLEJONPJJG.ABNKINHJJGO)))
			{
				if (DBIAIFGFHBD.LMGDJNALIML(AHPBDLGGLLM.GPNEDNDNELJ, GHFCMFIPHNP.sideFilter, IBCCCKFAFJG: true))
				{
					PLDNADKNAIA.HitType = JOLLJJFFMLM.Role;
					PLDNADKNAIA.HitRole = num;
				}
				else
				{
					PLDNADKNAIA.ThroughRoles.Add(num);
				}
			}
		}
		return PLDNADKNAIA;
	}

	private static NCNLJOAEJGK DLLDIMKPDLO(NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK EGOOMCHELHO, List<NCNLJOAEJGK> FOLEGEMAMIN, OCLKAEDMMAH OLHBNJPIPKA)
	{
		if (EGOOMCHELHO.GPNEDNDNELJ != IMJEPJKHLDA.GPNEDNDNELJ && OLHBNJPIPKA.BEPLNHDONMN(EGOOMCHELHO.GPNEDNDNELJ, FJHCEGBHBJM: true))
		{
			int num = EGOOMCHELHO.HMAFMFPMMAA - IMJEPJKHLDA.HMAFMFPMMAA;
			int num2 = EGOOMCHELHO.PDJKLHDPGMC - IMJEPJKHLDA.PDJKLHDPGMC;
			int num3 = num * num + num2 * num2;
			for (int num4 = FOLEGEMAMIN.Count - 1; num4 >= 0; num4--)
			{
				int num5 = FOLEGEMAMIN.get_Item(num4).HMAFMFPMMAA - IMJEPJKHLDA.HMAFMFPMMAA;
				int num6 = FOLEGEMAMIN.get_Item(num4).PDJKLHDPGMC - IMJEPJKHLDA.PDJKLHDPGMC;
				if (num5 * num + num6 * num2 < num3)
				{
					EGOOMCHELHO = FOLEGEMAMIN.get_Item(num4);
					if (EGOOMCHELHO.GPNEDNDNELJ == IMJEPJKHLDA.GPNEDNDNELJ || !OLHBNJPIPKA.BEPLNHDONMN(EGOOMCHELHO.GPNEDNDNELJ, FJHCEGBHBJM: true))
					{
						break;
					}
				}
			}
		}
		return EGOOMCHELHO;
	}

	private static PHIKKEPADGA MPMJDLLINMA(PHIKKEPADGA LLHCLCEKFBD)
	{
		return LLHCLCEKFBD switch
		{
			PHIKKEPADGA.eDown => PHIKKEPADGA.eUp, 
			PHIKKEPADGA.eUp => PHIKKEPADGA.eDown, 
			PHIKKEPADGA.eRight => PHIKKEPADGA.eLeft, 
			PHIKKEPADGA.eLeft => PHIKKEPADGA.eRight, 
			_ => throw new Exception("预期外情况，请确保移动方向是标准四方向！"), 
		};
	}

	private static bool ELJJLIHCMAN(float FDNNDMIBFEN, float KAAJHBCMAIJ, float ENDCMANJNKK, float EHCJNBHAIKF, float JNMGEKPDOCF, Vector3 IMJEPJKHLDA, Vector3 ACCPPFCJFKG, List<Vector3> FMDDONDECMJ, out Vector3 CDDENBGIPKG, out float IDDELLLEMNI)
	{
		bool dKJAFIMDMJJ = GLOHNDDICHG.HIOOBCPCLOH(FDNNDMIBFEN, KAAJHBCMAIJ, FMDDONDECMJ);
		bool jPBKFJGOIKG = GLOHNDDICHG.HIOOBCPCLOH(ENDCMANJNKK, EHCJNBHAIKF, FMDDONDECMJ);
		return ELJJLIHCMAN(dKJAFIMDMJJ, jPBKFJGOIKG, FDNNDMIBFEN, KAAJHBCMAIJ, ENDCMANJNKK, EHCJNBHAIKF, JNMGEKPDOCF, IMJEPJKHLDA, ACCPPFCJFKG, FMDDONDECMJ, out CDDENBGIPKG, out IDDELLLEMNI);
	}

	private static NCNLJOAEJGK MGKJJGPIPLO(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK IEELGIJIDAL, Vector3 ACCPPFCJFKG, OCLKAEDMMAH OLHBNJPIPKA)
	{
		if (!IEELGIJIDAL.BEKHOLNEJPB && !IODBNOAGLBD.IELDPCDONIK(IEELGIJIDAL.GPNEDNDNELJ) && !IEELGIJIDAL.PPOPJHJABOH && MCFCFONAKIL.BJLHJLFKMMM(IEELGIJIDAL) && !OLHBNJPIPKA.BEPLNHDONMN(IEELGIJIDAL.GPNEDNDNELJ, FJHCEGBHBJM: true))
		{
			return IEELGIJIDAL;
		}
		float num = 360f;
		NCNLJOAEJGK result = null;
		for (int i = 0; i < 8; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.BOGCIJHBKPK(IEELGIJIDAL, (BCMOLLNFFII)i);
			if (nCNLJOAEJGK != null && !nCNLJOAEJGK.BEKHOLNEJPB && !IODBNOAGLBD.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ) && !nCNLJOAEJGK.PPOPJHJABOH && MCFCFONAKIL.BJLHJLFKMMM(nCNLJOAEJGK) && !OLHBNJPIPKA.BEPLNHDONMN(nCNLJOAEJGK.GPNEDNDNELJ, FJHCEGBHBJM: true))
			{
				float num2 = GLOHNDDICHG.LCLBDHIFHHC(nCNLJOAEJGK.DNDDFBCEICN - CONEILLICCH.DNDDFBCEICN, ACCPPFCJFKG);
				if (num2 < num)
				{
					num = num2;
					result = nCNLJOAEJGK;
				}
			}
		}
		return result;
	}

	private static bool ELJJLIHCMAN(bool DKJAFIMDMJJ, bool JPBKFJGOIKG, float FDNNDMIBFEN, float KAAJHBCMAIJ, float ENDCMANJNKK, float EHCJNBHAIKF, float JNMGEKPDOCF, Vector3 IMJEPJKHLDA, Vector3 ACCPPFCJFKG, List<Vector3> FMDDONDECMJ, out Vector3 CDDENBGIPKG, out float IDDELLLEMNI)
	{
		if (DKJAFIMDMJJ & JPBKFJGOIKG)
		{
			float num = (FDNNDMIBFEN - IMJEPJKHLDA.x) * ACCPPFCJFKG.x + (KAAJHBCMAIJ - IMJEPJKHLDA.z) * ACCPPFCJFKG.z;
			float num2 = (ENDCMANJNKK - IMJEPJKHLDA.x) * ACCPPFCJFKG.x + (EHCJNBHAIKF - IMJEPJKHLDA.z) * ACCPPFCJFKG.z;
			CDDENBGIPKG = ((num < num2) ? new Vector3(FDNNDMIBFEN, JNMGEKPDOCF, KAAJHBCMAIJ) : new Vector3(ENDCMANJNKK, JNMGEKPDOCF, EHCJNBHAIKF));
			IDDELLLEMNI = ((num < num2) ? num : num2);
		}
		else
		{
			if (!DKJAFIMDMJJ && !JPBKFJGOIKG)
			{
				bool flag = false;
				IDDELLLEMNI = float.MaxValue;
				CDDENBGIPKG = Vector3.zero;
				for (int i = 0; i < FMDDONDECMJ.Count; i++)
				{
					Vector3 vector = FMDDONDECMJ.get_Item(i);
					Vector3 vector2 = FMDDONDECMJ.get_Item((i + 1) % FMDDONDECMJ.Count);
					if (GLOHNDDICHG.AODNPKIPGDK(FDNNDMIBFEN, KAAJHBCMAIJ, ENDCMANJNKK, EHCJNBHAIKF, vector.x, vector.z, vector2.x, vector2.z))
					{
						GLOHNDDICHG.EMPIEKOHGIH(FDNNDMIBFEN, KAAJHBCMAIJ, ENDCMANJNKK, EHCJNBHAIKF, vector.x, vector.z, vector2.x, vector2.z, out var MDLJCPCEJCM, out var JNMGEKPDOCF2);
						float num3 = (MDLJCPCEJCM - IMJEPJKHLDA.x) * ACCPPFCJFKG.x + (JNMGEKPDOCF2 - IMJEPJKHLDA.z) * ACCPPFCJFKG.z;
						if (!flag || num3 < IDDELLLEMNI)
						{
							CDDENBGIPKG = new Vector3(MDLJCPCEJCM, JNMGEKPDOCF, JNMGEKPDOCF2);
							IDDELLLEMNI = num3;
							flag = true;
						}
					}
				}
				return flag;
			}
			IDDELLLEMNI = 0f;
			CDDENBGIPKG = Vector3.zero;
			for (int j = 0; j < FMDDONDECMJ.Count; j++)
			{
				Vector3 vector3 = FMDDONDECMJ.get_Item(j);
				Vector3 vector4 = FMDDONDECMJ.get_Item((j + 1) % FMDDONDECMJ.Count);
				if (GLOHNDDICHG.AODNPKIPGDK(FDNNDMIBFEN, KAAJHBCMAIJ, ENDCMANJNKK, EHCJNBHAIKF, vector3.x, vector3.z, vector4.x, vector4.z))
				{
					GLOHNDDICHG.EMPIEKOHGIH(FDNNDMIBFEN, KAAJHBCMAIJ, ENDCMANJNKK, EHCJNBHAIKF, vector3.x, vector3.z, vector4.x, vector4.z, out var MDLJCPCEJCM2, out var JNMGEKPDOCF3);
					IDDELLLEMNI = (MDLJCPCEJCM2 - IMJEPJKHLDA.x) * ACCPPFCJFKG.x + (JNMGEKPDOCF3 - IMJEPJKHLDA.z) * ACCPPFCJFKG.z;
					CDDENBGIPKG = new Vector3(MDLJCPCEJCM2, JNMGEKPDOCF, JNMGEKPDOCF3);
					break;
				}
			}
			if (DKJAFIMDMJJ)
			{
				float num4 = (FDNNDMIBFEN - IMJEPJKHLDA.x) * ACCPPFCJFKG.x + (KAAJHBCMAIJ - IMJEPJKHLDA.z) * ACCPPFCJFKG.z;
				if (num4 < IDDELLLEMNI)
				{
					IDDELLLEMNI = num4;
					CDDENBGIPKG = new Vector3(FDNNDMIBFEN, JNMGEKPDOCF, KAAJHBCMAIJ);
				}
			}
			else
			{
				float num5 = (ENDCMANJNKK - IMJEPJKHLDA.x) * ACCPPFCJFKG.x + (EHCJNBHAIKF - IMJEPJKHLDA.z) * ACCPPFCJFKG.z;
				if (num5 < IDDELLLEMNI)
				{
					IDDELLLEMNI = num5;
					CDDENBGIPKG = new Vector3(ENDCMANJNKK, JNMGEKPDOCF, EHCJNBHAIKF);
				}
			}
		}
		return true;
	}

	private static ImpactResult PNCKLKMPFHJ(ImpactResult PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			PLDNADKNAIA = global::CBJBMMNFNCJ<ImpactResult>.BPNNBLKPKGL();
		}
		PLDNADKNAIA.HitCovers?.Clear();
		PLDNADKNAIA.StopGrid = 0u;
		PLDNADKNAIA.FallGrid = 0u;
		PLDNADKNAIA.ThroughRoles?.Clear();
		PLDNADKNAIA.HitType = JOLLJJFFMLM.None;
		return PLDNADKNAIA;
	}
}
