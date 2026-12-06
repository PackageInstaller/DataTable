using System;
using System.Globalization;
using UnityEngine;

public class GONANILNPOH : NNMDFGDHBIO
{
	private sealed class JEIAPJJHDJA
	{
		private readonly string HKALECDKCIC;

		private readonly float[] FCBPBFMBPGL;

		private int GBFDGLCHEBG;

		private bool FNMBBNMDKDM(char IMBDBDFDNLH)
		{
			EFCHCFKNLFA();
			if (GBFDGLCHEBG >= HKALECDKCIC.Length || HKALECDKCIC.get_Chars(GBFDGLCHEBG) != IMBDBDFDNLH)
			{
				return false;
			}
			GBFDGLCHEBG++;
			return true;
		}

		private double AEBEIGNJJIK()
		{
			double num = AGNAIJKLPFN();
			while (true)
			{
				EFCHCFKNLFA();
				if (FNMBBNMDKDM('+'))
				{
					num += AGNAIJKLPFN();
					continue;
				}
				if (!FNMBBNMDKDM('-'))
				{
					break;
				}
				num -= AGNAIJKLPFN();
			}
			return num;
		}

		private void EFCHCFKNLFA()
		{
			while (GBFDGLCHEBG < HKALECDKCIC.Length && char.IsWhiteSpace(HKALECDKCIC.get_Chars(GBFDGLCHEBG)))
			{
				GBFDGLCHEBG++;
			}
		}

		public JEIAPJJHDJA(string EFAOABPGIJN, float[] OIPNMIIEPGM)
		{
			HKALECDKCIC = EFAOABPGIJN ?? string.Empty;
			FCBPBFMBPGL = OIPNMIIEPGM ?? Array.Empty<float>();
		}

