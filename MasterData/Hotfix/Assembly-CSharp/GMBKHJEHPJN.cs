using System;
using System.Collections.Generic;
using UnityEngine;

public class GMBKHJEHPJN : NLFNBAOCONH
{
	private Dictionary<uint, JBALOJOONLL> LKIEOCKEAOH;

	public OEAKONFIJEA FOGGPDJOKBP => GJKAKFHGPHO;

	public override void DOMFAOFFAHA(List<uint> JPFCMHEDDEJ)
	{
		JPFCMHEDDEJ.Clear();
		foreach (KeyValuePair<uint, JBALOJOONLL> item in LKIEOCKEAOH)
		{
			JPFCMHEDDEJ.Add(item.Value.GPNEDNDNELJ);
		}
	}

	public unsafe override NCNLJOAEJGK EFNOKNLJFLE(uint IHCHOJFOAAJ, bool FODJKFKLDMF = true)
	{
		//IL_0003: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0008: Stack underflow*/ <= *(float*)(nint)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ <= /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Unknown opcode: 0xCD*/;
	}

	public new JBALOJOONLL KOABAJHAPNJ(Vector3 CPIMPEIJJCD)
	{
		uint iHCHOJFOAAJ = OEOECJDKKGM.OOMJHFMKNCA(CPIMPEIJJCD);
		return EFNOKNLJFLE(iHCHOJFOAAJ) as JBALOJOONLL;
	}

	public JBALOJOONLL JIKJGCAMLDE(Vector3 MJKKFAGFKPA)
	{
		uint iHCHOJFOAAJ = OEOECJDKKGM.BOHFMGEONNH(MJKKFAGFKPA);
		return EFNOKNLJFLE(iHCHOJFOAAJ) as JBALOJOONLL;
	}

	public override void CHDGEDMLMOP(uint HBHJPAJAFIH, HCEJBJJELAC IODBNOAGLBD)
	{
	}

	public GMBKHJEHPJN(OEAKONFIJEA IMJEPJKHLDA)
		: base(IMJEPJKHLDA)
	{
		LKIEOCKEAOH = new Dictionary<uint, JBALOJOONLL>(GJKAKFHGPHO.LKIEOCKEAOH.Count);
		foreach (KeyValuePair<uint, FHOACECHAHK> item in GJKAKFHGPHO.LKIEOCKEAOH)
		{
			FHOACECHAHK value = item.Value;
			LKIEOCKEAOH.Add(value.BJHIGAPDGBP, new JBALOJOONLL(value));
		}
	}

	public void BOABIOILMGE(uint IHCHOJFOAAJ, JBALOJOONLL AHPBDLGGLLM)
	{
		LKIEOCKEAOH.set_Item(IHCHOJFOAAJ, AHPBDLGGLLM);
	}

	public override void KEHMEBENHIL(List<NCNLJOAEJGK> JPFCMHEDDEJ)
	{
		JPFCMHEDDEJ.Clear();
		foreach (KeyValuePair<uint, JBALOJOONLL> item in LKIEOCKEAOH)
		{
			JPFCMHEDDEJ.Add(item.Value);
		}
	}

	public void MEDEJJGIOIP(JBALOJOONLL MOEKHGEKIDL)
	{
		ABEBCIAKEAE aBEBCIAKEAE = new ABEBCIAKEAE(OCOKJBLDFFD, KCEBGBAJOJJ, BEMNKOPKJAG, AFLNLPINBHC);
		GJKAKFHGPHO.NDLMDKEGECG = aBEBCIAKEAE.JNIBKDIHGJA(MOEKHGEKIDL.GPNEDNDNELJ);
	}

	public void CMOCEGNCOLL(uint IHCHOJFOAAJ)
	{
		GJKAKFHGPHO.LKIEOCKEAOH.Remove(IHCHOJFOAAJ);
	}

	public void CDBAEGJHANF()
	{
		foreach (KeyValuePair<uint, JBALOJOONLL> item in LKIEOCKEAOH)
		{
			JBALOJOONLL value = item.Value;
			if (value.HMAFMFPMMAA < ushort.MaxValue && value.PDJKLHDPGMC < ushort.MaxValue)
			{
				if (value.HMAFMFPMMAA < OCOKJBLDFFD)
				{
					GJKAKFHGPHO.OCOKJBLDFFD = value.HMAFMFPMMAA;
				}
				if (value.PDJKLHDPGMC < BEMNKOPKJAG)
				{
					GJKAKFHGPHO.BEMNKOPKJAG = value.PDJKLHDPGMC;
				}
				if (value.HMAFMFPMMAA > KCEBGBAJOJJ)
				{
					GJKAKFHGPHO.KCEBGBAJOJJ = value.HMAFMFPMMAA;
				}
				if (value.PDJKLHDPGMC > AFLNLPINBHC)
				{
					GJKAKFHGPHO.AFLNLPINBHC = value.PDJKLHDPGMC;
				}
			}
		}
	}

	public override int OAIIKDIECAP(uint HBHJPAJAFIH)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void KFPGIFDHNDP(JBALOJOONLL AHPBDLGGLLM)
	{
		if (LKIEOCKEAOH.ContainsKey(AHPBDLGGLLM.GPNEDNDNELJ))
		{
			throw new ArgumentException("存在相同ID的GridPoint");
		}
		LKIEOCKEAOH.Add(AHPBDLGGLLM.GPNEDNDNELJ, AHPBDLGGLLM);
	}

	public override void FOEAPPBHKNN(uint HBHJPAJAFIH, int INBEPFFJIJG)
	{
	}

	public override void KDGOCAMCMAE(HCEJBJJELAC IODBNOAGLBD)
	{
	}

	public override void LFHMGCIHJLJ(OEAKONFIJEA IMJEPJKHLDA)
	{
		throw new NotImplementedException("编辑器下禁用！");
	}

	public override bool GKMILDDKFAD(uint HBHJPAJAFIH, Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, HOOKCBGHHLC.MBGFNIEAKDI PMPLKAPKFGI)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public unsafe JBALOJOONLL DGDGPFEEKIF(uint IHCHOJFOAAJ, bool FODJKFKLDMF = true)
	{
		//IL_0003: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0008: Stack underflow*/ <= *(float*)(nint)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ <= /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Unknown opcode: 0xCD*/;
	}

	public override bool FEEDEDMAKKF(uint IHCHOJFOAAJ)
	{
		return GJKAKFHGPHO.LKIEOCKEAOH.ContainsKey(IHCHOJFOAAJ);
	}

	public override bool EFBFMPJJJLE(uint HBHJPAJAFIH, Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, bool JBKCEGJBJHA, HOOKCBGHHLC.MBGFNIEAKDI PMPLKAPKFGI)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
