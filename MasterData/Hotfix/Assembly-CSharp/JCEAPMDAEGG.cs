using System;
using CommonFrameWork;
using GF.DarKov.VolumeTrigger;
using UnityEngine;

public static class JCEAPMDAEGG
{
	private const string OBMPCABEPHF = "[VolumeTrigger]";

	private static bool CHCFDFPPBNB(uint PAPNJOHELJJ, uint CNIAKPFKFJF, string LDDGKDEBKFM, out uint BFBFCGKLGLE, out string LJOKKHADJFE)
	{
		BFBFCGKLGLE = CNIAKPFKFJF;
		LJOKKHADJFE = FFHMEDHDOCG.HIEPJKNPDEL(PAPNJOHELJJ, CNIAKPFKFJF);
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(LJOKKHADJFE))
		{
			return true;
		}
		if (CNIAKPFKFJF != 0)
		{
			string text = FFHMEDHDOCG.HIEPJKNPDEL(PAPNJOHELJJ, 0u);
			if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(text))
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.VolumeTrigger);
				BFBFCGKLGLE = 0u;
				LJOKKHADJFE = text;
				return true;
			}
		}
		ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] no trigger data: tag={0} stage={1} difficulty={2} path={3}", LDDGKDEBKFM, PAPNJOHELJJ, CNIAKPFKFJF, LJOKKHADJFE);
		return false;
	}

	public static void ABHPDOLCHJJ(string LDDGKDEBKFM)
	{
		try
		{
			HCNACLAIJAB(LDDGKDEBKFM);
		}
		catch (Exception mHKAFCPGLBK)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] load failed: tag={0} err={1}", LDDGKDEBKFM, mHKAFCPGLBK);
		}
	}

	private static void HCNACLAIJAB(string LDDGKDEBKFM)
	{
		BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
		if (bKMDJICAOOE == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] level config module missing: tag={0}", LDDGKDEBKFM);
			return;
		}
		uint num = bKMDJICAOOE.ILBMFDOIADL;
		if (num == 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] level id is 0: tag={0}", LDDGKDEBKFM);
			return;
		}
		int num2 = bKMDJICAOOE.BJHDNLKHMDJ;
		if (num2 < 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] difficulty is negative: stage={0} difficulty={1}", num, num2);
			num2 = 0;
		}
		if (!CHCFDFPPBNB(num, (uint)num2, LDDGKDEBKFM, out var BFBFCGKLGLE, out var LJOKKHADJFE))
		{
			return;
		}
		TextAsset textAsset = PBBDCHLHEGL.EOOJPPCBNLE<TextAsset>(LJOKKHADJFE);
		if (textAsset == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] load asset failed: path={0}", LJOKKHADJFE);
			return;
		}
		DarKovVolumeTriggerExportFile darKovVolumeTriggerExportFile = KKDKDJMKHGJ.DIIELFEDCEA(textAsset.bytes, (int)num, (int)BFBFCGKLGLE);
		if (darKovVolumeTriggerExportFile != null)
		{
			INDCODIBHHM iNDCODIBHHM = INDCODIBHHM.CPBCCELOMJJ;
			if (iNDCODIBHHM == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] system not registered, data dropped: path={0}", LJOKKHADJFE);
				return;
			}
			iNDCODIBHHM.LGOOBDIDEOJ(BFBFCGKLGLE, darKovVolumeTriggerExportFile.triggers);
			JCFBEKBMEJI.DALEECININJ?.KODJPHPJEDI();
		}
	}
}
