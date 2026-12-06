using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Cameras;

public class DIHHPLJBMMC : PIIDLAJBIBO
{
	private LobbyCameraFirstPersonController INCPMLKGDJJ;

	public override void MHBINBAAJID(bool NMBFAHLNFFF)
	{
		base.MHBINBAAJID(NMBFAHLNFFF);
		INCPMLKGDJJ?.MHBINBAAJID(NMBFAHLNFFF);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		CinemachineVirtualCamera firstPersonVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.firstPersonVCam;
		if (firstPersonVCam != null)
		{
			object obj;
			if ((obj = LCHDHKPOFMB) is bool && !(bool)obj)
			{
				if (INCPMLKGDJJ == null)
				{
					INCPMLKGDJJ = firstPersonVCam.transform.GGIKAPJFCNL<LobbyCameraFirstPersonController>();
				}
				INCPMLKGDJJ.transform.localPosition = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.localPosition;
				INCPMLKGDJJ.HKNKBGBICKL(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.localEulerAngles);
			}
			firstPersonVCam.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		MHBINBAAJID(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GEKHIFHGFFC(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LHCPFPLEDLO(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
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
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CKPKDOHNAAH();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK != null)
		{
			CinemachineVirtualCamera firstPersonVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.firstPersonVCam;
			if (firstPersonVCam != null)
			{
				firstPersonVCam.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		MHBINBAAJID(NMBFAHLNFFF: false);
	}

	public override void IFHHAKAMGGF()
	{
		base.IFHHAKAMGGF();
		INCPMLKGDJJ?.IFHHAKAMGGF();
	}
}
