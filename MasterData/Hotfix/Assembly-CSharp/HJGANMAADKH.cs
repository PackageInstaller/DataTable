using System;
using System.Collections.Generic;
using System.Text;
using GF2.FixedMath;

public class HJGANMAADKH : FMABEJIKOKB, KJKCOMAABEA, GEPNBLDKMLJ, IAOOPEPOJDO
{
	private HashSet<CLPBLLKJCIG> OJENEJFBPLJ = new HashSet<CLPBLLKJCIG>();

	private float BNBMJLCNGLL;

	private HashSet<Type> KMAHHGNJFEG = new HashSet<Type>();

	private bool JIENFAEPNLM;

	private void DFDGLBKDCCA()
	{
		foreach (CLPBLLKJCIG item in OJENEJFBPLJ)
		{
			uint mKCJOCBBDMM = GIHKAGKCKEL.EJNJEKKMDMC;
			if (item.HDAOKPHDAHF(mKCJOCBBDMM))
			{
				item.FIGBNJFFPAI(GIHKAGKCKEL);
				item.MCJPFDOOONA.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.CancelHold, KBCCFPEPHBO.MEKONCAOKFG(GIHKAGKCKEL.JIKEGFMPGMP)));
				item.HKIGNENHJCO(mKCJOCBBDMM, DJDEMLDMDHL: false);
			}
		}
		OJENEJFBPLJ.Clear();
	}

	public void AKILPADMCLC()
	{
		KMAHHGNJFEG.Clear();
	}

	public bool HPFMKADJHNI(PMGDNBGNODK EHCBBKCJOAK)
	{
		if (JIENFAEPNLM)
		{
			return false;
		}
		if (GIHKAGKCKEL.EOOGFICNNAN == CCPAMCMKACC.Car)
		{
			return EHCBBKCJOAK == PMGDNBGNODK.CarAbsorbBox;
		}
		return EHCBBKCJOAK != PMGDNBGNODK.CarAbsorbBox;
	}

	public override void Destroy()
	{
	}

	public void NIELEHPLALM(CLPBLLKJCIG JKJCIBCJEDH)
	{
		OJENEJFBPLJ.Remove(JKJCIBCJEDH);
		uint mKCJOCBBDMM = GIHKAGKCKEL.EJNJEKKMDMC;
		if (JKJCIBCJEDH.HDAOKPHDAHF(mKCJOCBBDMM))
		{
			JKJCIBCJEDH.FIGBNJFFPAI(GIHKAGKCKEL);
			JKJCIBCJEDH.HKIGNENHJCO(mKCJOCBBDMM, DJDEMLDMDHL: false);
		}
	}

	private void KLGMNLCDHFC(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		DFDGLBKDCCA();
	}

	void GEPNBLDKMLJ.ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		//ILSpy generated this explicit interface implementation from .override directive in KLGMNLCDHFC
		this.KLGMNLCDHFC(ref BLBAOLKJKLI);
	}

	public void FMHKHKFDJNL<T>() where T : CLPBLLKJCIG
	{
		Type typeFromHandle = typeof(T);
		if (KMAHHGNJFEG.Contains(typeFromHandle))
		{
			KMAHHGNJFEG.Remove(typeFromHandle);
		}
	}

	private void KJMDGMOCEJC(ref ENCGPDILLCN BLBAOLKJKLI)
	{
	}

	void GEPNBLDKMLJ.ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		//ILSpy generated this explicit interface implementation from .override directive in KJMDGMOCEJC
		this.KJMDGMOCEJC(ref BLBAOLKJKLI);
	}

	public void PIBNCNLBAKG<T>() where T : CLPBLLKJCIG
	{
		Type typeFromHandle = typeof(T);
		if (!KMAHHGNJFEG.Contains(typeFromHandle))
		{
			KMAHHGNJFEG.Add(typeFromHandle);
		}
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		GNGCBBDALLC fJLCJIEGCKC = IPGDKGJKDNO.FJLCJIEGCKC;
		if (fJLCJIEGCKC == GNGCBBDALLC.MaskInteract)
		{
			JIENFAEPNLM = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
		}
	}

	private void BNBBELHDDJH(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		foreach (CLPBLLKJCIG item in OJENEJFBPLJ)
		{
			bool flag = item.KGAIBFLFONA(GIHKAGKCKEL) && item.FKKGGOBGFKE(GIHKAGKCKEL, BNBMJLCNGLL) && AJADAPPNDAD(item);
			uint mKCJOCBBDMM = GIHKAGKCKEL.EJNJEKKMDMC;
			if (item.HDAOKPHDAHF(mKCJOCBBDMM) != flag)
			{
				if (flag)
				{
					item.HLJJBFMFKNL(GIHKAGKCKEL);
				}
				else
				{
					item.FIGBNJFFPAI(GIHKAGKCKEL);
				}
				item.HKIGNENHJCO(mKCJOCBBDMM, flag);
			}
		}
	}

	void KJKCOMAABEA.GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		//ILSpy generated this explicit interface implementation from .override directive in BNBBELHDDJH
		this.BNBBELHDDJH(PHLIBECGKMO, FFABEPFMOEI);
	}

	public string GNMPPAOPFLM()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (CLPBLLKJCIG item in OJENEJFBPLJ)
		{
			uint mKCJOCBBDMM = GIHKAGKCKEL.EJNJEKKMDMC;
			bool flag = item.HDAOKPHDAHF(mKCJOCBBDMM);
			stringBuilder.Append($"{item.GNMPPAOPFLM()},是否通过交互判断：{flag}");
			if (!flag)
			{
				bool flag2 = item.KGAIBFLFONA(GIHKAGKCKEL);
				bool flag3 = item.FKKGGOBGFKE(GIHKAGKCKEL, BNBMJLCNGLL);
				stringBuilder.Append($",面向检测：{flag3},交互物可交互检查：{flag2}");
			}
			stringBuilder.Append("\n");
		}
		return stringBuilder.ToString();
	}

	private bool AJADAPPNDAD(CLPBLLKJCIG JKJCIBCJEDH)
	{
		if (KMAHHGNJFEG.Count != 0)
		{
			return KMAHHGNJFEG.Contains(JKJCIBCJEDH.GetType());
		}
		return true;
	}

	public override void Init()
	{
	}

	public void CGMPJKBBACA(CLPBLLKJCIG JKJCIBCJEDH)
	{
		OJENEJFBPLJ.Add(JKJCIBCJEDH);
	}

	public HJGANMAADKH(BDMBBEEBBJP AGFOOEIJDHF)
		: base(AGFOOEIJDHF)
	{
		BNBMJLCNGLL = (float)LKPKEOCIFAI.FNDKCHDODEH.GDBKKPEPCCI / 2f;
	}
}
