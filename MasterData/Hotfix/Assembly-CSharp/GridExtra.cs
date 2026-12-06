using System.Collections.Generic;
using UnityEngine;

public class GridExtra : MonoBehaviour
{
	public uint m_GridExtra;

	public void GKCOPOJCKAL(Dictionary<uint, HMBGKCEHMEP> MPJMLNCBCKG)
	{
		if (m_GridExtra == 0)
		{
			return;
		}
		float y = transform.position.y;
		foreach (uint item in GPDHHEIFGED(EOOFPGNPJEF()))
		{
			if (MPJMLNCBCKG.ContainsKey(item))
			{
				if (y > MPJMLNCBCKG.get_Item(item).ECJNIEACGGL)
				{
					MPJMLNCBCKG.set_Item(item, new HMBGKCEHMEP(item, y, m_GridExtra));
				}
			}
			else
			{
				MPJMLNCBCKG.set_Item(item, new HMBGKCEHMEP(item, y, m_GridExtra));
			}
		}
	}

	public static bool KGLOMFIIOEI(Vector2 PLBJLNMMDCI, Vector2[] BLGEHPHBKPD)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/)
		{
			if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000a: Not a type handle*/;
		}
		/*Error near IL_0029: Read out of bounds.*/;
	}

	public static bool KGLOMFIIOEI(Vector2Int PLBJLNMMDCI, Vector2Int[] BLGEHPHBKPD)
	{
		int num = BLGEHPHBKPD.Length;
		int num2 = 0;
		bool flag = false;
		float num3 = PLBJLNMMDCI.x;
		float num4 = PLBJLNMMDCI.y;
		Vector2 vector = BLGEHPHBKPD[num - 1];
		float x = vector.x;
		float y = vector.y;
		while (num2 < num)
		{
			float num5 = x;
			float num6 = y;
			Vector2 vector2 = BLGEHPHBKPD[num2++];
			x = vector2.x;
			y = vector2.y;
			flag ^= ((y > num4) ^ (num6 > num4)) && num3 - x < (num4 - y) * (num5 - x) / (num6 - y);
		}
		return flag;
	}

	public static List<uint> GPDHHEIFGED(Vector2[] HCIOKMJFDAF)
	{
		Vector2Int[] array = new Vector2Int[HCIOKMJFDAF.Length];
		for (int i = 0; i < HCIOKMJFDAF.Length; i++)
		{
			Vector2 vector = HCIOKMJFDAF[i];
			Vector3 vector2 = OEOECJDKKGM.KLOPCBPOFEP(new Vector3(vector.x, 0f, vector.y));
			ushort x = (ushort)vector2.x;
			ushort y = (ushort)vector2.z;
			array[i] = new Vector2Int(x, y);
		}
		List<uint> list = new List<uint>();
		int num = int.MinValue;
		int num2 = int.MaxValue;
		int num3 = int.MaxValue;
		int num4 = int.MinValue;
		for (int j = 0; j < array.Length; j++)
		{
			Vector2Int vector2Int = array[j];
			if (vector2Int.x < num3)
			{
				num3 = vector2Int.x;
			}
			if (vector2Int.x > num4)
			{
				num4 = vector2Int.x;
			}
			if (vector2Int.y > num)
			{
				num = vector2Int.y;
			}
			if (vector2Int.y < num2)
			{
				num2 = vector2Int.y;
			}
		}
		for (int k = num3; k <= num4; k++)
		{
			for (int l = num2; l <= num; l++)
			{
				if (KGLOMFIIOEI(OEOECJDKKGM.IPNEBCLEHDD((ushort)k, (ushort)l), HCIOKMJFDAF))
				{
					uint item = OEOECJDKKGM.OOMJHFMKNCA((ushort)k, (ushort)l);
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	public GridExtra()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected Vector2[] EOOFPGNPJEF()
	{
		if (transform != null)
		{
			new Vector2(transform.position.x, transform.position.z);
			BoxCollider component = transform.GetComponent<BoxCollider>();
			Vector2[] array = new Vector2[4];
			Vector3 max = component.bounds.max;
			Vector3 min = component.bounds.min;
			if (component != null)
			{
				array[0] = new Vector2(min.x, min.z);
				array[1] = new Vector2(min.x, max.z);
				array[2] = new Vector2(max.x, max.z);
				array[3] = new Vector2(max.x, min.z);
			}
			List<Vector2> list = new List<Vector2>();
			Vector2[] array2 = array;
			foreach (Vector2 item in array2)
			{
				list.Add(item);
			}
			return list.ToArray();
		}
		return null;
	}
}
