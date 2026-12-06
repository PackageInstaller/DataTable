using System.Collections.Generic;

public class PNFIPJOHGPC : JJLHGCCHEDD
{
	private HashSet<KOBDBDHMMAP> EIPAOPDDILH = new HashSet<KOBDBDHMMAP>();

	private List<NOIBENINIII> JAEEHECDGNI = new List<NOIBENINIII>();

	private readonly OEKIFGPLMFM[] PHJNIJNIOAG = new OEKIFGPLMFM[1];

	private bool DJILIAALAOC;

	private readonly HashSet<KOBDBDHMMAP> BDFCOLAPMEF = new HashSet<KOBDBDHMMAP>();

	private readonly HashSet<KOBDBDHMMAP> BMPEEOGNBIB = new HashSet<KOBDBDHMMAP>();

	public override void ANFGKNDPANM(float PHLIBECGKMO)
	{
		DJILIAALAOC = true;
		foreach (KOBDBDHMMAP item in EIPAOPDDILH)
		{
			if (!BMPEEOGNBIB.Contains(item))
			{
				JAEEHECDGNI.Clear();
				BNLDIHEGMIB bNLDIHEGMIB = item.FJABCJPEOOM();
				if (bNLDIHEGMIB == null)
				{
					item.JFDNGNLAPGA(in JAEEHECDGNI);
					continue;
				}
				HashSet<GAOIAFMJJNA> nMCHHCKKFKA = item.NLNCLPNFFIP;
				PHJNIJNIOAG[0] = bNLDIHEGMIB;
				DMAIBPDOCDD.DDIEJIKCEEN.LKOGPJGLDIF(nMCHHCKKFKA, ref JAEEHECDGNI, PHJNIJNIOAG);
				PHJNIJNIOAG[0] = null;
				item.JFDNGNLAPGA(in JAEEHECDGNI);
			}
		}
		DJILIAALAOC = false;
		KIBNJNEKEJB();
	}

	public override void NHLCAJHFPLF()
	{
		KIBNJNEKEJB();
	}

	public void PJOLDGINECL(KOBDBDHMMAP OIHHJLNGEEL)
	{
		if (OIHHJLNGEEL != null)
		{
			if (DJILIAALAOC)
			{
				BMPEEOGNBIB.Remove(OIHHJLNGEEL);
				BDFCOLAPMEF.Add(OIHHJLNGEEL);
			}
			else
			{
				EIPAOPDDILH.Add(OIHHJLNGEEL);
			}
		}
	}

	private void KIBNJNEKEJB()
	{
		if (BDFCOLAPMEF.Count > 0)
		{
			foreach (KOBDBDHMMAP item in BDFCOLAPMEF)
			{
				EIPAOPDDILH.Add(item);
			}
			BDFCOLAPMEF.Clear();
		}
		if (BMPEEOGNBIB.Count <= 0)
		{
			return;
		}
		foreach (KOBDBDHMMAP item2 in BMPEEOGNBIB)
		{
			EIPAOPDDILH.Remove(item2);
		}
		BMPEEOGNBIB.Clear();
	}

	public void KAHPDLCHJAH(KOBDBDHMMAP OIHHJLNGEEL)
	{
		if (OIHHJLNGEEL != null)
		{
			if (DJILIAALAOC)
			{
				BDFCOLAPMEF.Remove(OIHHJLNGEEL);
				BMPEEOGNBIB.Add(OIHHJLNGEEL);
			}
			else
			{
				EIPAOPDDILH.Remove(OIHHJLNGEEL);
			}
		}
	}

	public override void LPGHBBNLIFA()
	{
	}

	public override void PAKCEIGMFDA()
	{
	}

	public override void GCOIBHGFMOC()
	{
		EIPAOPDDILH.Clear();
		BDFCOLAPMEF.Clear();
		BMPEEOGNBIB.Clear();
		DJILIAALAOC = false;
	}
}
