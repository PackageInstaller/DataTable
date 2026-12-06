using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Cameras;
using UnityEngine;

public class IFEIMJLBKOF : PIIDLAJBIBO
{
	private GameObject FJLLOAMPHBK;

	private LobbyCameraButtGameController MPJPIGLMBBO;

	private Vector3 GEIDBCDPKAP;

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		CinemachineVirtualCamera buttGameCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.buttGameCam;
		if (buttGameCam != null)
		{
			if (MPJPIGLMBBO == null)
			{
				MPJPIGLMBBO = buttGameCam.transform.GGIKAPJFCNL<LobbyCameraButtGameController>();
			}
			MPJPIGLMBBO.IMPHIKGPAIN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LODBPGKBPMN);
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.PEDFIIILEGO.BOCBJPGAKHF();
			Transform transform2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.CFBKIDADOAD.BOCBJPGAKHF();
			if (transform != null && transform2 != null)
			{
				float y = (transform.position.y + transform2.position.y) / 2f;
				Transform transform3 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.IFPKLMLIDKP.transform;
				if (FJLLOAMPHBK == null)
				{
					FJLLOAMPHBK = new GameObject("CameraTarget");
					FJLLOAMPHBK.transform.position = new Vector3(transform3.position.x, y, transform3.position.z);
					FJLLOAMPHBK.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.IFPKLMLIDKP.transform, worldPositionStays: true);
					FJLLOAMPHBK.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
				}
				MPJPIGLMBBO.KIEMJALFEBJ(FJLLOAMPHBK.transform);
				buttGameCam.Follow = FJLLOAMPHBK.transform;
				buttGameCam.LookAt = FJLLOAMPHBK.transform;
				buttGameCam.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			MPJPIGLMBBO.MHBINBAAJID(KPGAKHIKMJC: true);
		}
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		GEIDBCDPKAP = camera.transform.localScale;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.FJLPHMPDMDG(AMCPGMLCHMJ: true);
	}

	public void MDOIDNMCBKP()
	{
		MPJPIGLMBBO?.HKCPCFBBNMB(PBGNLEHEPMN: true);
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
			CinemachineVirtualCamera buttGameCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.buttGameCam;
			if (buttGameCam != null)
			{
				buttGameCam.Follow = null;
				buttGameCam.LookAt = null;
				buttGameCam.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		MPJPIGLMBBO?.MHBINBAAJID(KPGAKHIKMJC: false);
		MPJPIGLMBBO?.HKCPCFBBNMB(PBGNLEHEPMN: false);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.localScale = GEIDBCDPKAP;
		}
	}

	public void FPDFDGJPHCL()
	{
		MPJPIGLMBBO?.HKCPCFBBNMB(PBGNLEHEPMN: false);
	}

	public unsafe override void LKOLLIOIEBI(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		//IL_0007: Invalid comparison between Unknown and F8
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0049: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				if (!((double)/*Error near IL_0009: Stack underflow*/ < 6.0))
				{
					if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)(*(ushort*)2))
					{
						/*Error near IL_000d: Invalid branch target*/;
					}
					/*Error near IL_0043: Invalid branch target*/;
				}
				if (/*Error near IL_0048: Stack underflow*/ < /*Error near IL_0048: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_004b: Stack underflow*/ <= (long)checked((ulong)/*Error near IL_0049: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0050: Stack underflow*/ >= /*Error near IL_0050: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0050: Unknown opcode: 0xB2*/;
			}
			if (/*Error near IL_0036: Stack underflow*/ < /*Error near IL_0036: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0036: starg 53 (out-of-bounds)*/;
		}
		if (/*Error near IL_003a: Stack underflow*/ >= /*Error near IL_003a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_003a: Not a type handle*/;
	}
}
