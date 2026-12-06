using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;

internal static class HJMIPEHOMBD
{
	private const int PMPOJGCACBC = 10;

	private static bool DMICNJCLIEM;

	public static int MAKIAKLOKKE()
	{
		int num = 10;
		if (LKPKEOCIFAI.CJBBBNEDPJE != null)
		{
			num = (int)LKPKEOCIFAI.CJBBBNEDPJE.CPFBGKHCFFC;
		}
		if (num <= 0)
		{
			if (!DMICNJCLIEM)
			{
				DMICNJCLIEM = true;
				NKPCJIMOOLG.HCACLDKOOCC($"[HpSegment] multiple_max_hp_limit 缺省/非法({num})，按缺省 {10}");
			}
			num = 10;
		}
		return num;
	}

	private static List<int> OCDAMOBFNJL(KIGIFPPMDJM MHOMGIADNBB)
	{
		RepeatedField<uint> repeatedField = MHOMGIADNBB.CLEPBEADOIO;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return null;
		}
		List<int> list = new List<int>(repeatedField.Count);
		for (int i = 0; i < repeatedField.Count; i++)
		{
			list.Add((int)repeatedField[i]);
		}
		return list;
	}

	public static int[] BEIPHFLGFKL(KIGIFPPMDJM MHOMGIADNBB)
	{
		if (MHOMGIADNBB == null)
		{
			return null;
		}
		List<int> list = OCDAMOBFNJL(MHOMGIADNBB);
		if (list == null || list.Count == 0)
		{
			return null;
		}
		int num = MAKIAKLOKKE();
		int num2 = Math.Max(0, num - 1);
		if (list.Count > num2)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"[HpSegment] enemy {MHOMGIADNBB.BJHIGAPDGBP} multiple_max_hp 超长({list.Count})，截到上限{num}（额外最多{num2}）");
			while (list.Count > num2)
			{
				list.RemoveAt(list.Count - 1);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) <= 0)
			{
				NKPCJIMOOLG.HCACLDKOOCC($"[HpSegment] enemy {MHOMGIADNBB.BJHIGAPDGBP} multiple_max_hp 含0/负({list.get_Item(i)})，整单无分段");
				return null;
			}
		}
		int[] array = new int[list.Count + 1];
		array[0] = 1000;
		for (int j = 0; j < list.Count; j++)
		{
			array[j + 1] = list.get_Item(j);
		}
		return array;
	}
}
