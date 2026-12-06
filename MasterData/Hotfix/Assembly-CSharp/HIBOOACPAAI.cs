using Cinemachine;
using UnityEngine;

public abstract class HIBOOACPAAI : JEDDCELOEPH.CLFPKNOMCEK
{
	private long IMCELJLGGJA;

	private Vector3 DJBLFJKCJLB;

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(41u, NIFOIDENHAG);
	}

	private bool NIFOIDENHAG(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if ((KADMGCKFHND as DNJBEJGCEKM).NGKDJOAJPGD is CBECIGCMOBD cBECIGCMOBD && IMCELJLGGJA == cBECIGCMOBD.JJPDIFGCGDP.LLECENAFMBE.OLGAMPAGFCE)
		{
			ONIOCHBDGJL(DJBLFJKCJLB);
		}
		return true;
	}

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
	}

	protected abstract void ONIOCHBDGJL(Vector3 OPADFCOKLIM);

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		DNJBEJGCEKM dNJBEJGCEKM = (DNJBEJGCEKM)LCHDHKPOFMB;
		CustomizeCameraParam customizeCameraParam = OGAHJJLDFAI.ONJJNIKLOPA;
		GEDOJPFMCMG gEDOJPFMCMG = dNJBEJGCEKM.JOKJKBCBJAG("SkillAttacker") as GEDOJPFMCMG;
		IMCELJLGGJA = gEDOJPFMCMG.GPNEDNDNELJ;
		if (!(dNJBEJGCEKM.JOKJKBCBJAG("SkillTargetRole") is GEDOJPFMCMG gEDOJPFMCMG2))
		{
			DJBLFJKCJLB = (Vector3)dNJBEJGCEKM.JOKJKBCBJAG("SkillTargetPos");
		}
		else
		{
			DJBLFJKCJLB = gEDOJPFMCMG2.AMPNKEIAONA;
		}
		DJBLFJKCJLB.y = 0f;
		if (customizeCameraParam != null)
		{
			Vector4 stageRange = customizeCameraParam.StageRange;
			float x = Mathf.Clamp(DJBLFJKCJLB.x, stageRange.x, stageRange.y);
			float z = Mathf.Clamp(DJBLFJKCJLB.z, stageRange.z, stageRange.w);
			DJBLFJKCJLB = new Vector3(x, 0f, z);
		}
		CFKGNJFCCFB(MKJAGHBNNEC(JLMEKGFLIMM.KFKMNNNAMEL, 0));
		Vector3 vector = ((customizeCameraParam == null) ? DOOKJHKEONF.PGMDKDCJLPH.LBJAPELKOGO() : NKKIJGDCLGA.HMHGCBPAIPA(customizeCameraParam.AngleX, customizeCameraParam.AngleY, customizeCameraParam.Distance));
		Transform transform = AIMBMNHBDAE.transform;
		transform.rotation = Quaternion.LookRotation(-vector);
		transform.transform.position = DJBLFJKCJLB + vector;
		LensSettings lens = AIMBMNHBDAE.m_Lens;
		lens.FieldOfView = DOIAAKIFOEE.NKHPFEJAKMB;
		AIMBMNHBDAE.m_Lens = lens;
	}
}
