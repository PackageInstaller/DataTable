using System.Collections.Generic;

public class NGEHKLDDJLN : NNOCOMOKKFG, OGOOAPNGNEF
{
	private Dictionary<int, Queue<EIMLDMBKGLN>> BIDAOKJLHHC;

	private PJCELPHPCIL[] ENKKMDNEIMM;

	public void DNFDEIMCFDC<T>(T DMLAAAJAFLL) where T : PJCELPHPCIL
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out PEAEDDCGGFL DADOPOJBBPO))
		{
			int jFDBEBMJNEE = (int)DADOPOJBBPO;
			DNFDEIMCFDC(jFDBEBMJNEE, DMLAAAJAFLL);
		}
	}

	public void GBCNPCHKCBF<T>(T OIAPNLFMIFI) where T : EIMLDMBKGLN
	{
		if (OIAPNLFMIFI != null)
		{
			OIAPNLFMIFI.GGMBBFPLMHH();
			int hashCode = typeof(T).GetHashCode();
			if (BIDAOKJLHHC.Count != 0 && BIDAOKJLHHC.TryGetValue(hashCode, out var value))
			{
				value.Enqueue(OIAPNLFMIFI);
			}
		}
	}

	public T DGNOIAMIIEE<T>() where T : PJCELPHPCIL, new()
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out PEAEDDCGGFL DADOPOJBBPO))
		{
			int num = (int)DADOPOJBBPO;
			if (ENKKMDNEIMM[num] == null)
			{
				T dMLAAAJAFLL = new T();
				DNFDEIMCFDC(num, dMLAAAJAFLL);
			}
			return ENKKMDNEIMM[num] as T;
		}
		return null;
	}

	public void GHPCAEGMIMN()
	{
	}

	public override void HALGMFLBNEP()
	{
		for (int i = 0; i < ENKKMDNEIMM.Length; i++)
		{
			if (ENKKMDNEIMM[i] != null)
			{
				ENKKMDNEIMM[i].NIJCKENBIHJ();
			}
			ENKKMDNEIMM[i] = null;
		}
	}

	protected override void OONPKLNIDAK()
	{
		LBFEFJLEJBG();
		for (int i = 0; i < ENKKMDNEIMM.Length; i++)
		{
			if (ENKKMDNEIMM[i] != null)
			{
				ENKKMDNEIMM[i].NIJCKENBIHJ();
				ENKKMDNEIMM[i] = null;
			}
		}
	}

	public T ODCBCLAGCEA<T>() where T : PJCELPHPCIL
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out PEAEDDCGGFL DADOPOJBBPO))
		{
			int jFDBEBMJNEE = (int)DADOPOJBBPO;
			return ODCBCLAGCEA<T>(jFDBEBMJNEE);
		}
		return null;
	}

	public T ODCBCLAGCEA<T>(PEAEDDCGGFL PAPJDGEPNMB) where T : PJCELPHPCIL
	{
		return ODCBCLAGCEA<T>((int)PAPJDGEPNMB);
	}

	public void FLEEKHBILKG()
	{
		MFPNKIHBEEE mFPNKIHBEEE = new MFPNKIHBEEE();
		mFPNKIHBEEE.HCNACLAIJAB();
		DNFDEIMCFDC(mFPNKIHBEEE);
	}

	public T ODCBCLAGCEA<T>(int JFDBEBMJNEE) where T : PJCELPHPCIL
	{
		if (JFDBEBMJNEE == -1 || JFDBEBMJNEE >= ENKKMDNEIMM.Length)
		{
			return null;
		}
		return ENKKMDNEIMM[JFDBEBMJNEE] as T;
	}

	private void AJEAECMNDPC()
	{
		BIDAOKJLHHC = new Dictionary<int, Queue<EIMLDMBKGLN>>(16);
	}

	private void LBFEFJLEJBG()
	{
		if (BIDAOKJLHHC == null)
		{
			return;
		}
		foreach (Queue<EIMLDMBKGLN> value in BIDAOKJLHHC.Values)
		{
			value.Clear();
		}
		BIDAOKJLHHC.Clear();
	}

	public void NICOKPIEMHN()
	{
		for (int i = 0; i < ENKKMDNEIMM.Length; i++)
		{
			if (ENKKMDNEIMM[i] != null && !ENKKMDNEIMM[i].CCMOBHOJGFE)
			{
				ENKKMDNEIMM[i].NIJCKENBIHJ();
				ENKKMDNEIMM[i] = null;
			}
		}
	}

	public void DNFDEIMCFDC<T>(int JFDBEBMJNEE, T DMLAAAJAFLL) where T : PJCELPHPCIL
	{
		ENKKMDNEIMM[JFDBEBMJNEE] = DMLAAAJAFLL;
		DMLAAAJAFLL.LPGHBBNLIFA();
	}

	public T GMBACJEEACH<T>() where T : EIMLDMBKGLN, new()
	{
		int hashCode = typeof(T).GetHashCode();
		if (!BIDAOKJLHHC.TryGetValue(hashCode, out var value))
		{
			value = new Queue<EIMLDMBKGLN>(32);
			BIDAOKJLHHC.Add(hashCode, value);
		}
		if (value.Count == 0)
		{
			return new T();
		}
		return (T)value.Dequeue();
	}

	public override void FAGHHFMMNLH()
	{
		AJEAECMNDPC();
		ENKKMDNEIMM = new PJCELPHPCIL[7];
	}
}
