using System;
using System.Collections.Generic;
using GF2.FixedMath;
using UnityEngine;

public class GLOHNDDICHG
{
	public const double GGNEKOOPGLG = Math.PI;

	public static BCMOLLNFFII EPOPEKOAJPB(Vector3 CIDGKDLIJCI, Vector3 FHNICBNKFLP)
	{
		return EPOPEKOAJPB(fix64.MEKONCAOKFG(JMMDHFCPKEK(FHNICBNKFLP, CIDGKDLIJCI)));
	}

	public static int GGLDAHKAMBF(int DBOMFBCEICD)
	{
		return (DBOMFBCEICD + 999 * Math.Sign(DBOMFBCEICD)) / 1000;
	}

	public static bool CHONEJCHKCD(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, Vector2 EPCMFJADIGC, Vector2 HIBJHKBGELE, bool CGPJGBKJHJA = true)
	{
		if (CGPJGBKJHJA)
		{
			if (!(FBCLBHAPFPD(ACCGGGPIHAM, FMDHHEJLPML, HIBJHKBGELE) >= 0.0) || !(FBCLBHAPFPD(FMDHHEJLPML, EPCMFJADIGC, HIBJHKBGELE) >= 0.0) || !(FBCLBHAPFPD(EPCMFJADIGC, ACCGGGPIHAM, HIBJHKBGELE) >= 0.0))
			{
				if (FBCLBHAPFPD(ACCGGGPIHAM, FMDHHEJLPML, HIBJHKBGELE) <= 0.0 && FBCLBHAPFPD(FMDHHEJLPML, EPCMFJADIGC, HIBJHKBGELE) <= 0.0)
				{
					return FBCLBHAPFPD(EPCMFJADIGC, ACCGGGPIHAM, HIBJHKBGELE) <= 0.0;
				}
				return false;
			}
			return true;
		}
		if (!(FBCLBHAPFPD(ACCGGGPIHAM, FMDHHEJLPML, HIBJHKBGELE) > 0.0) || !(FBCLBHAPFPD(FMDHHEJLPML, EPCMFJADIGC, HIBJHKBGELE) > 0.0) || !(FBCLBHAPFPD(EPCMFJADIGC, ACCGGGPIHAM, HIBJHKBGELE) > 0.0))
		{
			if (FBCLBHAPFPD(ACCGGGPIHAM, FMDHHEJLPML, HIBJHKBGELE) < 0.0 && FBCLBHAPFPD(FMDHHEJLPML, EPCMFJADIGC, HIBJHKBGELE) < 0.0)
			{
				return FBCLBHAPFPD(EPCMFJADIGC, ACCGGGPIHAM, HIBJHKBGELE) < 0.0;
			}
			return false;
		}
		return true;
	}

	public static bool HNLGEOBELFC(Vector3 MBMBOLIAIJP, Vector3 ACCPPFCJFKG, Vector3 JCAIHGAEPDD, Vector3 GFJLEDIDCNG, Vector3 AOFBMHNMJHP, out float GIANBBJADPH)
	{
		Vector3 vector = GFJLEDIDCNG - JCAIHGAEPDD;
		Vector3 vector2 = AOFBMHNMJHP - JCAIHGAEPDD;
		Vector3 rhs = Vector3.Cross(ACCPPFCJFKG, vector2);
		float num = Vector3.Dot(vector, rhs);
		Vector3 lhs;
		if (num > 0f)
		{
			lhs = MBMBOLIAIJP - JCAIHGAEPDD;
		}
		else
		{
			lhs = JCAIHGAEPDD - MBMBOLIAIJP;
			num = 0f - num;
		}
		if (num < 0.0001f)
		{
			GIANBBJADPH = 0f;
			return false;
		}
		float num2 = Vector3.Dot(lhs, rhs);
		if (num2 < 0f || num2 > num)
		{
			GIANBBJADPH = 0f;
			return false;
		}
		Vector3 rhs2 = Vector3.Cross(lhs, vector);
		float num3 = Vector3.Dot(ACCPPFCJFKG, rhs2);
		if (num3 < 0f || num2 + num3 > num)
		{
			GIANBBJADPH = 0f;
			return false;
		}
		GIANBBJADPH = Vector3.Dot(vector2, rhs2) / num;
		return true;
	}

