using System.Collections.Generic;
using UnityEngine;

public class AJJMEDJBODO
{
	private static readonly int[][] IFLECHJILPB = new int[6][]
	{
		new int[2] { 1, 0 },
		new int[2] { 1, -1 },
		new int[2] { 0, -1 },
		new int[2] { -1, 0 },
		new int[2] { -1, 1 },
		new int[2] { 0, 1 }
	};

	public static void FEHDFOHJJID(int IFCJPOLDPDP, int FMDDONDECMJ, List<int> GAPOKEMFKGJ, int NOLHMGEFDHO)
	{
		GAPOKEMFKGJ.Clear();
		GAPOKEMFKGJ.Add(IFCJPOLDPDP);
		List<int> list = new List<int>();
		for (int i = 1; i <= FMDDONDECMJ; i++)
		{
			list.Clear();
			foreach (int item2 in GAPOKEMFKGJ)
			{
				int[] array = JDENDGDFFCJ(item2, NOLHMGEFDHO);
				for (int j = 0; j < IFLECHJILPB.Length; j++)
				{
					int[] array2 = IFLECHJILPB[j];
					int[] array3 = new int[2]
					{
						array[0] + array2[0],
						array[1] + array2[1]
					};
					int item = LGKJJHPPLJM(array3[0], array3[1], NOLHMGEFDHO);
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			GAPOKEMFKGJ.AddRange(list);
		}
	}

	public AJJMEDJBODO()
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

	public static int[] JDENDGDFFCJ(int ADGAEJOCILH, int NOLHMGEFDHO)
	{
		int num = (ADGAEJOCILH - 1) / NOLHMGEFDHO;
		int num2 = (ADGAEJOCILH - 1) % NOLHMGEFDHO;
		return new int[2] { num, num2 };
	}

	public static uint IDHGPJHBFDB(Vector3 HIBJHKBGELE, int NOLHMGEFDHO)
	{
		float f = HIBJHKBGELE.x / 1.5347807f;
		float f2 = HIBJHKBGELE.z / 1.7722121f;
		int num = Mathf.RoundToInt(f);
		int y = Mathf.RoundToInt(f2);
		Vector3Int vector3Int = new Vector3Int(num, y, 0);
		bool flag = num % 2 == 0;
		List<Vector3Int> list = new List<Vector3Int>
		{
			vector3Int + new Vector3Int(flag ? 1 : 0, -1, 0),
			vector3Int + new Vector3Int(flag ? (-1) : 0, -1, 0),
			vector3Int + new Vector3Int(flag ? 1 : 0, 1, 0),
			vector3Int + new Vector3Int(flag ? (-1) : 0, 1, 0),
			vector3Int + new Vector3Int(1, 0, 0),
			vector3Int + new Vector3Int(-1, 0, 0)
		};
		Vector3Int vector3Int2 = vector3Int;
		Vector3 a = new Vector3(HIBJHKBGELE.x, 0f, HIBJHKBGELE.z);
		foreach (Vector3Int item in list)
		{
			Vector3 b = DOEMEKLDMGM.GFICAGBALEC(item.x, item.y);
			Vector3 b2 = DOEMEKLDMGM.GFICAGBALEC(vector3Int2.x, vector3Int2.y);
			if (Vector3.Distance(a, b) < Vector3.Distance(a, b2))
			{
				vector3Int2 = item;
			}
		}
		if (vector3Int2.x < 0 || vector3Int2.y < 0 || vector3Int2.x > NOLHMGEFDHO - 1 || vector3Int2.y > NOLHMGEFDHO - 1)
		{
			return 0u;
		}
		return (uint)LGKJJHPPLJM(vector3Int2.x, vector3Int2.y, NOLHMGEFDHO);
	}

	public static int LGKJJHPPLJM(int MDLJCPCEJCM, int JNMGEKPDOCF, int NOLHMGEFDHO)
	{
		return MDLJCPCEJCM * NOLHMGEFDHO + JNMGEKPDOCF + 1;
	}

	public static EBEAAADCCFJ BIIGHINOCEH(Vector2Int JIEIFLHDGFN, NKCKAHBMBGF PLCFFDLGPCK = NKCKAHBMBGF.LineTop)
	{
		if (PLCFFDLGPCK == NKCKAHBMBGF.LineTop)
		{
			int x = JIEIFLHDGFN.x;
			return new EBEAAADCCFJ(JIEIFLHDGFN.y - JIEIFLHDGFN.x / 2, x, PLCFFDLGPCK);
		}
		int mDLJCPCEJCM = JIEIFLHDGFN.x - JIEIFLHDGFN.y / 2;
		int y = JIEIFLHDGFN.y;
		return new EBEAAADCCFJ(mDLJCPCEJCM, y, PLCFFDLGPCK);
	}
}
