using System.Collections.Generic;

internal sealed class HNNLDIGAHNJ
{
	public const int BNEIKPMBJKL = 0;

	private const int JMAJEJGDBNG = 200;

	private const int PGJIHPGLGNJ = 300;

	private const int NBOMOLPJLKA = 400;

	private const int OGMMEONGKEG = 500;

	private const int JNPGANFKJDH = 600;

	private const int KBFEHFECGBJ = 700;

	private const int BKBJJFLPPKA = 800;

	private const int OHCIEDHEJMB = 900;

	private const uint GKCFDCNNMNM = 2u;

	private readonly Dictionary<uint, LECLJLKNHJI> NEKKIPPOBPN = new Dictionary<uint, LECLJLKNHJI>();

	private static bool OLDOAFMHNPH(GHCJGELIJML BBBCBJOMFIE, out uint MDGKPNMCALN)
	{
		MDGKPNMCALN = 0u;
		if (BBBCBJOMFIE == null)
		{
			return false;
		}
		switch (BBBCBJOMFIE.BFNMHCFDELN)
		{
		case PABGMDOBDPM.CanAccept:
			if (BBBCBJOMFIE.KAEHEKEHHOM == 2)
			{
				MDGKPNMCALN = BBBCBJOMFIE.IAIBHKIGMGF;
			}
			break;
		case PABGMDOBDPM.Doing:
			if (BBBCBJOMFIE.FGDGPFKEDMD == 2 && BBBCBJOMFIE.JGJAALBKNMA != 0)
			{
				MDGKPNMCALN = BBBCBJOMFIE.JGJAALBKNMA;
			}
			else if (BBBCBJOMFIE.KAEHEKEHHOM == 2)
			{
				MDGKPNMCALN = BBBCBJOMFIE.IAIBHKIGMGF;
			}
			break;
		case PABGMDOBDPM.CanFinish:
			if (BBBCBJOMFIE.FGDGPFKEDMD == 2)
			{
				MDGKPNMCALN = BBBCBJOMFIE.JGJAALBKNMA;
			}
			break;
		}
		return MDGKPNMCALN != 0;
	}

	public bool CFDOAINLGKB(uint EEIIEJNMGAP, out LECLJLKNHJI DCNCKLOKFJM)
	{
		DCNCKLOKFJM = default;
		if (EEIIEJNMGAP != 0)
		{
			return NEKKIPPOBPN.TryGetValue(EEIIEJNMGAP, out DCNCKLOKFJM);
		}
		return false;
	}

	public void OOBMAFNFHCM()
	{
		NEKKIPPOBPN.Clear();
		IReadOnlyDictionary<uint, GHCJGELIJML> readOnlyDictionary = JCFBEKBMEJI.DALEECININJ?.CPFACOEBHLF?.JBPDIDKHCFN;
		if (readOnlyDictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, GHCJGELIJML> item in readOnlyDictionary)
		{
			GHCJGELIJML value = item.Value;
			if (OLDOAFMHNPH(value, out var MDGKPNMCALN) && IDPOBMMBEFN(value, out var OFEAMDIDEMG) && (!NEKKIPPOBPN.TryGetValue(MDGKPNMCALN, out var value2) || (value2.GMMDDKGEFAI <= OFEAMDIDEMG && (value2.GMMDDKGEFAI != OFEAMDIDEMG || value2.LDAEOACEHHM.NIGNAOPNOIE > value.NIGNAOPNOIE))))
			{
				NEKKIPPOBPN.set_Item(MDGKPNMCALN, new LECLJLKNHJI(value, OFEAMDIDEMG));
			}
		}
	}

	private static bool IDPOBMMBEFN(GHCJGELIJML BBBCBJOMFIE, out int OFEAMDIDEMG)
	{
		OFEAMDIDEMG = 0;
		switch (BBBCBJOMFIE.NLCEOGLCJCH)
		{
		case KLHLNPFLBCH.Main:
			switch (BBBCBJOMFIE.BFNMHCFDELN)
			{
			case PABGMDOBDPM.CanAccept:
				OFEAMDIDEMG = 700;
				return true;
			case PABGMDOBDPM.Doing:
				OFEAMDIDEMG = 800;
				return true;
			case PABGMDOBDPM.CanFinish:
				OFEAMDIDEMG = 900;
				return true;
			}
			break;
		case KLHLNPFLBCH.Side:
			switch (BBBCBJOMFIE.BFNMHCFDELN)
			{
			case PABGMDOBDPM.CanAccept:
				OFEAMDIDEMG = 400;
				return true;
			case PABGMDOBDPM.Doing:
				OFEAMDIDEMG = 500;
				return true;
			case PABGMDOBDPM.CanFinish:
				OFEAMDIDEMG = 600;
				return true;
			}
			break;
		case KLHLNPFLBCH.FamousGun:
			switch (BBBCBJOMFIE.BFNMHCFDELN)
			{
			case PABGMDOBDPM.Doing:
				OFEAMDIDEMG = 200;
				return true;
			case PABGMDOBDPM.CanFinish:
				OFEAMDIDEMG = 300;
				return true;
			}
			break;
		}
		return false;
	}
}
