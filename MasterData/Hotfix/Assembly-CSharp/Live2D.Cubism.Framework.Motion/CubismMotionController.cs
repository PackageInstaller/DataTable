using System;
using Live2D.Cubism.Framework.MotionFade;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Live2D.Cubism.Framework.Motion;

[RequireComponent(typeof(CubismFadeController))]
public class CubismMotionController : MonoBehaviour
{
	[SerializeField]
	public Action<float> AnimationEndHandler;

	public int LayerCount = 1;

	private CubismFadeMotionList JKIBOKOHPIC;

	private bool PLLGFHPPJJI;

	private PlayableGraph AMLDBJGBGOA;

	private AnimationPlayableOutput EMCKKHGGJCM;

	private AnimationLayerMixerPlayable LBBPDPDHHGO;

	private FANCPKFENOJ[] OHMLPKHGGJG;

	private int[] DLJKANFPMJM;

	private unsafe void OnDestroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public GMEEIGJNPDB[] PKFKCOGLKHD()
	{
		if (OHMLPKHGGJG == null)
		{
			LayerCount = ((LayerCount < 1) ? 1 : LayerCount);
			OHMLPKHGGJG = new FANCPKFENOJ[LayerCount];
			DLJKANFPMJM = new int[LayerCount];
		}
		return OHMLPKHGGJG;
	}

	public bool KOKLLPMJNOD()
	{
		if (!PLLGFHPPJJI || !AMLDBJGBGOA.IsValid() || JKIBOKOHPIC == null || OHMLPKHGGJG == null)
		{
			return true;
		}
		bool result = true;
		for (int i = 0; i < OHMLPKHGGJG.Length; i++)
		{
			if (!OHMLPKHGGJG[i].CHBHOPHEGHL)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private void IEDIEHFKBPN(int DBCJOJGIAGB, float BELEJMIPJMO)
	{
		DLJKANFPMJM[DBCJOJGIAGB] = 0;
		if (AnimationEndHandler != null)
		{
			AnimationEndHandler(BELEJMIPJMO);
		}
	}

	public bool AKPBKEPENNO(int DBCJOJGIAGB = 0)
	{
		if (DBCJOJGIAGB < 0 || DBCJOJGIAGB >= LayerCount)
		{
			return false;
		}
		return !OHMLPKHGGJG[DBCJOJGIAGB].CHBHOPHEGHL;
	}

	public void MONEBKPEEGH(int HAGBONMOMGL, int DBCJOJGIAGB = 0)
	{
		if (DBCJOJGIAGB >= 0 && DBCJOJGIAGB < LayerCount)
		{
			OHMLPKHGGJG[DBCJOJGIAGB].EFEIGIOGJJM();
		}
	}

	public void KIEMPIFANIN(int DBCJOJGIAGB, float HKBKMKOIBMD)
	{
		if (DBCJOJGIAGB > 0 && DBCJOJGIAGB < LayerCount)
		{
			OHMLPKHGGJG[DBCJOJGIAGB].KIEMPIFANIN(HKBKMKOIBMD);
			LBBPDPDHHGO.SetInputWeight(DBCJOJGIAGB, HKBKMKOIBMD);
		}
	}

	public unsafe void KOMHJDKLMJL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void GJLJLBJHEBI()
	{
		PLLGFHPPJJI = false;
		if (OHMLPKHGGJG != null)
		{
			for (int i = 0; i < OHMLPKHGGJG.Length; i++)
			{
				if (OHMLPKHGGJG[i] != null)
				{
					FANCPKFENOJ obj = OHMLPKHGGJG[i];
					obj.MAFJOMFABGG = (Action<int, float>)Delegate.Remove(obj.MAFJOMFABGG, new Action<int, float>(IEDIEHFKBPN));
				}
			}
		}
		if (DLJKANFPMJM != null)
		{
			Array.Clear(DLJKANFPMJM, 0, DLJKANFPMJM.Length);
		}
		if (AMLDBJGBGOA.IsValid())
		{
			AMLDBJGBGOA.Destroy();
		}
		AMLDBJGBGOA = default;
		EMCKKHGGJCM = default;
		LBBPDPDHHGO = default;
	}

	public void OAGPFHBGKLJ()
	{
		GJLJLBJHEBI();
		JKIBOKOHPIC = GetComponent<CubismFadeController>().CubismFadeMotionList;
		if (JKIBOKOHPIC == null)
		{
			Debug.LogError("CubismMotionController : CubismFadeMotionList doesn't set in CubismFadeController.");
			return;
		}
		Animator component = GetComponent<Animator>();
		if (component.runtimeAnimatorController != null)
		{
			return;
		}
		PlayableGraph playableGraph = component.playableGraph;
		if (playableGraph.IsValid())
		{
			playableGraph.GetOutput(0).SetWeight(0f);
		}
		try
		{
			AMLDBJGBGOA = PlayableGraph.Create("Playable Graph : " + this.EJMBEPBDDBH().name);
			AMLDBJGBGOA.SetTimeUpdateMode(DirectorUpdateMode.Manual);
			EMCKKHGGJCM = AnimationPlayableOutput.Create(AMLDBJGBGOA, "Animation", component);
			EMCKKHGGJCM.SetWeight(1f);
			LBBPDPDHHGO = AnimationLayerMixerPlayable.Create(AMLDBJGBGOA, LayerCount);
			if (OHMLPKHGGJG == null)
			{
				LayerCount = ((LayerCount < 1) ? 1 : LayerCount);
				OHMLPKHGGJG = new FANCPKFENOJ[LayerCount];
				DLJKANFPMJM = new int[LayerCount];
			}
			for (int i = 0; i < LayerCount; i++)
			{
				OHMLPKHGGJG[i] = FANCPKFENOJ.KMEGIIAGBKN(AMLDBJGBGOA, JKIBOKOHPIC, i);
				FANCPKFENOJ obj = OHMLPKHGGJG[i];
				obj.MAFJOMFABGG = (Action<int, float>)Delegate.Combine(obj.MAFJOMFABGG, new Action<int, float>(IEDIEHFKBPN));
				LBBPDPDHHGO.ConnectInput(i, OHMLPKHGGJG[i].BKLDGCLHOGE, 0);
				LBBPDPDHHGO.SetInputWeight(i, 1f);
			}
			EMCKKHGGJCM.SetSourcePlayable(LBBPDPDHHGO);
			PLLGFHPPJJI = true;
		}
		catch
		{
			GJLJLBJHEBI();
			throw;
		}
	}

	private void OnDisable()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB())
		{
			GJLJLBJHEBI();
		}
	}