	public static void KFDAFCPHMCI(BCMOLLNFFII KJHBGFCCFCE, out BCMOLLNFFII PJOIPIOICJC, out BCMOLLNFFII GLFKEDCJMLP)
	{
		switch (KJHBGFCCFCE)
		{
		case BCMOLLNFFII.Dir_Forward:
		case BCMOLLNFFII.Dir_Back:
			PJOIPIOICJC = BCMOLLNFFII.Dir_Left;
			GLFKEDCJMLP = BCMOLLNFFII.Dir_Right;
			break;
		case BCMOLLNFFII.Dir_Right:
		case BCMOLLNFFII.Dir_Left:
			PJOIPIOICJC = BCMOLLNFFII.Dir_Back;
			GLFKEDCJMLP = BCMOLLNFFII.Dir_Forward;
			break;
		case BCMOLLNFFII.Dir_Right_Forward:
		case BCMOLLNFFII.Dir_Left_Back:
			PJOIPIOICJC = BCMOLLNFFII.Dir_Left_Forward;
			GLFKEDCJMLP = BCMOLLNFFII.Dir_Right_Back;
			break;
		case BCMOLLNFFII.Dir_Left_Forward:
		case BCMOLLNFFII.Dir_Right_Back:
			PJOIPIOICJC = BCMOLLNFFII.Dir_Left_Back;
			GLFKEDCJMLP = BCMOLLNFFII.Dir_Right_Forward;
			break;
		default:
			PJOIPIOICJC = BCMOLLNFFII.Dir_Invalid;
			GLFKEDCJMLP = BCMOLLNFFII.Dir_Invalid;
			break;
		}
	}

	public static bool EMPIEKOHGIH(float FDNNDMIBFEN, float GEMFDICKGIG, float ENDCMANJNKK, float IFOLFMMCCKO, float GGGAGAOHMJO, float MFBIDAKBHHG, float JIDNPCDHCLF, float IMHCAHPDJOP, out float MDLJCPCEJCM, out float JNMGEKPDOCF)
	{
		if (CGEMHMDNGBH.GCCFHCIBJNK(FDNNDMIBFEN, ENDCMANJNKK))
		{
			if (CGEMHMDNGBH.GCCFHCIBJNK(GGGAGAOHMJO, JIDNPCDHCLF))
			{
				MDLJCPCEJCM = FDNNDMIBFEN;
				JNMGEKPDOCF = GEMFDICKGIG;
				return false;
			}
			float num = (MFBIDAKBHHG - IMHCAHPDJOP) / (GGGAGAOHMJO - JIDNPCDHCLF);
			float num2 = MFBIDAKBHHG - num * GGGAGAOHMJO;
			MDLJCPCEJCM = FDNNDMIBFEN;
			JNMGEKPDOCF = num * MDLJCPCEJCM + num2;
			return true;
		}
		float num3 = (GEMFDICKGIG - IFOLFMMCCKO) / (FDNNDMIBFEN - ENDCMANJNKK);
		float num4 = GEMFDICKGIG - num3 * FDNNDMIBFEN;
		if (CGEMHMDNGBH.GCCFHCIBJNK(GGGAGAOHMJO, JIDNPCDHCLF))
		{
			MDLJCPCEJCM = GGGAGAOHMJO;
			JNMGEKPDOCF = num3 * MDLJCPCEJCM + num4;
			return true;
		}
		float num5 = (MFBIDAKBHHG - IMHCAHPDJOP) / (GGGAGAOHMJO - JIDNPCDHCLF);
		if (CGEMHMDNGBH.GCCFHCIBJNK(num3, num5))
		{
			MDLJCPCEJCM = FDNNDMIBFEN;
			JNMGEKPDOCF = GEMFDICKGIG;
			return false;
		}
		float num6 = MFBIDAKBHHG - num5 * GGGAGAOHMJO;
		MDLJCPCEJCM = (num6 - num4) / (num3 - num5);
		JNMGEKPDOCF = num3 * MDLJCPCEJCM + num4;
		return true;
	}

	public static float LCLBDHIFHHC(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		FEJNILNCPEL.y = 0f;
		BHPNAHLMIHE.y = 0f;
		return Vector3.Angle(FEJNILNCPEL, BHPNAHLMIHE);
	}

	public static BCMOLLNFFII KPNECDBEKNP(Vector3 KJHBGFCCFCE)
	{
		KJHBGFCCFCE.y = 0f;
		return KPNECDBEKNP(fix64.MEKONCAOKFG(JMMDHFCPKEK(Vector3.forward, KJHBGFCCFCE)));
	}

	public static void KFDAFCPHMCI(Vector3 KJHBGFCCFCE, out Vector3 PJOIPIOICJC, out Vector3 GLFKEDCJMLP)
	{
		PJOIPIOICJC = MPIPBNPMLEF(KJHBGFCCFCE, 90f);
		GLFKEDCJMLP = MPIPBNPMLEF(KJHBGFCCFCE, -90f);
	}