		private double CEJEFDKPDLP()
		{
			EFCHCFKNLFA();
			if (FNMBBNMDKDM('+'))
			{
				return CEJEFDKPDLP();
			}
			if (FNMBBNMDKDM('-'))
			{
				return 0.0 - CEJEFDKPDLP();
			}
			if (FNMBBNMDKDM('('))
			{
				double result = AEBEIGNJJIK();
				if (!FNMBBNMDKDM(')'))
				{
					throw new FormatException();
				}
				return result;
			}
			if (FNMBBNMDKDM('{'))
			{
				int gBFDGLCHEBG = GBFDGLCHEBG;
				while (GBFDGLCHEBG < HKALECDKCIC.Length && char.IsDigit(HKALECDKCIC.get_Chars(GBFDGLCHEBG)))
				{
					GBFDGLCHEBG++;
				}
				if (gBFDGLCHEBG == GBFDGLCHEBG || !FNMBBNMDKDM('}'))
				{
					throw new FormatException();
				}
				int num = int.Parse(HKALECDKCIC.Substring(gBFDGLCHEBG, GBFDGLCHEBG - 1 - gBFDGLCHEBG));
				if (num < 0 || num >= FCBPBFMBPGL.Length)
				{
					throw new FormatException();
				}
				return FCBPBFMBPGL[num];
			}
			int gBFDGLCHEBG2 = GBFDGLCHEBG;
			while (GBFDGLCHEBG < HKALECDKCIC.Length && (char.IsDigit(HKALECDKCIC.get_Chars(GBFDGLCHEBG)) || HKALECDKCIC.get_Chars(GBFDGLCHEBG) == '.'))
			{
				GBFDGLCHEBG++;
			}
			if (gBFDGLCHEBG2 == GBFDGLCHEBG || !double.TryParse(HKALECDKCIC.Substring(gBFDGLCHEBG2, GBFDGLCHEBG - gBFDGLCHEBG2), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
			{
				throw new FormatException();
			}
			return result2 / 1000.0;
		}

		private double AGNAIJKLPFN()
		{
			double num = CEJEFDKPDLP();
			while (true)
			{
				EFCHCFKNLFA();
				if (FNMBBNMDKDM('*'))
				{
					num *= CEJEFDKPDLP();
					continue;
				}
				if (!FNMBBNMDKDM('/'))
				{
					break;
				}
				num /= CEJEFDKPDLP();
			}
			return num;
		}

		public double MCJIKJFDIIN()
		{
			double result = AEBEIGNJJIK();
			EFCHCFKNLFA();
			if (GBFDGLCHEBG != HKALECDKCIC.Length)
			{
				throw new FormatException();
			}
			return result;
		}
	}

	public static float NHFNLJEFOCB(float HNHCCAJFDEG, NOIBENINIII NDAJIJLLPDN, NOIBENINIII JFOOMIGHDBP, bool HKEFFPBCFLD, bool IEAOGICIAGK)
	{
		float num = 1f + NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.WeaponDamageBoostRatio);
		float num2 = 1f;
		num = ((!IEAOGICIAGK) ? (num * NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.DamageCoefficient)) : (num * 1f));
		if (HKEFFPBCFLD)
		{
			num2 = Mathf.Max(1f, NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.CritMult) + NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.WeaponCritMultAddRatio)) - JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.CritResistMult);
		}
		HNHCCAJFDEG *= num * num2;
		return HNHCCAJFDEG;
	}

	public override void DMACILDKJIL()
	{
	}

	public static int OPCBMLFAEKH(float HNHCCAJFDEG, NOIBENINIII NDAJIJLLPDN, NOIBENINIII JFOOMIGHDBP)
	{
		float num = JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.ArmorDamageTakenRatio);
		if (num <= 0f)
		{
			num = 1f;
		}
		return (int)(HNHCCAJFDEG * NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.ArmorDamage) * num);
	}

	public static int NAFHHAKPHOF(float HNHCCAJFDEG, NOIBENINIII NDAJIJLLPDN, NOIBENINIII JFOOMIGHDBP, bool KCBFDIGCKJN, int JKJFFNKCNIF, bool CJALGNENNJD)
	{
		float num = JFMCIBONBFM(NDAJIJLLPDN, JFOOMIGHDBP, KCBFDIGCKJN, JKJFFNKCNIF);
		float num2 = NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.DamageDealtRate) + JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.DamageTakenRate);
		num2 = Mathf.Max(0f, 1f + num2);
		float num4;
		if (KCBFDIGCKJN)
		{
			float num3 = (CJALGNENNJD ? 0f : JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.BodyArmorDamageReduction));
			num4 = HNHCCAJFDEG * num * (1f - num3) * num2;
		}
		else
		{
			float num5 = (CJALGNENNJD ? 0f : JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.BodyBluntDamageReduction));
			num4 = HNHCCAJFDEG * NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.BluntDamageCoefficient) * (1f - num5) * num2;
		}
		return (int)num4;
	}

	public override void BIAFEHHDHEF()
	{
	}

	public static bool MDFIPOEFMPJ(NOIBENINIII NDAJIJLLPDN, NOIBENINIII JFOOMIGHDBP, bool MHGKHEBMEJB, bool BBEEGPOKMAA, uint LICLLHBLMAP)
	{
		if (MHGKHEBMEJB & BBEEGPOKMAA)
		{
			return true;
		}
		int value = (int)((NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.CritChance) + NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.WeaponCritChanceAddRatio) - JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.CritResistChance)) * 1000f);
		value = Mathf.Clamp(value, 0, 1000);
		ulong JGBDIPMBBDA;
		if (BIHPCMDJDBK.CJMIODAMPAK)
		{
			return BIHPCMDJDBK.KDAPIPEMEKA(NDAJIJLLPDN?.EJNJEKKMDMC ?? 0, LICLLHBLMAP, value, out JGBDIPMBBDA);
		}
		JGBDIPMBBDA = (ulong)EMGEKFPAICD();
		return (int)JGBDIPMBBDA < value;
	}

	public static bool CFJMANHJABA(NOIBENINIII NDAJIJLLPDN, NOIBENINIII JFOOMIGHDBP)
	{
		int value = (int)((NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.CritChance) + NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.SkillCritChanceAddRatio) - JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.CritResistChance)) * 1000f);
		value = Mathf.Clamp(value, 0, 1000);
		return EMGEKFPAICD() < value;
	}

	private static float FCBPLHIAAME(NOIBENINIII NDAJIJLLPDN, NOIBENINIII JFOOMIGHDBP, int JKJFFNKCNIF)
	{
		float num = NDAJIJLLPDN.EMNDFIBKDBE((KPNIDJECOML)(4013 + JKJFFNKCNIF)) + NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.AllElementalDamageDealtRate);
		float num2 = JFOOMIGHDBP.EMNDFIBKDBE((KPNIDJECOML)(4019 + JKJFFNKCNIF)) + JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.AllElementalDamageTakenRate);
		float num3 = num + num2;
		return Mathf.Max(0f, 1f + num3);
	}

	private static float JOAGEIHLPLD(string FLJLLILPOHI, NOIBENINIII IMJEPJKHLDA, NOIBENINIII JKNJPNHNFMA, NOIBENINIII IEELGIJIDAL)
	{
		FLJLLILPOHI = FLJLLILPOHI?.Trim();
		if (string.IsNullOrEmpty(FLJLLILPOHI))
		{
			return 0f;
		}
		string[] array = null;
		EPFAAIAAHLH ePFAAIAAHLH;
		if (FLJLLILPOHI.IndexOf(':') < 0)
		{
			if (!uint.TryParse(FLJLLILPOHI, out var result))
			{
				return 0f;
			}
			ePFAAIAAHLH = (EPFAAIAAHLH)result;
		}
		else
		{
			array = FLJLLILPOHI.Split(':');
			if (!uint.TryParse(array[0], out var result2))
			{
				return 0f;
			}
			ePFAAIAAHLH = (EPFAAIAAHLH)result2;
		}
		switch (ePFAAIAAHLH)
		{
		case EPFAAIAAHLH.Proficiency:
			return IMJEPJKHLDA?.DDNBHKNHDBN?.OBOANGJFEJP ?? 0;
		case EPFAAIAAHLH.BuffStack:
		{
			if (array == null || array.Length < 2 || !uint.TryParse(array[1], out var result5))
			{
				return 0f;
			}
			return IMJEPJKHLDA?.NPNJFEFMCEN?.OMBEDLLEOMM(result5)?.PLOJGEPEHHL ?? 0;
		}
		case EPFAAIAAHLH.Attribute:
		{
			if (array == null || array.Length < 3 || !uint.TryParse(array[1], out var result3) || !uint.TryParse(array[2], out var result4))
			{
				return 0f;
			}
			NOIBENINIII nOIBENINIII;
			switch ((HIJEKOINHIL)result3)
			{
			case HIJEKOINHIL.Source:
				nOIBENINIII = IMJEPJKHLDA;
				break;
			case HIJEKOINHIL.Releaser:
				nOIBENINIII = JKNJPNHNFMA;
				break;
			case HIJEKOINHIL.Receiver:
				nOIBENINIII = IEELGIJIDAL;
				break;
			default:
				Debug.LogWarning($"[DarKovCalculate] Unknown attribute role={result3}");
				return 0f;
			}
			if (nOIBENINIII == null || nOIBENINIII.PCEENLDJAOB || nOIBENINIII.OOKDOHDEFMC)
			{
				return 0f;
			}
			return ((float?)nOIBENINIII.MFIOGNJJLCB?.JOKJKBCBJAG((int)result4)) ?? 0f;
		}
		case EPFAAIAAHLH.WorldLevel:
			return DMAIBPDOCDD.MHLBKMBMMJI.CEHFLNFNONE.BDFOCHGIHLA.BAHBPMFMOFJ;
		default:
			return 0f;
		}
	}

	private static float[] IGHJFNNCJPI(string OHONBAIHFMB, NOIBENINIII IMJEPJKHLDA, NOIBENINIII JKNJPNHNFMA, NOIBENINIII IEELGIJIDAL)
	{
		if (string.IsNullOrEmpty(OHONBAIHFMB))
		{
			return Array.Empty<float>();
		}
		string[] array = OHONBAIHFMB.Split(',');
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = JOAGEIHLPLD(array[i], IMJEPJKHLDA, JKNJPNHNFMA, IEELGIJIDAL);
		}
		return array2;
	}

	private static int EMGEKFPAICD()
	{
		return UnityEngine.Random.Range(0, 1000);
	}

	private static float JFMCIBONBFM(NOIBENINIII NDAJIJLLPDN, NOIBENINIII JFOOMIGHDBP, bool KCBFDIGCKJN, int JKJFFNKCNIF)
	{
		if (!KCBFDIGCKJN)
		{
			return 1f;
		}
		float num = FCBPLHIAAME(NDAJIJLLPDN, JFOOMIGHDBP, JKJFFNKCNIF);
		return 1f * num;
	}

	private static float MCIDPLMKEHI(string AJKMGHMPGPO, float[] OIPNMIIEPGM)
	{
		if (string.IsNullOrEmpty(AJKMGHMPGPO))
		{
			return 0f;
		}
		try
		{
			float num = (float)new JEIAPJJHDJA(AJKMGHMPGPO, OIPNMIIEPGM).MCJIKJFDIIN();
			return (float.IsNaN(num) || float.IsInfinity(num)) ? 0f : num;
		}
		catch
		{
			return 0f;
		}
	}

	public static float KNPCOMMLBBH(int NAEMIGAHHKF, NOIBENINIII IMJEPJKHLDA, NOIBENINIII JKNJPNHNFMA, NOIBENINIII IEELGIJIDAL)
	{
		DDOPBDJEJGF dataById = LKPKEOCIFAI.BPPMEPGBLND.GetDataById(NAEMIGAHHKF);
		if (dataById == null)
		{
			return 0f;
		}
		float[] oIPNMIIEPGM = IGHJFNNCJPI(dataById.OHONBAIHFMB, IMJEPJKHLDA, JKNJPNHNFMA, IEELGIJIDAL);
		return MCIDPLMKEHI(dataById.AJKMGHMPGPO, oIPNMIIEPGM);
	}

	public static float ODLNNHECMCF(float HNHCCAJFDEG, NOIBENINIII NDAJIJLLPDN, NOIBENINIII JFOOMIGHDBP, bool HKEFFPBCFLD)
	{
		float num = 1f + NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.SkillDamageBoostRatio);
		float num2 = 1f;
		if (HKEFFPBCFLD)
		{
			num2 = Mathf.Max(1f, NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.CritMult) + NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.SkillCritMultAddRatio)) - JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.CritResistMult);
		}
		HNHCCAJFDEG *= num * num2;
		return HNHCCAJFDEG;
	}

	public static bool KKLHIMPPNKP(NOIBENINIII NDAJIJLLPDN, NOIBENINIII JFOOMIGHDBP)
	{
		if (JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.BePierced) > 0f)
		{
			return true;
		}
		uint num = ((JFOOMIGHDBP.EOOGFICNNAN != GAOIAFMJJNA.UnitCharacter) ? 1u : LKPKEOCIFAI.PBKDJDIEMAG.NPDJGHMDJEF);
		float num2 = JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.BodyArmorLevel) / (float)num;
		if (JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.MaxSheild) == 0f || JFOOMIGHDBP.EMNDFIBKDBE(KPNIDJECOML.SheildCurrent) == 0f)
		{
			num2 = 0f;
		}
		float jGOINJJAIPK = NOPECNBKLGJ.IMEHFOJFKKB.JGOINJJAIPK;
		float num3 = NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.ArmorPiercingLevel);
		if (num3 * jGOINJJAIPK <= 0f)
		{
			return false;
		}
		int value = (int)(((num3 * jGOINJJAIPK - num2) / (num3 * jGOINJJAIPK) + NDAJIJLLPDN.EMNDFIBKDBE(KPNIDJECOML.PiercedAddRatio)) * 1000f);
		value = Mathf.Clamp(value, 0, 1000);
		return EMGEKFPAICD() < value;
	}

	public override void HFDIIEGCJFF()
	{
	}
}
