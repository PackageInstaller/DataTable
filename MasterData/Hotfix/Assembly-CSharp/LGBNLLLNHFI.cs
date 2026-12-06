using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class LGBNLLLNHFI
{
	[CompilerGenerated]
	private sealed class BBIDELGLNMC
	{
		public LGBNLLLNHFI _003C_003E4__this;

		public (float centerRow, float centerCol) center;

		public List<(int row, int col)> rotatedCoords;

		internal (int row, int col) AMFKCOIMHPF((int row, int col) coord)
		{
			return _003C_003E4__this.HGMLKBGHPCC(coord, rotatedCoords);
		}

		internal int LDMODBFDMND((int row, int col) coord)
		{
			return _003C_003E4__this.IFIPECFHLFD(coord.row, coord.col);
		}

		internal (int row, int col) BMMPIIIPPEN((float row, float col) coord)
		{
			return _003C_003E4__this.MIENFBMLHIK(coord, center);
		}

		public BBIDELGLNMC()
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

	private int FAMOEBKFMIF;

	private int EIHNINPMFAJ;

	private Func<int, EPFKIBBIEGH> OBNHGHEIHDD;

	private List<int> NMAIJODLEMA = new List<int>();

	private bool DOLMABEEMJH(float MBGNAOPMGKG, float IJJOKMHFOKD)
	{
		if (MBGNAOPMGKG >= 0f && MBGNAOPMGKG < (float)EIHNINPMFAJ && IJJOKMHFOKD >= 0f)
		{
			return IJJOKMHFOKD < (float)FAMOEBKFMIF;
		}
		return false;
	}

	public List<int> OIIKNIOCOEI(Vector2 HAACCAHJKFH, uint HMOOJCDFDGD, uint KFMMJOPGGOG, bool MGMDEMPIMOJ)
	{
		NMAIJODLEMA.Clear();
		uint num = ((KFMMJOPGGOG > HMOOJCDFDGD) ? ((KFMMJOPGGOG - HMOOJCDFDGD) * 2 + HMOOJCDFDGD) : HMOOJCDFDGD);
		float num2 = HAACCAHJKFH.x - (float)KFMMJOPGGOG;
		float num3 = HAACCAHJKFH.y - (float)(KFMMJOPGGOG - HMOOJCDFDGD);
		float num4 = num2 + (float)num - 1f;
		float num5 = num3 + (float)KFMMJOPGGOG - 1f;
		if (num2 < 0f)
		{
			return NMAIJODLEMA;
		}
		num2 = ((num2 < 0f) ? 0f : num2);
		num4 = ((num4 > (float)FAMOEBKFMIF) ? ((float)FAMOEBKFMIF) : num4);
		for (int i = (int)num2; (float)i <= num4; i++)
		{
			for (int j = (int)num3; (float)j <= num5; j++)
			{
				NMAIJODLEMA.Add(i * FAMOEBKFMIF + j);
			}
		}
		return FONCGEAMOCC(NMAIJODLEMA, (int)KFMMJOPGGOG, (int)KFMMJOPGGOG, MGMDEMPIMOJ);
	}

	private (int row, int col) MIENFBMLHIK((float row, float col) PLBJLNMMDCI, (float centerRow, float centerCol) OEKBDIEELED)
	{
		float num = PLBJLNMMDCI.row - OEKBDIEELED.centerRow;
		float num2 = PLBJLNMMDCI.col - OEKBDIEELED.centerCol;
		float num3 = 0f - num;
		return (row: (int)(OEKBDIEELED.centerRow + num2), col: (int)(OEKBDIEELED.centerCol + num3));
	}

	public List<int> FONCGEAMOCC(List<int> DOMAFIKEMKM, int KFMMJOPGGOG, int FPCGIAKOFJF, bool MGMDEMPIMOJ)
	{
		Vector2? vector = DEFNENEACHG(DOMAFIKEMKM, KFMMJOPGGOG, FPCGIAKOFJF, MGMDEMPIMOJ);
		NMAIJODLEMA.Clear();
		if (vector.HasValue)
		{
			for (int i = (int)vector.Value.x; (float)i < vector.Value.x + (float)FPCGIAKOFJF; i++)
			{
				for (int j = (int)vector.Value.y; (float)j < vector.Value.y + (float)KFMMJOPGGOG; j++)
				{
					NMAIJODLEMA.Add(i * FAMOEBKFMIF + j);
				}
			}
		}
		return NMAIJODLEMA;
	}

	public List<int> PGMNLMEMBFG(List<int> FEMDLAHICEI, uint FGCMPAFPBJP, uint KLCPEBDGJAM)
	{
		BBIDELGLNMC CS_0024_003C_003E8__locals10 = new BBIDELGLNMC();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		if (FEMDLAHICEI == null || FEMDLAHICEI.Count == 0)
		{
			return new List<int>();
		}
		(float, float, float, float, float, float) tuple = JMKJHJCJLAO(FEMDLAHICEI);
		CS_0024_003C_003E8__locals10.center = (centerRow: tuple.Item5, centerCol: tuple.Item6);
		if (FGCMPAFPBJP % 2 != KLCPEBDGJAM % 2)
		{
			CS_0024_003C_003E8__locals10.center = (centerRow: (int)tuple.Item5, centerCol: (int)tuple.Item6);
		}
		CS_0024_003C_003E8__locals10.rotatedCoords = (from coord in FEMDLAHICEI.Select(GGDELJDCGHH)
			select CS_0024_003C_003E8__locals10._003C_003E4__this.MIENFBMLHIK(coord, CS_0024_003C_003E8__locals10.center)).ToList();
		return (from x in (from coord in CS_0024_003C_003E8__locals10.rotatedCoords.Select(((int row, int col) coord) => CS_0024_003C_003E8__locals10._003C_003E4__this.HGMLKBGHPCC(coord, CS_0024_003C_003E8__locals10.rotatedCoords)).ToList()
				select CS_0024_003C_003E8__locals10._003C_003E4__this.IFIPECFHLFD(coord.row, coord.col)).Distinct()
			orderby x
			select x).ToList();
	}

	public List<int> KABMBGDPIAA(Vector2 HAACCAHJKFH, uint HMOOJCDFDGD, uint KFMMJOPGGOG, bool MGMDEMPIMOJ)
	{
		NMAIJODLEMA.Clear();
		uint num = ((KFMMJOPGGOG > HMOOJCDFDGD) ? ((KFMMJOPGGOG - HMOOJCDFDGD) * 2 + HMOOJCDFDGD) : HMOOJCDFDGD);
		float num2 = HAACCAHJKFH.x + (float)KFMMJOPGGOG;
		float num3 = HAACCAHJKFH.y + (float)(KFMMJOPGGOG - HMOOJCDFDGD);
		float num4 = num2 + (float)num - 1f;
		float num5 = num3 + (float)KFMMJOPGGOG - 1f;
		if (num2 > (float)EIHNINPMFAJ)
		{
			return NMAIJODLEMA;
		}
		num2 = ((num2 < 0f) ? 0f : num2);
		num4 = ((num4 > (float)FAMOEBKFMIF) ? ((float)FAMOEBKFMIF) : num4);
		for (int i = (int)num2; (float)i <= num4; i++)
		{
			for (int j = (int)num3; (float)j <= num5; j++)
			{
				NMAIJODLEMA.Add(i * FAMOEBKFMIF + j);
			}
		}
		return FONCGEAMOCC(NMAIJODLEMA, (int)KFMMJOPGGOG, (int)KFMMJOPGGOG, MGMDEMPIMOJ);
	}

	private (int row, int col) HGMLKBGHPCC((int row, int col) PLBJLNMMDCI, List<(int row, int col)> ABJHBIBLMIH)
	{
		if (ABJHBIBLMIH.All(((int row, int col) PDHMIFOADMN) => DOLMABEEMJH(PDHMIFOADMN.row, PDHMIFOADMN.col)))
		{
			return PLBJLNMMDCI;
		}
		int num = ABJHBIBLMIH.Min(((int row, int col) p) => p.row);
		int num2 = ABJHBIBLMIH.Max(((int row, int col) p) => p.row);
		int num3 = ABJHBIBLMIH.Min(((int row, int col) p) => p.col);
		int num4 = ABJHBIBLMIH.Max(((int row, int col) p) => p.col);
		int num5 = 0;
		int num6 = 0;
		if (num < 0)
		{
			num5 = -num;
		}
		else if (num2 >= EIHNINPMFAJ)
		{
			num5 = EIHNINPMFAJ - 1 - num2;
		}
		if (num3 < 0)
		{
			num6 = -num3;
		}
		else if (num4 >= FAMOEBKFMIF)
		{
			num6 = FAMOEBKFMIF - 1 - num4;
		}
		return (row: PLBJLNMMDCI.row + num5, col: PLBJLNMMDCI.col + num6);
	}

	private int IFIPECFHLFD(float MBGNAOPMGKG, float IJJOKMHFOKD)
	{
		return (int)(MBGNAOPMGKG * (float)FAMOEBKFMIF + IJJOKMHFOKD);
	}

	private (float row, float col) GGDELJDCGHH(int JFDBEBMJNEE)
	{
		return (row: JFDBEBMJNEE / FAMOEBKFMIF, col: JFDBEBMJNEE % FAMOEBKFMIF);
	}

	public List<int> AFBNDPFANGP(Vector2 HAACCAHJKFH, uint HMOOJCDFDGD, uint KFMMJOPGGOG, bool MGMDEMPIMOJ)
	{
		NMAIJODLEMA.Clear();
		uint num = ((KFMMJOPGGOG > HMOOJCDFDGD) ? ((KFMMJOPGGOG - HMOOJCDFDGD) * 2 + HMOOJCDFDGD) : HMOOJCDFDGD);
		float num2 = HAACCAHJKFH.x - (float)(KFMMJOPGGOG - HMOOJCDFDGD);
		float num3 = HAACCAHJKFH.y - (float)HMOOJCDFDGD;
		float num4 = num2 + (float)KFMMJOPGGOG - 1f;
		float num5 = num3 + (float)num - 1f;
		if (num3 < 0f)
		{
			return NMAIJODLEMA;
		}
		num3 = ((num3 < 0f) ? 0f : num3);
		num5 = ((num5 > (float)FAMOEBKFMIF) ? ((float)FAMOEBKFMIF) : num5);
		for (int i = (int)num2; (float)i <= num4; i++)
		{
			for (int j = (int)num3; (float)j <= num5; j++)
			{
				NMAIJODLEMA.Add(i * FAMOEBKFMIF + j);
			}
		}
		return FONCGEAMOCC(NMAIJODLEMA, (int)KFMMJOPGGOG, (int)KFMMJOPGGOG, MGMDEMPIMOJ);
	}

	public List<int> GDPIANMOMPL(Vector2 HAACCAHJKFH, uint HMOOJCDFDGD, uint KFMMJOPGGOG, bool MGMDEMPIMOJ)
	{
		NMAIJODLEMA.Clear();
		uint num = ((KFMMJOPGGOG > HMOOJCDFDGD) ? ((KFMMJOPGGOG - HMOOJCDFDGD) * 2 + HMOOJCDFDGD) : HMOOJCDFDGD);
		float num2 = HAACCAHJKFH.x - (float)(KFMMJOPGGOG - HMOOJCDFDGD);
		float num3 = HAACCAHJKFH.y + (float)KFMMJOPGGOG;
		float num4 = num2 + (float)KFMMJOPGGOG - 1f;
		float num5 = num3 + (float)num - 1f;
		if (num3 > (float)FAMOEBKFMIF)
		{
			return NMAIJODLEMA;
		}
		num3 = ((num3 < 0f) ? 0f : num3);
		num5 = ((num5 > (float)FAMOEBKFMIF) ? ((float)FAMOEBKFMIF) : num5);
		for (int i = (int)num2; (float)i <= num4; i++)
		{
			for (int j = (int)num3; (float)j <= num5; j++)
			{
				NMAIJODLEMA.Add(i * FAMOEBKFMIF + j);
			}
		}
		return FONCGEAMOCC(NMAIJODLEMA, (int)KFMMJOPGGOG, (int)KFMMJOPGGOG, MGMDEMPIMOJ);
	}

	private Vector2? DEFNENEACHG(List<int> CJGGMGEDAPJ, int FGCMPAFPBJP, int KLCPEBDGJAM, bool MGMDEMPIMOJ)
	{
		if (CJGGMGEDAPJ.Count == 0)
		{
			return null;
		}
		int num = CJGGMGEDAPJ.First();
		int num2 = CJGGMGEDAPJ.Last();
		Vector2 vector = new Vector2(num / FAMOEBKFMIF, num % FAMOEBKFMIF);
		Vector2 vector2 = new Vector2(num2 / FAMOEBKFMIF, num2 % FAMOEBKFMIF);
		int num3 = (int)vector.x;
		int num4 = (int)vector.y;
		int num5 = (int)vector2.x;
		int num6 = (int)vector2.y;
		if (num3 < 0 || num4 < 0 || num5 >= EIHNINPMFAJ || num6 >= FAMOEBKFMIF || num3 > num5 || num4 > num6 || FGCMPAFPBJP <= 0 || KLCPEBDGJAM <= 0 || FGCMPAFPBJP > num6 - num4 + 1 || KLCPEBDGJAM > num5 - num3 + 1)
		{
			return null;
		}
		int num7 = num5 - KLCPEBDGJAM + 1;
		int num8 = num6 - FGCMPAFPBJP + 1;
		for (int i = num3; i <= num7; i++)
		{
			for (int j = num4; j <= num8; j++)
			{
				if (MGMDEMPIMOJ || BFFMLMGDPFB(i, j, KLCPEBDGJAM, FGCMPAFPBJP))
				{
					return new Vector2(i, j);
				}
			}
		}
		return null;
	}

	private (float minRow, float maxRow, float minCol, float maxCol, float centerRow, float centerCol) JMKJHJCJLAO(List<int> FFGKAHJEJMD)
	{
		List<(float row, float col)> source = FFGKAHJEJMD.Select(GGDELJDCGHH).ToList();
		float num = source.Min(((float row, float col) c) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloc 124 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		float num2 = source.Max(((float row, float col) c) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloc 124 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		float num3 = source.Min(((float row, float col) c) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloca 124 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		float num4 = source.Max(((float row, float col) c) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloca 124 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		float item = (num + num2) / 2f;
		float item2 = (num3 + num4) / 2f;
		return (minRow: num, maxRow: num2, minCol: num3, maxCol: num4, centerRow: item, centerCol: item2);
	}

	private bool BFFMLMGDPFB(int KHBJPMGNHOC, int LGDGJGJDDOA, int FGCMPAFPBJP, int KLCPEBDGJAM)
	{
		for (int i = KHBJPMGNHOC; i < KHBJPMGNHOC + FGCMPAFPBJP; i++)
		{
			for (int j = LGDGJGJDDOA; j < LGDGJGJDDOA + KLCPEBDGJAM; j++)
			{
				EPFKIBBIEGH ePFKIBBIEGH = OBNHGHEIHDD(i * FAMOEBKFMIF + j);
				if (ePFKIBBIEGH == EPFKIBBIEGH.Occupied || ePFKIBBIEGH == EPFKIBBIEGH.Ban || ePFKIBBIEGH == EPFKIBBIEGH.Conflict)
				{
					return false;
				}
			}
		}
		return true;
	}

	public LGBNLLLNHFI(int HKBKMKOIBMD, int KLCPEBDGJAM, Func<int, EPFKIBBIEGH> LNNOAFIDNEL = null)
	{
		FAMOEBKFMIF = HKBKMKOIBMD;
		EIHNINPMFAJ = KLCPEBDGJAM;
		OBNHGHEIHDD = LNNOAFIDNEL;
	}

	[CompilerGenerated]
	private bool AHOLCOBOMCN((int row, int col) PDHMIFOADMN)
	{
		return DOLMABEEMJH(PDHMIFOADMN.row, PDHMIFOADMN.col);
	}
}
