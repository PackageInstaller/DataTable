using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;

public class KBKMIAKGLGE : JEDDCELOEPH.CLFPKNOMCEK
{
	[CompilerGenerated]
	private HCMEGELGGDA FKMGJCCLPGD__BackingField;

	private bool ELBHMPKCPPF;

	private Vector3 LHDGHOBJGKB;

	private List<NCNLJOAEJGK> JIEHIFDMKPO;

	public HCMEGELGGDA MPENGFBMNJI
	{
		[CompilerGenerated]
		get
		{
			return FKMGJCCLPGD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FKMGJCCLPGD__BackingField = value;
		}
	}

	protected virtual bool LFBIPABAMOA
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected string GEPGONNMGBP
	{
		get
		{
			if (LKPKEOCIFAI.CAHFMCNKGKL.ALGOHPPOPAE.Length == 0)
			{
				Debug.LogError("全局表对应体型相机配置异常！！");
				return "AutoMoveA";
			}
			int num = MPENGFBMNJI.JEMOHMDKCNI.CIENNEBFEHB.EAGIMKMJEDN;
			if (num == 0 || num > LKPKEOCIFAI.CAHFMCNKGKL.ALGOHPPOPAE.Length)
			{
				Debug.LogWarning($"预期外的体型配置{num} 全局表对应体型相机数组长度{LKPKEOCIFAI.CAHFMCNKGKL.ALGOHPPOPAE.Length}");
				num = 1;
			}
			return LKPKEOCIFAI.CAHFMCNKGKL.ALGOHPPOPAE[num - 1];
		}
	}

