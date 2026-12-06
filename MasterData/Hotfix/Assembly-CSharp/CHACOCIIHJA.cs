using System.Collections.Generic;
using UnityEngine.Rendering;

public class CHACOCIIHJA
{
	private Dictionary<uint, PDAPCKJFIDF> HBPIDIGCCAA = new Dictionary<uint, PDAPCKJFIDF>();

	private ObjectPool<PDAPCKJFIDF> HNJDENFMBEG = new ObjectPool<PDAPCKJFIDF>(PDAPCKJFIDF.BFCDEEPPOFC, PDAPCKJFIDF.AHLLKOBKEIA);

	private HashSet<uint> AKBGHBODFMJ = new HashSet<uint>();

	private HashSet<uint> KPHKAFGICIH = new HashSet<uint>();

	private HashSet<uint> MKHEMKBPBHL = new HashSet<uint>();

	public void FJOGMKANJJG(GKCAJHOMOPH JBMFNALODFH)
	{
		if (!HBPIDIGCCAA.ContainsKey(JBMFNALODFH.ILPFBONJBCK))
		{
			PDAPCKJFIDF pDAPCKJFIDF = HNJDENFMBEG.Get();
			pDAPCKJFIDF.GJMCHIEMNBP(JBMFNALODFH);
			HBPIDIGCCAA.Add(JBMFNALODFH.ILPFBONJBCK, pDAPCKJFIDF);
		}
	}

	public void JBMNACFLGAA(GKCAJHOMOPH JBMFNALODFH)
	{
		if (!HBPIDIGCCAA.TryGetValue(JBMFNALODFH.ILPFBONJBCK, out var value))
		{
			BMHNFIHMHCD(JBMFNALODFH, JDEINOPIFLJ: true);
			return;
		}
		value.HPFDLCNPOBG(JBMFNALODFH);
		if (value.GLDJKHAENDF())
		{
			KPHKAFGICIH.Add(JBMFNALODFH.ILPFBONJBCK);
		}
		AKBGHBODFMJ.Add(JBMFNALODFH.ILPFBONJBCK);
	}

	public void IDEGEKFCDGP(ref HashSet<uint> HKNAGINKEPN, ref HashSet<uint> DHHEIGGBJFD, ref HashSet<uint> NOHAIDDOILG)
	{
		foreach (KeyValuePair<uint, PDAPCKJFIDF> item2 in HBPIDIGCCAA)
		{
			uint item = item2.Value.LHDLJFHBFHA;
			if (MKHEMKBPBHL.Contains(item))
			{
				NOHAIDDOILG?.Add(item);
			}
			else if (KPHKAFGICIH.Contains(item))
			{
				HKNAGINKEPN?.Add(item);
			}
			else if (!AKBGHBODFMJ.Contains(item))
			{
				DHHEIGGBJFD?.Add(item);
			}
		}
		HBLIAAAFPEH();
	}

	private void BMHNFIHMHCD(GKCAJHOMOPH JBMFNALODFH, bool JDEINOPIFLJ = false)
	{
		if (!HBPIDIGCCAA.ContainsKey(JBMFNALODFH.ILPFBONJBCK))
		{
			PDAPCKJFIDF pDAPCKJFIDF = HNJDENFMBEG.Get();
			if (JDEINOPIFLJ)
			{
				MKHEMKBPBHL.Add(JBMFNALODFH.ILPFBONJBCK);
			}
			pDAPCKJFIDF.GJMCHIEMNBP(JBMFNALODFH, JDEINOPIFLJ);
			HBPIDIGCCAA.Add(JBMFNALODFH.ILPFBONJBCK, pDAPCKJFIDF);
		}
	}

	public void HBLIAAAFPEH()
	{
		foreach (KeyValuePair<uint, PDAPCKJFIDF> item in HBPIDIGCCAA)
		{
			HNJDENFMBEG.Release(item.Value);
		}
		AKBGHBODFMJ.Clear();
		KPHKAFGICIH.Clear();
		MKHEMKBPBHL.Clear();
		HBPIDIGCCAA.Clear();
	}
}
