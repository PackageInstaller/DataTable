using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Animations;

public class LJLPBLOEPDE : NKHLIIMIOFL
{
	private HCMEGELGGDA CEFINEHAJDF;

	private Vector3 MKPMAADNDNA;

	private bool HCBENPBDEIM(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		OBOONDNMPED<HLFBDJHPPAD>(KADMGCKFHND);
		return true;
	}

	public override void GBFEFEANGBB(bool ECACABAAFDJ)
	{
		HNGGOIIHFAG(ECACABAAFDJ, CEFINEHAJDF);
		base.GBFEFEANGBB(ECACABAAFDJ);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		CEFINEHAJDF = dNJBEJGCEKM.PGLIFEADPLM as HCMEGELGGDA;
		IReadOnlyList<uint> readOnlyList = dNJBEJGCEKM.NGKDJOAJPGD as IReadOnlyList<uint>;
		Vector3 aCCPPFCJFKG;
		if (readOnlyList.Count > 1)
		{
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(readOnlyList.get_Item(0));
			aCCPPFCJFKG = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(readOnlyList.get_Item(1)).FIKBKOKEOIB - nCNLJOAEJGK.FIKBKOKEOIB;
		}
		else
		{
			aCCPPFCJFKG = CEFINEHAJDF.JILALONNJLE.KEDKDBNFCJF;
		}
		CFKGNJFCCFB(MKJAGHBNNEC(MICHINNMLPB(CEFINEHAJDF), 0));
		NKNNCJMEECE(aCCPPFCJFKG);
		if (DOOKJHKEONF.ECACABAAFDJ)
		{
			HNGGOIIHFAG(NMBFAHLNFFF: true, CEFINEHAJDF);
		}
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	private bool CGLMHIAIDJK(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (!DOOKJHKEONF.ECACABAAFDJ)
		{
			OBOONDNMPED<GJMNOPEPGDJ>();
			return true;
		}
		return false;
	}

	private string MICHINNMLPB(HCMEGELGGDA MJCGECFOFLP)
	{
		CustomAutoCameraCfg customAutoCameraCfg = MJCGECFOFLP.JEMOHMDKCNI.EDKDAPFBELC<CustomAutoCameraCfg>();
		if (customAutoCameraCfg != null && customAutoCameraCfg.EAAJJGEMLMA(GPHDGKJFFKG.ConveyorBelt, out var KJLDMPIDMEC) && CustomAutoCameraCfg.JDFNFBCAGKJ(KJLDMPIDMEC, MJCGECFOFLP))
		{
			return KJLDMPIDMEC.path;
		}
		if (LKPKEOCIFAI.CAHFMCNKGKL.MAFJLAFKDHC.Length == 0)
		{
			Debug.LogError("全局表GlobalPerform.TpsConveyerbeltCamera 配置异常！！");
			return "TPSPerform/TPSMoveA";
		}
		int num = MJCGECFOFLP.JEMOHMDKCNI.CIENNEBFEHB.EAGIMKMJEDN;
		if (num == 0 || num > LKPKEOCIFAI.CAHFMCNKGKL.LHPEJOAJELB.Length)
		{
			Debug.LogWarning($"预期外的体型配置{num} 全局表GlobalPerform.TpsConveyerbeltCamera对应体型相机数组长度{LKPKEOCIFAI.CAHFMCNKGKL.MAFJLAFKDHC.Length}");
			num = 1;
		}
		return LKPKEOCIFAI.CAHFMCNKGKL.MAFJLAFKDHC[num - 1];
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, global::LKIEDBJHDOG<HGIFCJABNKJ> PPDCFMMNJGJ)
	{
		if (DOOKJHKEONF.ECACABAAFDJ)
		{
			HNGGOIIHFAG(NMBFAHLNFFF: false, CEFINEHAJDF);
		}
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(221061u, HCMJKKELFHO);
		POKNMPLHGLK(18u, CGLMHIAIDJK);
		POKNMPLHGLK(221064u, HCBENPBDEIM);
	}

	private void NKNNCJMEECE(Vector3 ACCPPFCJFKG)
	{
		MKPMAADNDNA = ACCPPFCJFKG;
		JEMOHMDKCNI jEMOHMDKCNI = CEFINEHAJDF.JEMOHMDKCNI;
		Transform transform = jEMOHMDKCNI.IJEFOGPHPEI.Find("ConveyorBeltCameraPoint");
		if (transform == null)
		{
			GameObject gameObject = new GameObject("ConveyorBeltCameraPoint");
			transform = gameObject.transform;
			transform.SetParent(jEMOHMDKCNI.IJEFOGPHPEI);
			PositionConstraint positionConstraint = gameObject.AddComponent<PositionConstraint>();
			ConstraintSource item = new ConstraintSource
			{
				sourceTransform = jEMOHMDKCNI.BIMLIPCAPBJ,
				weight = 1f
			};
			positionConstraint.SetSources(new List<ConstraintSource> { item });
			positionConstraint.constraintActive = true;
			positionConstraint.transform.position = jEMOHMDKCNI.BIMLIPCAPBJ.position;
		}
		transform.forward = ACCPPFCJFKG;
		AIMBMNHBDAE.Follow = transform;
		AIMBMNHBDAE.LookAt = transform;
	}

	protected override void KKKPJAHDADK()
	{
		base.KKKPJAHDADK();
		if (CEFINEHAJDF != null)
		{
			FAAEJELHCGO(CEFINEHAJDF);
		}
	}

	private bool HCMJKKELFHO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		DNJBEJGCEKM dNJBEJGCEKM = KADMGCKFHND as DNJBEJGCEKM;
		if (dNJBEJGCEKM.PGLIFEADPLM is HCMEGELGGDA hCMEGELGGDA && hCMEGELGGDA.GPNEDNDNELJ == CEFINEHAJDF.GPNEDNDNELJ)
		{
			Vector3 vector = (Vector3)dNJBEJGCEKM.NGKDJOAJPGD;
			if (Vector3.Angle(vector, MKPMAADNDNA) > 5f)
			{
				NKNNCJMEECE(vector);
			}
		}
		return true;
	}

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
		foreach (string item in LKPKEOCIFAI.CAHFMCNKGKL.MAFJLAFKDHC)
		{
			IAGHNCKEIFD.GEMNPCKGAIA(item, 1);
		}
	}
}
