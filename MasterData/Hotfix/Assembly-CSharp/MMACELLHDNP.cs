using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Cameras;
using UnityEngine;

public class MMACELLHDNP : PIIDLAJBIBO
{
	[CompilerGenerated]
	private LobbyCameraCustomWallController LNLIMIHDPMK__BackingField;

	[CompilerGenerated]
	private FOEFIBOMCCE HDBNGLMPDDN__BackingField;

	[CompilerGenerated]
	private bool LOCLNJNCACP__BackingField;

	private CinemachineVirtualCamera OKFPOCEIBBH;

	private bool EAEIBDNNAGJ;

	private CinemachineBlendDefinition LHLOCNHJKGI;

	private CinemachineBlenderSettings GIPDHPGMLPK;

	private CinemachineBrain.UpdateMethod PBPKJEKCCHL;

	private CinemachineBrain.BrainUpdateMethod MFFELFKPNPD;

	private uint KENNJNOLCDL;

	public LobbyCameraCustomWallController KENCAHHFCJN
	{
		[CompilerGenerated]
		get
		{
			return LNLIMIHDPMK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LNLIMIHDPMK__BackingField = value;
		}
	}

	public FOEFIBOMCCE OOHBLBIMLHK
	{
		[CompilerGenerated]
		get
		{
			return HDBNGLMPDDN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HDBNGLMPDDN__BackingField = value;
		}
	}

	public bool OLAGLPHLKJP
	{
		[CompilerGenerated]
		get
		{
			return LOCLNJNCACP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOCLNJNCACP__BackingField = value;
		}
	}

	public uint FELJPPCKCLO
	{
		get
		{
			if (OOHBLBIMLHK == null)
			{
				return 0u;
			}
			return OOHBLBIMLHK.FELJPPCKCLO;
		}
	}

