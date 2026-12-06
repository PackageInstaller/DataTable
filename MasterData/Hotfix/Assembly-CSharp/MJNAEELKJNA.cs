using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class MJNAEELKJNA : global::CNKJFNHAEPF<PGIAAAMODAM>
{
	private List<JFBJECAJJFP> BAFKHHPCOAB = new List<JFBJECAJJFP>();

	private List<JFBJECAJJFP> MJPLFKJKEFO = new List<JFBJECAJJFP>();

	private void NDCHFHKFMBP()
	{
		foreach (JFBJECAJJFP item in new List<JFBJECAJJFP>(BAFKHHPCOAB))
		{
			item.HCDLKCNIDHJ();
		}
	}

	public sealed override void KHKKOIACPJF(ODBPJMAPHKG CKAAEELGKDP)
	{
		AGAKLCLLJEN.FPNPPHIPMGF(AJEIKDPGGEK.BKFJAAAGBMG, ECACABAAFDJ: true);
		AGAKLCLLJEN.FPNPPHIPMGF(AJEIKDPGGEK.DNCIMIPOOLA, ECACABAAFDJ: false);
		Singleton<MessageSystemEx>.Instance.AddListener(301034u, PALMMNCMNHJ);
		Singleton<MessageSystemEx>.Instance.AddListener(301030u, BJDOOFJEAKP);
		Singleton<MessageSystemEx>.Instance.AddListener(301031u, NFACBBGLDEA);
		Singleton<MessageSystemEx>.Instance.AddListener(301032u, BJIFJGIGBDG);
		Singleton<MessageSystemEx>.Instance.AddListener(301033u, OACBHDMCFGJ);
	}

	private void BJIFJGIGBDG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void BJDOOFJEAKP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public void MBPNALPEHLK(JFBJECAJJFP LIIAEDJDEMG)
	{
		BAFKHHPCOAB.Remove(LIIAEDJDEMG);
		MJPLFKJKEFO.Add(LIIAEDJDEMG);
	}

	private void OACBHDMCFGJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void PALMMNCMNHJ(string JKPOBAHELJM, float LMPKNNDBFFF)
	{
		JFBJECAJJFP jFBJECAJJFP = ICDOGLABGLK();
		jFBJECAJJFP.PKBKGFGNFBL(JKPOBAHELJM, LMPKNNDBFFF);
		jFBJECAJJFP.FJCKNDEFDKB();
	}

	[CompilerGenerated]
	private void DHANHDKELAN(JFBJECAJJFP OMOKFOCADMA)
	{
		MBPNALPEHLK(OMOKFOCADMA);
	}

	private void PALMMNCMNHJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint iPHIGCPAMGO = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		float lMPKNNDBFFF = (float)DKMPBDOFJNA.NGKDJOAJPGD;
		string jKPOBAHELJM = HOMJKCMHFCE.OEFJKLGKDEC((int)iPHIGCPAMGO);
		PALMMNCMNHJ(jKPOBAHELJM, lMPKNNDBFFF);
	}

	private void NFACBBGLDEA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301034u, PALMMNCMNHJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301030u, BJDOOFJEAKP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301031u, NFACBBGLDEA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301032u, BJIFJGIGBDG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301033u, OACBHDMCFGJ);
	}

	public JFBJECAJJFP ICDOGLABGLK()
	{
		int count = MJPLFKJKEFO.Count;
		if (count == 0)
		{
			if (BAFKHHPCOAB.Count == 0)
			{
				GameObject gameObject = AJEIKDPGGEK.DNCIMIPOOLA.gameObject;
				JFBJECAJJFP jFBJECAJJFP = new JFBJECAJJFP();
				jFBJECAJJFP.JFMPBAPKJHD(gameObject);
				jFBJECAJJFP.AABGAEPKMDC((JFBJECAJJFP OMOKFOCADMA) =>
				{
					MBPNALPEHLK(OMOKFOCADMA);
				});
				int num = count;
				jFBJECAJJFP.PFCMEJCNCJO(num);
				MJPLFKJKEFO.Insert(num, jFBJECAJJFP);
			}
			else
			{
				NDCHFHKFMBP();
			}
		}
		if (MJPLFKJKEFO.Count == 0)
		{
			Debug.LogError("数量不足");
			return null;
		}
		JFBJECAJJFP jFBJECAJJFP2 = MJPLFKJKEFO.get_Item(MJPLFKJKEFO.Count - 1);
		MJPLFKJKEFO.RemoveAt(MJPLFKJKEFO.Count - 1);
		BAFKHHPCOAB.Add(jFBJECAJJFP2);
		return jFBJECAJJFP2;
	}
}
