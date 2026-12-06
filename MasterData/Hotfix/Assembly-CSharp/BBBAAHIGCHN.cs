using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Cameras;
using UnityEngine;

public class BBBAAHIGCHN : PNIJFNJEHDI
{
	private ECKPAKHGOAI KGDGBDKJEBD;

	private Camera KPADMDOFCMJ;

	private Camera AELFGBKPPPK;

	private CinemachineBlenderSettings NOMJGFLAKNI;

	private CameraDitherSetting AAHHBPGIMNL;

	private Transform HDBFFDDIJFE;

	[CompilerGenerated]
	private LobbyCameraNode GKINOJBJBIP__BackingField;

	[CompilerGenerated]
	private LobbyCameraConfig CBOCEHBFELN__BackingField;

	private uint COIMENLGOFL;

	private uint OBHOCPBIPGL;

	private float KNICMGAFJHM;

	private float CEMBCCLLBNM;

	private float LJAPDPAHIAK;

	private float GOIPECMPLKA;

	private List<KOALNCOOKKG> DODLLDFPCEE = new List<KOALNCOOKKG>();

	public ECKPAKHGOAI AEFKHIBNIHM => KGDGBDKJEBD;

	public bool FKLBAKLBKGH
	{
		get
		{
			if (KGDGBDKJEBD?.OBAJNFKKENH() is MMACELLHDNP mMACELLHDNP)
			{
				return mMACELLHDNP.OLAGLPHLKJP;
			}
			return false;
		}
	}

	public Camera IDIFDAKBCOE => KPADMDOFCMJ;

	public Transform BKANDEMDIOE
	{
		get
		{
			if (HDBFFDDIJFE == null)
			{
				HDBFFDDIJFE = IDIFDAKBCOE.transform.Find("MainCameraEffectRoot");
			}
			return HDBFFDDIJFE;
		}
	}

	public LobbyCameraNode CBGJLGPFBLK
	{
		[CompilerGenerated]
		get
		{
			return GKINOJBJBIP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GKINOJBJBIP__BackingField = value;
		}
	}

	public LobbyCameraConfig LODBPGKBPMN
	{
		[CompilerGenerated]
		get
		{
			return CBOCEHBFELN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CBOCEHBFELN__BackingField = value;
		}
	}

	public void JHHGHCJJFLB(bool NMBFAHLNFFF)
	{
		if (CBGJLGPFBLK != null && CBGJLGPFBLK.cameraBrain != null)
		{
			CBGJLGPFBLK.cameraBrain.enabled = NMBFAHLNFFF;
		}
	}

	public uint CBJJCFGGFJI()
	{
		return OBHOCPBIPGL;
	}

	public void EEFBJHAAJAM()
	{
		foreach (KOALNCOOKKG item in DODLLDFPCEE)
		{
			item.PBGFKLPHAOP(JLDANEKNAAH: true);
		}
		DODLLDFPCEE.Clear();
	}

	public override void CLOLOIGJNFF()
	{
		if (KGDGBDKJEBD == null)
		{
			KGDGBDKJEBD = new ECKPAKHGOAI();
		}
		if (LODBPGKBPMN == null)
		{
			LODBPGKBPMN = Singleton<JIHMNDGPNMF>.Instance.PAOJAANMEIC("LobbyCameraConfig");
		}
		if (NOMJGFLAKNI == null)
		{
			NOMJGFLAKNI = (CinemachineBlenderSettings)Singleton<JIHMNDGPNMF>.Instance.IODGKIAMDNN(NEHNHAKBBHB.LIKEBMPFJFC);
		}
	}

