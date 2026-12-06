using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class DJLJEDGAODF : PIIDLAJBIBO
{
	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.FJLPHMPDMDG(AMCPGMLCHMJ: false, 0.5f);
		Transform follow = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.PPGEMFFIDEL("FollowPoint");
		CinemachineVirtualCamera followVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.followVCam;
		if (followVCam != null)
		{
			followVCam.KJKHOEOBEPE(JLDANEKNAAH: true);
			followVCam.Follow = follow;
		}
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
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr != null)
		{
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.PPGEMFFIDEL("CameraPoint");
			if (transform != null)
			{
				transform.localEulerAngles = new Vector3(10f, 0f, 0f);
			}
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK != null)
		{
			CinemachineVirtualCamera freeLookVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.freeLookVCam;
			CinemachineVirtualCamera followVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.followVCam;
			if (followVCam != null && freeLookVCam != null)
			{
				freeLookVCam.transform.localPosition = followVCam.transform.localPosition;
				followVCam.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}
}
