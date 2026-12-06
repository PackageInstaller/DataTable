using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class HHCMIKJJFEK : PIIDLAJBIBO
{
	private GameObject OLMPCPJBENK;

	[SerializeField]
	[Header("相机配置")]
	private float cameraDistanceMultiplier = 2.2f;

	[SerializeField]
	private float minCameraDistance = 1.5f;

	[SerializeField]
	private float maxCameraDistance = 8f;

	[SerializeField]
	private float defaultSideDistance = 3f;

	[SerializeField]
	private float sideAngleOffset = 30f;

	[Header("碰撞检测配置")]
	[SerializeField]
	private LayerMask collisionLayerMask = -1;

	[SerializeField]
	private bool enableVerticalCollisionCheck;

	[SerializeField]
	private float verticalRayOffset = 0.5f;

	private float JADGMJEONBA(Vector3 IELCECJECBE, Vector3 MAFGBGEHLBJ, float FLFFOBIOCPG, LayerMask? COHAEOFBNPK = null)
	{
		LayerMask layerMask = COHAEOFBNPK ?? collisionLayerMask;
		if (Physics.Raycast(IELCECJECBE, MAFGBGEHLBJ, out var hitInfo, FLFFOBIOCPG, layerMask))
		{
			return Mathf.Max(hitInfo.distance - 0.2f, minCameraDistance);
		}
		return FLFFOBIOCPG;
	}

	private void EEEOKGCCFFB(CinemachineVirtualCamera ADKKEJKGCMJ, CinemachineTransposer MOBPOGFDAFE, Transform AGHNEMPMGHM, Transform OJIOIMMJMCM, Vector3 NMKIMMPDHHP, Vector3 GLHOGKJLAKJ, Vector3 NJDDKLDAMDO)
	{
		GKHKMCGAHCF();
		OLMPCPJBENK.transform.position = OJIOIMMJMCM.position;
		OLMPCPJBENK.transform.rotation = Quaternion.LookRotation(GLHOGKJLAKJ);
		float angle = ((Vector3.Cross(NJDDKLDAMDO, GLHOGKJLAKJ).normalized.y > 0f) ? sideAngleOffset : (0f - sideAngleOffset));
		OLMPCPJBENK.transform.Rotate(Vector3.up, angle);
		float fLFFOBIOCPG = defaultSideDistance;
		float num = JADGMJEONBA(OLMPCPJBENK.transform.position, -OLMPCPJBENK.transform.forward, fLFFOBIOCPG, -8193);
		MOBPOGFDAFE.m_FollowOffset.z = 0f - num;
		ADKKEJKGCMJ.Follow = OLMPCPJBENK.transform;
		ADKKEJKGCMJ.LookAt = OLMPCPJBENK.transform;
	}

	private void OONPKLNIDAK()
	{
		if (OLMPCPJBENK != null)
		{
			Object.Destroy(OLMPCPJBENK);
		}
	}

	private void BJNEHFFEELI(CinemachineVirtualCamera ADKKEJKGCMJ, CinemachineTransposer MOBPOGFDAFE, Transform AGHNEMPMGHM, Transform OJIOIMMJMCM, Vector3 NMKIMMPDHHP, Vector3 GLHOGKJLAKJ)
	{
		GKHKMCGAHCF();
		float num = Vector3.Distance(AGHNEMPMGHM.position, OJIOIMMJMCM.position);
		OLMPCPJBENK.transform.position = (AGHNEMPMGHM.position + OJIOIMMJMCM.position) * 0.5f;
		float fLFFOBIOCPG = Mathf.Clamp(cameraDistanceMultiplier * num, minCameraDistance, maxCameraDistance);
		Vector3 normalized = Vector3.Cross(GLHOGKJLAKJ, Vector3.up).normalized;
		Vector3 normalized2 = Vector3.Cross(Vector3.up, GLHOGKJLAKJ).normalized;
		Vector3 vector = HJLDOKEKGME(OLMPCPJBENK.transform.position, normalized, normalized2, fLFFOBIOCPG, NMKIMMPDHHP);
		float num2 = JADGMJEONBA(OLMPCPJBENK.transform.position, vector, fLFFOBIOCPG);
		OLMPCPJBENK.transform.rotation = Quaternion.LookRotation(vector);
		MOBPOGFDAFE.m_FollowOffset.z = 0f - num2;
		ADKKEJKGCMJ.Follow = OLMPCPJBENK.transform;
		ADKKEJKGCMJ.LookAt = OLMPCPJBENK.transform;
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, global::LKIEDBJHDOG<ECKPAKHGOAI> PPDCFMMNJGJ)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr == null)
		{
			return;
		}
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK != null)
		{
			CinemachineVirtualCamera interactVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.interactVCam;
			if (interactVCam != null)
			{
				interactVCam.KJKHOEOBEPE(JLDANEKNAAH: false);
				interactVCam.Follow = null;
				interactVCam.LookAt = null;
			}
		}
		if (OLMPCPJBENK != null)
		{
			OLMPCPJBENK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private float IMCPBJFHIFF(Vector3 PIGOJIEBAAF, Vector3 IILDNMHLEHC, float MLCNNBGPCCD, float FLFFOBIOCPG, Vector3 NMKIMMPDHHP)
	{
		if (MLCNNBGPCCD == 0f)
		{
			return 0f;
		}
		if (Physics.Raycast(PIGOJIEBAAF + IILDNMHLEHC * Mathf.Min(MLCNNBGPCCD, FLFFOBIOCPG) + Vector3.up * verticalRayOffset, -Vector3.up, out var _, verticalRayOffset * 2f, collisionLayerMask))
		{
			return 0f;
		}
		return MLCNNBGPCCD;
	}

	private Vector3 HJLDOKEKGME(Vector3 PIGOJIEBAAF, Vector3 NLPFCJNLIHE, Vector3 ANNNKNELCKP, float FLFFOBIOCPG, Vector3 NMKIMMPDHHP)
	{
		float num = FLFFOBIOCPG;
		float num2 = FLFFOBIOCPG;
		if (Physics.Raycast(PIGOJIEBAAF, NLPFCJNLIHE, out var hitInfo, FLFFOBIOCPG, collisionLayerMask))
		{
			num = hitInfo.distance;
		}
		if (Physics.Raycast(PIGOJIEBAAF, ANNNKNELCKP, out var hitInfo2, FLFFOBIOCPG, collisionLayerMask))
		{
			num2 = hitInfo2.distance;
		}
		if (enableVerticalCollisionCheck)
		{
			num = IMCPBJFHIFF(PIGOJIEBAAF, NLPFCJNLIHE, num, FLFFOBIOCPG, NMKIMMPDHHP);
			num2 = IMCPBJFHIFF(PIGOJIEBAAF, ANNNKNELCKP, num2, FLFFOBIOCPG, NMKIMMPDHHP);
		}
		if (num > 0f && num2 > 0f && num != num2)
		{
			if (!(num > num2))
			{
				return NLPFCJNLIHE;
			}
			return ANNNKNELCKP;
		}
		if (num == FLFFOBIOCPG && num2 == FLFFOBIOCPG)
		{
			float num3 = Vector3.Distance(PIGOJIEBAAF - NLPFCJNLIHE * FLFFOBIOCPG, NMKIMMPDHHP);
			float num4 = Vector3.Distance(PIGOJIEBAAF - ANNNKNELCKP * FLFFOBIOCPG, NMKIMMPDHHP);
			if (!(num3 <= num4))
			{
				return ANNNKNELCKP;
			}
			return NLPFCJNLIHE;
		}
		if (!(num > 0f))
		{
			return NLPFCJNLIHE;
		}
		return ANNNKNELCKP;
	}

	private void GKHKMCGAHCF()
	{
		if (OLMPCPJBENK == null)
		{
			OLMPCPJBENK = new GameObject("InteractTarget");
			OLMPCPJBENK.hideFlags = HideFlags.HideAndDontSave;
		}
		OLMPCPJBENK.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		CinemachineVirtualCamera interactVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.interactVCam;
		if (interactVCam != null)
		{
			Vector3 position = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.position;
			Transform head = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IFOBEEGOJBB().Head;
			Transform transform = LCHDHKPOFMB as Transform;
			if (head == null || transform == null)
			{
				return;
			}
			CinemachineTransposer cinemachineTransposer = interactVCam.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachineTransposer;
			if (cinemachineTransposer == null)
			{
				return;
			}
			Vector3 normalized = (transform.position - head.position).normalized;
			Vector3 normalized2 = (position - head.position).normalized;
			if (Vector3.Dot(normalized, normalized2) > -0.1f)
			{
				BJNEHFFEELI(interactVCam, cinemachineTransposer, head, transform, position, normalized);
			}
			else
			{
				EEEOKGCCFFB(interactVCam, cinemachineTransposer, head, transform, position, normalized, normalized2);
			}
			interactVCam.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.FJLPHMPDMDG(AMCPGMLCHMJ: false, 0.5f);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LHCPFPLEDLO(NMBFAHLNFFF: false);
	}
}
