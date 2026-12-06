using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class LHLKJAODILF(MLGCBFDMNPA LBAGFFMFJLC) : global::AHAAAPDFHHJ<COAKJOFKDEN>(LBAGFFMFJLC)
{
	[CompilerGenerated]
	private bool LKIMBCBIFID__BackingField = true;

	protected override bool EBNEIDFOEPF
	{
		[CompilerGenerated]
		get
		{
			return LKIMBCBIFID__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LKIMBCBIFID__BackingField = value;
		}
	}

	protected override void HPEMFOAJBLD()
	{
		HCMEGELGGDA hCMEGELGGDA = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(IAMNDCLKDIB.GGCNAAFDMME);
		hCMEGELGGDA.GIEMFNGNNLG();
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(643u, IAMNDCLKDIB.GGCNAAFDMME, hCMEGELGGDA);
		hCMEGELGGDA.DCFFLEFFKLM();
		COGIONIMADL cOGIONIMADL = MBMFANKHLOG.IBFGDJBKDDO(IAMNDCLKDIB.GGCNAAFDMME);
		if (cOGIONIMADL != null && MBMFANKHLOG.FMLEICMBGAA(cOGIONIMADL.MHBILKBFIJM, out var _, out var EEDPIDDJKGL))
		{
			List<COGIONIMADL> list = global::CBJBMMNFNCJ<List<COGIONIMADL>>.BPNNBLKPKGL();
			MBMFANKHLOG.ACJNBHNFGIN<OEHOEIKKKMH>(list, cOGIONIMADL.MHBILKBFIJM + 1, EEDPIDDJKGL);
			COGIONIMADL cOGIONIMADL2 = null;
			uint num = 0u;
			for (int i = 0; i < list.Count; i++)
			{
				if (!FKMFKJHEBJL.GLHHCLDNIIE(out var PGNGAOJMPEF))
				{
					continue;
				}
				if (PGNGAOJMPEF.DMGIDECONIG != 0)
				{
					if (cOGIONIMADL2 == null || num != PGNGAOJMPEF.DMGIDECONIG)
					{
						cOGIONIMADL2 = list.get_Item(i);
					}
					else
					{
						NKHLABCOKNA nKHLABCOKNA = MBMFANKHLOG.NLOHPJAKHBI(list.get_Item(i));
						cOGIONIMADL2.CMGGLHPABHK.NFINBOEOCOC.Add(nKHLABCOKNA.HCJPPENCLFB);
					}
					num = PGNGAOJMPEF.DMGIDECONIG;
				}
				else
				{
					cOGIONIMADL2 = null;
					num = 0u;
				}
			}
		}
		KIKIGOOBEJP();
	}
}
