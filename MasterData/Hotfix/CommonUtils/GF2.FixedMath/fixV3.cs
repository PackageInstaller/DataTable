using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GF2.FixedMath;

[Serializable]
public struct fixV3
{
	private static fix64 ZeroEpsilonSq;

	internal static fixV3 InternalZero;

	internal static fixV3 Arbitrary;

	public fix64 x;

	public fix64 y;

	public fix64 z;

	public static readonly fixV3 zero;

	public static readonly fixV3 left;

	public static readonly fixV3 right;

	public static readonly fixV3 up;

	public static readonly fixV3 down;

	public static readonly fixV3 back;

	public static readonly fixV3 forward;

	public static readonly fixV3 one;

	public static readonly fixV3 MinValue;

	public static readonly fixV3 MaxValue;

	public fix64 sqrMagnitude => fix64.PFGINIDOEPH(fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(x, x), fix64.EPKDOJLJKKD(y, y)), fix64.EPKDOJLJKKD(z, z));

	public fix64 magnitude => fix64.FDDEMIGPCKK(fix64.PFGINIDOEPH(fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(x, x), fix64.EPKDOJLJKKD(y, y)), fix64.EPKDOJLJKKD(z, z)));

	public fixV3 normalized
	{
		get
		{
			fixV3 result = new fixV3(x, y, z);
			result.BDOIKGFFFLP();
			return result;
		}
	}

	public fixV3(int MDLJCPCEJCM, int JNMGEKPDOCF, int DMDHHKAKIGL)
	{
		x = fix64.MEKONCAOKFG(MDLJCPCEJCM);
		y = fix64.MEKONCAOKFG(JNMGEKPDOCF);
		z = fix64.MEKONCAOKFG(DMDHHKAKIGL);
	}

	public static fixV3 AFNKAFAGNIB(fixV3 FEJNILNCPEL, fixV3 BHPNAHLMIHE, fix64 CJKIMHCCNEJ)
	{
		return PFGINIDOEPH(FEJNILNCPEL, EPKDOJLJKKD(LIPKFHHPDOF(BHPNAHLMIHE, FEJNILNCPEL), CJKIMHCCNEJ));
	}

	public static fix64 HDOBEMKPLIK(fixV3 FEJNILNCPEL, fixV3 BHPNAHLMIHE, fixV3 AINAKKLMPEA)
	{
		fixV3 nCLEFDPKPIB = FEJNILNCPEL.normalized;
		fixV3 bLPHMCDJGKI = BHPNAHLMIHE.normalized;
		fix64 mDLJCPCEJCM = fix64.EPKDOJLJKKD(AOLBENNAICA.NNEFKCJGPFH(AOLBENNAICA.LACLIAFNBKE(BJFHCNBOKON(nCLEFDPKPIB, bLPHMCDJGKI), fix64.MEKONCAOKFG(-4294967296L), fix64.MEKONCAOKFG(4294967296L))), AOLBENNAICA.KJIPAKEGJME);
		fix64 jNMGEKPDOCF = fix64.MEKONCAOKFG(AOLBENNAICA.MINEBGHIHKO(BJFHCNBOKON(AINAKKLMPEA, DNPPFGPGIGC(nCLEFDPKPIB, bLPHMCDJGKI))));
		return fix64.EPKDOJLJKKD(mDLJCPCEJCM, jNMGEKPDOCF);
	}

	public static fixV3 EPCJAIHKPJD(fixV3 KABIAPCDDHC, fixV3 MGEKFGBIEBP)
	{
		fix64 fix65 = BJFHCNBOKON(MGEKFGBIEBP, MGEKFGBIEBP);
		if (fix64.GJFPPBMKEJA(fix65, AOLBENNAICA.DHMJLBDFJJA))
		{
			return zero;
		}
		return NHLIFFEIEPA(EPKDOJLJKKD(MGEKFGBIEBP, BJFHCNBOKON(KABIAPCDDHC, MGEKFGBIEBP)), fix65);
	}

	public unsafe fixV3(fix64 MDLJCPCEJCM, fix64 JNMGEKPDOCF, fix64 DMDHHKAKIGL)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > ~(*(int*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_000b: Stack underflow*/ = /*Error near IL_000b: Stack underflow*/;
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ != /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ >= /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ <= /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static fixV3 DNPPFGPGIGC(fixV3 NCLEFDPKPIB, fixV3 BLPHMCDJGKI)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public override string ToString()
	{
		return $"({x.AEGDKGKFIEC():f1}, {y.AEGDKGKFIEC():f1}, {z.AEGDKGKFIEC():f1})";
	}

	public void OJCMHBFMPAM(fixV3 FAGMGGJEEDO)
	{
		x = fix64.EPKDOJLJKKD(x, FAGMGGJEEDO.x);
		y = fix64.EPKDOJLJKKD(y, FAGMGGJEEDO.y);
		z = fix64.EPKDOJLJKKD(z, FAGMGGJEEDO.z);
	}

	public unsafe void FEFCMDCNIAL(fix64 MDLJCPCEJCM, fix64 JNMGEKPDOCF, fix64 DMDHHKAKIGL)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > ~(*(int*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_000b: Stack underflow*/ = /*Error near IL_000b: Stack underflow*/;
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ != /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ >= /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ <= /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static fixV3 FBAEBGJNMOO(fixV3 EGFNLOJKJML, fix64 AOFECNJHCOJ)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0005: ldloc 232 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Read out of bounds.*/;
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(fixV3 EGFNLOJKJML, fixV3 KIGFCKJIJIA)
	{
		if (fix64.DPCKPIFHMEG(EGFNLOJKJML.x, KIGFCKJIJIA.x) && fix64.DPCKPIFHMEG(EGFNLOJKJML.y, KIGFCKJIJIA.y))
		{
			return fix64.DPCKPIFHMEG(EGFNLOJKJML.z, KIGFCKJIJIA.z);
		}
		return false;
	}

	[SpecialName]
	public static fixV3 MFNNACHANHK(fixV3 EGFNLOJKJML, fixV3 KIGFCKJIJIA)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public static void FBAEBGJNMOO(ref fixV3 EGFNLOJKJML, fix64 AOFECNJHCOJ, out fixV3 PLDNADKNAIA)
	{
		PLDNADKNAIA.x = fix64.EPKDOJLJKKD(EGFNLOJKJML.x, AOFECNJHCOJ);
		PLDNADKNAIA.y = fix64.EPKDOJLJKKD(EGFNLOJKJML.y, AOFECNJHCOJ);
		PLDNADKNAIA.z = fix64.EPKDOJLJKKD(EGFNLOJKJML.z, AOFECNJHCOJ);
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ y.GetHashCode() ^ z.GetHashCode();
	}

	public static fixV3 NBIPALFBBDJ(fixV3 KABIAPCDDHC, fix64 AJKFCPJPDHH)
	{
		return EPKDOJLJKKD(BDOIKGFFFLP(KABIAPCDDHC), AJKFCPJPDHH);
	}

	public static void DNPPFGPGIGC(ref fixV3 NCLEFDPKPIB, ref fixV3 BLPHMCDJGKI, out fixV3 PLDNADKNAIA)
	{
		fix64 fix65 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(NCLEFDPKPIB.y, BLPHMCDJGKI.z), fix64.EPKDOJLJKKD(NCLEFDPKPIB.z, BLPHMCDJGKI.y));
		fix64 fix66 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(NCLEFDPKPIB.z, BLPHMCDJGKI.x), fix64.EPKDOJLJKKD(NCLEFDPKPIB.x, BLPHMCDJGKI.z));
		fix64 fix67 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(NCLEFDPKPIB.x, BLPHMCDJGKI.y), fix64.EPKDOJLJKKD(NCLEFDPKPIB.y, BLPHMCDJGKI.x));
		PLDNADKNAIA.x = fix65;
		PLDNADKNAIA.y = fix66;
		PLDNADKNAIA.z = fix67;
	}

	public static fixV3 OJCMHBFMPAM(fixV3 ELGNEOOPABF, fixV3 MIHCKLMPIKH)
	{
		fixV3 result = default;
		result.x = fix64.EPKDOJLJKKD(ELGNEOOPABF.x, MIHCKLMPIKH.x);
		result.y = fix64.EPKDOJLJKKD(ELGNEOOPABF.y, MIHCKLMPIKH.y);
		result.z = fix64.EPKDOJLJKKD(ELGNEOOPABF.z, MIHCKLMPIKH.z);
		return result;
	}

	[SpecialName]
	public static fixV3 LIPKFHHPDOF(fixV3 EGFNLOJKJML, fixV3 KIGFCKJIJIA)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public unsafe static fix64 BJFHCNBOKON(fixV3 NCLEFDPKPIB, fixV3 BLPHMCDJGKI)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0006: Stack underflow*/ = /*Error near IL_0006: Stack underflow*/;
		if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (!(BPNAMLNEDMJ is fixV3 fixV4))
		{
			return false;
		}
		if (fix64.DPCKPIFHMEG(x, fixV4.x) && fix64.DPCKPIFHMEG(y, fixV4.y))
		{
			return fix64.DPCKPIFHMEG(z, fixV4.z);
		}
		return false;
	}

	public bool EAFGFEHDBHK()
	{
		return fix64.DPCKPIFHMEG(sqrMagnitude, fix64.Zero);
	}

	[SpecialName]
	public unsafe static fix64 EPKDOJLJKKD(fixV3 EGFNLOJKJML, fixV3 KIGFCKJIJIA)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0006: Stack underflow*/ = /*Error near IL_0006: Stack underflow*/;
		if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void FLPGMFMBOKD(ref fixV3 EGFNLOJKJML, fix64 AOFECNJHCOJ, out fixV3 PLDNADKNAIA)
	{
		PLDNADKNAIA.x = fix64.NHLIFFEIEPA(EGFNLOJKJML.x, AOFECNJHCOJ);
		PLDNADKNAIA.y = fix64.NHLIFFEIEPA(EGFNLOJKJML.y, AOFECNJHCOJ);
		PLDNADKNAIA.z = fix64.NHLIFFEIEPA(EGFNLOJKJML.z, AOFECNJHCOJ);
	}

	public static void CJLLBBJILPI(ref fixV3 EGFNLOJKJML, ref fixV3 KIGFCKJIJIA, out fixV3 PLDNADKNAIA)
	{
		fix64 fix65 = fix64.LIPKFHHPDOF(EGFNLOJKJML.x, KIGFCKJIJIA.x);
		fix64 fix66 = fix64.LIPKFHHPDOF(EGFNLOJKJML.y, KIGFCKJIJIA.y);
		fix64 fix67 = fix64.LIPKFHHPDOF(EGFNLOJKJML.z, KIGFCKJIJIA.z);
		PLDNADKNAIA.x = fix65;
		PLDNADKNAIA.y = fix66;
		PLDNADKNAIA.z = fix67;
	}

	public static fix64 BJFHCNBOKON(ref fixV3 NCLEFDPKPIB, ref fixV3 BLPHMCDJGKI)
	{
		return fix64.PFGINIDOEPH(fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(NCLEFDPKPIB.x, BLPHMCDJGKI.x), fix64.EPKDOJLJKKD(NCLEFDPKPIB.y, BLPHMCDJGKI.y)), fix64.EPKDOJLJKKD(NCLEFDPKPIB.z, BLPHMCDJGKI.z));
	}

	public static void LDLOOKIHCMO(ref fixV3 EGFNLOJKJML, ref fixV3 KIGFCKJIJIA, out fixV3 PLDNADKNAIA)
	{
		fix64 fix65 = fix64.PFGINIDOEPH(EGFNLOJKJML.x, KIGFCKJIJIA.x);
		fix64 fix66 = fix64.PFGINIDOEPH(EGFNLOJKJML.y, KIGFCKJIJIA.y);
		fix64 fix67 = fix64.PFGINIDOEPH(EGFNLOJKJML.z, KIGFCKJIJIA.z);
		PLDNADKNAIA.x = fix65;
		PLDNADKNAIA.y = fix66;
		PLDNADKNAIA.z = fix67;
	}

	public static fixV3 GDFDPDCJDBN(fixV3 KABIAPCDDHC, fixV3 NEJOGHFLELD)
	{
		return LIPKFHHPDOF(KABIAPCDDHC, EPCJAIHKPJD(KABIAPCDDHC, NEJOGHFLELD));
	}

	public static void ECFJNJHLJDG(ref fixV3 EGFNLOJKJML, ref fixV3 KIGFCKJIJIA, out fixV3 PLDNADKNAIA)
	{
		PLDNADKNAIA.x = (fix64.FNCJFNAMCBH(EGFNLOJKJML.x, KIGFCKJIJIA.x) ? EGFNLOJKJML.x : KIGFCKJIJIA.x);
		PLDNADKNAIA.y = (fix64.FNCJFNAMCBH(EGFNLOJKJML.y, KIGFCKJIJIA.y) ? EGFNLOJKJML.y : KIGFCKJIJIA.y);
		PLDNADKNAIA.z = (fix64.FNCJFNAMCBH(EGFNLOJKJML.z, KIGFCKJIJIA.z) ? EGFNLOJKJML.z : KIGFCKJIJIA.z);
	}

	[SpecialName]
	public static fixV3 NHLIFFEIEPA(fixV3 EGFNLOJKJML, fix64 KIGFCKJIJIA)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0005: ldloc 215 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Read out of bounds.*/;
	}

	[SpecialName]
	public static fixV3 EPKDOJLJKKD(fix64 EGFNLOJKJML, fixV3 KIGFCKJIJIA)
	{
		FBAEBGJNMOO(ref KIGFCKJIJIA, EGFNLOJKJML, out var PLDNADKNAIA);
		return PLDNADKNAIA;
	}

	public void CBFFCGLCNME()
	{
		x = fix64.NJFMLNBGHCA(x);
		y = fix64.NJFMLNBGHCA(y);
		z = fix64.NJFMLNBGHCA(z);
	}

	public bool HNOKHPOFJBO()
	{
		return fix64.GJFPPBMKEJA(sqrMagnitude, ZeroEpsilonSq);
	}

	[SpecialName]
	public static fixV3 MEKONCAOKFG(Vector3 IGPEAMDAAAF)
	{
		return new fixV3(fix64.MEKONCAOKFG(IGPEAMDAAAF.x), fix64.MEKONCAOKFG(IGPEAMDAAAF.y), fix64.MEKONCAOKFG(IGPEAMDAAAF.z));
	}

	public void IFMDCJDIHIJ()
	{
		x = fix64.Zero;
		y = fix64.Zero;
		z = fix64.Zero;
	}

	public static fix64 CBMMNJHIOLH(fixV3 GFJLEDIDCNG, fixV3 AOFBMHNMJHP)
	{
		return fix64.FDDEMIGPCKK(fix64.PFGINIDOEPH(fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(fix64.LIPKFHHPDOF(GFJLEDIDCNG.x, AOFBMHNMJHP.x), fix64.LIPKFHHPDOF(GFJLEDIDCNG.x, AOFBMHNMJHP.x)), fix64.EPKDOJLJKKD(fix64.LIPKFHHPDOF(GFJLEDIDCNG.y, AOFBMHNMJHP.y), fix64.LIPKFHHPDOF(GFJLEDIDCNG.y, AOFBMHNMJHP.y))), fix64.EPKDOJLJKKD(fix64.LIPKFHHPDOF(GFJLEDIDCNG.z, AOFBMHNMJHP.z), fix64.LIPKFHHPDOF(GFJLEDIDCNG.z, AOFBMHNMJHP.z))));
	}

	public static fixV3 CBFFCGLCNME(fixV3 IMBDBDFDNLH)
	{
		CBFFCGLCNME(ref IMBDBDFDNLH, out var PLDNADKNAIA);
		return PLDNADKNAIA;
	}

	public static fixV3 GILFOBPFLDA(fixV3 FAGMGGJEEDO)
	{
		return new fixV3(fix64.GILFOBPFLDA(FAGMGGJEEDO.x), fix64.GILFOBPFLDA(FAGMGGJEEDO.y), fix64.GILFOBPFLDA(FAGMGGJEEDO.z));
	}

	[SpecialName]
	public static fixV3 EPKDOJLJKKD(fixV3 EGFNLOJKJML, fix64 KIGFCKJIJIA)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0005: ldloc 232 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Read out of bounds.*/;
	}

	public static void OLCCKIFEKOG(ref fixV3 EGFNLOJKJML, ref fixV3 KIGFCKJIJIA, out fixV3 PLDNADKNAIA)
	{
		PLDNADKNAIA.x = (fix64.GJFPPBMKEJA(EGFNLOJKJML.x, KIGFCKJIJIA.x) ? EGFNLOJKJML.x : KIGFCKJIJIA.x);
		PLDNADKNAIA.y = (fix64.GJFPPBMKEJA(EGFNLOJKJML.y, KIGFCKJIJIA.y) ? EGFNLOJKJML.y : KIGFCKJIJIA.y);
		PLDNADKNAIA.z = (fix64.GJFPPBMKEJA(EGFNLOJKJML.z, KIGFCKJIJIA.z) ? EGFNLOJKJML.z : KIGFCKJIJIA.z);
	}

	public static fixV3 ECFJNJHLJDG(fixV3 EGFNLOJKJML, fixV3 KIGFCKJIJIA)
	{
		ECFJNJHLJDG(ref EGFNLOJKJML, ref KIGFCKJIJIA, out var PLDNADKNAIA);
		return PLDNADKNAIA;
	}

	public static fixV3 LDLOOKIHCMO(fixV3 EGFNLOJKJML, fixV3 KIGFCKJIJIA)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	public static bool IBNIKKECHNI(fixV3 EGFNLOJKJML, fixV3 KIGFCKJIJIA)
	{
		if (fix64.DPCKPIFHMEG(EGFNLOJKJML.x, KIGFCKJIJIA.x) && fix64.DPCKPIFHMEG(EGFNLOJKJML.y, KIGFCKJIJIA.y))
		{
			return fix64.IBNIKKECHNI(EGFNLOJKJML.z, KIGFCKJIJIA.z);
		}
		return true;
	}

	public static fixV3 OLCCKIFEKOG(fixV3 EGFNLOJKJML, fixV3 KIGFCKJIJIA)
	{
		OLCCKIFEKOG(ref EGFNLOJKJML, ref KIGFCKJIJIA, out var PLDNADKNAIA);
		return PLDNADKNAIA;
	}

	public static fix64 IONGNCKDGBP(fixV3 FEJNILNCPEL, fixV3 BHPNAHLMIHE)
	{
		return fix64.EPKDOJLJKKD(AOLBENNAICA.NNEFKCJGPFH(AOLBENNAICA.LACLIAFNBKE(BJFHCNBOKON(FEJNILNCPEL.normalized, BHPNAHLMIHE.normalized), fix64.MEKONCAOKFG(-4294967296L), fix64.MEKONCAOKFG(4294967296L))), AOLBENNAICA.KJIPAKEGJME);
	}

	static fixV3()
	{
		ZeroEpsilonSq = AOLBENNAICA.DHMJLBDFJJA;
		one = new fixV3(1, 1, 1);
		zero = new fixV3(0, 0, 0);
		left = new fixV3(-1, 0, 0);
		right = new fixV3(1, 0, 0);
		up = new fixV3(0, 1, 0);
		down = new fixV3(0, -1, 0);
		back = new fixV3(0, 0, -1);
		forward = new fixV3(0, 0, 1);
		MinValue = new fixV3(fix64.MinValue);
		MaxValue = new fixV3(fix64.MaxValue);
		Arbitrary = new fixV3(1, 1, 1);
		InternalZero = zero;
	}

	public void BDOIKGFFFLP()
	{
		fix64 mDLJCPCEJCM = fix64.PFGINIDOEPH(fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(x, x), fix64.EPKDOJLJKKD(y, y)), fix64.EPKDOJLJKKD(z, z));
		fix64 jNMGEKPDOCF = fix64.NHLIFFEIEPA(fix64.One, fix64.FDDEMIGPCKK(mDLJCPCEJCM));
		x = fix64.EPKDOJLJKKD(x, jNMGEKPDOCF);
		y = fix64.EPKDOJLJKKD(y, jNMGEKPDOCF);
		z = fix64.EPKDOJLJKKD(z, jNMGEKPDOCF);
	}

	public static fixV3 FLPGMFMBOKD(fixV3 EGFNLOJKJML, fix64 AOFECNJHCOJ)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0005: ldloc 215 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Read out of bounds.*/;
	}

	public static void BDOIKGFFFLP(ref fixV3 IMBDBDFDNLH, out fixV3 PLDNADKNAIA)
	{
		fix64 mDLJCPCEJCM = fix64.PFGINIDOEPH(fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(IMBDBDFDNLH.x, IMBDBDFDNLH.x), fix64.EPKDOJLJKKD(IMBDBDFDNLH.y, IMBDBDFDNLH.y)), fix64.EPKDOJLJKKD(IMBDBDFDNLH.z, IMBDBDFDNLH.z));
		fix64 jNMGEKPDOCF = fix64.NHLIFFEIEPA(fix64.One, fix64.FDDEMIGPCKK(mDLJCPCEJCM));
		PLDNADKNAIA.x = fix64.EPKDOJLJKKD(IMBDBDFDNLH.x, jNMGEKPDOCF);
		PLDNADKNAIA.y = fix64.EPKDOJLJKKD(IMBDBDFDNLH.y, jNMGEKPDOCF);
		PLDNADKNAIA.z = fix64.EPKDOJLJKKD(IMBDBDFDNLH.z, jNMGEKPDOCF);
	}

	public static fixV3 CJLLBBJILPI(fixV3 EGFNLOJKJML, fixV3 KIGFCKJIJIA)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public fixV3(fix64 JAKAGNCHAKP)
	{
		x = JAKAGNCHAKP;
		y = JAKAGNCHAKP;
		z = JAKAGNCHAKP;
	}

	[SpecialName]
	public static fixV3 PFGINIDOEPH(fixV3 EGFNLOJKJML, fixV3 KIGFCKJIJIA)
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public static void DFJMDGNEMKD(ref fixV3 NCLEFDPKPIB, ref fixV3 BLPHMCDJGKI)
	{
		fix64 fix65 = NCLEFDPKPIB.x;
		NCLEFDPKPIB.x = BLPHMCDJGKI.x;
		BLPHMCDJGKI.x = fix65;
		fix65 = NCLEFDPKPIB.y;
		NCLEFDPKPIB.y = BLPHMCDJGKI.y;
		BLPHMCDJGKI.y = fix65;
		fix65 = NCLEFDPKPIB.z;
		NCLEFDPKPIB.z = BLPHMCDJGKI.z;
		BLPHMCDJGKI.z = fix65;
	}

	public static void CBFFCGLCNME(ref fixV3 IMBDBDFDNLH, out fixV3 PLDNADKNAIA)
	{
		fix64 fix65 = fix64.NJFMLNBGHCA(IMBDBDFDNLH.x);
		fix64 fix66 = fix64.NJFMLNBGHCA(IMBDBDFDNLH.y);
		fix64 fix67 = fix64.NJFMLNBGHCA(IMBDBDFDNLH.z);
		PLDNADKNAIA.x = fix65;
		PLDNADKNAIA.y = fix66;
		PLDNADKNAIA.z = fix67;
	}

	public static fixV3 BDOIKGFFFLP(fixV3 IMBDBDFDNLH)
	{
		BDOIKGFFFLP(ref IMBDBDFDNLH, out var PLDNADKNAIA);
		return PLDNADKNAIA;
	}
}