	public static float IFBJAEOHMNC(float KKLLNAOJDIL)
	{
		return 6.283186f * KKLLNAOJDIL;
	}

	public static BCMOLLNFFII KPNECDBEKNP(float DHGMFPJDFNG)
	{
		while (DHGMFPJDFNG < 0f)
		{
			DHGMFPJDFNG += 360f;
		}
		while (DHGMFPJDFNG >= 360f)
		{
			DHGMFPJDFNG -= 360f;
		}
		if (DHGMFPJDFNG >= 45f && DHGMFPJDFNG < 135f)
		{
			return BCMOLLNFFII.Dir_Right;
		}
		if (DHGMFPJDFNG >= 135f && DHGMFPJDFNG < 225f)
		{
			return BCMOLLNFFII.Dir_Back;
		}
		if (DHGMFPJDFNG >= 225f && DHGMFPJDFNG < 315f)
		{
			return BCMOLLNFFII.Dir_Left;
		}
		return BCMOLLNFFII.Dir_Forward;
	}

	public static Vector2 NLHPNPKBKCC(float ONGOCIIFDHH, float JCAIANEHFOD, float PINEJLOBBCI, float HFEOOMHNABO, float KPHEICCOMMG, float POIGMHOGKBE)
	{
		float num = ONGOCIIFDHH - PINEJLOBBCI;
		float num2 = JCAIANEHFOD - HFEOOMHNABO;
		float num3 = KPHEICCOMMG - PINEJLOBBCI;
		float num4 = POIGMHOGKBE - HFEOOMHNABO;
		float num5 = (num * num3 + num2 * num4) / (num3 * num3 + num4 * num4);
		if (num5 <= 0f)
		{
			return new Vector2(PINEJLOBBCI, HFEOOMHNABO);
		}
		if (num5 >= 1f)
		{
			return new Vector2(KPHEICCOMMG, POIGMHOGKBE);
		}
		float x = PINEJLOBBCI + num5 * num3;
		float y = HFEOOMHNABO + num5 * num4;
		return new Vector2(x, y);
	}

	public static BCMOLLNFFII BJOJBIDLLHJ(BCMOLLNFFII ACCPPFCJFKG)
	{
		return ACCPPFCJFKG switch
		{
			BCMOLLNFFII.Dir_Forward => BCMOLLNFFII.Dir_Back, 
			BCMOLLNFFII.Dir_Right_Forward => BCMOLLNFFII.Dir_Left_Back, 
			BCMOLLNFFII.Dir_Right => BCMOLLNFFII.Dir_Left, 
			BCMOLLNFFII.Dir_Right_Back => BCMOLLNFFII.Dir_Left_Forward, 
			BCMOLLNFFII.Dir_Back => BCMOLLNFFII.Dir_Forward, 
			BCMOLLNFFII.Dir_Left_Back => BCMOLLNFFII.Dir_Right_Forward, 
			BCMOLLNFFII.Dir_Left => BCMOLLNFFII.Dir_Right, 
			BCMOLLNFFII.Dir_Left_Forward => BCMOLLNFFII.Dir_Right_Back, 
			_ => BCMOLLNFFII.Dir_Invalid, 
		};
	}

	public static bool HLCEJOMEJDN(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, List<Vector3> BLGEHPHBKPD)
	{
		for (int i = 0; i < BLGEHPHBKPD.Count; i++)
		{
			Vector3 vector = BLGEHPHBKPD.get_Item(i);
			Vector3 vector2 = BLGEHPHBKPD.get_Item((i + 1) % BLGEHPHBKPD.Count);
			if (AODNPKIPGDK(CONEILLICCH.x, CONEILLICCH.z, JCECOLIPJCB.x, JCECOLIPJCB.z, vector.x, vector.z, vector2.x, vector2.z))
			{
				return true;
			}
		}
		return false;
	}

	private static bool DJOGMDBMDDC(float ACCGGGPIHAM, float FMDHHEJLPML, float EPCMFJADIGC, float GLMFLEDLPEK)
	{
		if (Math.Max(ACCGGGPIHAM, FMDHHEJLPML) >= Math.Min(EPCMFJADIGC, GLMFLEDLPEK))
		{
			return Math.Min(ACCGGGPIHAM, FMDHHEJLPML) <= Math.Max(EPCMFJADIGC, GLMFLEDLPEK);
		}
		return false;
	}

