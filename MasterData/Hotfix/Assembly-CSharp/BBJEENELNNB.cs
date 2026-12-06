using System;
using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Cameras;
using UnityEngine;

public class BBJEENELNNB : PIIDLAJBIBO
{
	private LobbyCameraFocusController NPKKDDIJHOG;

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		CinemachineVirtualCamera focusVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.focusVCam;
		if (focusVCam != null)
		{
			if (NPKKDDIJHOG == null)
			{
				NPKKDDIJHOG = focusVCam.gameObject.GGIKAPJFCNL<LobbyCameraFocusController>();
			}
			NPKKDDIJHOG.IMPHIKGPAIN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LODBPGKBPMN);
			NPKKDDIJHOG.HKNKBGBICKL(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.localEulerAngles);
			float forwardMoveDis = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LODBPGKBPMN.forwardMoveDis;
			Vector3 vector = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.position + MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.forward * forwardMoveDis;
			if (Physics.Linecast(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.position, vector, out var hitInfo))
			{
				vector = hitInfo.point;
			}
			NPKKDDIJHOG.JHNFEHAPJGF(vector);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.FJLPHMPDMDG(AMCPGMLCHMJ: false, 0.5f);
			focusVCam.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		MHBINBAAJID(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KPKDEOOEDBK(LHAKAMMMCHM: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GEKHIFHGFFC(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LHCPFPLEDLO(NMBFAHLNFFF: false);
	}

	public override void IFHHAKAMGGF()
	{
		base.IFHHAKAMGGF();
		NPKKDDIJHOG?.IFHHAKAMGGF();
	}

	public override void MHBINBAAJID(bool NMBFAHLNFFF)
	{
		base.MHBINBAAJID(NMBFAHLNFFF);
		NPKKDDIJHOG?.MHBINBAAJID(NMBFAHLNFFF);
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		EHEBHLBPNDG();
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, global::LKIEDBJHDOG<ECKPAKHGOAI> PPDCFMMNJGJ)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr == null)
		{
			return;
		}
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KPKDEOOEDBK(LHAKAMMMCHM: true);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK != null)
		{
			CinemachineVirtualCamera focusVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.focusVCam;
			if (focusVCam != null)
			{
				focusVCam.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		MHBINBAAJID(NMBFAHLNFFF: false);
		MKONPBOMDPD();
	}

	private void EHEBHLBPNDG()
	{
		try
		{
			Plane[] planes = GeometryUtility.CalculateFrustumPlanes(Camera.main);
			foreach (BIEKJCNGBCH item in Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF)
			{
				if (item == null)
				{
					continue;
				}
				uint gLMHFKJLMDP = item.ODIOMGCMBHK.OMPKIALFHKL;
				GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(gLMHFKJLMDP);
				if (!(gPDCPOHFKPD?.LLJMDMEOLKJ != null))
				{
					continue;
				}
				bool flag = false;
				SkinnedMeshRenderer[] componentsInChildren = gPDCPOHFKPD.LLJMDMEOLKJ.GetComponentsInChildren<SkinnedMeshRenderer>();
				foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
				{
					if (GeometryUtility.TestPlanesAABB(planes, skinnedMeshRenderer.bounds))
					{
						gPDCPOHFKPD.DJEADODEMPN(BIADIIAIDHG: true, 0);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					gPDCPOHFKPD.DJEADODEMPN(BIADIIAIDHG: false);
				}
			}
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"报错了 {arg}");
		}
	}

	private void MKONPBOMDPD()
	{
		try
		{
			foreach (BIEKJCNGBCH item in Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF)
			{
				if (item != null)
				{
					uint gLMHFKJLMDP = item.ODIOMGCMBHK.OMPKIALFHKL;
					GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(gLMHFKJLMDP);
					if (!(gPDCPOHFKPD?.LLJMDMEOLKJ == null))
					{
						gPDCPOHFKPD.DJEADODEMPN(BIADIIAIDHG: false);
					}
				}
			}
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"报错了 {arg}");
		}
	}
}