	public void JNAPOMNJDGI(AnimationClip LPGLJLFKGKP, int DBCJOJGIAGB = 0, int OFEAMDIDEMG = 2, bool ABIFNFEAIOP = true, float GMLNMKJCLGK = 1f)
	{
		if (!enabled || !PLLGFHPPJJI || JKIBOKOHPIC == null || LPGLJLFKGKP == null || DBCJOJGIAGB < 0 || DBCJOJGIAGB >= LayerCount || (DLJKANFPMJM[DBCJOJGIAGB] >= OFEAMDIDEMG && OFEAMDIDEMG != 3))
		{
			Debug.Log("can't start motion.");
			return;
		}
		DLJKANFPMJM[DBCJOJGIAGB] = OFEAMDIDEMG;
		OHMLPKHGGJG[DBCJOJGIAGB].JNAPOMNJDGI(LPGLJLFKGKP, ABIFNFEAIOP, GMLNMKJCLGK);
		if (!AMLDBJGBGOA.IsPlaying())
		{
			AMLDBJGBGOA.Play();
		}
	}

	public void BAAMNONGKEJ(int DBCJOJGIAGB, int JFDBEBMJNEE, bool ABIFNFEAIOP)
	{
		if (DBCJOJGIAGB >= 0 && DBCJOJGIAGB < LayerCount)
		{
			OHMLPKHGGJG[DBCJOJGIAGB].NPEPDNBGLCC(JFDBEBMJNEE, ABIFNFEAIOP);
		}
	}

