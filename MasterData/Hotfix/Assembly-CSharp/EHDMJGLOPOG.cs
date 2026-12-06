using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;

public class EHDMJGLOPOG : ANBJENKDBBO
{
	private List<PJBGCFIAKBK> IGNDGHCABAE = new List<PJBGCFIAKBK>(3);

	public OEOACFNCOIJ GDBPJMCGOPL => IGNDGHCABAE.get_Item(0) as OEOACFNCOIJ;

	public MAMKFHCMJPM ICIDLMLLKFB => IGNDGHCABAE.get_Item(1) as MAMKFHCMJPM;

	public IPHPMKMBAKK HPGPJHLPAGN => IGNDGHCABAE.get_Item(2) as IPHPMKMBAKK;

	public OJNGHGODJGL MIIEDCEKMDL => IGNDGHCABAE.get_Item(3) as OJNGHGODJGL;

	public override void FLEEKHBILKG()
	{
		NHOKCIPANPL(new OEOACFNCOIJ());
		NHOKCIPANPL(new MAMKFHCMJPM());
		NHOKCIPANPL(new IPHPMKMBAKK());
		NHOKCIPANPL(new OJNGHGODJGL());
	}

	public unsafe void LKBPKEDOLGO(AOGHKBBKKJA JOEHCILNJKF)
	{
		IGNDGHCABAE.POGMEHPDBOA((PJBGCFIAKBK element) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < *(int*)(int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		IGNDGHCABAE.POGMEHPDBOA((PJBGCFIAKBK element, AOGHKBBKKJA serverData) =>
		{
			element.MKMDPCLEGDN(serverData);
		}, JOEHCILNJKF);
		IGNDGHCABAE.POGMEHPDBOA((PJBGCFIAKBK element) =>
		{
			element.PIDHEGPFBLJ();
		});
	}

	private void NHOKCIPANPL(PJBGCFIAKBK GKDMIBHGCOH)
	{
		IGNDGHCABAE.Add(GKDMIBHGCOH);
		GKDMIBHGCOH.CPHAJOBJLKL();
	}

	public void ALJNGBEKILL()
	{
		IGNDGHCABAE.POGMEHPDBOA((PJBGCFIAKBK element) =>
		{
			element.ALJNGBEKILL();
		});
	}

	public override void NICOKPIEMHN()
	{
		HNBJHEBJCLP();
	}

	public unsafe void OEIMHGBEHBF(RepeatedField<AOGHKBBKKJA> NAHPKBJNKBI)
	{
		IGNDGHCABAE.POGMEHPDBOA((PJBGCFIAKBK element) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < *(int*)(int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		IGNDGHCABAE.POGMEHPDBOA((PJBGCFIAKBK element) =>
		{
			element.NIJCKENBIHJ();
		});
		if (NAHPKBJNKBI != null)
		{
			for (int num = 0; num < NAHPKBJNKBI.Count; num++)
			{
				BDNMKOMGJCE jBMFNALODFH = BDNMKOMGJCE.FOCLMAONKKE(NAHPKBJNKBI[num]);
				bool flag = false;
				foreach (PJBGCFIAKBK item in IGNDGHCABAE)
				{
					if (item.HHBNFDNAFBE(jBMFNALODFH))
					{
						if (flag)
						{
							jBMFNALODFH = BDNMKOMGJCE.FOCLMAONKKE(NAHPKBJNKBI[num]);
						}
						item.OJPJAOGNPLN(jBMFNALODFH);
						flag = true;
					}
				}
			}
		}
		IGNDGHCABAE.POGMEHPDBOA((PJBGCFIAKBK element) =>
		{
			element.DJADMAPAEAJ();
		});
	}

	private void HNBJHEBJCLP()
	{
		for (int num = IGNDGHCABAE.Count - 1; num >= 0; num--)
		{
			PJBGCFIAKBK pJBGCFIAKBK = IGNDGHCABAE.get_Item(num);
			try
			{
				pJBGCFIAKBK?.BGEOHDGJPOC();
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}

	public override void GHPCAEGMIMN()
	{
	}
}
