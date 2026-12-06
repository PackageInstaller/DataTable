using System.Collections.Generic;

public class IJKJEGPKOOC<T> : global::CBJBMMNFNCJ<List<T>>
{
	private IJKJEGPKOOC(int OKIHDECNDKB)
		: base(OKIHDECNDKB)
	{
	}

	public static List<T> KIOMHMGBHLJ(int HGBFLAPDKOG)
	{
		lock (global::CBJBMMNFNCJ<List<T>>.LFGGGPMDCPL)
		{
			if (global::CBJBMMNFNCJ<List<T>>.HPOEHDGDCCF.Count > 0)
			{
				List<T> list = null;
				int index = -1;
				for (int num = global::CBJBMMNFNCJ<List<T>>.HPOEHDGDCCF.Count - 1; num >= 0; num--)
				{
					List<T> list2 = global::CBJBMMNFNCJ<List<T>>.HPOEHDGDCCF.get_Item(num);
					if (list2.Capacity == HGBFLAPDKOG)
					{
						list = list2;
						index = num;
						break;
					}
					if (list2.Capacity > HGBFLAPDKOG && list2.Capacity <= HGBFLAPDKOG * 2 && (list == null || list2.Capacity < list.Capacity))
					{
						list = list2;
						index = num;
					}
				}
				if (list != null)
				{
					global::CBJBMMNFNCJ<List<T>>.HPOEHDGDCCF.RemoveAt(index);
					global::CBJBMMNFNCJ<List<T>>.LFGGGPMDCPL.Remove(list);
					return list;
				}
			}
			return new List<T>(HGBFLAPDKOG);
		}
	}

	private IJKJEGPKOOC(int OKIHDECNDKB, int AOMCFPFOEJK)
		: base(OKIHDECNDKB, AOMCFPFOEJK)
	{
	}
}
