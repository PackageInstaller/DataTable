using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public abstract class PGFKHDPJGAE : JEDDCELOEPH.CLFPKNOMCEK
{
	private static string GEPGONNMGBP = "MultiDead";

	protected HCMEGELGGDA KHDEBKEOJFP;

	private int IKIJNIFDNEF;

	protected Vector3 PALCNPAOKLG;

	private bool IJKNAJHBIDF(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		HCMEGELGGDA hCMEGELGGDA = (LCHDHKPOFMB as DNJBEJGCEKM).NGKDJOAJPGD as HCMEGELGGDA;
		PALCNPAOKLG = hCMEGELGGDA.AEMIODFJKKJ.BMPKMJAHGJB;
		return true;
	}

	public abstract void BPPCGADLHGI();

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
		IAGHNCKEIFD.GEMNPCKGAIA(GEPGONNMGBP, JEDDCELOEPH.LLNNCAOGNGA);
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (--IKIJNIFDNEF <= 0)
		{
			BPPCGADLHGI();
		}
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(221003u, IJKNAJHBIDF);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		CFKGNJFCCFB(MKJAGHBNNEC(GEPGONNMGBP, 3));
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		KHDEBKEOJFP = dNJBEJGCEKM.PGLIFEADPLM as HCMEGELGGDA;
		List<HCMEGELGGDA> list = dNJBEJGCEKM.NGKDJOAJPGD as List<HCMEGELGGDA>;
		CinemachineTargetGroup.Target[] array = new CinemachineTargetGroup.Target[list.Count];
		float weight = 1f / (float)list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = default;
			array[i].target = list.get_Item(i).JEMOHMDKCNI.MPJKALMKEDE(PIMILFHPNJI.ChestNode).EEICGDNBCHC;
			array[i].weight = weight;
			array[i].radius = 1f;
		}
		CinemachineTargetGroup componentInChildren = HPNEGFGKGCA.transform.GetComponentInChildren<CinemachineTargetGroup>();
		componentInChildren.m_Targets = array;
		Vector3 eulerAngles = componentInChildren.transform.rotation.eulerAngles;
		eulerAngles.y = DOOKJHKEONF.FPHJHJENBMM();
		componentInChildren.transform.rotation = Quaternion.Euler(eulerAngles);
		AIMBMNHBDAE.Follow = componentInChildren.transform;
		componentInChildren.AGDMHCHGDGN();
		PALCNPAOKLG = KHDEBKEOJFP.AEMIODFJKKJ.BMPKMJAHGJB;
		IKIJNIFDNEF = LKPKEOCIFAI.CAHFMCNKGKL.MFLEJDDONJC;
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}
}
