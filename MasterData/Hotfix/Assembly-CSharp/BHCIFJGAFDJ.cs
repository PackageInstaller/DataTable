using System.Collections.Generic;
using UnityEngine;

public class BHCIFJGAFDJ : APMNFFDLMAA, GBGKODMIKAO
{
	private struct CNPAGANOAGB : DKMFIIDKMEM
	{
		public uint BOOLEMIPOEM;

		public uint FNONDKOEDPD;

		public bool MGBNNMPJCPG;

		public uint OOLAJGDDLJA => BOOLEMIPOEM;

		public uint IOFMEMLHHPC => FNONDKOEDPD;

		public bool AIEFNGJIHOA => MGBNNMPJCPG;

		public CNPAGANOAGB(uint BOOLEMIPOEM, uint FNONDKOEDPD, bool MGBNNMPJCPG)
		{
			this.BOOLEMIPOEM = BOOLEMIPOEM;
			this.FNONDKOEDPD = FNONDKOEDPD;
			this.MGBNNMPJCPG = MGBNNMPJCPG;
		}
	}

	private struct CODEEEHGINL : NGDDOAIGHBK
	{
		public uint BOOLEMIPOEM;

		public Vector3 KGFLEAEECAD;

		public uint OOLAJGDDLJA => BOOLEMIPOEM;

		public Vector3 KEDKDBNFCJF => KGFLEAEECAD;

		public CODEEEHGINL(uint LFNKFBAPPOE, Vector3 KJHBGFCCFCE)
		{
			BOOLEMIPOEM = LFNKFBAPPOE;
			KGFLEAEECAD = KJHBGFCCFCE;
		}
	}

	private readonly SortedDictionary<int, Dictionary<long, Dictionary<uint, OBJMPABDBJC>>> AOCBKAIKADL = new SortedDictionary<int, Dictionary<long, Dictionary<uint, OBJMPABDBJC>>>();

	private List<Dictionary<long, List<CNPAGANOAGB>>> JOIOKCEPCKA = new List<Dictionary<long, List<CNPAGANOAGB>>>(8);

	private List<Dictionary<long, List<CODEEEHGINL>>> MMNHPBBCIBJ = new List<Dictionary<long, List<CODEEEHGINL>>>(8);

	public void Release()
	{
		AOCBKAIKADL.Clear();
		for (int i = 0; i < JOIOKCEPCKA.Count; i++)
		{
			foreach (KeyValuePair<long, List<CNPAGANOAGB>> item in JOIOKCEPCKA.get_Item(i))
			{
				global::CBJBMMNFNCJ<List<CNPAGANOAGB>>.ReleaseGlobal(item.Value);
			}
			JOIOKCEPCKA.get_Item(i).Clear();
		}
		JOIOKCEPCKA.Clear();
		for (int j = 0; j < MMNHPBBCIBJ.Count; j++)
		{
			foreach (KeyValuePair<long, List<CODEEEHGINL>> item2 in MMNHPBBCIBJ.get_Item(j))
			{
				global::CBJBMMNFNCJ<List<CODEEEHGINL>>.ReleaseGlobal(item2.Value);
			}
			MMNHPBBCIBJ.get_Item(j).Clear();
		}
		MMNHPBBCIBJ.Clear();
	}

	public void KKCIOEKKCFB(long IOJPEFJHEJM, int HOLGLJJKALN, uint JCMPGFFGENB, FKKHFCIBBJF MJCKAFAFJCH, Vector3 KJHBGFCCFCE)
	{
		if (!AOCBKAIKADL.TryGetValue(HOLGLJJKALN, out var value))
		{
			AOCBKAIKADL.Add(HOLGLJJKALN, value = new Dictionary<long, Dictionary<uint, OBJMPABDBJC>>());
		}
		if (!value.TryGetValue(IOJPEFJHEJM, out var value2))
		{
			value.Add(IOJPEFJHEJM, value2 = new Dictionary<uint, OBJMPABDBJC>());
		}
		value2.set_Item(JCMPGFFGENB, new OBJMPABDBJC
		{
			AOKHNOKFMIC = MJCKAFAFJCH,
			KEDKDBNFCJF = KJHBGFCCFCE
		});
	}

