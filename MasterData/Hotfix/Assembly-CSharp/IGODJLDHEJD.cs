using System.Text;
using Animancer;
using UnityEngine;

public sealed class IGODJLDHEJD
{
	private const string OBMPCABEPHF = "[TPoseProbe]";

	private const float HGLCLHIFAMA = 0.5f;

	private const float EELEJGLDANG = 1f;

	private const float POGJHGHPPPF = 10f;

	private const float HGCJLNNDJEL = 0.01f;

	private const int HBPBCCAEDOL = 1;

	private const int LIDFEDAALNM = 2;

	private const int IAKIAHPPHBK = 4;

	private const int OKLNDGJGGEE = 8;

	private const int MCLDMONPKAC = 16;

	private const int CEKBCCEJEDF = 32;

	private const int DLLFDJEKPCE = 64;

	private const int GNPGJJFAHLK = 128;

	private const int JFBHJCHGOCE = 256;

	private float GNKJNEGAHPL;

	private float EAAEKLDJOKL = -1f;

	private float GJDGDKJLMHN = -1f;

	private bool NBBGEKKACHA;

	private int NFACFCBBNPD;

	private bool POIOJOPIABM;

	private int HKCCJPHIGEJ;

	private float JGPECGFBLCA = -1f;

	private float BBPFPJMFDEK = -1f;

	private int HOPAPPNMDJN;

	private string LKFJABJMAII;

	private float AMOABMDDCJI = -1f;

	private float EDOEOLBNFBG = -1f;

	private int OKKGBIJMBOH = -1;

	private float IMAECJFOLDO = -1f;

	private readonly StringBuilder OLGPPDJJPGN = new StringBuilder(1024);

	public void IDCLDOIEKIK(int MCPCECDACEB)
	{
		EDOEOLBNFBG = Time.realtimeSinceStartup;
		OKKGBIJMBOH = MCPCECDACEB;
		POIOJOPIABM = false;
		CFGAIOPAJAB();
	}

