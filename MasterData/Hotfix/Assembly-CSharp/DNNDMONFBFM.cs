using System.Collections.Generic;
using UnityEngine;

public class DNNDMONFBFM
{
	private uint ABEHEDHJPOJ;

	private string JPFEEEFPIPE;

	private AEKFOBHKCNL KNDMCCLIAFH;

	private GameObject JGBCPIDLFDO;

	private bool CHIKBNGLJJG;

	public void IMPHIKGPAIN(uint EFGNEKBGPIA)
	{
		if (EFGNEKBGPIA <= 1)
		{
			return;
		}
		if (CHIKBNGLJJG)
		{
			KDBMMHFJHPO dataById = LKPKEOCIFAI.JGDKEIMBOJE.GetDataById(EFGNEKBGPIA, ignoreEmpty: true);
			if (dataById != null && dataById.BLFHCKIEJKM != 0)
			{
				KNDMCCLIAFH = LKPKEOCIFAI.PJFPNMEHFBF.GetDataById(dataById.BLFHCKIEJKM);
			}
		}
		else
		{
			KDBMMHFJHPO dataById2 = LKPKEOCIFAI.JGDKEIMBOJE.GetDataById(EFGNEKBGPIA, ignoreEmpty: true);
			if (dataById2 != null && dataById2.BLFHCKIEJKM != 0)
			{
				KNDMCCLIAFH = LKPKEOCIFAI.PJFPNMEHFBF.GetDataById(dataById2.BLFHCKIEJKM);
			}
		}
	}

	public void AMKNLFKIFDO(PEJCAMCAJGM HJJAMOABLJJ, Dictionary<KGCNKMIJKON, object> HFJAEJLMMAN = null)
	{
		if (KNDMCCLIAFH == null)
		{
			return;
		}
		JPFEEEFPIPE = string.Empty;
		switch (HJJAMOABLJJ)
		{
		case PEJCAMCAJGM.eEmbattleDragEnd:
			JPFEEEFPIPE = KNDMCCLIAFH.OLMAFEOEDLI;
			break;
		case PEJCAMCAJGM.eEmbattleClickRole:
			JPFEEEFPIPE = KNDMCCLIAFH.PMFNFFBPJJM;
			break;
		case PEJCAMCAJGM.eBattleStart:
			JPFEEEFPIPE = KNDMCCLIAFH.HPGMBOPBKLG;
			break;
		case PEJCAMCAJGM.eClickRole:
			JPFEEEFPIPE = KNDMCCLIAFH.JCMGOEGLILJ;
			break;
		case PEJCAMCAJGM.eAutoSwitchRole:
			JPFEEEFPIPE = KNDMCCLIAFH.IBECJFIGPKJ;
			break;
		case PEJCAMCAJGM.eCancelClickRole:
			JPFEEEFPIPE = KNDMCCLIAFH.MAJFGCONHMO;
			break;
		case PEJCAMCAJGM.eStartMove:
			JPFEEEFPIPE = KNDMCCLIAFH.FCKDOIFBIOF;
			break;
		case PEJCAMCAJGM.eBeHurted:
			JPFEEEFPIPE = KNDMCCLIAFH.GPPFLCBLAMH;
			break;
		case PEJCAMCAJGM.eNormalKill:
			JPFEEEFPIPE = KNDMCCLIAFH.CMLBKPNLGEM;
			break;
		case PEJCAMCAJGM.eCritKill:
			JPFEEEFPIPE = KNDMCCLIAFH.JGLOCKIDENH;
			break;
		case PEJCAMCAJGM.eWin:
			JPFEEEFPIPE = KNDMCCLIAFH.GMCCHNAFGMJ;
			break;
		case PEJCAMCAJGM.eLose:
			JPFEEEFPIPE = KNDMCCLIAFH.CNNNGDGKOIJ;
			break;
		case PEJCAMCAJGM.eDead:
			JPFEEEFPIPE = KNDMCCLIAFH.BDGPACCAPKM;
			break;
		case PEJCAMCAJGM.BreakWillValue:
		{
			int num = HFJAEJLMMAN.MMPJNFPPMGJ(KGCNKMIJKON.eRoleHp);
			int num2 = HFJAEJLMMAN.MMPJNFPPMGJ(KGCNKMIJKON.eRoleMaxHp);
			if (num2 > 0)
			{
				float num3 = (float)LKPKEOCIFAI.MIMNIEJBLCO.DENODEIPFPH / 1000f;
				float num4 = (float)num / (float)num2;
				int num5 = HFJAEJLMMAN.MMPJNFPPMGJ(KGCNKMIJKON.eIsElementRestr);
				if (num4 > num3)
				{
					JPFEEEFPIPE = ((num5 > 0) ? string.Empty : KNDMCCLIAFH.AHOIHCKEDON);
				}
			}
			break;
		}
		case PEJCAMCAJGM.eBeHurtedLow:
			JPFEEEFPIPE = KNDMCCLIAFH.PMCKAMEOKFN;
			break;
		}
		if (!MFOJJCADFLK.FNGCCMMKDEK(JPFEEEFPIPE))
		{
			CGBMGEDJEOK.GIHGGCIHBLK(JPFEEEFPIPE.BGEHJPHGIKO(), JGBCPIDLFDO);
		}
	}

	public DNNDMONFBFM(GameObject AGFOOEIJDHF, bool HDOAIFEKDCM)
	{
		JGBCPIDLFDO = AGFOOEIJDHF;
		CHIKBNGLJJG = HDOAIFEKDCM;
	}
}