	public void KJAHEIDLLAP(long IOJPEFJHEJM, int HOLGLJJKALN, uint JCMPGFFGENB, Vector3 KJHBGFCCFCE)
	{
		if (MMNHPBBCIBJ.Count < HOLGLJJKALN)
		{
			for (int i = MMNHPBBCIBJ.Count; i < HOLGLJJKALN; i++)
			{
				MMNHPBBCIBJ.Add(new Dictionary<long, List<CODEEEHGINL>>(8));
			}
		}
		Dictionary<long, List<CODEEEHGINL>> dictionary = MMNHPBBCIBJ.get_Item(HOLGLJJKALN - 1);
		if (!dictionary.TryGetValue(IOJPEFJHEJM, out var value))
		{
			value = global::CBJBMMNFNCJ<List<CODEEEHGINL>>.BPNNBLKPKGL();
			dictionary.Add(IOJPEFJHEJM, value);
		}
		for (int j = 0; j < value.Count; j++)
		{
			CODEEEHGINL value2 = value.get_Item(j);
			if (value2.BOOLEMIPOEM == JCMPGFFGENB)
			{
				value2.KGFLEAEECAD = KJHBGFCCFCE;
				value.set_Item(j, value2);
				return;
			}
		}
		value.Add(new CODEEEHGINL(JCMPGFFGENB, KJHBGFCCFCE));
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
	}

	public void LKHPGMGEDMM(long IOJPEFJHEJM, int HOLGLJJKALN, GLIINMBDFHA IDBBKILMMDF)
	{
		if (IDBBKILMMDF == null)
		{
			return;
		}
		if (JOIOKCEPCKA.Count < HOLGLJJKALN)
		{
			for (int i = JOIOKCEPCKA.Count; i < HOLGLJJKALN; i++)
			{
				JOIOKCEPCKA.Add(new Dictionary<long, List<CNPAGANOAGB>>(8));
			}
		}
		Dictionary<long, List<CNPAGANOAGB>> dictionary = JOIOKCEPCKA.get_Item(HOLGLJJKALN - 1);
		if (!dictionary.TryGetValue(IOJPEFJHEJM, out var value))
		{
			value = global::CBJBMMNFNCJ<List<CNPAGANOAGB>>.BPNNBLKPKGL();
			dictionary.Add(IOJPEFJHEJM, value);
		}
		uint num = IDBBKILMMDF.OOLAJGDDLJA.GPNEDNDNELJ;
		for (int j = 0; j < value.Count; j++)
		{
			CNPAGANOAGB value2 = value.get_Item(j);
			if (value2.OOLAJGDDLJA == num)
			{
				value2.MGBNNMPJCPG = IDBBKILMMDF.AIEFNGJIHOA;
				value2.FNONDKOEDPD = IDBBKILMMDF.IOFMEMLHHPC.GPNEDNDNELJ;
				value.set_Item(j, value2);
				return;
			}
		}
		value.Add(new CNPAGANOAGB(num, IDBBKILMMDF.IOFMEMLHHPC.GPNEDNDNELJ, IDBBKILMMDF.AIEFNGJIHOA));
	}

	public OBJMPABDBJC MFAALGOBPJK(long IOJPEFJHEJM, int HOLGLJJKALN, uint JCMPGFFGENB)
	{
		OBJMPABDBJC result = null;
		foreach (KeyValuePair<int, Dictionary<long, Dictionary<uint, OBJMPABDBJC>>> item in AOCBKAIKADL)
		{
			if (item.Key > HOLGLJJKALN)
			{
				break;
			}
			if (item.Value.TryGetValue(IOJPEFJHEJM, out var value) && value.TryGetValue(JCMPGFFGENB, out var value2))
			{
				result = value2;
			}
		}
		return result;
	}

	public NGDDOAIGHBK HCCKHICMLKN(long IOJPEFJHEJM, int HOLGLJJKALN, uint JCMPGFFGENB)
	{
		if (HOLGLJJKALN > MMNHPBBCIBJ.Count)
		{
			return null;
		}
		if (MMNHPBBCIBJ.get_Item(HOLGLJJKALN - 1).TryGetValue(IOJPEFJHEJM, out var value))
		{
			foreach (CODEEEHGINL item in value)
			{
				if (item.BOOLEMIPOEM == JCMPGFFGENB)
				{
					return item;
				}
			}
		}
		return null;
	}

	public DKMFIIDKMEM NJCNADEMIMK(long IOJPEFJHEJM, int HOLGLJJKALN, uint JCMPGFFGENB)
	{
		if (HOLGLJJKALN > JOIOKCEPCKA.Count)
		{
			HOLGLJJKALN = JOIOKCEPCKA.Count;
		}
		for (int num = HOLGLJJKALN; num > 0; num--)
		{
			if (JOIOKCEPCKA.get_Item(num - 1).TryGetValue(IOJPEFJHEJM, out var value))
			{
				foreach (CNPAGANOAGB item in value)
				{
					if (item.OOLAJGDDLJA == JCMPGFFGENB)
					{
						return item;
					}
				}
			}
		}
		return null;
	}
}
