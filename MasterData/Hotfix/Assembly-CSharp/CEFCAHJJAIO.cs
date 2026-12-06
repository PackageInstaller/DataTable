using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Cameras;
using UnityEngine;

public class CEFCAHJJAIO : PIIDLAJBIBO
{
	private const float GCIFMCHOCHD = 1.2f;

	private static readonly Vector3 CIOLIIKCIJL = new Vector3(0f, 180f, 0f);

	private GameObject FJLLOAMPHBK;

	private LobbyCameraFitnessGameController MPJPIGLMBBO;

	private Vector3 GEIDBCDPKAP;

	public void MDOIDNMCBKP()
	{
		MPJPIGLMBBO?.HKCPCFBBNMB(PBGNLEHEPMN: true);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		CinemachineVirtualCamera fitnessGameCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.fitnessGameCam;
		if (fitnessGameCam != null)
		{
			if (MPJPIGLMBBO == null)
			{
				MPJPIGLMBBO = fitnessGameCam.transform.GGIKAPJFCNL<LobbyCameraFitnessGameController>();
			}
			LobbyCameraConfig oHOBGIGFMNL = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LODBPGKBPMN;
			Vector2 vector = BCAACEEHPEM(oHOBGIGFMNL);
			MPJPIGLMBBO.IMPHIKGPAIN(oHOBGIGFMNL, vector.x, vector.y, BBBCKPBLFNG(oHOBGIGFMNL));
			Transform transform = Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK().NHFPOLCKGMJ.transform;
			Transform transform2 = Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK().NHFPOLCKGMJ.transform;
			if (transform != null && transform2 != null)
			{
				if (FJLLOAMPHBK == null)
				{
					FJLLOAMPHBK = new GameObject("CameraTarget");
					FJLLOAMPHBK.transform.SetParent(Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK().NHFPOLCKGMJ.transform);
					FJLLOAMPHBK.transform.localPosition = new Vector3(0f, DHOPMNDBDPC(), 0f);
					FJLLOAMPHBK.transform.localEulerAngles = CIOLIIKCIJL;
				}
				MPJPIGLMBBO.KIEMJALFEBJ(FJLLOAMPHBK.transform);
				fitnessGameCam.Follow = FJLLOAMPHBK.transform;
				fitnessGameCam.LookAt = FJLLOAMPHBK.transform;
				fitnessGameCam.KJKHOEOBEPE(JLDANEKNAAH: true);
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

	private float DHOPMNDBDPC()
	{
		return Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK().NCOMDIFMKLO switch
		{
			ELCLECKEIGP.BBPACABGNMM.Punch => (float)NBNIDKMHOMD.JHJBAOOLLJJ.PLBKHEAONBI, 
			ELCLECKEIGP.BBPACABGNMM.Treadmill => (float)NBNIDKMHOMD.JHJBAOOLLJJ.OPDJGNNMNKI, 
			ELCLECKEIGP.BBPACABGNMM.Bench => (float)NBNIDKMHOMD.JHJBAOOLLJJ.EJLAIHMFEFI, 
			_ => 1.2f, 
		};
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
			CinemachineVirtualCamera fitnessGameCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.fitnessGameCam;
			if (fitnessGameCam != null)
			{
				fitnessGameCam.Follow = null;
				fitnessGameCam.LookAt = null;
				fitnessGameCam.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		MPJPIGLMBBO?.MHBINBAAJID(KPGAKHIKMJC: false);
		MPJPIGLMBBO?.HKCPCFBBNMB(PBGNLEHEPMN: false);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.localScale = GEIDBCDPKAP;
		}
	}

	public void KAIGKLBFGFE()
	{
		MPJPIGLMBBO?.KAIGKLBFGFE();
	}

	private Vector2 BCAACEEHPEM(LobbyCameraConfig OHOBGIGFMNL)
	{
		switch (Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK().NCOMDIFMKLO)
		{
		case ELCLECKEIGP.BBPACABGNMM.Punch:
			return new Vector2(OHOBGIGFMNL.gymGame_punchYaw, OHOBGIGFMNL.gymGame_punchPitch);
		case ELCLECKEIGP.BBPACABGNMM.Treadmill:
			if (!(Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK() is FJEBDBFNHJN { BNCOOMDJNDA: DEKMCBGGKNC.P2 }))
			{
				return new Vector2(OHOBGIGFMNL.gymGame_treadmillP1Yaw, OHOBGIGFMNL.gymGame_treadmillP1Pitch);
			}
			return new Vector2(OHOBGIGFMNL.gymGame_treadmillP2Yaw, OHOBGIGFMNL.gymGame_treadmillP2Pitch);
		case ELCLECKEIGP.BBPACABGNMM.Bench:
			if (!(Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK() is JHOFCDOJOLL { BNCOOMDJNDA: DEKMCBGGKNC.P2 }))
			{
				return new Vector2(OHOBGIGFMNL.gymGame_benchP1Yaw, OHOBGIGFMNL.gymGame_benchP1Pitch);
			}
			return new Vector2(OHOBGIGFMNL.gymGame_benchP2Yaw, OHOBGIGFMNL.gymGame_benchP2Pitch);
		default:
			return new Vector2(100f, 30f);
		}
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

	public void FPDFDGJPHCL()
	{
		MPJPIGLMBBO?.HKCPCFBBNMB(PBGNLEHEPMN: false);
	}

	public void CMDAMDOAEMA(Transform FOMFAONJJPG)
	{
		if (!(FJLLOAMPHBK == null) && !(FOMFAONJJPG == null))
		{
			FJLLOAMPHBK.transform.SetParent(FOMFAONJJPG);
			FJLLOAMPHBK.transform.localPosition = new Vector3(0f, DHOPMNDBDPC(), 0f);
			FJLLOAMPHBK.transform.localEulerAngles = CIOLIIKCIJL;
			Vector2 vector = BCAACEEHPEM(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LODBPGKBPMN);
			MPJPIGLMBBO?.ENNADGHDHHP(vector.x, vector.y);
		}
	}

	private float BBBCKPBLFNG(LobbyCameraConfig OHOBGIGFMNL)
	{
		return Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK().NCOMDIFMKLO switch
		{
			ELCLECKEIGP.BBPACABGNMM.Punch => OHOBGIGFMNL.gymGame_punchDistance, 
			ELCLECKEIGP.BBPACABGNMM.Treadmill => OHOBGIGFMNL.gymGame_treadmillDistance, 
			ELCLECKEIGP.BBPACABGNMM.Bench => OHOBGIGFMNL.gymGame_benchDistance, 
			_ => 3f, 
		};
	}
}
