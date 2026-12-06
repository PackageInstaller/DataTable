using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Animancer;
using GF.DarKov;
using UnityEngine;

public class LPENNPKINHK
{
	[CompilerGenerated]
	private string OOKBHNHKFFN__BackingField;

	private AnimancerComponent EBAHAEPDLCM;

	private int CPODOLACLPH;

	private AvatarMask BGGAMKNDNBD;

	private AnimancerLayer OBBICPDEHIK;

	private AnimancerClipsConfig EDHCHPHENFC;

	private Dictionary<string, ITransitionDetailed> IAAPICPNPHH;

	public string MOLMKCBPIAH
	{
		[CompilerGenerated]
		get
		{
			return OOKBHNHKFFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOKBHNHKFFN__BackingField = value;
		}
	}

	public float OIHOGHDOJED
	{
		get
		{
			if (OBBICPDEHIK == null)
			{
				return 0f;
			}
			return OBBICPDEHIK.Weight;
		}
		set
		{
			if (OBBICPDEHIK != null)
			{
				OBBICPDEHIK.Weight = value;
			}
		}
	}

	public int CAECBNLNHBG()
	{
		return CPODOLACLPH;
	}

	public AnimancerState EFLNMFNCJEM(ITransition HEHGOKEBIPF)
	{
		return OBBICPDEHIK.GetOrCreateState(HEHGOKEBIPF);
	}

	public void KIEMPIFANIN(float HKBKMKOIBMD)
	{
		OBBICPDEHIK.Weight = HKBKMKOIBMD;
	}

	public bool OIGOFJGGCIM()
	{
		AnimancerState currentState = OBBICPDEHIK.CurrentState;
		if (currentState != null && currentState.FadeSpeed != 0f)
		{
			return true;
		}
		return false;
	}

	public ITransitionDetailed BMHMNEHCPCI(string LCHEENAAGGA)
	{
		if (string.IsNullOrWhiteSpace(LCHEENAAGGA))
		{
			return null;
		}
		HBILGNGBCIP(LCHEENAAGGA, out var HEHGOKEBIPF);
		return HEHGOKEBIPF;
	}

	private void FMAGBGKBPNC(float AHHLPGBHKKH, bool NBCNGFKBMFJ)
	{
		if (OBBICPDEHIK == null && !(EBAHAEPDLCM == null) && CPODOLACLPH >= 0)
		{
			OBBICPDEHIK = EBAHAEPDLCM.Layers.get_Item(CPODOLACLPH);
			OBBICPDEHIK.SetMask(BGGAMKNDNBD);
			OBBICPDEHIK.Weight = AHHLPGBHKKH;
			OBBICPDEHIK.ApplyAnimatorIK = NBCNGFKBMFJ;
		}
	}

	private bool HMIPHONLBFN(string LCHEENAAGGA, out ITransitionDetailed HEHGOKEBIPF)
	{
		HEHGOKEBIPF = null;
		if (IAAPICPNPHH != null && IAAPICPNPHH.TryGetValue(LCHEENAAGGA, out HEHGOKEBIPF))
		{
			return true;
		}
		if (!OMENOJDAHHI.HKKCDJFEMGP.TryGetValue(LCHEENAAGGA, out var value))
		{
			return false;
		}
		if (EDHCHPHENFC == null || !EDHCHPHENFC.HBILGNGBCIP(value, out var PLDNADKNAIA) || !(PLDNADKNAIA is MixerTransition2D copyFrom))
		{
			return false;
		}
		MixerTransition2D mixerTransition2D = new MixerTransition2D();
		mixerTransition2D.CopyFrom(copyFrom);
		if (IAAPICPNPHH == null)
		{
			IAAPICPNPHH = new Dictionary<string, ITransitionDetailed>();
		}
		IAAPICPNPHH.set_Item(LCHEENAAGGA, (ITransitionDetailed)mixerTransition2D);
		HEHGOKEBIPF = mixerTransition2D;
		return true;
	}

