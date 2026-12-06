using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;

public class NCALCIBJHLB : FMABEJIKOKB, KJKCOMAABEA, IAOOPEPOJDO
{
	[CompilerGenerated]
	private sealed class CDKOPJOJLOL
	{
		public PGJJCEPFMEL vh;

		public NCALCIBJHLB _003C_003E4__this;

		internal void JFIBOFDDKCP(uint id)
		{
			vh.BACGNJEFFDB();
			_003C_003E4__this.AJGJCHCCPNN.GCOIBHGFMOC(vh);
		}

		public CDKOPJOJLOL()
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
	}

	private HashSet<uint> MJIJBMDILPN = new HashSet<uint>();

	private HashSet<uint> ANPIELJEBLF = new HashSet<uint>();

	private Dictionary<uint, PGJJCEPFMEL> CJFNEOHGLLK = new Dictionary<uint, PGJJCEPFMEL>();

	private global::PLODOGMFFBO<PGJJCEPFMEL> AJGJCHCCPNN = new global::PLODOGMFFBO<PGJJCEPFMEL>(4, 64);

	private const float BFJOCGEBFDP = 0.1f;

	private float FMAJIIKDDJK;

	public override void Init()
	{
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		GNGCBBDALLC fJLCJIEGCKC = IPGDKGJKDNO.FJLCJIEGCKC;
		if (fJLCJIEGCKC == GNGCBBDALLC.Visible)
		{
			FIKJANOIAHI(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
		}
	}

	private HashSet<uint> IIMNOIPPJFJ()
	{
		if (!DMAIBPDOCDD.JOFCDBFLMNO.IAHEIAIKDDF.FGEEOABMPJP(GIHKAGKCKEL.EJNJEKKMDMC, out var MOOIAKONNFG))
		{
			return null;
		}
		return MOOIAKONNFG.IIMNOIPPJFJ();
	}

	private void LHNAHHIONAC()
	{
		MJIJBMDILPN.Clear();
		HashSet<uint> hashSet = IIMNOIPPJFJ();
		if (hashSet != null)
		{
			foreach (uint item in hashSet)
			{
				if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(item, out var PLJIMODMACH))
				{
					NCNLJOAEJGK nCNLJOAEJGK = PLJIMODMACH.COAJIAIFHLN.FHLDLJFHCML;
					MJIJBMDILPN.Add(nCNLJOAEJGK.GPNEDNDNELJ);
					if (!CJFNEOHGLLK.TryGetValue(nCNLJOAEJGK.GPNEDNDNELJ, out var value))
					{
						value = AJGJCHCCPNN.KIOMHMGBHLJ();
						value.MJBJPMMHCOB(nCNLJOAEJGK);
						value.CBBBACEDFIK();
						CJFNEOHGLLK.set_Item(nCNLJOAEJGK.GPNEDNDNELJ, value);
					}
				}
			}
		}
		ANPIELJEBLF.Clear();
		foreach (KeyValuePair<uint, PGJJCEPFMEL> item2 in CJFNEOHGLLK)
		{
			if (!MJIJBMDILPN.Contains(item2.Key))
			{
				ANPIELJEBLF.Add(item2.Key);
			}
		}
		foreach (uint item3 in ANPIELJEBLF)
		{
			CDKOPJOJLOL CS_0024_003C_003E8__locals6 = new CDKOPJOJLOL();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			if (CJFNEOHGLLK.TryGetValue(item3, out CS_0024_003C_003E8__locals6.vh))
			{
				CJFNEOHGLLK.Remove(item3);
				CS_0024_003C_003E8__locals6.vh.FPNOCLBEIFP((uint id) =>
				{
					CS_0024_003C_003E8__locals6.vh.BACGNJEFFDB();
					CS_0024_003C_003E8__locals6._003C_003E4__this.AJGJCHCCPNN.GCOIBHGFMOC(CS_0024_003C_003E8__locals6.vh);
				});
			}
		}
	}

	private void BNBBELHDDJH(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		FMAJIIKDDJK += fix64.EPKDOJLJKKD(PHLIBECGKMO, FFABEPFMOEI).AEGDKGKFIEC();
		if (FMAJIIKDDJK >= 0.1f)
		{
			LHNAHHIONAC();
			FMAJIIKDDJK = 0f;
		}
		foreach (PGJJCEPFMEL value in CJFNEOHGLLK.Values)
		{
			value.Update();
		}
	}

	void KJKCOMAABEA.GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		//ILSpy generated this explicit interface implementation from .override directive in BNBBELHDDJH
		this.BNBBELHDDJH(PHLIBECGKMO, FFABEPFMOEI);
	}

	public override void Destroy()
	{
		foreach (KeyValuePair<uint, PGJJCEPFMEL> item in CJFNEOHGLLK)
		{
			item.Value.BACGNJEFFDB();
			AJGJCHCCPNN.GCOIBHGFMOC(item.Value);
		}
		CJFNEOHGLLK.Clear();
		AJGJCHCCPNN.FCPGOMPBDOK();
	}

	private void FIKJANOIAHI(bool JMIBAFKJDJF)
	{
		if (DMAIBPDOCDD.JOFCDBFLMNO.IAHEIAIKDDF.FGEEOABMPJP(GIHKAGKCKEL.EJNJEKKMDMC, out var MOOIAKONNFG))
		{
			MOOIAKONNFG.NOJELNIJMGF(JMIBAFKJDJF);
		}
	}

	public NCALCIBJHLB(BDMBBEEBBJP AGFOOEIJDHF)
		: base(AGFOOEIJDHF)
	{
	}
}
