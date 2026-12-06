using System.Collections.Generic;
using UnityEngine;

public sealed class DAGEIBDLIJL : NLJDHFJCPBJ
{
	private sealed class FOPDPKCHOMF
	{
		public readonly List<CCGPGODDNDF> DBCOMAOLBOO = new List<CCGPGODDNDF>(6);

		public int JKJLBIGPCFF = -1;

		public float ICOPMLJHNOE;
	}

	private readonly Dictionary<uint, FOPDPKCHOMF> KGJGLAOCOMB = new Dictionary<uint, FOPDPKCHOMF>();

	private readonly Dictionary<uint, uint> DHNIDHEKFKO = new Dictionary<uint, uint>();

	private readonly Stack<FOPDPKCHOMF> AMBDPJHNGEE = new Stack<FOPDPKCHOMF>();

	public bool HCAPFJEIHFN(CCGPGODDNDF NANICIJNHKA, Vector3 HFEEGBHECJE, out float IMPENCFILKP)
	{
		IMPENCFILKP = 0f;
		if (!DHNIDHEKFKO.TryGetValue(NANICIJNHKA.DECAHODEMEC, out var value) || !KGJGLAOCOMB.TryGetValue(value, out var value2))
		{
			return false;
		}
		DEADNLFFIOM dEADNLFFIOM = NANICIJNHKA.HCDCJDDBPFN();
		if (!dEADNLFFIOM.IGIGMFBACPM || dEADNLFFIOM.LADOMFNPHAO)
		{
			return false;
		}
		int frameCount = Time.frameCount;
		if (value2.JKJLBIGPCFF == frameCount)
		{
			IMPENCFILKP = value2.ICOPMLJHNOE;
			return true;
		}
		float num = float.MaxValue;
		for (int i = 0; i < value2.DBCOMAOLBOO.Count; i++)
		{
			CCGPGODDNDF cCGPGODDNDF = value2.DBCOMAOLBOO.get_Item(i);
			if (cCGPGODDNDF == null)
			{
				continue;
			}
			DEADNLFFIOM dEADNLFFIOM2 = cCGPGODDNDF.HCDCJDDBPFN();
			if (dEADNLFFIOM2.IGIGMFBACPM && !dEADNLFFIOM2.LADOMFNPHAO)
			{
				float num2 = Vector3.Distance(HFEEGBHECJE, cCGPGODDNDF.BMPKMJAHGJB);
				if (num2 < num)
				{
					num = num2;
				}
			}
		}
		if (num == float.MaxValue)
		{
			return false;
		}
		value2.JKJLBIGPCFF = frameCount;
		value2.ICOPMLJHNOE = num;
		IMPENCFILKP = num;
		return true;
	}

	public void GBAGMBGOLOM(uint BELEJMIPJMO)
	{
		if (!DHNIDHEKFKO.TryGetValue(BELEJMIPJMO, out var value))
		{
			return;
		}
		DHNIDHEKFKO.Remove(BELEJMIPJMO);
		if (!KGJGLAOCOMB.TryGetValue(value, out var value2))
		{
			return;
		}
		for (int num = value2.DBCOMAOLBOO.Count - 1; num >= 0; num--)
		{
			CCGPGODDNDF cCGPGODDNDF = value2.DBCOMAOLBOO.get_Item(num);
			if (cCGPGODDNDF == null || cCGPGODDNDF.DECAHODEMEC == BELEJMIPJMO)
			{
				value2.DBCOMAOLBOO.RemoveAt(num);
			}
		}
		if (value2.DBCOMAOLBOO.Count == 0)
		{
			KGJGLAOCOMB.Remove(value);
			EJHCJDJNNDH(value2);
		}
	}

	private void EJHCJDJNNDH(FOPDPKCHOMF NLNIODAMACF)
	{
		NLNIODAMACF.DBCOMAOLBOO.Clear();
		NLNIODAMACF.JKJLBIGPCFF = -1;
		NLNIODAMACF.ICOPMLJHNOE = 0f;
		AMBDPJHNGEE.Push(NLNIODAMACF);
	}

	public void MMFBFPLDPLN(CCGPGODDNDF NANICIJNHKA)
	{
		if (NANICIJNHKA != null && !DHNIDHEKFKO.ContainsKey(NANICIJNHKA.DECAHODEMEC) && NANICIJNHKA.HCDCJDDBPFN().MBJEKCKOAJM is JCKMLKBLMDJ { NIGNAOPNOIE: not 0u, JNMLMFHIDBM: { FABFCJJJIHG: not false } } jCKMLKBLMDJ)
		{
			if (!KGJGLAOCOMB.TryGetValue(jCKMLKBLMDJ.NIGNAOPNOIE, out var value))
			{
				value = ((AMBDPJHNGEE.Count > 0) ? AMBDPJHNGEE.Pop() : new FOPDPKCHOMF());
				KGJGLAOCOMB.Add(jCKMLKBLMDJ.NIGNAOPNOIE, value);
			}
			value.DBCOMAOLBOO.Add(NANICIJNHKA);
			DHNIDHEKFKO.Add(NANICIJNHKA.DECAHODEMEC, jCKMLKBLMDJ.NIGNAOPNOIE);
		}
	}

	public void NIJCKENBIHJ()
	{
		foreach (FOPDPKCHOMF value in KGJGLAOCOMB.Values)
		{
			EJHCJDJNNDH(value);
		}
		KGJGLAOCOMB.Clear();
		DHNIDHEKFKO.Clear();
	}
}
