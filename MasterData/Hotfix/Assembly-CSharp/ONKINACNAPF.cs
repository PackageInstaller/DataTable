using System.Collections.Generic;
using CommonFrameWork;

public class ONKINACNAPF
{
	public HBLOAPNMMHD CCAGLCECIOB;

	public HBLOAPNMMHD IOCJINOCDKO;

	public readonly EGMKKKPPMHD? KAHDJAMOPAL;

	public readonly HKGPJAKNMDP FCEENHGHECC;

	public HOOKCBGHHLC ACHFHANEPAA => FCEENHGHECC.OHJJNCNJCCN;

	public bool KKBJGAFJACP => CCAGLCECIOB.GPNEDNDNELJ > 0;

	public bool LCBENLCMAKI => IOCJINOCDKO.GPNEDNDNELJ > 0;

	public bool NOEBBFMPKNK => ACHFHANEPAA.CHAIHIMEKDB.HasValue;

	public bool ACJMHPKJBKN(out uint CNMKPLPPBBL)
	{
		CNMKPLPPBBL = 0u;
		IReadOnlyList<HOOKCBGHHLC.LCKCJBJFGJD> readOnlyList = ACHFHANEPAA.NLAEOOEAOAH;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return false;
		}
		CNMKPLPPBBL = readOnlyList.get_Item(0).GPAOPDMHHFH;
		return true;
	}

	public DJNKOKAJJMF CKOPNEMDMHG()
	{
		if (!KKBJGAFJACP)
		{
			return ACHFHANEPAA.BHOANNJHGPA;
		}
		if (NOEBBFMPKNK)
		{
			return ACHFHANEPAA.CHAIHIMEKDB.Value.FCAIJKDEKHF;
		}
		return ACHFHANEPAA.BHOANNJHGPA;
	}

	public void MLCBIPNBJLE(HBLOAPNMMHD IEELGIJIDAL)
	{
		if (CCAGLCECIOB.GPNEDNDNELJ == 0L)
		{
			CCAGLCECIOB = IEELGIJIDAL;
		}
		else if (NOEBBFMPKNK)
		{
			IOCJINOCDKO = IEELGIJIDAL;
		}
		else
		{
			CCAGLCECIOB = IEELGIJIDAL;
		}
	}

	public void MNGADFPHFHM()
	{
		if (LCBENLCMAKI)
		{
			IOCJINOCDKO = default;
		}
		else
		{
			CCAGLCECIOB = default;
		}
	}

	public bool DEIADPGKFDP(HKGPJAKNMDP PAICNDDONKG, out uint CMIJCFHPPEM, out EGMKKKPPMHD CEKAHLBEKCJ)
	{
		CMIJCFHPPEM = 0u;
		CEKAHLBEKCJ = EGMKKKPPMHD.MakerPoint;
		if (PAICNDDONKG == null)
		{
			return false;
		}
		if (LCBENLCMAKI && ACHFHANEPAA.NLAEOOEAOAH.Count > 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"BattleSkill id = {FCEENHGHECC.IMMLAELBCLA}, 技能配置有误：既配置了二次选敌，又配置了多次选敌");
		}
		IReadOnlyList<HOOKCBGHHLC.LCKCJBJFGJD> readOnlyList = ACHFHANEPAA.NLAEOOEAOAH;
		if (readOnlyList == null)
		{
			return false;
		}
		JGLEJONPJJG iEELGIJIDAL = OFAMOFJMMAP(PAICNDDONKG.GIHKAGKCKEL);
		JGLEJONPJJG pLKKMOJMPPO = PAICNDDONKG.GIHKAGKCKEL;
		MLGCBFDMNPA lBAGFFMFJLC = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		foreach (HOOKCBGHHLC.LCKCJBJFGJD item in readOnlyList)
		{
			bool flag = true;
			DKKCLPNLJGG mLGAODMLFIH = item.MLGAODMLFIH;
			if (mLGAODMLFIH != null)
			{
				flag = HNIJBMEOMAP.APHGJKGJLOM(lBAGFFMFJLC, mLGAODMLFIH, iEELGIJIDAL, pLKKMOJMPPO);
			}
			if (flag)
			{
				CMIJCFHPPEM = item.GPAOPDMHHFH;
				CEKAHLBEKCJ = item.KAHDJAMOPAL;
				return true;
			}
		}
		return false;
	}

	public bool PKIBKAJGGEB()
	{
		if (!KKBJGAFJACP)
		{
			return false;
		}
		if (NOEBBFMPKNK && !LCBENLCMAKI)
		{
			return false;
		}
		return true;
	}

	public bool BLHHACNCDCL()
	{
		if (!KKBJGAFJACP)
		{
			return !LCBENLCMAKI;
		}
		return false;
	}

	public ONKINACNAPF(HKGPJAKNMDP EELLGMAJIBP, EGMKKKPPMHD? CEKAHLBEKCJ = null)
	{
		FCEENHGHECC = EELLGMAJIBP;
		KAHDJAMOPAL = CEKAHLBEKCJ;
	}

	private JGLEJONPJJG OFAMOFJMMAP(JGLEJONPJJG HJLIJANPKMD)
	{
		if (CCAGLCECIOB.PMNBAHFIOLA())
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(CCAGLCECIOB.GPNEDNDNELJ);
			if (gEDOJPFMCMG != null)
			{
				return gEDOJPFMCMG;
			}
		}
		return HJLIJANPKMD;
	}
}
