using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class DCCCLBHPGFL
{
	public readonly uint CAPFJNDIMAF;

	private readonly Func<uint, CFHKLIAJCDN> FDOCBJAOJGB;

	private readonly bool OHIEDPICMPP;

	private readonly uint NEPNPKFBCKD;

	private readonly uint AEKINOGCAKJ;

	private bool BALCLDHLOAJ;

	private bool MNEMJGCLPLD;

	private uint KKCEFCMAOEJ;

	private uint KNEFIKHKPPH;

	private IKGEDAEGMDH GBPJMGNPACE;

	[CompilerGenerated]
	private IKGEDAEGMDH OONCGNNMCAC__BackingField;

	public IKGEDAEGMDH JICPAABPLBH
	{
		[CompilerGenerated]
		get
		{
			return OONCGNNMCAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OONCGNNMCAC__BackingField = value;
		}
	}

	private IKGEDAEGMDH PMKOFFAGEAP(IReadOnlyList<DEADNLFFIOM> BJFADKFHDDO)
	{
		if (CAPFJNDIMAF == 0 || BJFADKFHDDO == null)
		{
			MNEMJGCLPLD = true;
			return default;
		}
		DEADNLFFIOM? dEADNLFFIOM = null;
		for (int i = 0; i < BJFADKFHDDO.Count; i++)
		{
			DEADNLFFIOM value = BJFADKFHDDO.get_Item(i);
			if (value.MBJEKCKOAJM is BFJMDODNFDK bFJMDODNFDK && bFJMDODNFDK.CAPFJNDIMAF == CAPFJNDIMAF && !value.MKLKIMEMKAM && !value.LADOMFNPHAO && !value.DIDKOHGHABA && (!OHIEDPICMPP || bFJMDODNFDK.EJNJEKKMDMC != NEPNPKFBCKD || bFJMDODNFDK.PKAELGHNPLD != AEKINOGCAKJ))
			{
				if (value.IMHEENIFJDM || dEADNLFFIOM.HasValue)
				{
					MNEMJGCLPLD = true;
					return default;
				}
				dEADNLFFIOM = value;
			}
		}
		if (!dEADNLFFIOM.HasValue)
		{
			if (!BALCLDHLOAJ || MNEMJGCLPLD)
			{
				return default;
			}
			return GBPJMGNPACE;
		}
		DEADNLFFIOM value2 = dEADNLFFIOM.Value;
		BFJMDODNFDK bFJMDODNFDK2 = (BFJMDODNFDK)value2.MBJEKCKOAJM;
		CFHKLIAJCDN cFHKLIAJCDN = FDOCBJAOJGB(value2.BFNMHCFDELN);
		GBPJMGNPACE = new IKGEDAEGMDH(cFHKLIAJCDN != null, (cFHKLIAJCDN != null) ? (bFJMDODNFDK2.PKAELGHNPLD + cFHKLIAJCDN.LECHENBJCOG) : 0u, value2.MICOJKOEJPG);
		BALCLDHLOAJ = true;
		MNEMJGCLPLD = false;
		KKCEFCMAOEJ = bFJMDODNFDK2.EJNJEKKMDMC;
		KNEFIKHKPPH = bFJMDODNFDK2.PKAELGHNPLD;
		return GBPJMGNPACE;
	}

	public IKGEDAEGMDH JLMICOGNMBA(IReadOnlyList<DEADNLFFIOM> BJFADKFHDDO)
	{
		JICPAABPLBH = PMKOFFAGEAP(BJFADKFHDDO);
		return JICPAABPLBH;
	}

	public DCCCLBHPGFL(uint OPKGGMEDAML, Func<uint, CFHKLIAJCDN> AIKKOOIMFMN, DCCCLBHPGFL AEPJJGGOCLM = null)
	{
		CAPFJNDIMAF = OPKGGMEDAML;
		FDOCBJAOJGB = AIKKOOIMFMN;
		OHIEDPICMPP = AEPJJGGOCLM?.BALCLDHLOAJ ?? false;
		NEPNPKFBCKD = AEPJJGGOCLM?.KKCEFCMAOEJ ?? 0;
		AEKINOGCAKJ = AEPJJGGOCLM?.KNEFIKHKPPH ?? 0;
	}
}