	public float EPKAICDLDAG(string LPDCEFFGEMM, string MBBGBFIJHPA)
	{
		float MKLGCENPBKL = 0f;
		if (!string.IsNullOrWhiteSpace(LPDCEFFGEMM))
		{
			AnimancerClipsConfig eDHCHPHENFC = EDHCHPHENFC;
			if ((object)eDHCHPHENFC != null && eDHCHPHENFC.HBILGNGBCIP(LPDCEFFGEMM, MBBGBFIJHPA, out MKLGCENPBKL))
			{
				return MKLGCENPBKL;
			}
		}
		if (HBILGNGBCIP(MBBGBFIJHPA, out var HEHGOKEBIPF))
		{
			return HEHGOKEBIPF.FadeDuration;
		}
		return 0f;
	}

	public bool HBILGNGBCIP(string LCHEENAAGGA, out ITransitionDetailed HEHGOKEBIPF)
	{
		HEHGOKEBIPF = null;
		if (string.IsNullOrWhiteSpace(LCHEENAAGGA))
		{
			return false;
		}
		if (EDHCHPHENFC != null && EDHCHPHENFC.HBILGNGBCIP(LCHEENAAGGA, out HEHGOKEBIPF))
		{
			return true;
		}
		return HMIPHONLBFN(LCHEENAAGGA, out HEHGOKEBIPF);
	}

	public bool LAFFGEEDPEJ(string BJJOMCGHLOM)
	{
		AnimancerState animancerState = EFLNMFNCJEM(BJJOMCGHLOM);
		if (animancerState == null)
		{
			return false;
		}
		float normalizedTime = animancerState.NormalizedTime;
		if (animancerState.IsLooping)
		{
			return normalizedTime % 1f > 0.95f;
		}
		return normalizedTime > 0.95f;
	}

	public bool MJHNAKGINED(string BJJOMCGHLOM)
	{
		return EFLNMFNCJEM(BJJOMCGHLOM)?.IsPlaying ?? false;
	}

	public AnimancerState EFLNMFNCJEM(string BJJOMCGHLOM)
	{
		ITransitionDetailed transitionDetailed = BMHMNEHCPCI(BJJOMCGHLOM);
		if (transitionDetailed != null && transitionDetailed.IsValid)
		{
			return EFLNMFNCJEM(transitionDetailed);
		}
		Debug.LogError("gameObject(" + EBAHAEPDLCM.name + ") stateName:" + BJJOMCGHLOM + " is not exist");
		return null;
	}

	public virtual void NPDMGKJOMDO(AnimancerComponent GCJJPBOHKPP, LayerData LJMABNJLPNL, AnimancerClipsConfig EDHCHPHENFC)
	{
		EBAHAEPDLCM = GCJJPBOHKPP;
		this.EDHCHPHENFC = EDHCHPHENFC;
		BGGAMKNDNBD = LJMABNJLPNL.avtarMask;
		CPODOLACLPH = LJMABNJLPNL.layerIndex;
		MOLMKCBPIAH = LJMABNJLPNL.layerName;
		FMAGBGKBPNC(LJMABNJLPNL.defaultWeight, LJMABNJLPNL.iKPass);
	}

	public AnimancerState PADJHECFOCO(string LCHEENAAGGA, float IKALFBEIPAJ, FadeMode GDOKHMHOCKH = FadeMode.FixedDuration)
	{
		AnimancerState dCNCKLOKFJM = EFLNMFNCJEM(LCHEENAAGGA);
		return PADJHECFOCO(dCNCKLOKFJM, IKALFBEIPAJ, GDOKHMHOCKH);
	}

	public LPENNPKINHK()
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

	public void LHCOHJCEEJJ(float GIKEOMKKDBL, float IKALFBEIPAJ)
	{
		OBBICPDEHIK.StartFade(GIKEOMKKDBL, IKALFBEIPAJ);
	}

	public AnimancerState PADJHECFOCO(AnimancerState DCNCKLOKFJM, float IKALFBEIPAJ, FadeMode GDOKHMHOCKH = FadeMode.FixedDuration)
	{
		if (DCNCKLOKFJM == null)
		{
			return null;
		}
		if (OBBICPDEHIK == null)
		{
			return null;
		}
		return OBBICPDEHIK.Play(DCNCKLOKFJM, IKALFBEIPAJ, GDOKHMHOCKH);
	}
}