	public static Vector3 CDEMOFHEOMC(BCMOLLNFFII ACCPPFCJFKG, bool KFGECDAGJJE = true)
	{
		if (KFGECDAGJJE)
		{
			ACCPPFCJFKG = COBDFAEINHB(ACCPPFCJFKG);
		}
		return ACCPPFCJFKG switch
		{
			BCMOLLNFFII.Dir_Forward => Vector3.forward, 
			BCMOLLNFFII.Dir_Right_Forward => Vector3.forward + Vector3.right, 
			BCMOLLNFFII.Dir_Right => Vector3.right, 
			BCMOLLNFFII.Dir_Right_Back => Vector3.right + Vector3.back, 
			BCMOLLNFFII.Dir_Back => Vector3.back, 
			BCMOLLNFFII.Dir_Left_Back => Vector3.back + Vector3.left, 
			BCMOLLNFFII.Dir_Left => Vector3.left, 
			BCMOLLNFFII.Dir_Left_Forward => Vector3.left + Vector3.forward, 
			_ => Vector3.zero, 
		};
	}

	public static float OEOEOIIONHD(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		FEJNILNCPEL.y = 0f;
		BHPNAHLMIHE.y = 0f;
		return Vector3.SignedAngle(FEJNILNCPEL, BHPNAHLMIHE, Vector3.up);
	}

	private static float NCMCEJHJODE(float LGEMEKHEDFH, float IAPIKMDBHLP, float MOMABDDDNCG, float HBIHACLPNBF)
	{
		return LGEMEKHEDFH * HBIHACLPNBF - IAPIKMDBHLP * MOMABDDDNCG;
	}

	public static BCMOLLNFFII EPOPEKOAJPB(Vector3 CIDGKDLIJCI)
	{
		CIDGKDLIJCI.y = 0f;
		return EPOPEKOAJPB(fix64.MEKONCAOKFG(JMMDHFCPKEK(Vector3.forward, CIDGKDLIJCI)));
	}

	public static BCMOLLNFFII MBHNGMLECAP(float DHGMFPJDFNG)
	{
		while (DHGMFPJDFNG < 0f)
		{
			DHGMFPJDFNG += 360f;
		}
		while (DHGMFPJDFNG >= 360f)
		{
			DHGMFPJDFNG -= 360f;
		}
		switch (LKPKEOCIFAI.CJBBBNEDPJE.OOKOLOGMAPG)
		{
		case 1:
			if (CGEMHMDNGBH.GILFOBPFLDA(DHGMFPJDFNG - 45f) < float.Epsilon || CGEMHMDNGBH.GILFOBPFLDA(DHGMFPJDFNG - 135f) < float.Epsilon)
			{
				return BCMOLLNFFII.Dir_Right;
			}
			if (CGEMHMDNGBH.GILFOBPFLDA(DHGMFPJDFNG - 225f) < float.Epsilon || CGEMHMDNGBH.GILFOBPFLDA(DHGMFPJDFNG - 315f) < float.Epsilon)
			{
				return BCMOLLNFFII.Dir_Left;
			}
			break;
		case 2:
			if (CGEMHMDNGBH.GILFOBPFLDA(DHGMFPJDFNG - 45f) < float.Epsilon || CGEMHMDNGBH.GILFOBPFLDA(DHGMFPJDFNG - 315f) < float.Epsilon)
			{
				return BCMOLLNFFII.Dir_Forward;
			}
			if (CGEMHMDNGBH.GILFOBPFLDA(DHGMFPJDFNG - 225f) < float.Epsilon || CGEMHMDNGBH.GILFOBPFLDA(DHGMFPJDFNG - 135f) < float.Epsilon)
			{
				return BCMOLLNFFII.Dir_Back;
			}
			break;
		}
		if (DHGMFPJDFNG >= 45f && DHGMFPJDFNG < 135f)
		{
			return BCMOLLNFFII.Dir_Right;
		}
		if (DHGMFPJDFNG >= 135f && DHGMFPJDFNG < 225f)
		{
			return BCMOLLNFFII.Dir_Back;
		}
		if (DHGMFPJDFNG >= 225f && DHGMFPJDFNG < 315f)
		{
			return BCMOLLNFFII.Dir_Left;
		}
		return BCMOLLNFFII.Dir_Forward;
	}

