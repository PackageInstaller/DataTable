using Cinemachine;
using UnityEngine;

public class HLFBDJHPPAD : KMBHCBGEHHO
{
	private HCMEGELGGDA CEFINEHAJDF;

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		CEFINEHAJDF = dNJBEJGCEKM.PGLIFEADPLM as HCMEGELGGDA;
		string lPDEJPJJGNE = GAJBDBKCINI.MICHINNMLPB(CEFINEHAJDF, GIPKJFAOALA: false);
		CFKGNJFCCFB(MKJAGHBNNEC(lPDEJPJJGNE, 0));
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
				followOffset = Quaternion.LookRotation(CEFINEHAJDF.JEMOHMDKCNI.KEDKDBNFCJF, Vector3.up) * followOffset;
				cinemachineComponent.m_FollowOffset = followOffset;
			}
		}
		AnimatorSpeedCtrl componentInChildren = HPNEGFGKGCA.GetComponentInChildren<AnimatorSpeedCtrl>();
		if (componentInChildren != null)
		{
			componentInChildren.JDILFIPPPDL(CEFINEHAJDF);
		}
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(221025u, CIFIBFPGDAI);
		POKNMPLHGLK(221059u, CIFIBFPGDAI);
		POKNMPLHGLK(504u, NKDDLMHCJIF);
	}

	private static bool NKDDLMHCJIF(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		_ = 38;
		/*Error near IL_0009: Read out of bounds.*/;
	}

	protected override void KKKPJAHDADK()
	{
		base.KKKPJAHDADK();
		if (CEFINEHAJDF != null)
		{
			FAAEJELHCGO(CEFINEHAJDF);
		}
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
	}

	private bool CIFIBFPGDAI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xFE3B*/;
	}

	public HLFBDJHPPAD()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}
}
