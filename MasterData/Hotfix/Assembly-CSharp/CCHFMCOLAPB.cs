using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CCHFMCOLAPB
{
	[CompilerGenerated]
	private GDNJENJKMKP GGIBMDEDJKI__BackingField;

	[CompilerGenerated]
	private NOIBENINIII HCKHGAAOBON__BackingField;

	[CompilerGenerated]
	private NOIBENINIII GIFDOAMANDM__BackingField;

	[CompilerGenerated]
	private NOIBENINIII PLJHLCFBOLK__BackingField;

	[CompilerGenerated]
	private List<BKLKBBMDOEK> HKJNAAJCHHG__BackingField;

	[CompilerGenerated]
	private FNAHDLGOLEJ DJLEJABOPAD__BackingField;

	[CompilerGenerated]
	private Dictionary<int, int> IGMMCFMKNFP__BackingField;

	[CompilerGenerated]
	private int KDJCGALGBCF__BackingField;

	[CompilerGenerated]
	private int DOPONJPFBMD__BackingField;

	protected NPJOBKMCFKI BLFOEJILJML;

	public GDNJENJKMKP NLCEOGLCJCH
	{
		[CompilerGenerated]
		get
		{
			return GGIBMDEDJKI__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			GGIBMDEDJKI__BackingField = value;
		}
	}

	public NOIBENINIII FOGGPDJOKBP
	{
		[CompilerGenerated]
		get
		{
			return HCKHGAAOBON__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HCKHGAAOBON__BackingField = value;
		}
	}

	public NOIBENINIII MFNJDMDKFLP
	{
		[CompilerGenerated]
		get
		{
			return GIFDOAMANDM__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			GIFDOAMANDM__BackingField = value;
		}
	}

	public NOIBENINIII CJFMKBOELMI
	{
		[CompilerGenerated]
		get
		{
			return PLJHLCFBOLK__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PLJHLCFBOLK__BackingField = value;
		}
	}

	public List<BKLKBBMDOEK> BNNBFGFAFLE
	{
		[CompilerGenerated]
		get
		{
			return HKJNAAJCHHG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HKJNAAJCHHG__BackingField = value;
		}
	}

	public FNAHDLGOLEJ BDOOJGEFBCC
	{
		[CompilerGenerated]
		get
		{
			return DJLEJABOPAD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DJLEJABOPAD__BackingField = value;
		}
	}

	public Dictionary<int, int> BJMDHBMDEPI
	{
		[CompilerGenerated]
		get
		{
			return IGMMCFMKNFP__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			IGMMCFMKNFP__BackingField = value;
		}
	}

	public int KDJCJGALJNF
	{
		[CompilerGenerated]
		get
		{
			return KDJCGALGBCF__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KDJCGALGBCF__BackingField = value;
		}
	}

	public int GFECJPONBFP
	{
		[CompilerGenerated]
		get
		{
			return DOPONJPFBMD__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			DOPONJPFBMD__BackingField = value;
		}
	}

	public uint EEIHHPDOLBF => BLFOEJILJML?.IHCHOJFOAAJ ?? 0;

	internal int HGAKLGHLBCI
	{
		get
		{
			if (NLCEOGLCJCH != GDNJENJKMKP.Attribute)
			{
				return 0;
			}
			return INPCDELNIBI(0);
		}
	}

	internal static bool AKFBEGIDEHG(GDNJENJKMKP PAPJDGEPNMB, GAOIAFMJJNA NIBPJNFAFLJ)
	{
		if (PAPJDGEPNMB == GDNJENJKMKP.Damage || PAPJDGEPNMB == GDNJENJKMKP.Attribute || PAPJDGEPNMB == GDNJENJKMKP.AddBuff || PAPJDGEPNMB == GDNJENJKMKP.KnockUp)
		{
			if (NIBPJNFAFLJ != GAOIAFMJJNA.InterationEntity)
			{
				return NIBPJNFAFLJ == GAOIAFMJJNA.CoverEntity;
			}
			return true;
		}
		return false;
	}

	public static T CPHAJOBJLKL<T>(uint IHCHOJFOAAJ, NOIBENINIII IMJEPJKHLDA, NOIBENINIII JKNJPNHNFMA, Dictionary<int, int> OHONBAIHFMB = null) where T : CCHFMCOLAPB, new()
	{
		NPJOBKMCFKI dataById = LKPKEOCIFAI.KCPLIFAHOFF.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			T val = new T();
			val.FEFCMDCNIAL(null, IMJEPJKHLDA, JKNJPNHNFMA);
			return val;
		}
		CCHFMCOLAPB cCHFMCOLAPB = null;
		switch (dataById.PAPJDGEPNMB)
		{
		case 1u:
		case 2u:
			cCHFMCOLAPB = new MLDPBOHJMLB();
			break;
		case 4u:
		case 5u:
			cCHFMCOLAPB = new AFKKICGAFAP();
			break;
		case 6u:
			cCHFMCOLAPB = new GFIOOGOKLAM();
			break;
		case 7u:
			cCHFMCOLAPB = new GFIOOGOKLAM();
			break;
		case 8u:
			cCHFMCOLAPB = new AFPBJONDMJC();
			break;
		case 9u:
			cCHFMCOLAPB = new MCPEELBLKEB();
			break;
		case 10u:
			cCHFMCOLAPB = new AHKHLHKCNKF();
			break;
		case 11u:
			cCHFMCOLAPB = new CNKLDCAFJMN();
			break;
		case 12u:
			cCHFMCOLAPB = new JONHNDFAPJC();
			break;
		case 13u:
			cCHFMCOLAPB = new PDHFBIJMGFO();
			break;
		case 14u:
			cCHFMCOLAPB = new FNLIGMFLKDH();
			break;
		case 15u:
			cCHFMCOLAPB = new PBKLCIHLMBJ();
			break;
		case 16u:
			cCHFMCOLAPB = new DHHEDBHLFDN();
			break;
		case 17u:
			cCHFMCOLAPB = new ECAFJPHADNO();
			break;
		default:
			cCHFMCOLAPB = new CCHFMCOLAPB();
			break;
		}
		cCHFMCOLAPB.NLCEOGLCJCH = DHAAIOEIDMI(dataById.PAPJDGEPNMB);
		cCHFMCOLAPB.FEFCMDCNIAL(dataById, IMJEPJKHLDA, JKNJPNHNFMA);
		cCHFMCOLAPB.BJMDHBMDEPI = OHONBAIHFMB;
		return cCHFMCOLAPB as T;
	}

	public void FEFCMDCNIAL(NPJOBKMCFKI OHOBGIGFMNL, NOIBENINIII IMJEPJKHLDA, NOIBENINIII JKNJPNHNFMA)
	{
		FOGGPDJOKBP = IMJEPJKHLDA;
		MFNJDMDKFLP = JKNJPNHNFMA;
		BLFOEJILJML = OHOBGIGFMNL;
	}

	public CCHFMCOLAPB()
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

	public void AOEHCKHGJAO(string CFJOPLKBKLE)
	{
	}

	public void APOCOPNJILB(FNAHDLGOLEJ PAPJDGEPNMB)
	{
		BDOOJGEFBCC = PAPJDGEPNMB;
	}

	internal bool AKFBEGIDEHG(NOIBENINIII IEELGIJIDAL)
	{
		return AKFBEGIDEHG(NLCEOGLCJCH, IEELGIJIDAL.EOOGFICNNAN);
	}

	internal static GDNJENJKMKP DHAAIOEIDMI(uint GJGAFAIKJLF)
	{
		switch (GJGAFAIKJLF)
		{
		case 1u:
		case 2u:
			return GDNJENJKMKP.Damage;
		case 4u:
		case 5u:
			return GDNJENJKMKP.Cure;
		case 6u:
			return GDNJENJKMKP.AddBuff;
		case 7u:
			return GDNJENJKMKP.DisperseBuff;
		case 8u:
			return GDNJENJKMKP.InterruptSkill;
		case 9u:
			return GDNJENJKMKP.ArmorDamage;
		case 10u:
			return GDNJENJKMKP.Repel;
		case 11u:
			return GDNJENJKMKP.KnockUp;
		case 12u:
			return GDNJENJKMKP.CameraShake;
		case 13u:
			return GDNJENJKMKP.SoundField;
		case 14u:
			return GDNJENJKMKP.CoverDamage;
		case 15u:
			return GDNJENJKMKP.ChangeHatred;
		case 16u:
			return GDNJENJKMKP.UpdateBuff;
		case 17u:
			return GDNJENJKMKP.BuffTime;
		default:
			return GDNJENJKMKP.Attribute;
		}
	}

	protected int INPCDELNIBI(int JFDBEBMJNEE)
	{
		if (BLFOEJILJML != null && BLFOEJILJML.OHONBAIHFMB.Count > JFDBEBMJNEE)
		{
			return BLFOEJILJML.OHONBAIHFMB[JFDBEBMJNEE];
		}
		return 0;
	}

	public virtual void DGFCIHCNDKP(NOIBENINIII IEELGIJIDAL)
	{
		CJFMKBOELMI = IEELGIJIDAL;
		if (NLCEOGLCJCH == GDNJENJKMKP.Attribute)
		{
			if (AKFBEGIDEHG(IEELGIJIDAL) || IEELGIJIDAL.MFIOGNJJLCB == null || INPCDELNIBI(0) == 0 || INPCDELNIBI(1) == 0)
			{
				return;
			}
			if (Enum.IsDefined(typeof(KPNIDJECOML), INPCDELNIBI(0)))
			{
				int num = INPCDELNIBI(0);
				int num2 = INPCDELNIBI(1);
				bool num3 = num >= 1010 && num <= 1015;
				bool flag = num2 > 0;
				if (num3 & flag)
				{
					if (IEELGIJIDAL.MFIOGNJJLCB.JOKJKBCBJAG(8023) <= 0)
					{
						int num4 = num - 1010;
						float b = 1f + FOGGPDJOKBP.EMNDFIBKDBE((KPNIDJECOML)(5037 + num4)) + FOGGPDJOKBP.EMNDFIBKDBE(KPNIDJECOML.ElementProgressDealtBoostRatio) + IEELGIJIDAL.EMNDFIBKDBE((KPNIDJECOML)(5043 + num4)) + IEELGIJIDAL.EMNDFIBKDBE(KPNIDJECOML.ElementProgressTakenBoostRatio);
						num2 = (int)((float)num2 * Mathf.Max(0f, b));
						if (IEELGIJIDAL.EDOGJFBNOGG != null && IEELGIJIDAL.EDOGJFBNOGG.DOKPBGOMNIG((KPNIDJECOML)num, num2))
						{
							KDJCJGALJNF = num;
							GFECJPONBFP = num2;
						}
					}
				}
				else
				{
					KDJCJGALJNF = num;
					if (flag)
					{
						num2 = IEELGIJIDAL.CCGEDCMGLCK.GPJINALCMHG((KPNIDJECOML)num, num2);
					}
					GFECJPONBFP = num2;
					IEELGIJIDAL.CCGEDCMGLCK?.GMPELDMCFJO((KPNIDJECOML)num, num2);
				}
			}
			else
			{
				Debug.LogError($"[{EEIHHPDOLBF}]未定义属性类型{INPCDELNIBI(0)}");
			}
		}
		else
		{
			Debug.LogError($"[{EEIHHPDOLBF}]未重载元素执行");
		}
	}

	public void ODAMGPMCGJD(FLKLDBNECAC JJHIEGJDPCP, int IMBDBDFDNLH)
	{
		if (BJMDHBMDEPI == null)
		{
			BJMDHBMDEPI = new Dictionary<int, int>(4);
		}
		BJMDHBMDEPI.set_Item((int)JJHIEGJDPCP, IMBDBDFDNLH);
	}

	public void OIMIECKMMCB(NOIBENINIII GEEIOAEFEIG, List<BKLKBBMDOEK> HHKFHNHNIBE)
	{
		CJFMKBOELMI = GEEIOAEFEIG;
		BNNBFGFAFLE = HHKFHNHNIBE?.ConvertAll((BKLKBBMDOEK record) => record.Clone());
	}

	public virtual void EFOFNHDAKPN(NOIBENINIII IEELGIJIDAL)
	{
	}
}
