using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EKHDPFPMIKK : JFKCECHCMMP
{
	[CompilerGenerated]
	private List<uint> KAMIMMPJCIH__BackingField;

	[CompilerGenerated]
	private List<int> HNOEFMHMLGH__BackingField;

	public List<uint> PBNPHDDDOHB
	{
		[CompilerGenerated]
		get
		{
			return KAMIMMPJCIH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KAMIMMPJCIH__BackingField = value;
		}
	}

	public List<int> CMEMMMLKMOC
	{
		[CompilerGenerated]
		get
		{
			return HNOEFMHMLGH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HNOEFMHMLGH__BackingField = value;
		}
	}

	public EKHDPFPMIKK()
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

	private bool BKOOEELFODE(uint KOKKEMABOMA, int INBEPFFJIJG)
	{
		if (KOKKEMABOMA == 0 || INBEPFFJIJG == 0)
		{
			return true;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(KOKKEMABOMA);
		if (dataById.GKAOIJPACNM != 0)
		{
			List<HIHIFAFGBPG> list = JCFBEKBMEJI.AFHDFIAFOOI.GBAOOBFNIEM(KOKKEMABOMA);
			if (list == null)
			{
				return false;
			}
			int num = INBEPFFJIJG;
			foreach (HIHIFAFGBPG item in list)
			{
				int num2 = (int)(dataById.GKAOIJPACNM - item.EBIIFENCKDE);
				ICGIBJMKKJL.IIKAEJAGLLB(num2 >= 0, "最大使用次数小于已使用次数");
				num2 = Mathf.Max(num2, 0);
				num -= num2;
				if (num <= 0)
				{
					return true;
				}
			}
			return false;
		}
		return JCFBEKBMEJI.AFHDFIAFOOI.HPLADNICFDB(KOKKEMABOMA) >= INBEPFFJIJG;
	}

	public MKOACACMMOJ BKOOEELFODE(NOIBENINIII OLIOHPIGCIM, NOIBENINIII DKCCIKDMMLJ, CABOLFFPIPE JJKLPBJIONI, NBMOLDKLMIA EFJNAGEOFLA)
	{
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK;
		if (OLIOHPIGCIM != pMNDGJJMIOH.AGKLHECLKBL)
		{
			return MKOACACMMOJ.KPJMJDBIFAE;
		}
		for (int i = 0; i < PBNPHDDDOHB.Count; i++)
		{
			uint num = PBNPHDDDOHB.get_Item(i);
			int iNBEPFFJIJG = CMEMMMLKMOC.get_Item(i);
			if (!BKOOEELFODE(num, iNBEPFFJIJG))
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(num);
				string bOCLDIAIIEM = KOGHHNJMGHO.ALPNAACBMPL(PJJEJNAMPAL.CheckItem, oIJFLKHENML?.LOFOELMBDBM.EFBNCCHMFCE ?? num.ToString());
				return new MKOACACMMOJ(LKGCPLHEDDK.ItemCheckError, bOCLDIAIIEM);
			}
		}
		return MKOACACMMOJ.KPJMJDBIFAE;
	}

	public void CGCEFKBMKEB(uint IHCHOJFOAAJ, int INBEPFFJIJG)
	{
		PBNPHDDDOHB = new List<uint>();
		CMEMMMLKMOC = new List<int>();
		PBNPHDDDOHB.Add(IHCHOJFOAAJ);
		CMEMMMLKMOC.Add(INBEPFFJIJG);
	}

	public void CGCEFKBMKEB(List<uint> FJCKKPPFOEF, List<int> MDFKLHBLKGC)
	{
		ICGIBJMKKJL.IIKAEJAGLLB(FJCKKPPFOEF != null && MDFKLHBLKGC != null && FJCKKPPFOEF.Count == MDFKLHBLKGC.Count, "ItemConditition Info Error!");
		PBNPHDDDOHB = FJCKKPPFOEF;
		CMEMMMLKMOC = MDFKLHBLKGC;
	}
}
