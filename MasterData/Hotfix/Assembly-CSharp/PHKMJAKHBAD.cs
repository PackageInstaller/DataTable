using System.Collections.Generic;

public class PHKMJAKHBAD : NNOCOMOKKFG, EBJHONHIIDB
{
	private Dictionary<int, Queue<EIMLDMBKGLN>> BIDAOKJLHHC;

	private KIKJAOJAJON[] ENKKMDNEIMM;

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

	private void AJEAECMNDPC()
	{
		BIDAOKJLHHC = new Dictionary<int, Queue<EIMLDMBKGLN>>(16);
	}

	public void HFDIIEGCJFF()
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

	public T DGNOIAMIIEE<T>() where T : KIKJAOJAJON, new()
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out OMJIKEIKBOA DADOPOJBBPO))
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

	public T ODCBCLAGCEA<T>(OMJIKEIKBOA PAPJDGEPNMB) where T : KIKJAOJAJON
	{
		return ODCBCLAGCEA<T>((int)PAPJDGEPNMB);
	}

	public void DNFDEIMCFDC<T>(int JFDBEBMJNEE, T DMLAAAJAFLL) where T : KIKJAOJAJON
	{
		ENKKMDNEIMM[JFDBEBMJNEE] = DMLAAAJAFLL;
		DMLAAAJAFLL.LPGHBBNLIFA();
	}

	public T ODCBCLAGCEA<T>(int JFDBEBMJNEE) where T : KIKJAOJAJON
	{
		if (JFDBEBMJNEE == -1 || JFDBEBMJNEE >= ENKKMDNEIMM.Length)
		{
			return null;
		}
		return ENKKMDNEIMM[JFDBEBMJNEE] as T;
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

	public void DNFDEIMCFDC<T>(T DMLAAAJAFLL) where T : KIKJAOJAJON
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out OMJIKEIKBOA DADOPOJBBPO))
		{
			int jFDBEBMJNEE = (int)DADOPOJBBPO;
			DNFDEIMCFDC(jFDBEBMJNEE, DMLAAAJAFLL);
		}
	}

	public override void FAGHHFMMNLH()
	{
		AJEAECMNDPC();
		ENKKMDNEIMM = new KIKJAOJAJON[6];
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

	public override void IJPODGDABOP()
	{
		base.IJPODGDABOP();
		DGNOIAMIIEE<BKMDJICAOOE>();
	}

	public void BIAFEHHDHEF()
	{
		DGNOIAMIIEE<NOPECNBKLGJ>();
		DGNOIAMIIEE<FLMECONOJPA>();
	}

	public void DMACILDKJIL()
	{
	}

	public T ODCBCLAGCEA<T>() where T : KIKJAOJAJON
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out OMJIKEIKBOA DADOPOJBBPO))
		{
			int jFDBEBMJNEE = (int)DADOPOJBBPO;
			return ODCBCLAGCEA<T>(jFDBEBMJNEE);
		}
		return null;
	}
}
