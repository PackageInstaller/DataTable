using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class GJFENBPEEDN : MHENBDMLMAE
{
	[CompilerGenerated]
	private JLHDDOIAFAB LIAMOCGKGFB__BackingField;

	[CompilerGenerated]
	private List<EFHAFGNGNDK> NMAMFKHJMBP__BackingField = new List<EFHAFGNGNDK>();

	[CompilerGenerated]
	private List<EFHAFGNGNDK> BNDABIGCMNO__BackingField = new List<EFHAFGNGNDK>();

	public JLHDDOIAFAB OBBDIOFLNKK
	{
		[CompilerGenerated]
		get
		{
			return LIAMOCGKGFB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LIAMOCGKGFB__BackingField = value;
		}
	}

	public List<EFHAFGNGNDK> LMOIHNGOJEF
	{
		[CompilerGenerated]
		get
		{
			return NMAMFKHJMBP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NMAMFKHJMBP__BackingField = value;
		}
	}

	public List<EFHAFGNGNDK> KIKMDNBHHJL
	{
		[CompilerGenerated]
		get
		{
			return BNDABIGCMNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BNDABIGCMNO__BackingField = value;
		}
	}

	private EFHAFGNGNDK JKPNGECIODP(JLHDDOIAFAB CADIJMJKGEG, string LJOKKHADJFE, int CEHNCBPPFKH = 0, bool MFPHAMBJPOI = true)
	{
		EFHAFGNGNDK eFHAFGNGNDK = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(LJOKKHADJFE);
		if (MFPHAMBJPOI)
		{
			eFHAFGNGNDK.PADJHECFOCO();
			eFHAFGNGNDK.MBBACMGANGM = Quaternion.AngleAxis(CEHNCBPPFKH, Vector3.up);
		}
		switch (CADIJMJKGEG)
		{
		case JLHDDOIAFAB.ScreenVFX:
			eFHAFGNGNDK.FENHMIJEFPN(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.KPLCJBKBDIC.MDLHGGKNLML(CPGAMMLPOOP.eStage), EMHHKPEMBGH: false);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.KPLCJBKBDIC.EOGOLICEBPL();
			break;
		case JLHDDOIAFAB.SceneVFX:
		{
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
			Vector2Int vector2Int = pJMCJFAEDFP.LLNFIDOBHCG;
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.KOABAJHAPNJ((ushort)vector2Int.x, (ushort)vector2Int.y);
			if (nCNLJOAEJGK != null)
			{
				eFHAFGNGNDK.IKFEKJOELCN(nCNLJOAEJGK.DNDDFBCEICN);
			}
			break;
		}
		}
		return eFHAFGNGNDK;
	}

	public void MAMDDJDJNGM(IReadOnlyCollection<uint> FOBNCIBHHLN)
	{
		if (FOBNCIBHHLN == null)
		{
			return;
		}
		foreach (uint item in FOBNCIBHHLN)
		{
			OKIBPIENNCK dataById = LKPKEOCIFAI.BDACEHPJBBP.GetDataById(item);
			if (dataById != null)
			{
				JLHDDOIAFAB jLHDDOIAFAB = (JLHDDOIAFAB)dataById.IGDDGNJNIFD;
				if (jLHDDOIAFAB != JLHDDOIAFAB.Unknown)
				{
					KIKMDNBHHJL.Add(JKPNGECIODP(jLHDDOIAFAB, dataById.ENFFBJEAIDP, int.TryParse(dataById.NDLECBCLBDP, out var result) ? result : 0));
				}
			}
		}
	}

	public GJFENBPEEDN LJDOJCJJOHI(uint PBOAPBOOKLK, IReadOnlyCollection<uint> FOBNCIBHHLN)
	{
		PLJBBOPMNNL dataById = LKPKEOCIFAI.PKAOIBDKECJ.GetDataById(PBOAPBOOKLK);
		if (dataById == null)
		{
			return this;
		}
		JLHDDOIAFAB jLHDDOIAFAB = (int.TryParse(dataById.IGDDGNJNIFD, out var result) ? ((JLHDDOIAFAB)result) : JLHDDOIAFAB.Unknown);
		if (jLHDDOIAFAB == JLHDDOIAFAB.Unknown)
		{
			return this;
		}
		LMOIHNGOJEF.Add(JKPNGECIODP(jLHDDOIAFAB, dataById.GDMLDHJFBEB, int.TryParse(dataById.NDLECBCLBDP, out var result2) ? result2 : 0));
		MAMDDJDJNGM(FOBNCIBHHLN);
		return this;
	}

	public void Clear()
	{
		OBBDIOFLNKK = JLHDDOIAFAB.Unknown;
		foreach (EFHAFGNGNDK item in LMOIHNGOJEF)
		{
			item.BGEOHDGJPOC();
		}
		LMOIHNGOJEF.Clear();
		foreach (EFHAFGNGNDK item2 in KIKMDNBHHJL)
		{
			item2.BGEOHDGJPOC();
		}
		KIKMDNBHHJL.Clear();
	}
}