	public void DDMBHKAJDFH(KOALNCOOKKG ELMFNGIGAFA)
	{
		EEFBJHAAJAM();
		if (ELMFNGIGAFA == null)
		{
			return;
		}
		if (ELMFNGIGAFA.OEGPPIBHOMI.IEKJADCOGOC.Count > 0)
		{
			foreach (uint item in ELMFNGIGAFA.OEGPPIBHOMI.IEKJADCOGOC)
			{
				KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item);
				if (kOALNCOOKKG != null)
				{
					DODLLDFPCEE.Add(kOALNCOOKKG);
				}
			}
		}
		foreach (KOALNCOOKKG item2 in DODLLDFPCEE)
		{
			item2.PBGFKLPHAOP(JLDANEKNAAH: false);
		}
	}

	private void NAICMKLIOHB()
	{
		COIMENLGOFL = 0u;
		OBHOCPBIPGL = 0u;
		KNICMGAFJHM = 0f;
		CEMBCCLLBNM = 0f;
		LJAPDPAHIAK = 0f;
		GOIPECMPLKA = 0f;
	}

	public float LHEKGPGHEIK()
	{
		return CEMBCCLLBNM;
	}

	public override void HDEEKGGDAHK()
	{
		if ((KGDGBDKJEBD == null || (!(KGDGBDKJEBD.OBAJNFKKENH() is OCNFGIPJLIE) && !(KGDGBDKJEBD.OBAJNFKKENH() is DIHHPLJBMMC))) && AELFGBKPPPK != null)
		{
			AELFGBKPPPK.fieldOfView = KPADMDOFCMJ.fieldOfView;
			AELFGBKPPPK.nearClipPlane = KPADMDOFCMJ.nearClipPlane;
			AELFGBKPPPK.farClipPlane = KPADMDOFCMJ.farClipPlane;
		}
	}

	public override void HDHBPLBCFEH()
	{
		NAICMKLIOHB();
		KGDGBDKJEBD?.HDHBPLBCFEH(KPADMDOFCMJ);
	}

	public void MNMGCPLPKFL(Action JJKNCOLEFOO)
	{
		if (KGDGBDKJEBD.OBAJNFKKENH() is PIIDLAJBIBO pIIDLAJBIBO)
		{
			pIIDLAJBIBO.MPBCOMDMJEE(JJKNCOLEFOO);
		}
		else
		{
			JJKNCOLEFOO?.Invoke();
		}
	}

	public Transform KPHLFDJEKLG()
	{
		if (KGDGBDKJEBD != null && KGDGBDKJEBD.OBAJNFKKENH() is PIIDLAJBIBO pIIDLAJBIBO)
		{
			return pIIDLAJBIBO.KPHLFDJEKLG();
		}
		return null;
	}

	public void CCKNOJOIDKN(LobbyCameraNode NMHIDLMLBHE)
	{
		CBGJLGPFBLK = NMHIDLMLBHE;
		KPADMDOFCMJ = NMHIDLMLBHE?.mainCamera;
		AELFGBKPPPK = KPADMDOFCMJ.transform.Find("3DUICamera").GetComponent<Camera>();
		AELFGBKPPPK.fieldOfView = KPADMDOFCMJ.fieldOfView;
		AELFGBKPPPK.nearClipPlane = KPADMDOFCMJ.nearClipPlane;
		AELFGBKPPPK.farClipPlane = KPADMDOFCMJ.farClipPlane;
	}

	public void BCHKHEDHPCK(Transform GCHJIGEGKLP, KOALNCOOKKG DKCCIKDMMLJ = null, float LNCKHOIOCCK = 45f, bool NLHFONJEAHK = false, bool AMCPGMLCHMJ = false, bool FJKFFLNMCMA = true)
	{
		if (KGDGBDKJEBD != null && GCHJIGEGKLP != null)
		{
			bool flag = Vector3.Distance(IDIFDAKBCOE.transform.position, GCHJIGEGKLP.position) > LODBPGKBPMN.cameraQuickMoveThreshold;
			CFBIKGPNJOE(flag & FJKFFLNMCMA);
			DDMBHKAJDFH(DKCCIKDMMLJ);
			MEILPKNECHC mEILPKNECHC = new MEILPKNECHC(GCHJIGEGKLP.position, GCHJIGEGKLP.eulerAngles, NLHFONJEAHK, AMCPGMLCHMJ);
			mEILPKNECHC.LNCKHOIOCCK = LNCKHOIOCCK;
			KGDGBDKJEBD.OBOONDNMPED<JPGOBIKPHML>(mEILPKNECHC);
		}
	}

	public void FJLPHMPDMDG(bool AMCPGMLCHMJ, float LMPKNNDBFFF = 1f)
	{
		if (AMCPGMLCHMJ)
		{
			CinemachineBlendDefinition defaultBlend = new CinemachineBlendDefinition
			{
				m_Style = CinemachineBlendDefinition.Style.Cut
			};
			CBGJLGPFBLK.cameraBrain.m_DefaultBlend = defaultBlend;
		}
		else
		{
			CinemachineBlendDefinition defaultBlend2 = new CinemachineBlendDefinition
			{
				m_Style = CinemachineBlendDefinition.Style.EaseIn,
				m_Time = LMPKNNDBFFF
			};
			CBGJLGPFBLK.cameraBrain.m_DefaultBlend = defaultBlend2;
		}
	}

	public void NJJDKBHEHDG()
	{
		if (KGDGBDKJEBD.OBAJNFKKENH() is PIIDLAJBIBO pIIDLAJBIBO)
		{
			pIIDLAJBIBO.IFHHAKAMGGF();
		}
	}

	public void ONIPBNJBMNA(float LNCKHOIOCCK)
	{
		if (AELFGBKPPPK != null)
		{
			AELFGBKPPPK.fieldOfView = LNCKHOIOCCK;
		}
	}

	public void CKPKDOHNAAH()
	{
		if (LJAPDPAHIAK > 0f)
		{
			GOIPECMPLKA += Time.time - LJAPDPAHIAK;
			LJAPDPAHIAK = 0f;
		}
	}

	public LobbyCameraCustomWallController BEOJCLEMJJL(FOEFIBOMCCE JLGHAFBMMJN)
	{
		bool oLNCIOJLKNH = !(KGDGBDKJEBD.OBAJNFKKENH() is MMACELLHDNP mMACELLHDNP) || mMACELLHDNP.OLAGLPHLKJP;
		KGDGBDKJEBD.OBOONDNMPED<MMACELLHDNP>(JLGHAFBMMJN, oLNCIOJLKNH);
		return (KGDGBDKJEBD.OBAJNFKKENH() as MMACELLHDNP)?.KENCAHHFCJN;
	}

	public float HKLGGKFOOCH()
	{
		return GOIPECMPLKA;
	}

	public void NKFHFNOAFEO()
	{
		OBHOCPBIPGL++;
		LJAPDPAHIAK = Time.time;
	}

	public void BCHKHEDHPCK(MEILPKNECHC GCHJIGEGKLP, KOALNCOOKKG DKCCIKDMMLJ = null, float LNCKHOIOCCK = 45f)
	{
		if (KGDGBDKJEBD != null && GCHJIGEGKLP != null)
		{
			bool flag = Vector3.Distance(IDIFDAKBCOE.transform.position, GCHJIGEGKLP.OPADFCOKLIM) > LODBPGKBPMN.cameraQuickMoveThreshold;
			CFBIKGPNJOE(flag && GCHJIGEGKLP.JNCGJIGLOCH);
			DDMBHKAJDFH(DKCCIKDMMLJ);
			GCHJIGEGKLP.LNCKHOIOCCK = LNCKHOIOCCK;
			KGDGBDKJEBD.OBOONDNMPED<JPGOBIKPHML>(GCHJIGEGKLP);
		}
	}

	public void CBFFBBNBAED(FOEFIBOMCCE JLGHAFBMMJN)
	{
		if (JLGHAFBMMJN != null && KGDGBDKJEBD.OBAJNFKKENH() is MMACELLHDNP mMACELLHDNP && mMACELLHDNP.OOHBLBIMLHK == JLGHAFBMMJN)
		{
			KGDGBDKJEBD.LILKAOHPNOM();
		}
	}

	public void KPKDEOOEDBK(bool LHAKAMMMCHM)
	{
		if (!(KPADMDOFCMJ == null))
		{
			if (AAHHBPGIMNL == null)
			{
				AAHHBPGIMNL = KPADMDOFCMJ.GetComponent<CameraDitherSetting>();
			}
			AAHHBPGIMNL.AGBNLMEEIGH = LHAKAMMMCHM;
		}
	}

	public uint IGJDPAEKGKH()
	{
		return COIMENLGOFL;
	}

	public void PNFJNDFDFGG(Transform IEELGIJIDAL)
	{
		if (KGDGBDKJEBD.OBAJNFKKENH() is HDOBCHJAKAO hDOBCHJAKAO)
		{
			hDOBCHJAKAO.FOKBCOMHIFA(IEELGIJIDAL);
		}
	}

	public override void DBACAELENFL()
	{
		if (KGDGBDKJEBD != null)
		{
			KGDGBDKJEBD.GCOIBHGFMOC();
			KGDGBDKJEBD = null;
		}
		if (LODBPGKBPMN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(LODBPGKBPMN);
			LODBPGKBPMN = null;
		}
		if (NOMJGFLAKNI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(NOMJGFLAKNI);
			NOMJGFLAKNI = null;
		}
	}

	public void DFLGBCCOOJM()
	{
		if (KGDGBDKJEBD != null && KGDGBDKJEBD.OBAJNFKKENH() is PIIDLAJBIBO pIIDLAJBIBO)
		{
			pIIDLAJBIBO.FMLOJIJGJJI();
		}
	}

	public void KGIIANHENKM(BBODEAOMNAN EKEJDHNFFOO)
	{
		if (KGDGBDKJEBD.OBAJNFKKENH() is OCNFGIPJLIE oCNFGIPJLIE)
		{
			oCNFGIPJLIE.MKFECMANPOK(EKEJDHNFFOO);
		}
		else
		{
			AEFKHIBNIHM.OBOONDNMPED<OCNFGIPJLIE>(EKEJDHNFFOO);
		}
	}

	public void ANOJEGEBGOD()
	{
		if (KNICMGAFJHM > 0f)
		{
			CEMBCCLLBNM += Time.time - KNICMGAFJHM;
			KNICMGAFJHM = 0f;
		}
	}

	public void LCCIPGHADBE()
	{
		COIMENLGOFL++;
		KNICMGAFJHM = Time.time;
	}

	public void BPILAHNIGPC(bool NMBFAHLNFFF)
	{
		if (KGDGBDKJEBD != null && KGDGBDKJEBD.OBAJNFKKENH() is PIIDLAJBIBO pIIDLAJBIBO)
		{
			pIIDLAJBIBO.MHBINBAAJID(NMBFAHLNFFF);
		}
	}

	public CinemachineBlendDefinition BLDPPLLHECE(Vector3 AIKBEILBMJH)
	{
		CinemachineBlendDefinition cinemachineBlendDefinition = new CinemachineBlendDefinition
		{
			m_Style = CinemachineBlendDefinition.Style.EaseIn,
			m_Time = 0.4f
		};
		if (NOMJGFLAKNI != null && CBGJLGPFBLK.lockFirstVCam != null && Vector3.Distance(IDIFDAKBCOE.transform.position, AIKBEILBMJH) > LODBPGKBPMN.cameraQuickMoveThreshold)
		{
			cinemachineBlendDefinition = NOMJGFLAKNI.GetBlendForVirtualCameras("**ANY CAMERA**", CBGJLGPFBLK.lockFirstVCam.Name, cinemachineBlendDefinition);
		}
		return cinemachineBlendDefinition;
	}

	public override void HIMGLOBHPPI()
	{
		KGDGBDKJEBD?.Update();
	}

	public void CFBIKGPNJOE(bool GDOMFAOOJPD)
	{
		if (GDOMFAOOJPD)
		{
			CBGJLGPFBLK.cameraBrain.m_CustomBlends = NOMJGFLAKNI;
		}
		else
		{
			CBGJLGPFBLK.cameraBrain.m_CustomBlends = null;
		}
	}
}
