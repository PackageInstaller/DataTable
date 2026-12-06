using System.Collections.Generic;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;

public class JKIFIJKHENA : GJMNOPEPGDJ
{
	private void EJJEANEGLFD(Vector3 IEELGIJIDAL, CustomizeCameraParam BLBAOLKJKLI)
	{
		if (HPNEGFGKGCA != null)
		{
			MKPIHHGMKLH(HPNEGFGKGCA);
			HPNEGFGKGCA = null;
		}
		CFKGNJFCCFB(MKJAGHBNNEC(JLMEKGFLIMM.KFKMNNNAMEL, 0));
		Vector3 vector;
		if (BLBAOLKJKLI != null)
		{
			vector = NKKIJGDCLGA.HMHGCBPAIPA(BLBAOLKJKLI.AngleX, BLBAOLKJKLI.AngleY, BLBAOLKJKLI.Distance);
			Vector4 stageRange = BLBAOLKJKLI.StageRange;
			float x = Mathf.Clamp(IEELGIJIDAL.x, stageRange.x, stageRange.y);
			float z = Mathf.Clamp(IEELGIJIDAL.z, stageRange.z, stageRange.w);
			IEELGIJIDAL = new Vector3(x, 0f, z);
		}
		else
		{
			JFJNGOIGKHF jFJNGOIGKHF = DOOKJHKEONF.PGMDKDCJLPH;
			vector = NKKIJGDCLGA.HMHGCBPAIPA(jFJNGOIGKHF.MBHJNKJFEFG, jFJNGOIGKHF.BCJBNJOPFAF, jFJNGOIGKHF.MEEPBPJJGMN);
		}
		if (AIMBMNHBDAE != null)
		{
			Transform transform = AIMBMNHBDAE.transform;
			transform.rotation = Quaternion.LookRotation(-vector);
			transform.transform.position = IEELGIJIDAL + vector;
			LensSettings lens = AIMBMNHBDAE.m_Lens;
			lens.FieldOfView = DOIAAKIFOEE.NKHPFEJAKMB;
			AIMBMNHBDAE.m_Lens = lens;
		}
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(221031u, FNIOKFFFLFH);
	}

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
		IAGHNCKEIFD.GEMNPCKGAIA(JLMEKGFLIMM.KFKMNNNAMEL, 1);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.BBCLMNNOGEC == 0)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.BIMCLOHHBJJ();
			Vector3 iEELGIJIDAL;
			if (gEDOJPFMCMG == null)
			{
				PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(0);
				IReadOnlyList<LMCGCNEBIEH> readOnlyList = pJMCJFAEDFP.EHHKJHOGEEC;
				iEELGIJIDAL = pJMCJFAEDFP.EFNOKNLJFLE((uint)readOnlyList.get_Item(0).OGCDMPENHOI).DNDDFBCEICN;
			}
			else
			{
				iEELGIJIDAL = gEDOJPFMCMG.BHHDFGNPJGE.DNDDFBCEICN;
			}
			EJJEANEGLFD(iEELGIJIDAL, null);
		}
	}

	private bool FNIOKFFFLFH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		Vector3 iEELGIJIDAL = (Vector3)(KADMGCKFHND as DNJBEJGCEKM).PGLIFEADPLM;
		EJJEANEGLFD(iEELGIJIDAL, OGAHJJLDFAI.ONJJNIKLOPA);
		return true;
	}
}
