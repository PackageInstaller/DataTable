using System.Collections.Generic;
using UnityEngine;

public abstract class JBGIKFEFICP
{
	private JDHIIIPEEPG FOBHFKKEGOA;

	private JDHIIIPEEPG MAKFJJHPDBF;

	protected LayerMask JPBHFPKBEND;

	protected Transform CGALHNDBCOK;

	private List<int> MANMBNFNGPG = new List<int>(32);

	private List<Collider> NGCGCPHOOJB = new List<Collider>(32);

	private List<int> ADPMPGMEPPA = new List<int>(32);

	private List<Collider> CELFCPAIJHN = new List<Collider>(32);

	protected unsafe Collider[] DFJGEJEAIEB
	{
		get
		{
			if ((int)(*(double*)(nint)/*Error near IL_0001: Stack underflow*/) == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	protected void LPGHBBNLIFA(Transform PPJGFEAOAKE, LayerMask BCDLGENOHEG, JDHIIIPEEPG JAJLPLAJDGB, JDHIIIPEEPG GADPKDHJAGC)
	{
		GCOIBHGFMOC();
		JPBHFPKBEND = BCDLGENOHEG;
		CGALHNDBCOK = PPJGFEAOAKE;
		FOBHFKKEGOA = JAJLPLAJDGB;
		MAKFJJHPDBF = GADPKDHJAGC;
	}

	protected abstract int MOKAMFDGMGG();

	public void GCOIBHGFMOC()
	{
		if (MAKFJJHPDBF != null && NGCGCPHOOJB.Count > 0)
		{
			for (int i = 0; i < NGCGCPHOOJB.Count; i++)
			{
				Collider collider = NGCGCPHOOJB.get_Item(i);
				if (collider != null)
				{
					MAKFJJHPDBF(collider);
				}
			}
		}
		FOBHFKKEGOA = null;
		MAKFJJHPDBF = null;
		JPBHFPKBEND = 0;
		NGCGCPHOOJB.Clear();
		MANMBNFNGPG.Clear();
		CELFCPAIJHN.Clear();
		ADPMPGMEPPA.Clear();
	}

	public void Update()
	{
		if ((FOBHFKKEGOA == null && MAKFJJHPDBF == null) || JPBHFPKBEND.value == 0)
		{
			return;
		}
		int num = MOKAMFDGMGG();
		ADPMPGMEPPA.Clear();
		CELFCPAIJHN.Clear();
		for (int i = 0; i < num; i++)
		{
			Collider collider = DFJGEJEAIEB[i];
			DFJGEJEAIEB[i] = null;
			ADPMPGMEPPA.Add(collider.GetInstanceID());
			CELFCPAIJHN.Add(collider);
		}
		if (FOBHFKKEGOA != null)
		{
			for (int j = 0; j < num; j++)
			{
				if (!MANMBNFNGPG.Contains(ADPMPGMEPPA.get_Item(j)))
				{
					FOBHFKKEGOA(CELFCPAIJHN.get_Item(j));
				}
			}
		}
		if (MAKFJJHPDBF != null)
		{
			for (int k = 0; k < MANMBNFNGPG.Count; k++)
			{
				if (!ADPMPGMEPPA.Contains(MANMBNFNGPG.get_Item(k)))
				{
					Collider collider2 = NGCGCPHOOJB.get_Item(k);
					if (collider2 != null)
					{
						MAKFJJHPDBF(collider2);
					}
				}
			}
		}
		List<Collider> cELFCPAIJHN = CELFCPAIJHN;
		List<Collider> nGCGCPHOOJB = NGCGCPHOOJB;
		NGCGCPHOOJB = cELFCPAIJHN;
		CELFCPAIJHN = nGCGCPHOOJB;
		List<int> aDPMPGMEPPA = ADPMPGMEPPA;
		List<int> mANMBNFNGPG = MANMBNFNGPG;
		MANMBNFNGPG = aDPMPGMEPPA;
		ADPMPGMEPPA = mANMBNFNGPG;
	}
}
