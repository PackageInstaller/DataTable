using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DCameraManager : MonoBehaviour
{
	public Camera ClearCamera;

	public Camera UICamera;

	[SerializeField]
	protected AVG3DEngine engine;

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref engine);

	public AVG3DCameraManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void EEFBLFGBBAO()
	{
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null))
		{
			CinemachineVirtualCamera avgVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.avgVCam;
			if (avgVCam != null)
			{
				ACMDAMJEKOG(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE, avgVCam);
			}
		}
	}

	public void CBDPGJEKBIH()
	{
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null))
		{
			CinemachineVirtualCamera avgVCam = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.avgVCam;
			if (avgVCam != null)
			{
				ACMDAMJEKOG(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE, avgVCam);
			}
			if (engine.IBLHFEPPAHI.MetaData.PGLJAGLMHGK)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<OHJIPMJECDE>();
			}
		}
	}

	private void ACMDAMJEKOG(Camera NMLFPOPBFGO, CinemachineVirtualCamera ENEHKBKJPOB)
	{
		ENEHKBKJPOB.transform.position = NMLFPOPBFGO.transform.position;
		ENEHKBKJPOB.transform.rotation = NMLFPOPBFGO.transform.rotation;
		ENEHKBKJPOB.transform.localScale = NMLFPOPBFGO.transform.localScale;
		ENEHKBKJPOB.m_Lens.FieldOfView = NMLFPOPBFGO.fieldOfView;
	}

	public void NIJCKENBIHJ()
	{
	}
}
