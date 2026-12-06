using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class HAICEOEAKOA<T> : IEGBLOGADNI where T : HPEFBLANMMJ, new()
{
	private Transform HKNFKNKOAFG;

	private Transform KNAMIMPBGML;

	private string AJDDFDIOEFO;

	private Queue<HPEFBLANMMJ> BIDAOKJLHHC;

	private Queue<JJOEEGPJMJH> DPMENJJJAOG;

	private PAFKGJJLBBB BOLKJGCICLC;

	public void LPGHBBNLIFA(string IPHKEPIABKB, PAFKGJJLBBB PBDLEPADONJ)
	{
		AJDDFDIOEFO = IPHKEPIABKB;
		BOLKJGCICLC = PBDLEPADONJ;
		BIDAOKJLHHC = new Queue<HPEFBLANMMJ>(BOLKJGCICLC.PMMOBDFIGNP + 1);
		DPMENJJJAOG = new Queue<JJOEEGPJMJH>(8);
		BOLKJGCICLC.LPGHBBNLIFA(DPMENJJJAOG, GMBACJEEACH, PAGFAABHEIO);
	}

	public void HDOHIOILNED()
	{
		BOLKJGCICLC?.HNPGLFMMBGJ();
	}

	public void GCOIBHGFMOC()
	{
		BOLKJGCICLC.MHEEICBDOEE();
		int count = BIDAOKJLHHC.Count;
		for (int i = 0; i < count; i++)
		{
			HPEFBLANMMJ hPEFBLANMMJ = BIDAOKJLHHC.Dequeue();
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(hPEFBLANMMJ.MFAEDABLJDB);
		}
		BIDAOKJLHHC.Clear();
	}

	public void NIJCKENBIHJ(bool BDMBMEDNGNN = true)
	{
		if (BDMBMEDNGNN)
		{
			DPMENJJJAOG.Clear();
		}
		BOLKJGCICLC.BOOANDLFHCI();
	}

	private HPEFBLANMMJ GMBACJEEACH(JJOEEGPJMJH DMLAAAJAFLL)
	{
		HPEFBLANMMJ hPEFBLANMMJ;
		if (BIDAOKJLHHC.Count == 0)
		{
			hPEFBLANMMJ = new T();
			string lJOKKHADJFE = string.Format("{0}/{1}", "Assets/_UI", AJDDFDIOEFO);
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, HKNFKNKOAFG);
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			hPEFBLANMMJ.GDCNKNLNPAN(gameObject);
		}
		else
		{
			hPEFBLANMMJ = BIDAOKJLHHC.Dequeue();
		}
		hPEFBLANMMJ.NLIODEOLIOF(DMLAAAJAFLL);
		hPEFBLANMMJ.MFAEDABLJDB.transform.SetParent(KNAMIMPBGML);
		return hPEFBLANMMJ;
	}

	public HAICEOEAKOA()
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

	public void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		BOLKJGCICLC?.LKOLLIOIEBI(PHLIBECGKMO);
	}

	private void PAGFAABHEIO(HPEFBLANMMJ OIAPNLFMIFI)
	{
		BIDAOKJLHHC.Enqueue(OIAPNLFMIFI);
		OIAPNLFMIFI.MFAEDABLJDB.transform.SetParent(HKNFKNKOAFG);
	}

	public void LDLOOKIHCMO(JJOEEGPJMJH FCMKJABEDAA)
	{
		DPMENJJJAOG.Enqueue(FCMKJABEDAA);
		BOLKJGCICLC.ABIICOBLCLM();
	}

	public void JFMPBAPKJHD(Transform LMJPLGAGIJI, Transform PEELDABKPBN)
	{
		HKNFKNKOAFG = LMJPLGAGIJI;
		KNAMIMPBGML = PEELDABKPBN;
	}

	public void LDLOOKIHCMO(List<JJOEEGPJMJH> JPFCMHEDDEJ)
	{
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			DPMENJJJAOG.Enqueue(JPFCMHEDDEJ.get_Item(i));
		}
		BOLKJGCICLC.ABIICOBLCLM();
	}
}