	private string CHBPFNPALAC(string GEGHENLENEF, KOGLJBPFAHL EIKBPCDDPBM, KLEJAKJNEKA AGFOOEIJDHF, AnimancerComponent GCJJPBOHKPP, int BOCCAHPDEDD, float CPLOMLEELGM)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		NOIBENINIII nOIBENINIII = AGFOOEIJDHF.MAOHHLJACDI;
		OLGPPDJJPGN.Clear();
		OLGPPDJJPGN.Append("[TPoseProbe]").Append(' ').Append(GEGHENLENEF)
			.Append(" frame=")
			.Append(Time.frameCount)
			.Append(" t=")
			.Append(realtimeSinceStartup.ToString("F2"))
			.Append(" badFor=")
			.Append(CPLOMLEELGM.ToString("F2"));
		if (nOIBENINIII != null)
		{
			OLGPPDJJPGN.Append(" entity=").Append(nOIBENINIII.EOOGFICNNAN).Append(',')
				.Append(nOIBENINIII.DECAHODEMEC)
				.Append(" master=")
				.Append((PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL == nOIBENINIII) ? 1 : 0);
		}
		OLGPPDJJPGN.Append(" go=").Append(GCJJPBOHKPP.gameObject.name).Append(" reasons=")
			.Append(MIFPFEPHOBL(BOCCAHPDEDD));
		Animator animator = GCJJPBOHKPP.Animator;
		OLGPPDJJPGN.Append("\n  graph: init=").Append(GCJJPBOHKPP.IsPlayableInitialized ? 1 : 0);
		if (GCJJPBOHKPP.IsPlayableInitialized)
		{
			OLGPPDJJPGN.Append(" playing=").Append(GCJJPBOHKPP.Playable.IsGraphPlaying ? 1 : 0).Append(" speed=")
				.Append(GCJJPBOHKPP.Playable.Speed.ToString("F2"))
				.Append(" layers=")
				.Append(GCJJPBOHKPP.Layers.Count);
		}
		OLGPPDJJPGN.Append(" compEnabled=").Append(GCJJPBOHKPP.enabled ? 1 : 0).Append(" onDisable=")
			.Append(GCJJPBOHKPP.ActionOnDisable)
			.Append(" timeStop=")
			.Append(ANONFFFAHIH.EJCBMNDMHIE ? 1 : 0);
		if (animator != null)
		{
			OLGPPDJJPGN.Append("\n  animator: enabled=").Append(animator.enabled ? 1 : 0).Append(" avatar=")
				.Append((animator.avatar != null) ? animator.avatar.name : "null")
				.Append(" valid=")
				.Append((animator.avatar != null && animator.avatar.isValid) ? 1 : 0)
				.Append(" human=")
				.Append(animator.isHuman ? 1 : 0)
				.Append(" culling=")
				.Append(animator.cullingMode)
				.Append(" rootMotion=")
				.Append(animator.applyRootMotion ? 1 : 0)
				.Append(" ctrl=")
				.Append((animator.runtimeAnimatorController != null) ? 1 : 0)
				.Append(" vel=")
				.Append(animator.velocity.magnitude.ToString("F3"));
		}
		else
		{
			OLGPPDJJPGN.Append("\n  animator: null");
		}
		if (GCJJPBOHKPP.IsPlayableInitialized)
		{
			for (int i = 0; i < GCJJPBOHKPP.Layers.Count; i++)
			{
				AnimancerLayer animancerLayer = GCJJPBOHKPP.Layers.get_Item(i);
				AnimancerState currentState = animancerLayer.CurrentState;
				OLGPPDJJPGN.Append("\n  L").Append(i).Append(" w=")
					.Append(animancerLayer.Weight.ToString("F2"))
					.Append(" states=")
					.Append(animancerLayer.ChildCount)
					.Append(" cur=");
				NINDGGLHCHF(currentState);
				for (int j = 0; j < animancerLayer.ChildCount; j++)
				{
					AnimancerState child = animancerLayer.GetChild(j);
					if (child != null && child != currentState && !(child.Weight <= 0f))
					{
						OLGPPDJJPGN.Append(" | ");
						NINDGGLHCHF(child);
					}
				}
				string text = EIKBPCDDPBM.LEPJIOBAONH(i);
				OLGPPDJJPGN.Append("\n     ledger=").Append(text ?? "none").Append(" ledgerIsCur=")
					.Append((EIKBPCDDPBM.DHFCMGIEMFE(i) == currentState) ? 1 : 0);
			}
		}
		if (nOIBENINIII != null)
		{
			EMNMIEHMDCH eMNMIEHMDCH = nOIBENINIII.COAJIAIFHLN;
			if (eMNMIEHMDCH != null)
			{
				OLGPPDJJPGN.Append("\n  move: dir=").Append((eMNMIEHMDCH.NMKKOHAHIJE.sqrMagnitude > 0.0001f) ? 1 : 0);
			}
			if (nOIBENINIII.MNBPAODDDJG != null)
			{
				OLGPPDJJPGN.Append(" rootMotionMove=").Append(nOIBENINIII.MNBPAODDDJG.LFFLNGGDAKH(GEGICPNHHCL.AnyTranslation) ? 1 : 0);
			}
		}
		OLGPPDJJPGN.Append("\n  ctx: disableCount=").Append(HKCCJPHIGEJ).Append(" lastDisableAgo=")
			.Append(POICGPJNCKD(realtimeSinceStartup, JGPECGFBLCA))
			.Append(" lastEnableAgo=")
			.Append(POICGPJNCKD(realtimeSinceStartup, BBPFPJMFDEK))
			.Append(" droppedPlay=")
			.Append(HOPAPPNMDJN)
			.Append(" lastDropped=")
			.Append(LKFJABJMAII ?? "none")
			.Append(" lastDroppedAgo=")
			.Append(POICGPJNCKD(realtimeSinceStartup, AMOABMDDCJI))
			.Append(" resReleaseAgo=")
			.Append(POICGPJNCKD(realtimeSinceStartup, IMAECJFOLDO))
			.Append(" resCompleteAgo=")
			.Append(POICGPJNCKD(realtimeSinceStartup, EDOEOLBNFBG))
			.Append(" snapshot=")
			.Append(OKKGBIJMBOH);
		return OLGPPDJJPGN.ToString();
	}

	private void NINDGGLHCHF(AnimancerState ILNNHDBMNMF)
	{
		if (ILNNHDBMNMF == null)
		{
			OLGPPDJJPGN.Append("null");
		}
		else
		{
			OLGPPDJJPGN.Append((ILNNHDBMNMF.Key != null) ? ILNNHDBMNMF.Key.ToString() : "nokey").Append('(').Append(ILNNHDBMNMF.GetType().Name)
				.Append(" clip=")
				.Append((ILNNHDBMNMF.Clip != null) ? ILNNHDBMNMF.Clip.name : "null")
				.Append(" play=")
				.Append(ILNNHDBMNMF.IsPlaying ? 1 : 0)
				.Append(" w=")
				.Append(ILNNHDBMNMF.Weight.ToString("F2"))
				.Append(" ew=")
				.Append(ILNNHDBMNMF.EffectiveWeight.ToString("F2"))
				.Append(" spd=")
				.Append(ILNNHDBMNMF.Speed.ToString("F2"))
				.Append(" nt=")
				.Append(ILNNHDBMNMF.NormalizedTime.ToString("F2"))
				.Append(" valid=")
				.Append(ILNNHDBMNMF.IsValid ? 1 : 0)
				.Append(')');
		}
	}

	private int NNANHFAGKBI(KOGLJBPFAHL EIKBPCDDPBM, AnimancerComponent GCJJPBOHKPP)
	{
		int num = 0;
		if (!GCJJPBOHKPP.IsPlayableInitialized)
		{
			return 1;
		}
		Animator animator = GCJJPBOHKPP.Animator;
		if (animator == null || !animator.enabled)
		{
			num |= 2;
		}
		else if (animator.avatar == null || !animator.avatar.isValid)
		{
			num |= 4;
		}
		if (!GCJJPBOHKPP.Playable.IsGraphPlaying && !ANONFFFAHIH.EJCBMNDMHIE)
		{
			num |= 0x100;
		}
		if (GCJJPBOHKPP.Layers.Count == 0)
		{
			return num | 8;
		}
		AnimancerLayer animancerLayer = GCJJPBOHKPP.Layers.get_Item(0);
		AnimancerState currentState = animancerLayer.CurrentState;
		if (currentState == null)
		{
			num |= 8;
		}
		else
		{
			if (!currentState.IsPlaying)
			{
				num |= 0x10;
			}
			if (ACDLEKBMCHF(currentState))
			{
				num |= 0x40;
			}
		}
		float num2 = 0f;
		for (int i = 0; i < animancerLayer.ChildCount; i++)
		{
			AnimancerState child = animancerLayer.GetChild(i);
			if (child != null)
			{
				num2 += child.Weight;
			}
		}
		if (animancerLayer.Weight * num2 < 0.01f)
		{
			num |= 0x20;
		}
		AnimancerState animancerState = EIKBPCDDPBM.DHFCMGIEMFE(0);
		if (animancerState != null && (animancerState != currentState || animancerState.Layer == null))
		{
			num |= 0x80;
		}
		return num;
	}

	public void GACDMHLOJED(int MCPCECDACEB)
	{
		IMAECJFOLDO = Time.realtimeSinceStartup;
		OKKGBIJMBOH = MCPCECDACEB;
	}

	private static void CMHFCBLMKEL(LogType PAPJDGEPNMB, string IHIJNGMLPPK)
	{
		Debug.LogFormat(PAPJDGEPNMB, LogOption.NoStacktrace, null, "{0}", IHIJNGMLPPK);
	}

	private static string MIFPFEPHOBL(int JEOBKKJDPFE)
	{
		if (JEOBKKJDPFE == 0)
		{
			return "none";
		}
		StringBuilder stringBuilder = new StringBuilder(64);
		if ((JEOBKKJDPFE & 1) != 0)
		{
			stringBuilder.Append("NoGraph|");
		}
		if ((JEOBKKJDPFE & 2) != 0)
		{
			stringBuilder.Append("AnimatorOff|");
		}
		if ((JEOBKKJDPFE & 4) != 0)
		{
			stringBuilder.Append("AvatarBad|");
		}
		if ((JEOBKKJDPFE & 8) != 0)
		{
			stringBuilder.Append("NoCurrent|");
		}
		if ((JEOBKKJDPFE & 0x10) != 0)
		{
			stringBuilder.Append("NotPlaying|");
		}
		if ((JEOBKKJDPFE & 0x20) != 0)
		{
			stringBuilder.Append("WeightZero|");
		}
		if ((JEOBKKJDPFE & 0x40) != 0)
		{
			stringBuilder.Append("ClipMissing|");
		}
		if ((JEOBKKJDPFE & 0x80) != 0)
		{
			stringBuilder.Append("LedgerMismatch|");
		}
		if ((JEOBKKJDPFE & 0x100) != 0)
		{
			stringBuilder.Append("GraphPaused|");
		}
		stringBuilder.Length--;
		return stringBuilder.ToString();
	}

	private static bool ACDLEKBMCHF(AnimancerState DCNCKLOKFJM)
	{
		int childCount = DCNCKLOKFJM.ChildCount;
		if (childCount == 0)
		{
			if (DCNCKLOKFJM is ClipState)
			{
				return DCNCKLOKFJM.Clip == null;
			}
			return false;
		}
		for (int i = 0; i < childCount; i++)
		{
			AnimancerState child = DCNCKLOKFJM.GetChild(i);
			if (child != null && ACDLEKBMCHF(child))
			{
				return true;
			}
		}
		return false;
	}

	public void OKLKJLAPMGP(KOGLJBPFAHL EIKBPCDDPBM, KLEJAKJNEKA AGFOOEIJDHF, float PHLIBECGKMO)
	{
		if (!IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.TPoseProbe))
		{
			CFGAIOPAJAB();
			return;
		}
		AnimancerComponent animancerComponent = (AGFOOEIJDHF?.KEKHHLLMHOM)?.JHJMBHDJDKN();
		if (animancerComponent == null)
		{
			CFGAIOPAJAB();
			return;
		}
		bool isActiveAndEnabled = animancerComponent.isActiveAndEnabled;
		if (isActiveAndEnabled != POIOJOPIABM)
		{
			if (isActiveAndEnabled)
			{
				BBPFPJMFDEK = Time.realtimeSinceStartup;
			}
			else
			{
				HKCCJPHIGEJ++;
				JGPECGFBLCA = Time.realtimeSinceStartup;
			}
			POIOJOPIABM = isActiveAndEnabled;
		}
		GNKJNEGAHPL += PHLIBECGKMO;
		if (GNKJNEGAHPL < 0.5f)
		{
			return;
		}
		GNKJNEGAHPL = 0f;
		if (!animancerComponent.gameObject.activeInHierarchy)
		{
			CFGAIOPAJAB();
			return;
		}
		int num = NNANHFAGKBI(EIKBPCDDPBM, animancerComponent);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (num == 0)
		{
			if (NBBGEKKACHA)
			{
				CMHFCBLMKEL(LogType.Warning, CHBPFNPALAC("EXIT", EIKBPCDDPBM, AGFOOEIJDHF, animancerComponent, NFACFCBBNPD, realtimeSinceStartup - EAAEKLDJOKL));
			}
			CFGAIOPAJAB();
			return;
		}
		if (EAAEKLDJOKL < 0f)
		{
			EAAEKLDJOKL = realtimeSinceStartup;
		}
		NFACFCBBNPD = num;
		if (!(realtimeSinceStartup - EAAEKLDJOKL < 1f))
		{
			if (!NBBGEKKACHA)
			{
				NBBGEKKACHA = true;
				GJDGDKJLMHN = realtimeSinceStartup;
				CMHFCBLMKEL(LogType.Error, CHBPFNPALAC("ENTER", EIKBPCDDPBM, AGFOOEIJDHF, animancerComponent, num, realtimeSinceStartup - EAAEKLDJOKL));
			}
			else if (realtimeSinceStartup - GJDGDKJLMHN >= 10f)
			{
				GJDGDKJLMHN = realtimeSinceStartup;
				CMHFCBLMKEL(LogType.Warning, CHBPFNPALAC("STILL", EIKBPCDDPBM, AGFOOEIJDHF, animancerComponent, num, realtimeSinceStartup - EAAEKLDJOKL));
			}
		}
	}

	private void CFGAIOPAJAB()
	{
		EAAEKLDJOKL = -1f;
		NBBGEKKACHA = false;
		NFACFCBBNPD = 0;
	}

	private static string POICGPJNCKD(float NPCCFMGCDCI, float GIANBBJADPH)
	{
		if (!(GIANBBJADPH < 0f))
		{
			return (NPCCFMGCDCI - GIANBBJADPH).ToString("F1");
		}
		return "never";
	}

	public void PFILAKBBOHH(string LCHEENAAGGA)
	{
		HOPAPPNMDJN++;
		LKFJABJMAII = LCHEENAAGGA;
		AMOABMDDCJI = Time.realtimeSinceStartup;
	}
}
