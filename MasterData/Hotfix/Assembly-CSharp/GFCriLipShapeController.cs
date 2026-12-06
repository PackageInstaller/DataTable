using System.Runtime.CompilerServices;
using CommonFrameWork;
using CriWare;
using UnityEngine;

public class GFCriLipShapeController : MonoBehaviour
{
	private CriAtomSource CNIHKCNABHP;

	private bool CAJAJGIAADJ;

	private CriLipsShapeForAtomSource PNDOKBLLCLO;

	private SkinnedMeshRenderer LJNHDOOCNNK;

	private bool KLHAEDBHPKA;

	private void Start()
	{
		LPGHBBNLIFA();
	}

	private void NIMBNIEKCLN()
	{
		if (CNIHKCNABHP != null)
		{
			CNIHKCNABHP.player.StopWithoutReleaseTime();
		}
		if (PNDOKBLLCLO != null)
		{
			PNDOKBLLCLO.AttachToAtomSource(null);
		}
		CAJAJGIAADJ = false;
	}

	public void LPGHBBNLIFA()
	{
		if (KLHAEDBHPKA)
		{
			return;
		}
		PNDOKBLLCLO = gameObject.GetComponent<CriLipsShapeForAtomSource>();
		if (!(CriWareAudioController.IMEHFOJFKKB == null))
		{
			CNIHKCNABHP = CriWareAudioController.IMEHFOJFKKB.characterSource.BIOFEJMNAIB;
			CNIHKCNABHP.player.StopWithoutReleaseTime();
			KLHAEDBHPKA = true;
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
			{
				LIHPMPCDLNA();
			});
		}
	}

	public GFCriLipShapeController()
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

	[CompilerGenerated]
	private void NJHDDMJPHPG(object BPHHALPPCME)
	{
		LIHPMPCDLNA();
	}

	private void LIHPMPCDLNA()
	{
		if (CNIHKCNABHP != null)
		{
			CNIHKCNABHP.player.StopWithoutReleaseTime();
		}
		if (!CAJAJGIAADJ)
		{
			PNDOKBLLCLO.AttachToAtomSource(CNIHKCNABHP);
		}
		PNDOKBLLCLO.blendShapeType = CriLipsShape.BlendShapeType.JapaneseAIUEO;
		PNDOKBLLCLO.enabled = true;
		CAJAJGIAADJ = true;
	}
}
