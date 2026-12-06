using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Cameras;
using UnityEngine;

public class OCNFGIPJLIE : PIIDLAJBIBO
{
	private LobbyCameraSelfieController JMGBNBIGLBM;

	private CinemachineVirtualCamera KIDPDDAOFGJ;

	public void MKFECMANPOK(BBODEAOMNAN EKEJDHNFFOO)
	{
		switch (EKEJDHNFFOO)
		{
		case BBODEAOMNAN.Camera:
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
			JMGBNBIGLBM.PMCPLKKFLPK();
			break;
		case BBODEAOMNAN.Commander:
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.FreeMove);
			JMGBNBIGLBM.PMCPLKKFLPK();
			break;
		case BBODEAOMNAN.Selfie:
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LMDMPJDHPFP();
			if (transform != null)
			{
				JMGBNBIGLBM.KIEMJALFEBJ(transform);
			}
			IFHHAKAMGGF();
			break;
		}
		}
		JMGBNBIGLBM?.KGIIANHENKM(EKEJDHNFFOO);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		KIDPDDAOFGJ = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.selfieCam;
		if (KIDPDDAOFGJ != null)
		{
			if (JMGBNBIGLBM == null)
			{
				JMGBNBIGLBM = KIDPDDAOFGJ.transform.GGIKAPJFCNL<LobbyCameraSelfieController>();
			}
			JMGBNBIGLBM.IMPHIKGPAIN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LODBPGKBPMN);
			KIDPDDAOFGJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GEKHIFHGFFC(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LHCPFPLEDLO(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		if (LCHDHKPOFMB is BBODEAOMNAN eKEJDHNFFOO)
		{
			MKFECMANPOK(eKEJDHNFFOO);
		}
		MHBINBAAJID(NMBFAHLNFFF: true);
	}

	public override void IFHHAKAMGGF()
	{
		base.IFHHAKAMGGF();
		JMGBNBIGLBM?.IFHHAKAMGGF();
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
	}

	public override void MHBINBAAJID(bool NMBFAHLNFFF)
	{
		base.MHBINBAAJID(NMBFAHLNFFF);
		JMGBNBIGLBM?.MHBINBAAJID(NMBFAHLNFFF);
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, global::LKIEDBJHDOG<ECKPAKHGOAI> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		if (KIDPDDAOFGJ != null)
		{
			KIDPDDAOFGJ.Follow = null;
			KIDPDDAOFGJ.LookAt = null;
			KIDPDDAOFGJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.EHBCAEMMEBP(IEKENHGJGHD: true);
		}
		MHBINBAAJID(NMBFAHLNFFF: false);
	}
}
