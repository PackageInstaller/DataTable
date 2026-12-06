using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using LogEngine;
using UnityEngine;

namespace MiniGames.Bicycle;

public class BicycleGameManager : MonoSingleton<BicycleGameManager>
{
	[CompilerGenerated]
	private sealed class JAFBJFMGAOJ
	{
		public BicycleGameManager _003C_003E4__this;

		public Action callback;

		public JAFBJFMGAOJ()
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

		internal void BKBBFHPJGFJ(object o)
		{
			_003C_003E4__this.gameState = MHNONBBOFDG.Playing;
			callback?.Invoke();
		}
	}

	public Character character;

	public CinemachineVirtualCamera virtualCamera;

	public CinemachineSmoothPath smoothPath;

	public MHNONBBOFDG gameState;

	public float curGameTime;

	public float curUnscaleGameTime;

	public float timeScale = 1f;

	private static bool LAJJBJJIHHO;

	private static uint FECNDDAAAMN;

	private static int MLGNIBMBPKD;

	public static uint ItemIndex;

	private MONILFKMADE OENHPMBDGMN;

	public MONILFKMADE KPKAJIIDBMD
	{
		get
		{
			if (OENHPMBDGMN == null)
			{
				OENHPMBDGMN = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MONILFKMADE>(LODPNJFOIBN.UILobbyMNGameBicycleMainPanel);
			}
			return OENHPMBDGMN;
		}
	}

	public void FAGHHFMMNLH()
	{
		LAJJBJJIHHO = false;
		FECNDDAAAMN = 0u;
		MLGNIBMBPKD = 0;
		Singleton<FDLFDDACDAN>.Instance.FAGHHFMMNLH();
		DJCLNKKIABM();
		if (virtualCamera != null && character != null)
		{
			virtualCamera.Follow = character.transform;
			virtualCamera.LookAt = character.transform;
		}
	}

	private void Update()
	{
		if (gameState == MHNONBBOFDG.Playing)
		{
			curGameTime += Time.deltaTime * timeScale;
			curUnscaleGameTime += Time.deltaTime;
		}
	}

	public void FOEBANLEGGM(uint KJLHHDNMNBP, int CJMOHNKPPKA)
	{
		if (gameState == MHNONBBOFDG.Finish)
		{
			return;
		}
		LoggerHelper.Info("游戏结束");
		LAJJBJJIHHO = true;
		FECNDDAAAMN = KJLHHDNMNBP;
		MLGNIBMBPKD = CJMOHNKPPKA;
		gameState = MHNONBBOFDG.Finish;
		KPKAJIIDBMD.GFHOLDCPBLB();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object a) =>
		{
			if (LobbyHelper.PGNKHAHKBGE)
			{
				Singleton<ELCLECKEIGP>.Instance.MBCFCHPADNK = false;
				Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(KLPOLAPCBLG: false, CBNCMFIAABF: true, LODPNJFOIBN.LoadingLobbyMNGameBicycleLoadingPanel);
			}
			else
			{
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
			}
		});
	}

	[CompilerGenerated]
	private void CHNNMGJLHIK()
	{
		KPKAJIIDBMD.PABPHDPKCHB();
	}

	public void FDKIFBOMNDA()
	{
		KPKAJIIDBMD.FDKIFBOMNDA();
		FEHNKNEHFIB(() =>
		{
			KPKAJIIDBMD.PABPHDPKCHB();
		});
	}

	public void JNGEEGEOFCI()
	{
		if (gameState == MHNONBBOFDG.Pause)
		{
			gameState = MHNONBBOFDG.Playing;
		}
	}

	public void FEHNKNEHFIB(Action JJKNCOLEFOO = null)
	{
		JAFBJFMGAOJ CS_0024_003C_003E8__locals4 = new JAFBJFMGAOJ();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		LoggerHelper.Info("倒计时开始");
		gameState = MHNONBBOFDG.CountDown;
		KPKAJIIDBMD.FEHNKNEHFIB();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object o) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.gameState = MHNONBBOFDG.Playing;
			CS_0024_003C_003E8__locals4.callback?.Invoke();
		});
	}

	public static bool CLIDAOGGMDM(out uint KJLHHDNMNBP, out int CJMOHNKPPKA)
	{
		KJLHHDNMNBP = FECNDDAAAMN;
		CJMOHNKPPKA = MLGNIBMBPKD;
		return LAJJBJJIHHO;
	}

	public void MHEEICBDOEE()
	{
		Singleton<FDLFDDACDAN>.Instance.MHEEICBDOEE();
		if (character != null)
		{
			character.GENJAPLEAPK();
		}
	}

	public void HEAHGBMBIPL()
	{
		if (gameState == MHNONBBOFDG.Playing)
		{
			gameState = MHNONBBOFDG.Pause;
		}
	}

	private Character DJCLNKKIABM()
	{
		GameObject gameObject = Singleton<KAMNEKGJGJG>.Instance.JABLMDBMBNO();
		if (gameObject == null)
		{
			return null;
		}
		GameObject gameObject2 = Singleton<KAMNEKGJGJG>.Instance.MGHBIHNFAHG();
		if (gameObject2 == null)
		{
			return null;
		}
		GameObject gameObject3 = Singleton<KAMNEKGJGJG>.Instance.JCLIPMLHDLH();
		if (gameObject3 == null)
		{
			return null;
		}
		GameObject gameObject4 = new GameObject("Player");
		character = gameObject4.AddComponent<Character>();
		character.MKHCLGHBOIJ(gameObject, gameObject2, gameObject3);
		character.FAGHHFMMNLH();
		return character;
	}
}
