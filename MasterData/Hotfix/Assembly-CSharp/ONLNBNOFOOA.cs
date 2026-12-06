using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class ONLNBNOFOOA<T> : DFNENOFBAJM where T : EFCONHDMOAA, new()
{
	private Transform HKNFKNKOAFG;

	private Transform KNAMIMPBGML;

	private string AJDDFDIOEFO;

	private Queue<EFCONHDMOAA> BIDAOKJLHHC;

	private Queue<JGPBBPNAOMA> DPMENJJJAOG;

	private JBLPJHGOEJL BOLKJGCICLC;

	public void HDOHIOILNED()
	{
		BOLKJGCICLC?.HNPGLFMMBGJ();
	}

	private void PAGFAABHEIO(EFCONHDMOAA OIAPNLFMIFI)
	{
		BIDAOKJLHHC.Enqueue(OIAPNLFMIFI);
		OIAPNLFMIFI.MFAEDABLJDB.transform.SetParent(HKNFKNKOAFG);
	}

	public ONLNBNOFOOA()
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

	private EFCONHDMOAA GMBACJEEACH(JGPBBPNAOMA DMLAAAJAFLL)
	{
		EFCONHDMOAA eFCONHDMOAA;
		if (BIDAOKJLHHC.Count == 0)
		{
			eFCONHDMOAA = new T();
			string lJOKKHADJFE = string.Format("{0}/{1}", "Assets/_UI", AJDDFDIOEFO);
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, HKNFKNKOAFG);
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			eFCONHDMOAA.GDCNKNLNPAN(gameObject);
		}
		else
		{
			eFCONHDMOAA = BIDAOKJLHHC.Dequeue();
		}
		eFCONHDMOAA.NLIODEOLIOF(DMLAAAJAFLL);
		eFCONHDMOAA.MFAEDABLJDB.transform.SetParent(KNAMIMPBGML);
		return eFCONHDMOAA;
	}

	public void LDLOOKIHCMO(List<JGPBBPNAOMA> JPFCMHEDDEJ)
	{
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			DPMENJJJAOG.Enqueue(JPFCMHEDDEJ.get_Item(i));
		}
		BOLKJGCICLC.ABIICOBLCLM();
	}

	public void GCOIBHGFMOC()
	{
		BOLKJGCICLC.MHEEICBDOEE();
		int count = BIDAOKJLHHC.Count;
		for (int i = 0; i < count; i++)
		{
			EFCONHDMOAA eFCONHDMOAA = BIDAOKJLHHC.Dequeue();
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(eFCONHDMOAA.MFAEDABLJDB);
		}
		BIDAOKJLHHC.Clear();
	}

	public void LPGHBBNLIFA(string IPHKEPIABKB, JBLPJHGOEJL PBDLEPADONJ)
	{
		AJDDFDIOEFO = IPHKEPIABKB;
		BOLKJGCICLC = PBDLEPADONJ;
		BIDAOKJLHHC = new Queue<EFCONHDMOAA>(BOLKJGCICLC.PMMOBDFIGNP + 1);
		DPMENJJJAOG = new Queue<JGPBBPNAOMA>(8);
		BOLKJGCICLC.LPGHBBNLIFA(DPMENJJJAOG, GMBACJEEACH, PAGFAABHEIO);
	}

	public void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		BOLKJGCICLC?.LKOLLIOIEBI(PHLIBECGKMO);
	}

	public void LDLOOKIHCMO(JGPBBPNAOMA FCMKJABEDAA)
	{
		DPMENJJJAOG.Enqueue(FCMKJABEDAA);
		BOLKJGCICLC.ABIICOBLCLM();
	}

	public void JFMPBAPKJHD(Transform LMJPLGAGIJI, Transform PEELDABKPBN)
	{
		HKNFKNKOAFG = LMJPLGAGIJI;
		KNAMIMPBGML = PEELDABKPBN;
	}

	public void NIJCKENBIHJ(bool BDMBMEDNGNN = true)
	{
		if (BDMBMEDNGNN)
		{
			DPMENJJJAOG.Clear();
		}
		BOLKJGCICLC.BOOANDLFHCI();
	}
}
