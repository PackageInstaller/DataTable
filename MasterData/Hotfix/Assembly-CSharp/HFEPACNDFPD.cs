using System.Runtime.CompilerServices;
using UnityEngine;

public class HFEPACNDFPD : FCPEIKLHALJ
{
	public int GHKKAOPFCFI = 1;

	public int IKMIBMKJOLH = 3;

	public float EKEMCDHGNKL = 1.5f;

	public GameObject HLBECNOEACF;

	public GameObject DLHKKEBFIBJ;

	public GameObject MJKOJPKODFO;

	public GameObject OHLPEKPJPIG;

	public override void BHJJHABHLIL(MonsterBase IGHOKCLHMJE)
	{
		if (ABJMFPKFPCC != null)
		{
			ABJMFPKFPCC.OICPBBBMPPH -= Time.deltaTime;
			if (GHKKAOPFCFI != 0 && GHKKAOPFCFI >= IKMIBMKJOLH)
			{
				GHKKAOPFCFI = 0;
				PLAIJJFCMBB();
				ILJGOEHKPFH(IGHOKCLHMJE);
				AEDFNKOPEKF = true;
			}
			if (!AEDFNKOPEKF)
			{
				BHMEPLNKGKA();
			}
		}
	}

	public override void HMIFNPKNFHN(MonsterBase IGHOKCLHMJE)
	{
		base.HMIFNPKNFHN(IGHOKCLHMJE);
	}

	public unsafe override void BHMEPLNKGKA()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
		if ((float)/*Error near IL_0006: Stack underflow*/ != (float)/*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(float*)(nint)/*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Invalid field token*/;
	}

	public void PLAIJJFCMBB()
	{
		DLHKKEBFIBJ.SetActive(GHKKAOPFCFI == 1);
		MJKOJPKODFO.SetActive(GHKKAOPFCFI == 2);
		OHLPEKPJPIG.SetActive(GHKKAOPFCFI == 3);
	}

	public void ILJGOEHKPFH(MonsterBase IGHOKCLHMJE)
	{
		ExplosionBoom component = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.BoomEffect, IGHOKCLHMJE.transform.position, Quaternion.identity).GetComponent<ExplosionBoom>();
		component.elementProperty = new FIOBGBFIHDB(ABJMFPKFPCC.JKJFFNKCNIF);
		component.elementProperty.EDNHLIPEAFN = ABJMFPKFPCC.EDNHLIPEAFN;
		component.elementProperty.OICPBBBMPPH = ABJMFPKFPCC.OICPBBBMPPH;
		component.elementProperty.DJBFJOBJEHN = ABJMFPKFPCC.DJBFJOBJEHN;
		component.elementProperty.OAGHCNJHBFJ = ABJMFPKFPCC.OAGHCNJHBFJ;
		component.elementProperty.CAGJLCGHNGI = ABJMFPKFPCC.CAGJLCGHNGI;
		component.elementProperty.PCKKJKAIPJN = ABJMFPKFPCC.PCKKJKAIPJN;
		if (component.damageNum <= 0)
		{
			component.damageNum += (int)component.elementProperty.OAGHCNJHBFJ;
		}
		component.NHLNHGCMBBC(EKEMCDHGNKL);
	}

	public void HOAIBNMJHJO(GameObject CCJHJFFLPJD)
	{
		AEDFNKOPEKF = false;
		GHKKAOPFCFI = 1;
		HLBECNOEACF = CCJHJFFLPJD;
		DLHKKEBFIBJ = HLBECNOEACF.transform.Find("BoomSign01").gameObject;
		MJKOJPKODFO = HLBECNOEACF.transform.Find("BoomSign02").gameObject;
		OHLPEKPJPIG = HLBECNOEACF.transform.Find("BoomSign03").gameObject;
		PLAIJJFCMBB();
	}

	public HFEPACNDFPD(FIOBGBFIHDB ABJMFPKFPCC)
		: base(ABJMFPKFPCC)
	{
		int count = ABJMFPKFPCC.PCKKJKAIPJN.Count;
		for (int i = 0; i < count; i++)
		{
			if (ABJMFPKFPCC.PCKKJKAIPJN.get_Item(i) == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().AJAHIMOEONH)
			{
				EKEMCDHGNKL += 0.3f;
			}
			else if (ABJMFPKFPCC.PCKKJKAIPJN.get_Item(i) == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().PNIGENLNNND)
			{
				IKMIBMKJOLH--;
				IKMIBMKJOLH = Mathf.Clamp(IKMIBMKJOLH, 2, 5);
			}
		}
		GHKKAOPFCFI = 1;
	}
}
