using Google.Protobuf.Collections;
using LogEngine;

internal static class DEOIGGBEGDB
{
	internal static KABMFHJOBHO ONAMGOJJOHF(MMKNPKIIDFA PAICNDDONKG)
	{
		if (PAICNDDONKG == null)
		{
			return KABMFHJOBHO.Send;
		}
		if (!GDCEGBGLOKJ(PAICNDDONKG))
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Skill))
			{
				LoggerHelper.Info($"[DarKovOp] skill hit dropped: root entity source not followed by skill source skillId={PAICNDDONKG.BOEJKPDMCBH}");
			}
			return KABMFHJOBHO.Drop;
		}
		int count = PAICNDDONKG.LGFMDEONNHI.Count;
		for (int num = PAICNDDONKG.LGFMDEONNHI.Count - 1; num >= 0; num--)
		{
			if (FOOABMJJBPP(PAICNDDONKG.BOEJKPDMCBH, PAICNDDONKG.LGFMDEONNHI[num]))
			{
				PAICNDDONKG.LGFMDEONNHI.RemoveAt(num);
			}
		}
		if (count <= 0 || PAICNDDONKG.LGFMDEONNHI.Count != 0)
		{
			return KABMFHJOBHO.Send;
		}
		return KABMFHJOBHO.LocalOnly;
	}

	private static bool GDCEGBGLOKJ(MMKNPKIIDFA PAICNDDONKG)
	{
		RepeatedField<BKLKBBMDOEK> repeatedField = PAICNDDONKG.LBGJIAPKMDE;
		if (repeatedField.Count == 0 || repeatedField[0].DIFODMKJDCG != BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity)
		{
			return true;
		}
		if (repeatedField.Count < 2)
		{
			return false;
		}
		if (repeatedField[1].DIFODMKJDCG != BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceSkill && repeatedField[1].DIFODMKJDCG != BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceItem)
		{
			return repeatedField[1].DIFODMKJDCG == BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceBuff;
		}
		return true;
	}

	private static bool CGMAJPDGMDG(DHBILMGKDOF HCAMKFEPJJI)
	{
		if (HCAMKFEPJJI.GDCJCGOHAHK == 0)
		{
			return false;
		}
		NPJOBKMCFKI dataById = LKPKEOCIFAI.KCPLIFAHOFF.GetDataById(HCAMKFEPJJI.GDCJCGOHAHK);
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (dataById == null || gMHPHGGHCAL == null || !gMHPHGGHCAL.NJNAICOMIBM(HCAMKFEPJJI.PMHNEKNPFGC, out var DKCCIKDMMLJ) || DKCCIKDMMLJ == null)
		{
			return false;
		}
		return CCHFMCOLAPB.AKFBEGIDEHG(CCHFMCOLAPB.DHAAIOEIDMI(dataById.PAPJDGEPNMB), DKCCIKDMMLJ.EOOGFICNNAN);
	}

	private static bool FOOABMJJBPP(uint CMIJCFHPPEM, DHBILMGKDOF HCAMKFEPJJI)
	{
		if (ICNKKIBOOAG.NMIEEMMOGEP.IJDJMLLMIBM(HCAMKFEPJJI.PMHNEKNPFGC))
		{
			return true;
		}
		if (HCAMKFEPJJI.IIJCMIJDBFC != null && HCAMKFEPJJI.GDCJCGOHAHK == 0)
		{
			LoggerHelper.Error($"[DarKovOp] content invariant violated: force_pos entry without result id, entry dropped skillId={CMIJCFHPPEM} target={HCAMKFEPJJI.PMHNEKNPFGC}");
			return true;
		}
		if (CGMAJPDGMDG(HCAMKFEPJJI))
		{
			LoggerHelper.Error($"[DarKovOp] content invariant violated: unit-only result on interaction target, entry dropped skillId={CMIJCFHPPEM} resultId={HCAMKFEPJJI.GDCJCGOHAHK} target={HCAMKFEPJJI.PMHNEKNPFGC}");
			return true;
		}
		return false;
	}
}