	public override void MHBINBAAJID(bool NMBFAHLNFFF)
	{
		KENCAHHFCJN?.MHBINBAAJID(NMBFAHLNFFF);
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		if (!(KENCAHHFCJN == null) && !(OKFPOCEIBBH == null))
		{
			BBBAAHIGCHN cameraMgr = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr;
			if (cameraMgr.CBGJLGPFBLK.cameraBrain.ActiveVirtualCamera == OKFPOCEIBBH && !cameraMgr.CBGJLGPFBLK.cameraBrain.IsBlending)
			{
				cameraMgr.ONIPBNJBMNA(OKFPOCEIBBH.m_Lens.FieldOfView);
			}
		}
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, global::LKIEDBJHDOG<ECKPAKHGOAI> PPDCFMMNJGJ)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.ANIEJNELGBK(NMBFAHLNFFF: false);
		KENCAHHFCJN?.GCOIBHGFMOC();
		if (OKFPOCEIBBH != null)
		{
			OKFPOCEIBBH.gameObject.SetActive(value: false);
		}
		BBBAAHIGCHN cameraMgr = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr;
		CinemachineBrain cameraBrain = cameraMgr.CBGJLGPFBLK.cameraBrain;
		if (EAEIBDNNAGJ)
		{
			cameraBrain.m_DefaultBlend = LHLOCNHJKGI;
			cameraBrain.m_CustomBlends = GIPDHPGMLPK;
			cameraBrain.m_UpdateMethod = PBPKJEKCCHL;
			cameraBrain.m_BlendUpdateMethod = MFFELFKPNPD;
			if (OLAGLPHLKJP && PPDCFMMNJGJ is DIHHPLJBMMC && cameraMgr.CBGJLGPFBLK.firstPersonVCam != null)
			{
				cameraMgr.CFBIKGPNJOE(GDOMFAOOJPD: false);
				cameraBrain.m_DefaultBlend = cameraMgr.BLDPPLLHECE(cameraMgr.CBGJLGPFBLK.firstPersonVCam.transform.position);
			}
		}
		KENCAHHFCJN = null;
		EAEIBDNNAGJ = false;
		OOHBLBIMLHK = null;
		OLAGLPHLKJP = false;
		if (KENNJNOLCDL != 0)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr?.EKDGFLEHEPL(KENNJNOLCDL, 0u);
			KENNJNOLCDL = 0u;
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		BBBAAHIGCHN cameraMgr = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr;
		KENCAHHFCJN = null;
		EAEIBDNNAGJ = false;
		OLAGLPHLKJP = LCHDHKPOFMB is AFFKAAPDEDD;
		OOHBLBIMLHK = ((LCHDHKPOFMB is AFFKAAPDEDD jDEPGPMNDLF) ? BIENNCGOMGJ(jDEPGPMNDLF) : (LCHDHKPOFMB as FOEFIBOMCCE));
		OKFPOCEIBBH = cameraMgr.CBGJLGPFBLK.customWallCamera;
		if (OOHBLBIMLHK == null || OKFPOCEIBBH == null)
		{
			Debug.LogError("[CustomWallCamera] Missing settings or virtual camera binding.");
			return;
		}
		KENCAHHFCJN = OKFPOCEIBBH.GetComponent<LobbyCameraCustomWallController>();
		if (KENCAHHFCJN == null)
		{
			KENCAHHFCJN = OKFPOCEIBBH.gameObject.AddComponent<LobbyCameraCustomWallController>();
		}
		try
		{
			KENCAHHFCJN.NPDMGKJOMDO(OOHBLBIMLHK, cameraMgr.IDIFDAKBCOE);
		}
		catch (ArgumentException ex)
		{
			Debug.LogError("[CustomWallCamera] Cannot initialize camera: " + ex.Message);
			KENCAHHFCJN.GCOIBHGFMOC();
			KENCAHHFCJN = null;
			return;
		}
		OKFPOCEIBBH.LookAt = null;
		cameraMgr.JHHGHCJJFLB(NMBFAHLNFFF: true);
		LHLOCNHJKGI = cameraMgr.CBGJLGPFBLK.cameraBrain.m_DefaultBlend;
		GIPDHPGMLPK = cameraMgr.CBGJLGPFBLK.cameraBrain.m_CustomBlends;
		PBPKJEKCCHL = cameraMgr.CBGJLGPFBLK.cameraBrain.m_UpdateMethod;
		MFFELFKPNPD = cameraMgr.CBGJLGPFBLK.cameraBrain.m_BlendUpdateMethod;
		cameraMgr.CBGJLGPFBLK.cameraBrain.m_UpdateMethod = CinemachineBrain.UpdateMethod.LateUpdate;
		cameraMgr.CBGJLGPFBLK.cameraBrain.m_BlendUpdateMethod = CinemachineBrain.BrainUpdateMethod.LateUpdate;
		cameraMgr.CFBIKGPNJOE(GDOMFAOOJPD: false);
		if (OLAGLPHLKJP)
		{
			cameraMgr.CBGJLGPFBLK.cameraBrain.m_DefaultBlend = cameraMgr.BLDPPLLHECE(OKFPOCEIBBH.transform.position);
		}
		else
		{
			cameraMgr.FJLPHMPDMDG(AMCPGMLCHMJ: true);
		}
		EAEIBDNNAGJ = true;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.ANIEJNELGBK(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GEKHIFHGFFC(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
		OKFPOCEIBBH.gameObject.SetActive(value: true);
		cameraMgr.ONIPBNJBMNA(OKFPOCEIBBH.m_Lens.FieldOfView);
		KENNJNOLCDL = 0u;
		JDMKLIPEKKE customEditMgr = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr;
		if (customEditMgr != null && customEditMgr.PIEELHAFJED != 0)
		{
			KENNJNOLCDL = customEditMgr.PIEELHAFJED;
			customEditMgr.EKDGFLEHEPL(KENNJNOLCDL, FELJPPCKCLO);
		}
	}

	private static FOEFIBOMCCE BIENNCGOMGJ(AFFKAAPDEDD JDEPGPMNDLF)
	{
		FOEFIBOMCCE fOEFIBOMCCE = FOEFIBOMCCE.MCOEGPHFNJO(DFADCJIPDON: new Rect(Vector2.zero, (Vector2)JDEPGPMNDLF.EJIPGJNPBFF * OEOHBJGGFKH.NAHINAHLMEK), FMJIBNDGDCI: Matrix4x4.TRS(JDEPGPMNDLF.JMMOANKCCOK, JDEPGPMNDLF.FKJELPKBGIJ, Vector3.one), MEEPBPJJGMN: 4f, NKOLPKECDIB: 45f, JJMIKFBGCBC: 50f);
		fOEFIBOMCCE.FELJPPCKCLO = JDEPGPMNDLF.FELJPPCKCLO;
		return fOEFIBOMCCE;
	}
}