	private bool FKKJKBJACMK(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG != 0)
		{
			OBOONDNMPED<HHBMDHMMLHL>(LCHDHKPOFMB);
		}
		else
		{
			OBOONDNMPED<CJMCGJGGPPH>(LCHDHKPOFMB);
		}
		return true;
	}

	private bool AGMOLFKCGHG(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM obj = LCHDHKPOFMB as DNJBEJGCEKM;
		Vector3 gOOONKDDAHE = (Vector3)obj.PGLIFEADPLM;
		float mKLGCENPBKL = (float)obj.NGKDJOAJPGD;
		OIMGJIKLIOP lCHDHKPOFMB = new OIMGJIKLIOP(gOOONKDDAHE, MPENGFBMNJI.JEMOHMDKCNI.BMPKMJAHGJB, mKLGCENPBKL);
		OBOONDNMPED<DMAJDMHELOE>(lCHDHKPOFMB);
		return true;
	}

	public override void GBFEFEANGBB(bool ECACABAAFDJ)
	{
		base.GBFEFEANGBB(ECACABAAFDJ);
		HNGGOIIHFAG(ECACABAAFDJ, MPENGFBMNJI);
		if (ECACABAAFDJ && LFBIPABAMOA && MPENGFBMNJI != null && MPENGFBMNJI.JEMOHMDKCNI.JLJJLHALGAD is GameObject gameObject)
		{
			AMIOPOCIMFE(ECACABAAFDJ: true, gameObject.transform, MPENGFBMNJI.JEMOHMDKCNI.KHEOJPKDDPJ.RoleRadius);
		}
		else
		{
			AMIOPOCIMFE(ECACABAAFDJ: false);
		}
	}

	protected virtual Transform AGAICDBHHGC()
	{
		return MPENGFBMNJI.JEMOHMDKCNI.BIMLIPCAPBJ;
	}

	private bool KCFGJHHMGGN(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM obj = LCHDHKPOFMB as DNJBEJGCEKM;
		Vector3 gOOONKDDAHE = (Vector3)obj.PGLIFEADPLM;
		float mKLGCENPBKL = (float)obj.NGKDJOAJPGD;
		OIMGJIKLIOP lCHDHKPOFMB = new OIMGJIKLIOP(gOOONKDDAHE, MPENGFBMNJI.JEMOHMDKCNI.BMPKMJAHGJB, mKLGCENPBKL, JJCDNPHLBPL: true);
		OBOONDNMPED<DMAJDMHELOE>(lCHDHKPOFMB);
		return true;
	}

	private bool MHNOFDEOKKD(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		List<Vector3> list = global::CBJBMMNFNCJ<List<Vector3>>.BPNNBLKPKGL();
		List<GEHLNJOEFPL> list2 = (List<GEHLNJOEFPL>)(LCHDHKPOFMB as DNJBEJGCEKM).PGLIFEADPLM;
		if (list2 == null)
		{
			return true;
		}
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
		foreach (GEHLNJOEFPL item in list2)
		{
			if (item.ADGAEJOCILH != 0)
			{
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(item.ADGAEJOCILH);
				list.Add(nCNLJOAEJGK.DNDDFBCEICN);
			}
		}
		OIMGJIKLIOP lCHDHKPOFMB = new OIMGJIKLIOP(LAPHFPGPNCG.POACBALODHI(list), MPENGFBMNJI.JEMOHMDKCNI.BMPKMJAHGJB, (float)(LKPKEOCIFAI.CAHFMCNKGKL.FALOBFAFONA + 30) / 60f);
		global::CBJBMMNFNCJ<List<Vector3>>.ReleaseGlobal(list);
		OBOONDNMPED<DMAJDMHELOE>(lCHDHKPOFMB);
		return true;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		MPENGFBMNJI = dNJBEJGCEKM.PGLIFEADPLM as HCMEGELGGDA;
		JIEHIFDMKPO = dNJBEJGCEKM.JOKJKBCBJAG("walkGrid") as List<NCNLJOAEJGK>;
		if (dNJBEJGCEKM.NGKDJOAJPGD is NKHLABCOKNA nKHLABCOKNA)
		{
			Vector3 vector = nKHLABCOKNA.JNJPFNCPPEP.BLHBGEOOKFB() - JIEHIFDMKPO.get_Item(JIEHIFDMKPO.Count - 1).DNDDFBCEICN;
			vector.y = 0f;
			LHDGHOBJGKB = vector.normalized;
			ELBHMPKCPPF = true;
		}
		else
		{
			Vector3 vector2 = JIEHIFDMKPO.get_Item(1).DNDDFBCEICN - JIEHIFDMKPO.get_Item(0).DNDDFBCEICN;
			vector2.y = 0f;
			LHDGHOBJGKB = vector2.normalized;
			ELBHMPKCPPF = false;
		}
		if (DOOKJHKEONF.ECACABAAFDJ && LFBIPABAMOA && MPENGFBMNJI != null && MPENGFBMNJI.JEMOHMDKCNI.JLJJLHALGAD is GameObject gameObject)
		{
			AMIOPOCIMFE(ECACABAAFDJ: true, gameObject.transform, MPENGFBMNJI.JEMOHMDKCNI.KHEOJPKDDPJ.RoleRadius);
		}
		Transform transform = AGAICDBHHGC();
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.CameraSystemDebugMode))
		{
			CFKGNJFCCFB(MKJAGHBNNEC(GEPGONNMGBP, 0));
		}
		else
		{
			CFKGNJFCCFB(MKJAGHBNNEC(GEPGONNMGBP, 1));
		}
		JEDDCELOEPH.CLFPKNOMCEK.IBKDIDFBOLH(transform, DOPNDNCHIAB: true);
		MoveVirtualCameraAgent component = HPNEGFGKGCA.GetComponent<MoveVirtualCameraAgent>();
		if (component != null)
		{
			Vector3 pFCMLPKMACJ = DOOKJHKEONF.CFPDNAKDNKH();
			Vector3 hFPCHDIINFL = DOOKJHKEONF.LBJAPELKOGO();
			component.MPCNKJNKGOL(transform, MPENGFBMNJI.JILALONNJLE.HFGLPCNFDFP(), DOOKJHKEONF.FPHJHJENBMM(), pFCMLPKMACJ, hFPCHDIINFL, this as DINELOBDOGK);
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
			componentInChildren.JDILFIPPPDL(MPENGFBMNJI);
		}
		if (GOKCGCDKNEI == BBBBFBEABIE.TPS && DOOKJHKEONF.ECACABAAFDJ)
		{
			HNGGOIIHFAG(NMBFAHLNFFF: true, MPENGFBMNJI);
		}
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	private bool PIHHPDFANFI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM obj = LCHDHKPOFMB as DNJBEJGCEKM;
		Vector3 gOOONKDDAHE = (Vector3)obj.PGLIFEADPLM;
		float mKLGCENPBKL = (int)obj.NGKDJOAJPGD;
		OIMGJIKLIOP lCHDHKPOFMB = new OIMGJIKLIOP(gOOONKDDAHE, MPENGFBMNJI.JEMOHMDKCNI.BMPKMJAHGJB, mKLGCENPBKL, JJCDNPHLBPL: false, IEBPHBEAGDB: true);
		OBOONDNMPED<DMAJDMHELOE>(lCHDHKPOFMB);
		return true;
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(18u, CGLMHIAIDJK);
		POKNMPLHGLK(711u, KBCCCEFMONG);
		POKNMPLHGLK(82u, CNCPAKJCEBM);
		POKNMPLHGLK(221025u, FKKJKBJACMK);
		POKNMPLHGLK(221039u, OEJAMLCPNBF);
		POKNMPLHGLK(221042u, NGICJCPAJMP);
		POKNMPLHGLK(221032u, AGMOLFKCGHG);
		POKNMPLHGLK(221037u, KCFGJHHMGGN);
		POKNMPLHGLK(221019u, OLCKBIMHMMN);
		POKNMPLHGLK(602u, MHNOFDEOKKD);
		POKNMPLHGLK(607u, PIHHPDFANFI);
	}

	private bool CGLMHIAIDJK(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x24*/;
	}

	private bool OLCKBIMHMMN(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		OBOONDNMPED<IEECCBMABFO>(KADMGCKFHND);
		return true;
	}

	public override void BMPPMCJCGEL()
	{
		if (DOOKJHKEONF.ECACABAAFDJ && (INEKKKBCCKI.LHGGJCBBHBA is JEDDCELOEPH.CLFPKNOMCEK { GOKCGCDKNEI: not BBBBFBEABIE.God } || !OGAHJJLDFAI.MFKCCCJIMFF.IsBlending) && MPENGFBMNJI != null && MPENGFBMNJI.JEMOHMDKCNI != null)
		{
			PNKNHPBGGFG pNKNHPBGGFG = MPENGFBMNJI.JEMOHMDKCNI.MPJKALMKEDE(PIMILFHPNJI.NameplateNode);
			if (pNKNHPBGGFG != null)
			{
				IMHBIDPMKNF(true, false, new FDJALNLHPJL(AIMBMNHBDAE.transform.position, pNKNHPBGGFG.OPADFCOKLIM, KBEBLHEANKM.GKFGONPJJND()));
			}
		}
	}

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
	}

	protected override void KKKPJAHDADK()
	{
		base.KKKPJAHDADK();
		if (!DOOKJHKEONF.ECACABAAFDJ)
		{
			return;
		}
		List<AHHJBCMJLFJ> list = global::CBJBMMNFNCJ<List<AHHJBCMJLFJ>>.BPNNBLKPKGL();
		PJMCJFAEDFP mCFCFONAKIL = MPENGFBMNJI.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(MPENGFBMNJI);
		LLACCNFHIEI.MIELPGNNDKD(JIEHIFDMKPO, list, MPENGFBMNJI.MJKKDIJGFNA, mCFCFONAKIL, MPENGFBMNJI.IMGJCKONECM.NAGCHEHLIDE);
		List<Collider> list2 = global::CBJBMMNFNCJ<List<Collider>>.BPNNBLKPKGL();
		foreach (AHHJBCMJLFJ item in list)
		{
			if (item.PAPJDGEPNMB == AHHJBCMJLFJ.EDMHKDJJJKJ.tabbing)
			{
				Vector3 vector = JIEHIFDMKPO.get_Item(item.FEJNILNCPEL).DNDDFBCEICN + new Vector3(0f, 0.2f, 0f);
				Vector3 vector2 = JIEHIFDMKPO.get_Item(item.BHPNAHLMIHE).DNDDFBCEICN + new Vector3(0f, 0.2f, 0f);
				float z = 1.8f;
				int num = Physics.OverlapBoxNonAlloc((vector + vector2) * 0.5f, new Vector3(0.2f, 0.2f, z) * 0.5f, orientation: Quaternion.FromToRotation(Vector3.forward, vector2 - vector), results: KBEBLHEANKM.DFJGEJEAIEB, mask: KBEBLHEANKM.GKFGONPJJND());
				for (int i = 0; i < num; i++)
				{
					list2.Add(KBEBLHEANKM.DFJGEJEAIEB[i]);
					KBEBLHEANKM.DFJGEJEAIEB[i] = null;
				}
			}
		}
		FAAEJELHCGO(list2);
		global::CBJBMMNFNCJ<List<Collider>>.ReleaseGlobal(list2);
		global::CBJBMMNFNCJ<List<AHHJBCMJLFJ>>.ReleaseGlobal(list);
		FAAEJELHCGO(MPENGFBMNJI);
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (MPENGFBMNJI != null)
		{
			KDBEGGHAILI(MPENGFBMNJI);
			int bJEEFAMCJLI = KBEBLHEANKM.KAELPOHMDKC();
			Vector3 vector = new Vector3((float)LKPKEOCIFAI.CAHFMCNKGKL.EANKNFAMDGB[0], (float)LKPKEOCIFAI.CAHFMCNKGKL.EANKNFAMDGB[1], (float)LKPKEOCIFAI.CAHFMCNKGKL.EANKNFAMDGB[2]);
			KAIDDJKKLGA(vector * 0.5f, bJEEFAMCJLI);
		}
	}

	private bool OEJAMLCPNBF(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		HCMEGELGGDA hCMEGELGGDA = (KADMGCKFHND as DNJBEJGCEKM).PGLIFEADPLM as HCMEGELGGDA;
		if (hCMEGELGGDA == MPENGFBMNJI)
		{
			OBOONDNMPED<DMAJDMHELOE>(hCMEGELGGDA.AEMIODFJKKJ.BMPKMJAHGJB);
		}
		return true;
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, global::LKIEDBJHDOG<HGIFCJABNKJ> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		if (DOOKJHKEONF.ECACABAAFDJ && LFBIPABAMOA)
		{
			AMIOPOCIMFE(ECACABAAFDJ: false);
		}
		if (DOOKJHKEONF.ECACABAAFDJ && GOKCGCDKNEI == BBBBFBEABIE.TPS)
		{
			HNGGOIIHFAG(NMBFAHLNFFF: false, MPENGFBMNJI);
		}
		JEDDCELOEPH.CLFPKNOMCEK.IBKDIDFBOLH(AGAICDBHHGC(), DOPNDNCHIAB: false);
	}

	private bool NGICJCPAJMP(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 1446393906;
		/*Error near IL_0007: Invalid metadata token*/;
	}

	private bool CNCPAKJCEBM(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x24*/;
	}
}
