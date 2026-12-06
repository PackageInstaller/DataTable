using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal class ABHGBNFAPKH : MHENBDMLMAE
{
	[CompilerGenerated]
	private readonly List<NCNLJOAEJGK> KNMOCLLOCAC__BackingField;

	[CompilerGenerated]
	private readonly List<NCNLJOAEJGK> BNEMLAMEHMF__BackingField;

	[CompilerGenerated]
	private int KBJADKJOGBO__BackingField;

	[CompilerGenerated]
	private readonly List<NCNLJOAEJGK> GNHGBOMCJOM__BackingField;

	[CompilerGenerated]
	private int PDOAONKFKGO__BackingField;

	[CompilerGenerated]
	private NCNLJOAEJGK CEPOIGHGIJJ__BackingField;

	private readonly HCPODNHBODK IFDHCFBEFHA = new HCPODNHBODK();

	private readonly LOFFNBDMICK AKBKBCMAKHB = new LOFFNBDMICK();

	private List<NCNLJOAEJGK> FBNMEBPNENG
	{
		[CompilerGenerated]
		get
		{
			return KNMOCLLOCAC__BackingField;
		}
	}

	private List<NCNLJOAEJGK> KPNBJLOBBKF
	{
		[CompilerGenerated]
		get
		{
			return BNEMLAMEHMF__BackingField;
		}
	}

	public int KBKADDDKMCB
	{
		[CompilerGenerated]
		get
		{
			return KBJADKJOGBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBJADKJOGBO__BackingField = value;
		}
	}

	public List<NCNLJOAEJGK> FPKMKHOMGJA
	{
		[CompilerGenerated]
		get
		{
			return GNHGBOMCJOM__BackingField;
		}
	}

	public int DMMIEAOIJAI
	{
		[CompilerGenerated]
		get
		{
			return PDOAONKFKGO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDOAONKFKGO__BackingField = value;
		}
	}

	public NCNLJOAEJGK OJECABPCDMO
	{
		[CompilerGenerated]
		get
		{
			return CEPOIGHGIJJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CEPOIGHGIJJ__BackingField = value;
		}
	}

	public bool JEKAKGCNFDD => IFDHCFBEFHA.JEKAKGCNFDD;

	public void DNCGGGMEJPK(PCPPKIFLAPO PFMENLECKAF, KPMGCBPIFBH AGFOOEIJDHF, PMGBFDEGGDF GDOKBOKKDEA, AKMOPIFGKBB IEELGIJIDAL)
	{
		Clear();
		IFDHCFBEFHA.LPKNPCOLKDJ = FBNMEBPNENG;
		IFDHCFBEFHA.KPNBJLOBBKF = KPNBJLOBBKF;
		GDOKBOKKDEA.FCLCKDEFONL(AGFOOEIJDHF.BHHDFGNPJGE, IEELGIJIDAL, IFDHCFBEFHA, AGFOOEIJDHF);
		NCNLJOAEJGK nCNLJOAEJGK = IEELGIJIDAL.MIBCJKCDMDG(AGFOOEIJDHF.EDAKGPGPHHA);
		KBKADDDKMCB = DACJDNDJMAG.PHJCPBEEPGH(FBNMEBPNENG, nCNLJOAEJGK);
		FBNMEBPNENG.Add(nCNLJOAEJGK);
		KPNBJLOBBKF.Add(nCNLJOAEJGK);
		IBIOGJGINJN(PFMENLECKAF, nCNLJOAEJGK);
	}

	public void Clear()
	{
		FBNMEBPNENG.Clear();
		KPNBJLOBBKF.Clear();
		IFDHCFBEFHA.Clear();
		FPKMKHOMGJA.Clear();
		OJECABPCDMO = null;
	}

	private void IBIOGJGINJN(PCPPKIFLAPO PFMENLECKAF, NCNLJOAEJGK NBFCCOJHGKC)
	{
		FPKMKHOMGJA.Clear();
		int num = 0;
		for (int num2 = FBNMEBPNENG.Count - 1; num2 >= 0; num2--)
		{
			LOFFNBDMICK LAMKPHALNFA = AKBKBCMAKHB;
			if (PFMENLECKAF.NJHGAEGMDOC(FBNMEBPNENG.get_Item(num2).GPNEDNDNELJ, ref LAMKPHALNFA))
			{
				num = num2;
				break;
			}
		}
		int num3 = num;
		if (num != FBNMEBPNENG.Count - 1)
		{
			NCNLJOAEJGK objB = FBNMEBPNENG.get_Item(num + 1);
			NCNLJOAEJGK objB2 = FBNMEBPNENG.get_Item(num);
			bool flag = false;
			bool flag2 = false;
			for (int num4 = KPNBJLOBBKF.Count - 1; num4 >= 0; num4--)
			{
				if (!flag2 || object.Equals(KPNBJLOBBKF.get_Item(num4), objB2))
				{
					flag2 = false;
					flag = object.Equals(KPNBJLOBBKF.get_Item(num4), objB2);
				}
				if (flag2 || object.Equals(KPNBJLOBBKF.get_Item(num4), objB))
				{
					flag2 = true;
					flag = true;
				}
				if (flag)
				{
					LOFFNBDMICK LAMKPHALNFA2 = AKBKBCMAKHB;
					if (PFMENLECKAF.NJHGAEGMDOC(KPNBJLOBBKF.get_Item(num4).GPNEDNDNELJ, ref LAMKPHALNFA2))
					{
						num = num4;
						break;
					}
				}
			}
		}
		OJECABPCDMO = KPNBJLOBBKF.get_Item(num);
		FPKMKHOMGJA.Add(OJECABPCDMO);
		for (int i = num3 + 1; i < FBNMEBPNENG.Count; i++)
		{
			FPKMKHOMGJA.Add(FBNMEBPNENG.get_Item(i));
		}
		DMMIEAOIJAI = DACJDNDJMAG.PHJCPBEEPGH(FPKMKHOMGJA, NBFCCOJHGKC);
	}

	public ABHGBNFAPKH()
	{
		KNMOCLLOCAC__BackingField = new List<NCNLJOAEJGK>();
		BNEMLAMEHMF__BackingField = new List<NCNLJOAEJGK>();
		GNHGBOMCJOM__BackingField = new List<NCNLJOAEJGK>();
	}
}
