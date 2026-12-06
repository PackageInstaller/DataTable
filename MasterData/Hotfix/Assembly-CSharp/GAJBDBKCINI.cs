using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class GAJBDBKCINI : NKHLIIMIOFL
{
	private const string NFDGDKLKHDB = "_Skill";

	private HCMEGELGGDA CEFINEHAJDF;

	private Vector3 LHDGHOBJGKB;

	private bool ELBHMPKCPPF;

	private bool HCBENPBDEIM(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (((KADMGCKFHND as DNJBEJGCEKM).PGLIFEADPLM as HCMEGELGGDA).GPNEDNDNELJ != CEFINEHAJDF.GPNEDNDNELJ)
		{
			OBOONDNMPED<HLFBDJHPPAD>(KADMGCKFHND);
			return true;
		}
		return false;
	}

	protected override void KKKPJAHDADK()
	{
		base.KKKPJAHDADK();
		if (CEFINEHAJDF != null)
		{
			FAAEJELHCGO(CEFINEHAJDF);
		}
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
		POKNMPLHGLK(18u, CGLMHIAIDJK);
		POKNMPLHGLK(221064u, HCBENPBDEIM);
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (CEFINEHAJDF != null)
		{
			KDBEGGHAILI(CEFINEHAJDF);
			int bJEEFAMCJLI = KBEBLHEANKM.KAELPOHMDKC();
			Vector3 vector = new Vector3((float)LKPKEOCIFAI.CAHFMCNKGKL.EANKNFAMDGB[0], (float)LKPKEOCIFAI.CAHFMCNKGKL.EANKNFAMDGB[1], (float)LKPKEOCIFAI.CAHFMCNKGKL.EANKNFAMDGB[2]);
			KAIDDJKKLGA(vector * 0.5f, bJEEFAMCJLI);
		}
	}

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
		foreach (string item in LKPKEOCIFAI.CAHFMCNKGKL.LHPEJOAJELB)
		{
			IAGHNCKEIFD.GEMNPCKGAIA(item, 1);
			IAGHNCKEIFD.GEMNPCKGAIA(item + "_Skill", 1);
		}
	}

	public static string MICHINNMLPB(HCMEGELGGDA MJCGECFOFLP, bool GIPKJFAOALA)
	{
		CustomAutoCameraCfg customAutoCameraCfg = MJCGECFOFLP.JEMOHMDKCNI.EDKDAPFBELC<CustomAutoCameraCfg>();
		if (customAutoCameraCfg != null && customAutoCameraCfg.EAAJJGEMLMA(GIPKJFAOALA ? GPHDGKJFFKG.MoveWithSkill : GPHDGKJFFKG.Move, out var KJLDMPIDMEC) && CustomAutoCameraCfg.JDFNFBCAGKJ(KJLDMPIDMEC, MJCGECFOFLP))
		{
			return KJLDMPIDMEC.path;
		}
		if (LKPKEOCIFAI.CAHFMCNKGKL.LHPEJOAJELB.Length == 0)
		{
			Debug.LogError("全局表GlobalPerform.TpsMoveCamera 配置异常！！");
			return "TPSPerform/TPSMoveA";
		}
		int num = MJCGECFOFLP.JEMOHMDKCNI.CIENNEBFEHB.EAGIMKMJEDN;
		if (num == 0 || num > LKPKEOCIFAI.CAHFMCNKGKL.LHPEJOAJELB.Length)
		{
			Debug.LogWarning($"预期外的体型配置{num} 全局表GlobalPerform.TpsMoveCamera对应体型相机数组长度{LKPKEOCIFAI.CAHFMCNKGKL.LHPEJOAJELB.Length}");
			num = 1;
		}
		return LKPKEOCIFAI.CAHFMCNKGKL.LHPEJOAJELB[num - 1];
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		CEFINEHAJDF = dNJBEJGCEKM.PGLIFEADPLM as HCMEGELGGDA;
		List<NCNLJOAEJGK> list = dNJBEJGCEKM.JOKJKBCBJAG("walkGrid") as List<NCNLJOAEJGK>;
		bool flag = false;
		Vector3 vector = Vector3.zero;
		for (int i = 1; i < list.Count; i++)
		{
			if (!list.get_Item(i - 1).BEKHOLNEJPB && list.get_Item(i).BEKHOLNEJPB)
			{
				vector = (list.get_Item(i).FIKBKOKEOIB - list.get_Item(i - 1).FIKBKOKEOIB).normalized;
				flag = true;
				break;
			}
		}
		if (dNJBEJGCEKM.NGKDJOAJPGD is NKHLABCOKNA { JNJPFNCPPEP: var hBLOAPNMMHD } nKHLABCOKNA)
		{
			if (hBLOAPNMMHD.GPNEDNDNELJ == CEFINEHAJDF.GPNEDNDNELJ)
			{
				Vector3 vector2 = list.get_Item(list.Count - 1).DNDDFBCEICN - list.get_Item(list.Count - 2).DNDDFBCEICN;
				vector2.y = 0f;
				LHDGHOBJGKB = vector2.normalized;
			}
			else
			{
				Vector3 vector3 = nKHLABCOKNA.JNJPFNCPPEP.BLHBGEOOKFB() - list.get_Item(list.Count - 1).DNDDFBCEICN;
				vector3.y = 0f;
				LHDGHOBJGKB = vector3.normalized;
			}
			if (flag)
			{
				LHDGHOBJGKB = OAIBNFKDPLA(vector, LHDGHOBJGKB, 30f, 130f);
			}
			ELBHMPKCPPF = true;
		}
		else if (flag)
		{
			LHDGHOBJGKB = vector;
			ELBHMPKCPPF = false;
		}
		else
		{
			Vector3 vector4 = list.get_Item(1).DNDDFBCEICN - list.get_Item(0).DNDDFBCEICN;
			vector4.y = 0f;
			LHDGHOBJGKB = vector4.normalized;
			ELBHMPKCPPF = false;
		}
		string text = MICHINNMLPB(CEFINEHAJDF, ELBHMPKCPPF);
		if (ELBHMPKCPPF)
		{
			text += "_Skill";
		}
		CFKGNJFCCFB(MKJAGHBNNEC(text, 0));
		MoveVirtualCameraAgent component = HPNEGFGKGCA.GetComponent<MoveVirtualCameraAgent>();
		if (component != null)
		{
			Vector3 pFCMLPKMACJ = DOOKJHKEONF.CFPDNAKDNKH();
			Vector3 hFPCHDIINFL = DOOKJHKEONF.LBJAPELKOGO();
			Transform iIHEELDFDPK = CEFINEHAJDF.JEMOHMDKCNI.BIMLIPCAPBJ;
			component.MPCNKJNKGOL(iIHEELDFDPK, CEFINEHAJDF.JILALONNJLE.HFGLPCNFDFP(), DOOKJHKEONF.FPHJHJENBMM(), pFCMLPKMACJ, hFPCHDIINFL, this as DINELOBDOGK);
			CinemachineTransposer cinemachineComponent = component.virtualCamera.GetCinemachineComponent<CinemachineTransposer>();
			if (cinemachineComponent != null)
			{
				Vector3 followOffset = component.followOffset;
				followOffset = Quaternion.LookRotation(LHDGHOBJGKB, Vector3.up) * followOffset;
				cinemachineComponent.m_FollowOffset = followOffset;
			}
		}
		AnimatorSpeedCtrl componentInChildren = HPNEGFGKGCA.GetComponentInChildren<AnimatorSpeedCtrl>();
		if (componentInChildren != null)
		{
			componentInChildren.JDILFIPPPDL(CEFINEHAJDF);
		}
		if (DOOKJHKEONF.ECACABAAFDJ)
		{
			HNGGOIIHFAG(NMBFAHLNFFF: true, CEFINEHAJDF);
		}
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	public override void GBFEFEANGBB(bool ECACABAAFDJ)
	{
		HNGGOIIHFAG(ECACABAAFDJ, CEFINEHAJDF);
		base.GBFEFEANGBB(ECACABAAFDJ);
	}

	public override void BMPPMCJCGEL()
	{
		if (DOOKJHKEONF.ECACABAAFDJ && CEFINEHAJDF != null && CEFINEHAJDF.JEMOHMDKCNI != null)
		{
			PNKNHPBGGFG pNKNHPBGGFG = CEFINEHAJDF.JEMOHMDKCNI.MPJKALMKEDE(PIMILFHPNJI.NameplateNode);
			if (pNKNHPBGGFG != null)
			{
				IMHBIDPMKNF(true, false, new FDJALNLHPJL(AIMBMNHBDAE.transform.position, pNKNHPBGGFG.OPADFCOKLIM, KBEBLHEANKM.KEJONMBAMFM()));
			}
		}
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

	private Vector3 OAIBNFKDPLA(Vector3 IMJEPJKHLDA, Vector3 IEELGIJIDAL, float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		IEELGIJIDAL.y = 0f;
		IMJEPJKHLDA.y = 0f;
		float num = Vector3.SignedAngle(IMJEPJKHLDA, IEELGIJIDAL, Vector3.up);
		float num2 = num;
		if (num > AHODKMPDNEP && num < 90f)
		{
			num2 = AHODKMPDNEP;
		}
		else if (num >= 90f && num < HIDMHKCBMGC)
		{
			num2 = HIDMHKCBMGC;
		}
		else if (num < 0f - AHODKMPDNEP && num > -90f)
		{
			num2 = 0f - AHODKMPDNEP;
		}
		else
		{
			if (!(num <= -90f) || !(num > 0f - HIDMHKCBMGC))
			{
				return IEELGIJIDAL;
			}
			num2 = 0f - HIDMHKCBMGC;
		}
		float f = num2 * ((float)Math.PI / 180f);
		float num3 = Mathf.Cos(f);
		float num4 = Mathf.Sin(f);
		float x = IMJEPJKHLDA.x * num3 + IMJEPJKHLDA.z * num4;
		float z = IMJEPJKHLDA.x * (0f - num4) + IMJEPJKHLDA.z * num3;
		return new Vector3(x, 0f, z);
	}
}
