using System;

public class CBHLJBHPEDF : EJPIMCCPBIG
{
	public CBHLJBHPEDF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		GLHJJIHKCFG.CEFLHKFIHKG.KLENPDGGFEO kLENPDGGFEO = OHLLHOPBMBI.LEFJEEBIIHG;
		if (kLENPDGGFEO == null || kLENPDGGFEO.BJHIGAPDGBP == 0)
		{
			return false;
		}
		FALEJFKFJAB fALEJFKFJAB = NBIGHOPNEMG.HJDOGMMOIGF;
		if (fALEJFKFJAB == null)
		{
			return false;
		}
		if (!fALEJFKFJAB.BGHMKINCFNF.TryGetValue(kLENPDGGFEO.BJHIGAPDGBP, out var value) || value?.GOIGHHDIENL == null)
		{
			return false;
		}
		switch (kLENPDGGFEO.OCBKOKIHDOB)
		{
		case GLHJJIHKCFG.CEFLHKFIHKG.KLENPDGGFEO.APIIJGOHNOB.AddWeapon:
			value.GOIGHHDIENL.AFKHHJDJPMI(kLENPDGGFEO.PJBCOFBLBLL?.ACIDBBLGGGK);
			return true;
		case GLHJJIHKCFG.CEFLHKFIHKG.KLENPDGGFEO.APIIJGOHNOB.CurWeaponUuid:
			if (value.GOIGHHDIENL.ACPHGFIIECM(kLENPDGGFEO.AEAECEAGPED))
			{
				DMAIBPDOCDD.NCNAIGCOEIB?.GEIBIJHPCFB(kLENPDGGFEO.BJHIGAPDGBP);
				fALEJFKFJAB.DIALLPLKAPJ.KPOBJBNKLJP(kLENPDGGFEO.BJHIGAPDGBP);
			}
			return true;
		default:
			return false;
		}
	}
}