	private void OnEnable()
	{
		if (IGAJMMDJDLK.MAKMDPJLIOB())
		{
			return;
		}
		GJLJLBJHEBI();
		JKIBOKOHPIC = GetComponent<CubismFadeController>().CubismFadeMotionList;
		if (JKIBOKOHPIC == null)
		{
			Debug.LogError("CubismMotionController : CubismFadeMotionList doesn't set in CubismFadeController.");
			return;
		}
		Animator component = GetComponent<Animator>();
		if (component.runtimeAnimatorController != null)
		{
			return;
		}
		PlayableGraph playableGraph = component.playableGraph;
		if (playableGraph.IsValid())
		{
			playableGraph.GetOutput(0).SetWeight(0f);
		}
		try
		{
			AMLDBJGBGOA = PlayableGraph.Create("Playable Graph : " + this.EJMBEPBDDBH().name);
			AMLDBJGBGOA.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
			EMCKKHGGJCM = AnimationPlayableOutput.Create(AMLDBJGBGOA, "Animation", component);
			EMCKKHGGJCM.SetWeight(1f);
			LBBPDPDHHGO = AnimationLayerMixerPlayable.Create(AMLDBJGBGOA, LayerCount);
			if (OHMLPKHGGJG == null)
			{
				LayerCount = ((LayerCount < 1) ? 1 : LayerCount);
				OHMLPKHGGJG = new FANCPKFENOJ[LayerCount];
				DLJKANFPMJM = new int[LayerCount];
			}
			for (int i = 0; i < LayerCount; i++)
			{
				OHMLPKHGGJG[i] = FANCPKFENOJ.KMEGIIAGBKN(AMLDBJGBGOA, JKIBOKOHPIC, i);
				FANCPKFENOJ obj = OHMLPKHGGJG[i];
				obj.MAFJOMFABGG = (Action<int, float>)Delegate.Combine(obj.MAFJOMFABGG, new Action<int, float>(IEDIEHFKBPN));
				LBBPDPDHHGO.ConnectInput(i, OHMLPKHGGJG[i].BKLDGCLHOGE, 0);
				LBBPDPDHHGO.SetInputWeight(i, 1f);
			}
			EMCKKHGGJCM.SetSourcePlayable(LBBPDPDHHGO);
			PLLGFHPPJJI = true;
		}
		catch
		{
			GJLJLBJHEBI();
			throw;
		}
	}

	public void GGDJNBLADFD(AnimationClip LPGLJLFKGKP, int DBCJOJGIAGB = 0, int OFEAMDIDEMG = 2, bool ABIFNFEAIOP = true, float GMLNMKJCLGK = 1f)
	{
		if (!enabled || !PLLGFHPPJJI || JKIBOKOHPIC == null || LPGLJLFKGKP == null || DBCJOJGIAGB < 0 || DBCJOJGIAGB >= LayerCount || (DLJKANFPMJM[DBCJOJGIAGB] >= OFEAMDIDEMG && OFEAMDIDEMG != 3))
		{
			Debug.Log("can't start motion.");
			return;
		}
		DLJKANFPMJM[DBCJOJGIAGB] = OFEAMDIDEMG;
		OHMLPKHGGJG[DBCJOJGIAGB].GGDJNBLADFD(LPGLJLFKGKP, ABIFNFEAIOP, GMLNMKJCLGK);
		if (!AMLDBJGBGOA.IsPlaying())
		{
			AMLDBJGBGOA.Play();
		}
	}

	public void PEEIDOMACAJ(int DBCJOJGIAGB, int JFDBEBMJNEE, float GMLNMKJCLGK)
	{
		if (DBCJOJGIAGB >= 0 && DBCJOJGIAGB < LayerCount)
		{
			OHMLPKHGGJG[DBCJOJGIAGB].HLICIHFOPJG(JFDBEBMJNEE, GMLNMKJCLGK);
		}
	}

	private void Update()
	{
		if (!PLLGFHPPJJI)
		{
			return;
		}
		for (int i = 0; i < OHMLPKHGGJG.Length; i++)
		{
			OHMLPKHGGJG[i].Update();
			if (OHMLPKHGGJG[i].CHBHOPHEGHL)
			{
				DLJKANFPMJM[i] = 0;
			}
		}
	}

	public void AOGJLPCPFGJ()
	{
		if (PLLGFHPPJJI && OHMLPKHGGJG != null)
		{
			for (int i = 0; i < LayerCount; i++)
			{
				OHMLPKHGGJG[i].EFEIGIOGJJM();
			}
		}
	}

	public void BPHKHLIPFPP(float FDKFKAEHGKM)
	{
		if (PLLGFHPPJJI && AMLDBJGBGOA.IsValid() && !(JKIBOKOHPIC == null) && OHMLPKHGGJG != null)
		{
			AMLDBJGBGOA.Evaluate(FDKFKAEHGKM);
			for (int i = 0; i < OHMLPKHGGJG.Length; i++)
			{
				OHMLPKHGGJG[i].BPHKHLIPFPP(FDKFKAEHGKM);
			}
		}
	}

	public void MMCMPMJMFMN(int DBCJOJGIAGB, bool MFFALKEKBDJ)
	{
		if (DBCJOJGIAGB > 0 && DBCJOJGIAGB < LayerCount)
		{
			LBBPDPDHHGO.SetLayerAdditive((uint)DBCJOJGIAGB, MFFALKEKBDJ);
		}
	}
}