	public static bool INCFOBDLHJC(Vector3 OMHODIHAPEJ, Vector3 NFPHNFLKAHA, Vector3 JCAIHGAEPDD, Vector3 GFJLEDIDCNG, Vector3 AOFBMHNMJHP)
	{
		if (HNLGEOBELFC(OMHODIHAPEJ, NFPHNFLKAHA - OMHODIHAPEJ, JCAIHGAEPDD, GFJLEDIDCNG, AOFBMHNMJHP, out var GIANBBJADPH))
		{
			if (GIANBBJADPH >= 0f)
			{
				return GIANBBJADPH <= 1f;
			}
			return false;
		}
		return false;
	}

	public static bool AODNPKIPGDK(float LGEMEKHEDFH, float IAPIKMDBHLP, float MOMABDDDNCG, float HBIHACLPNBF, float PHBCFNPJKHC, float HJPCLEIKJPM, float ENBGKHMFEAC, float EJLLGDLIHCM)
	{
		float lGEMEKHEDFH = LGEMEKHEDFH - PHBCFNPJKHC;
		float iAPIKMDBHLP = IAPIKMDBHLP - HJPCLEIKJPM;
		float mOMABDDDNCG = ENBGKHMFEAC - PHBCFNPJKHC;
		float hBIHACLPNBF = EJLLGDLIHCM - HJPCLEIKJPM;
		float lGEMEKHEDFH2 = MOMABDDDNCG - PHBCFNPJKHC;
		float iAPIKMDBHLP2 = HBIHACLPNBF - HJPCLEIKJPM;
		float lGEMEKHEDFH3 = ENBGKHMFEAC - LGEMEKHEDFH;
		float iAPIKMDBHLP3 = EJLLGDLIHCM - IAPIKMDBHLP;
		float num = MOMABDDDNCG - LGEMEKHEDFH;
		float hBIHACLPNBF2 = HBIHACLPNBF - IAPIKMDBHLP;
		float lGEMEKHEDFH4 = PHBCFNPJKHC - LGEMEKHEDFH;
		float iAPIKMDBHLP4 = HJPCLEIKJPM - IAPIKMDBHLP;
		float num2 = NCMCEJHJODE(lGEMEKHEDFH, iAPIKMDBHLP, mOMABDDDNCG, hBIHACLPNBF);
		float num3 = NCMCEJHJODE(lGEMEKHEDFH2, iAPIKMDBHLP2, mOMABDDDNCG, hBIHACLPNBF);
		if (num2 * num3 > 0f)
		{
			return false;
		}
		if (num2 == 0f && num3 == 0f)
		{
			if (num == 0f)
			{
				return DJOGMDBMDDC(IAPIKMDBHLP, HBIHACLPNBF, HJPCLEIKJPM, EJLLGDLIHCM);
			}
			return DJOGMDBMDDC(LGEMEKHEDFH, MOMABDDDNCG, PHBCFNPJKHC, ENBGKHMFEAC);
		}
		float num4 = NCMCEJHJODE(lGEMEKHEDFH3, iAPIKMDBHLP3, num, hBIHACLPNBF2);
		float num5 = NCMCEJHJODE(lGEMEKHEDFH4, iAPIKMDBHLP4, num, hBIHACLPNBF2);
		return num4 * num5 <= 0f;
	}

