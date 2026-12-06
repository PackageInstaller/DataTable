using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class PJOIKHJECGH
{
	private readonly List<BGNBLFECOPE> FMLFKLHMJJK = new List<BGNBLFECOPE>();

	[CompilerGenerated]
	private JOJHJILBGOG FFOFOBKPMKD__BackingField;

	public Action KNGEEAGMJOE;

	[CompilerGenerated]
	private bool PBFPEIOCDBA__BackingField;

	[CompilerGenerated]
	private bool OENKOIMOFKM__BackingField;

	public JOJHJILBGOG BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public bool HLPEHODEAKL
	{
		[CompilerGenerated]
		get
		{
			return PBFPEIOCDBA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PBFPEIOCDBA__BackingField = value;
		}
	}

	public bool NKFBJONOBFP
	{
		[CompilerGenerated]
		get
		{
			return OENKOIMOFKM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OENKOIMOFKM__BackingField = value;
		}
	}

	public void Start()
	{
		BFNMHCFDELN = JOJHJILBGOG.Running;
	}

	public void CMDIPCEEPHO()
	{
		if (BFNMHCFDELN < JOJHJILBGOG.End)
		{
			BFNMHCFDELN = JOJHJILBGOG.Abort;
			for (int i = 0; i < FMLFKLHMJJK.Count; i++)
			{
				FMLFKLHMJJK.get_Item(i).CMDIPCEEPHO();
			}
		}
	}

	public void IFEOEGOLKAI()
	{
		if (BFNMHCFDELN != JOJHJILBGOG.Running)
		{
			return;
		}
		foreach (BGNBLFECOPE item in FMLFKLHMJJK)
		{
			item.IFEOEGOLKAI();
			if (BFNMHCFDELN != JOJHJILBGOG.Running)
			{
				break;
			}
			if (item.GMKCODKAEKE)
			{
				CMDIPCEEPHO();
				break;
			}
		}
	}

	public BGNBLFECOPE AJFNGMFJPAG()
	{
		BGNBLFECOPE bGNBLFECOPE = new BGNBLFECOPE();
		FMLFKLHMJJK.Add(bGNBLFECOPE);
		return bGNBLFECOPE;
	}

	public PJOIKHJECGH JEKAPBCHDAD(ALGKEBNCLDD OILPNILJAGG)
	{
		AJFNGMFJPAG().KIPLBJAPPDH(OILPNILJAGG);
		return this;
	}

	public void LKOLLIOIEBI(float PHLIBECGKMO, NOIBENINIII AGFOOEIJDHF)
	{
		if (BFNMHCFDELN != JOJHJILBGOG.Running)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < FMLFKLHMJJK.Count; i++)
		{
			BGNBLFECOPE bGNBLFECOPE = FMLFKLHMJJK.get_Item(i);
			if (!bGNBLFECOPE.ANCLLGMIGPE)
			{
				bGNBLFECOPE.LKOLLIOIEBI(PHLIBECGKMO, AGFOOEIJDHF);
				if (BFNMHCFDELN != JOJHJILBGOG.Running)
				{
					return;
				}
				if (bGNBLFECOPE.GMKCODKAEKE)
				{
					CMDIPCEEPHO();
					return;
				}
				if (!bGNBLFECOPE.ANCLLGMIGPE)
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			BFNMHCFDELN = JOJHJILBGOG.End;
		}
	}
}
