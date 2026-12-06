using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;

namespace MiniGames.Motorcycle;

public class MotorcycleRoadStartTimeline : MonoBehaviour
{
	public PlayableDirector playableDirector;

	private Transform JGEPINANDLA;

	private Player FOKCCMBPPMC;

	private Transform GIOIHDIDFPD;

	private void Awake()
	{
		if (playableDirector != null)
		{
			playableDirector.Stop();
			playableDirector.stopped += JJHFJIOGGPK;
		}
		JGEPINANDLA = transform.Find("TimeLineRoot/root");
		if (JGEPINANDLA == null)
		{
			LoggerHelper.Error("MotorcycleRoadStartTimeline Awake Error playerRoot is Null");
		}
	}

	private void JJHFJIOGGPK(PlayableDirector DGHDEHALJAN)
	{
		if (FOKCCMBPPMC != null)
		{
			FOKCCMBPPMC.transform.SetParent(GIOIHDIDFPD);
			FOKCCMBPPMC.transform.MDCAEBBOIKK();
		}
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.LEEFMIMLLMN();
		MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public MotorcycleRoadStartTimeline()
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

	public void LPGHBBNLIFA(Player ADJLDNENEON)
	{
		FOKCCMBPPMC = ADJLDNENEON;
		if (FOKCCMBPPMC != null)
		{
			GIOIHDIDFPD = FOKCCMBPPMC.transform.parent;
			if (JGEPINANDLA != null)
			{
				FOKCCMBPPMC.transform.SetParent(JGEPINANDLA);
				FOKCCMBPPMC.transform.MDCAEBBOIKK();
			}
		}
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		playableDirector?.Play();
		MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
	}
}