	public static fix64 JPAMOLDJCJB(fix64 FDNNDMIBFEN, fix64 GEMFDICKGIG, fix64 ENDCMANJNKK, fix64 IFOLFMMCCKO)
	{
		fix64 fix65 = fix64.LIPKFHHPDOF(FDNNDMIBFEN, ENDCMANJNKK);
		fix64 fix66 = fix64.LIPKFHHPDOF(GEMFDICKGIG, IFOLFMMCCKO);
		return fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(fix65, fix65), fix64.EPKDOJLJKKD(fix66, fix66));
	}

	public static Vector3 KGJOBHKIAIN(Vector3 LLKOLAIIBDB, Vector3 PLBJLNMMDCI)
	{
		float x = LLKOLAIIBDB.x;
		float y = LLKOLAIIBDB.y;
		float z = LLKOLAIIBDB.z;
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = (float)Math.PI / 180f;
		x = x * num4 / 2f;
		y = y * num4 / 2f;
		z = z * num4 / 2f;
		num = CGEMHMDNGBH.GKIGLBAEGCI(x) * CGEMHMDNGBH.EPKHNKHGELH(y) * CGEMHMDNGBH.EPKHNKHGELH(z) + CGEMHMDNGBH.EPKHNKHGELH(x) * CGEMHMDNGBH.GKIGLBAEGCI(y) * CGEMHMDNGBH.GKIGLBAEGCI(z);
		num2 = CGEMHMDNGBH.EPKHNKHGELH(x) * CGEMHMDNGBH.GKIGLBAEGCI(y) * CGEMHMDNGBH.EPKHNKHGELH(z) - CGEMHMDNGBH.GKIGLBAEGCI(x) * CGEMHMDNGBH.EPKHNKHGELH(y) * CGEMHMDNGBH.GKIGLBAEGCI(z);
		num3 = CGEMHMDNGBH.EPKHNKHGELH(x) * CGEMHMDNGBH.EPKHNKHGELH(y) * CGEMHMDNGBH.GKIGLBAEGCI(z) - CGEMHMDNGBH.GKIGLBAEGCI(x) * CGEMHMDNGBH.GKIGLBAEGCI(y) * CGEMHMDNGBH.EPKHNKHGELH(z);
		float num5 = CGEMHMDNGBH.EPKHNKHGELH(x) * CGEMHMDNGBH.EPKHNKHGELH(y) * CGEMHMDNGBH.EPKHNKHGELH(z) + CGEMHMDNGBH.GKIGLBAEGCI(x) * CGEMHMDNGBH.GKIGLBAEGCI(y) * CGEMHMDNGBH.GKIGLBAEGCI(z);
		float num6 = num * 2f;
		float num7 = num2 * 2f;
		float num8 = num3 * 2f;
		float num9 = num * num6;
		float num10 = num2 * num7;
		float num11 = num3 * num8;
		float num12 = num * num7;
		float num13 = num * num8;
		float num14 = num2 * num8;
		float num15 = num5 * num6;
		float num16 = num5 * num7;
		float num17 = num5 * num8;
		Vector3 result = default;
		result.x = (float)((1.0 - ((double)num10 + (double)num11)) * (double)PLBJLNMMDCI.x + ((double)num12 - (double)num17) * (double)PLBJLNMMDCI.y + ((double)num13 + (double)num16) * (double)PLBJLNMMDCI.z);
		result.y = (float)(((double)num12 + (double)num17) * (double)PLBJLNMMDCI.x + (1.0 - ((double)num9 + (double)num11)) * (double)PLBJLNMMDCI.y + ((double)num14 - (double)num15) * (double)PLBJLNMMDCI.z);
		result.z = (float)(((double)num13 - (double)num16) * (double)PLBJLNMMDCI.x + ((double)num14 + (double)num15) * (double)PLBJLNMMDCI.y + (1.0 - ((double)num9 + (double)num10)) * (double)PLBJLNMMDCI.z);
		return result;
	}

	public static Vector3 FALOGGGHMHL(NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK JCECOLIPJCB)
	{
		Vector3 vector = JCECOLIPJCB.DNDDFBCEICN - CONEILLICCH.DNDDFBCEICN;
		vector.y = 0f;
		return vector.normalized;
	}

	public static bool MGIJANNADOK(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		return FEJNILNCPEL.x * BHPNAHLMIHE.z - BHPNAHLMIHE.x * FEJNILNCPEL.z <= 0f;
	}

	public static BCMOLLNFFII COBDFAEINHB(BCMOLLNFFII ACCPPFCJFKG)
	{
		return ACCPPFCJFKG switch
		{
			BCMOLLNFFII.Dir_Right_Forward => BCMOLLNFFII.Dir_Right, 
			BCMOLLNFFII.Dir_Right_Back => BCMOLLNFFII.Dir_Back, 
			BCMOLLNFFII.Dir_Left_Back => BCMOLLNFFII.Dir_Left, 
			BCMOLLNFFII.Dir_Left_Forward => BCMOLLNFFII.Dir_Forward, 
			_ => ACCPPFCJFKG, 
		};
	}

	public static float BBBOPNLBEFM(Vector2 LAMGGDPGHGA, Vector2 MOBAKKKOIEA)
	{
		float num = 0f;
		float num2 = Vector2.Angle(LAMGGDPGHGA, MOBAKKKOIEA);
		num = ((!(LAMGGDPGHGA.x * MOBAKKKOIEA.y - MOBAKKKOIEA.x * LAMGGDPGHGA.y > 0f)) ? (-1f) : 1f);
		return num2 * num;
	}

	public static BCMOLLNFFII KPNECDBEKNP(fix64 DHGMFPJDFNG)
	{
		while (fix64.GJFPPBMKEJA(DHGMFPJDFNG, fix64.MEKONCAOKFG(0)))
		{
			DHGMFPJDFNG = fix64.PFGINIDOEPH(DHGMFPJDFNG, fix64.MEKONCAOKFG(360));
		}
		while (fix64.EMJMCILLGIE(DHGMFPJDFNG, fix64.MEKONCAOKFG(360)))
		{
			DHGMFPJDFNG = fix64.LIPKFHHPDOF(DHGMFPJDFNG, fix64.MEKONCAOKFG(360));
		}
		if (fix64.EMJMCILLGIE(DHGMFPJDFNG, fix64.MEKONCAOKFG(45)) && fix64.GJFPPBMKEJA(DHGMFPJDFNG, fix64.MEKONCAOKFG(135)))
		{
			return BCMOLLNFFII.Dir_Right;
		}
		if (fix64.EMJMCILLGIE(DHGMFPJDFNG, fix64.MEKONCAOKFG(135)) && fix64.GJFPPBMKEJA(DHGMFPJDFNG, fix64.MEKONCAOKFG(225)))
		{
			return BCMOLLNFFII.Dir_Back;
		}
		if (fix64.EMJMCILLGIE(DHGMFPJDFNG, fix64.MEKONCAOKFG(225)) && fix64.GJFPPBMKEJA(DHGMFPJDFNG, fix64.MEKONCAOKFG(315)))
		{
			return BCMOLLNFFII.Dir_Left;
		}
		return BCMOLLNFFII.Dir_Forward;
	}

	public static float FMKODGDBAHP(float PPOHPBNCOJC)
	{
		if (PPOHPBNCOJC < 0f)
		{
			return 0f;
		}
		if (PPOHPBNCOJC > 1f)
		{
			return 1f;
		}
		return 0f - CGEMHMDNGBH.JNKBKNIMNED(2f, -10f * PPOHPBNCOJC) + 1f;
	}

	public static Vector3 MPIPBNPMLEF(Vector3 KABIAPCDDHC, float DHGMFPJDFNG)
	{
		float pPOHPBNCOJC = 0.01745329f * DHGMFPJDFNG;
		float num = CGEMHMDNGBH.EPKHNKHGELH(pPOHPBNCOJC);
		float num2 = CGEMHMDNGBH.GKIGLBAEGCI(pPOHPBNCOJC);
		float x = KABIAPCDDHC.x;
		KABIAPCDDHC.x = KABIAPCDDHC.z * num2 + x * num;
		KABIAPCDDHC.z = KABIAPCDDHC.z * num - x * num2;
		return KABIAPCDDHC;
	}

	public static BCMOLLNFFII EPOPEKOAJPB(fix64 DHGMFPJDFNG)
	{
		while (fix64.GJFPPBMKEJA(DHGMFPJDFNG, fix64.MEKONCAOKFG(0)))
		{
			DHGMFPJDFNG = fix64.PFGINIDOEPH(DHGMFPJDFNG, fix64.MEKONCAOKFG(360));
		}
		while (fix64.EMJMCILLGIE(DHGMFPJDFNG, fix64.MEKONCAOKFG(360)))
		{
			DHGMFPJDFNG = fix64.LIPKFHHPDOF(DHGMFPJDFNG, fix64.MEKONCAOKFG(360));
		}
		if (fix64.EMJMCILLGIE(DHGMFPJDFNG, fix64.MEKONCAOKFG(45)) && fix64.EADCAHOAADH(DHGMFPJDFNG, fix64.MEKONCAOKFG(135)))
		{
			return BCMOLLNFFII.Dir_Right;
		}
		if (fix64.FNCJFNAMCBH(DHGMFPJDFNG, fix64.MEKONCAOKFG(135)) && fix64.GJFPPBMKEJA(DHGMFPJDFNG, fix64.MEKONCAOKFG(225)))
		{
			return BCMOLLNFFII.Dir_Back;
		}
		if (fix64.EMJMCILLGIE(DHGMFPJDFNG, fix64.MEKONCAOKFG(225)) && fix64.EADCAHOAADH(DHGMFPJDFNG, fix64.MEKONCAOKFG(315)))
		{
			return BCMOLLNFFII.Dir_Left;
		}
		return BCMOLLNFFII.Dir_Forward;
	}

	public static float LCLNHDBBCJM(float LKGKGNMHHPP, float DLMKBBDEOPD, float LGEMEKHEDFH, float IAPIKMDBHLP, float MOMABDDDNCG, float HBIHACLPNBF)
	{
		float num = LKGKGNMHHPP - LGEMEKHEDFH;
		float num2 = DLMKBBDEOPD - IAPIKMDBHLP;
		float num3 = MOMABDDDNCG - LGEMEKHEDFH;
		float num4 = HBIHACLPNBF - IAPIKMDBHLP;
		float num5 = (num * num3 + num2 * num4) / (num3 * num3 + num4 * num4);
		if (num5 <= 0f)
		{
			return num * num + num2 * num2;
		}
		if (num5 >= 1f)
		{
			float num6 = LKGKGNMHHPP - MOMABDDDNCG;
			float num7 = DLMKBBDEOPD - HBIHACLPNBF;
			return num6 * num6 + num7 * num7;
		}
		float num8 = num - num5 * num3;
		float num9 = num2 - num5 * num4;
		return num8 * num8 + num9 * num9;
	}

	public static bool OEIAPHIFBPL(float BHLMPADJLPE, float MOBOMGEJDLF, float AMIDCIEGHBH, float LGEMEKHEDFH, float IAPIKMDBHLP, float MOMABDDDNCG, float HBIHACLPNBF)
	{
		float num = AMIDCIEGHBH * AMIDCIEGHBH;
		return LCLNHDBBCJM(BHLMPADJLPE, MOBOMGEJDLF, LGEMEKHEDFH, IAPIKMDBHLP, MOMABDDDNCG, HBIHACLPNBF) <= num;
	}

	public static bool DJGFCJINMLF(Vector3 ACCPPFCJFKG)
	{
		if (CGEMHMDNGBH.GILFOBPFLDA(ACCPPFCJFKG.x) == CGEMHMDNGBH.GILFOBPFLDA(ACCPPFCJFKG.z))
		{
			if (ACCPPFCJFKG.x == 0f)
			{
				return ACCPPFCJFKG.z != 0f;
			}
			return true;
		}
		return false;
	}

	public GLOHNDDICHG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	private static double FBCLBHAPFPD(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, Vector2 HIBJHKBGELE)
	{
		return (FMDHHEJLPML.x - ACCGGGPIHAM.x) * (HIBJHKBGELE.y - ACCGGGPIHAM.y) - (HIBJHKBGELE.x - ACCGGGPIHAM.x) * (FMDHHEJLPML.y - ACCGGGPIHAM.y);
	}

	public static float JMMDHFCPKEK(Vector3 GFGFIINPGNB, Vector3 GKJIFONJBBI, bool PPBLNMDGABB = false)
	{
		GFGFIINPGNB.y = 0f;
		GKJIFONJBBI.y = 0f;
		GFGFIINPGNB = GFGFIINPGNB.normalized;
		GKJIFONJBBI = GKJIFONJBBI.normalized;
		float num = Vector3.Angle(GFGFIINPGNB, GKJIFONJBBI);
		if (GFGFIINPGNB.x * GKJIFONJBBI.z - GFGFIINPGNB.z * GKJIFONJBBI.x > 0f)
		{
			num = 0f - num;
		}
		if (PPBLNMDGABB && num < 0f)
		{
			num += 360f;
		}
		return num;
	}

	public static bool HIOOBCPCLOH(float JFOAKPKMACC, float KHHDJLDNOAJ, List<Vector3> CDPKDIGHIJP)
	{
		if (CDPKDIGHIJP == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("error [PtInPolygon] ptPolygon == null");
			return false;
		}
		int num = 0;
		for (int i = 0; i < CDPKDIGHIJP.Count; i++)
		{
			Vector3 vector = CDPKDIGHIJP.get_Item(i);
			Vector3 vector2 = CDPKDIGHIJP.get_Item((i + 1) % CDPKDIGHIJP.Count);
			if (vector.z != vector2.z && !(KHHDJLDNOAJ < CGEMHMDNGBH.OLCCKIFEKOG(vector.z, vector2.z)) && !(KHHDJLDNOAJ >= CGEMHMDNGBH.ECFJNJHLJDG(vector.z, vector2.z)) && (double)(KHHDJLDNOAJ - vector.z) * (double)(vector2.x - vector.x) / (double)(vector2.z - vector.z) + (double)vector.x > (double)JFOAKPKMACC)
			{
				num++;
			}
		}
		return num % 2 == 1;
	}

	public static BCMOLLNFFII AKDGIOJOCBG(Vector3 ACCPPFCJFKG)
	{
		float num = Math.Abs(ACCPPFCJFKG.x);
		float num2 = Math.Abs(ACCPPFCJFKG.z);
		if (num < num2)
		{
			if (!(ACCPPFCJFKG.z > 0f))
			{
				return BCMOLLNFFII.Dir_Back;
			}
			return BCMOLLNFFII.Dir_Forward;
		}
		if (!(ACCPPFCJFKG.x > 0f))
		{
			return BCMOLLNFFII.Dir_Left;
		}
		return BCMOLLNFFII.Dir_Right;
	}
}
