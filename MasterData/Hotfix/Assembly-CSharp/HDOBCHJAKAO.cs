using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Cameras;
using Lobby.World.Model;
using LogEngine;
using UnityEngine;

public class HDOBCHJAKAO : PIIDLAJBIBO
{
	[CompilerGenerated]
	private sealed class DPIBAPGNOIC
	{
		public HDOBCHJAKAO _003C_003E4__this;

		public Action callback;

		internal void CMDJJCPKNIL(object o)
		{
			_003C_003E4__this.JALBDDDOBNG.GNJFAHLADGA();
			callback?.Invoke();
		}

		public DPIBAPGNOIC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private LobbyCameraFreeController JALBDDDOBNG;

	private ELFHGMIKNKC HGFGDJDIMJB;

	public unsafe override Transform KPHLFDJEKLG()
	{
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0004: Stack underflow*/ > (int)(*(short*)4))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Read out of bounds.*/;
	}

	public void FOKBCOMHIFA(Transform IEELGIJIDAL)
	{
		Transform transform = IEELGIJIDAL.Find("CameraPoint");
		JALBDDDOBNG.KIEMJALFEBJ(transform);
		JALBDDDOBNG.CinemachineCameraTarget = transform.gameObject;
		CinemachineVirtualCamera freeLookVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.freeLookVCam;
		freeLookVCam.Follow = transform;
		freeLookVCam.LookAt = transform;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		FMLOJIJGJJI();
		MHBINBAAJID(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.FreeMove);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GEKHIFHGFFC(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LHCPFPLEDLO(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CFBIKGPNJOE(GDOMFAOOJPD: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
		object obj;
		bool flag = default;
		int num;
		if ((obj = LCHDHKPOFMB) is bool)
		{
			flag = (bool)obj;
			num = 1;
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.FJLPHMPDMDG(AMCPGMLCHMJ: true);
		}
		else if (LCHDHKPOFMB is MNMOPKHDLME mNMOPKHDLME && mNMOPKHDLME != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.FJLPHMPDMDG(mNMOPKHDLME.BFEPAPJNADG, mNMOPKHDLME.BELDAPGMAEI);
		}
		else
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.FJLPHMPDMDG(AMCPGMLCHMJ: false, 0.8f);
		}
	}

	public override void FMLOJIJGJJI()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr == null)
		{
			return;
		}
		CinemachineVirtualCamera freeLookVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.freeLookVCam;
		if (freeLookVCam != null)
		{
			if (JALBDDDOBNG == null)
			{
				JALBDDDOBNG = freeLookVCam.transform.GGIKAPJFCNL<LobbyCameraFreeController>();
			}
			JALBDDDOBNG.IMPHIKGPAIN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LODBPGKBPMN);
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LMDMPJDHPFP();
			if (transform != null)
			{
				JALBDDDOBNG.KIEMJALFEBJ(transform);
				JALBDDDOBNG.CinemachineCameraTarget = transform.gameObject;
				freeLookVCam.Follow = transform;
				freeLookVCam.LookAt = transform;
			}
			freeLookVCam.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public override void MPBCOMDMJEE(Action JJKNCOLEFOO)
	{
		DPIBAPGNOIC CS_0024_003C_003E8__locals5 = new DPIBAPGNOIC();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals5.callback != null)
		{
			JALBDDDOBNG.OJILHCGJDIG(0f);
			HGFGDJDIMJB = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object o) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.JALBDDDOBNG.GNJFAHLADGA();
				CS_0024_003C_003E8__locals5.callback?.Invoke();
			});
		}
	}

	public override void IFHHAKAMGGF()
	{
		base.IFHHAKAMGGF();
		JALBDDDOBNG?.IFHHAKAMGGF();
	}

	public override void MHBINBAAJID(bool NMBFAHLNFFF)
	{
		base.MHBINBAAJID(NMBFAHLNFFF);
		if (JALBDDDOBNG != null)
		{
			JALBDDDOBNG.MHBINBAAJID(NMBFAHLNFFF);
		}
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (JALBDDDOBNG != null && JALBDDDOBNG.CinemachineCameraTarget == null)
		{
			LoggerHelper.Info("[LobbyCameraFree] mFreeController.CinemachineCameraTarget Lost Target");
			FMLOJIJGJJI();
		}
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
			CinemachineVirtualCamera freeLookVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.freeLookVCam;
			if (freeLookVCam != null)
			{
				freeLookVCam.Follow = null;
				freeLookVCam.LookAt = null;
				freeLookVCam.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		MHBINBAAJID(NMBFAHLNFFF: false);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP != null)
		{
			LobbyCharacterController lobbyCharacterController = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP;
			if (lobbyCharacterController.IFAEGHIGJOI())
			{
				lobbyCharacterController.GHCJNBAFOOM();
			}
			lobbyCharacterController.AEELGCAMBPL();
		}
		if (HGFGDJDIMJB != null)
		{
			HGFGDJDIMJB.OFCHJEBIIKP();
			HGFGDJDIMJB = null;
		}
	}
}
