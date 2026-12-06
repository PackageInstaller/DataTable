using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class PECDIOCHCKC
{
	private float FKMKLINIJPD = -1f;

	private float JHAPPEPODDK;

	private List<AnimationMixerPlayable> MAMENDHLNKP = new List<AnimationMixerPlayable>();

	public PECDIOCHCKC(PlayableDirector JOCLPKEJGPM, JJMBFFJGNJO GCJPMPHCKAN, float MKLGCENPBKL, JJMBFFJGNJO.EPCHOPLBEOB BLBAOLKJKLI, bool NGLAEIKDHJO, bool MLEGFKBKHFC)
	{
		if (NGLAEIKDHJO)
		{
			GCJPMPHCKAN.NEOODAJEGFL(JLDANEKNAAH: true);
		}
		GCJPMPHCKAN.PDNJDHNIIGA(BLBAOLKJKLI);
		if (MKLGCENPBKL <= 0f)
		{
			if (MLEGFKBKHFC)
			{
				JOCLPKEJGPM.Stop();
			}
			if (NGLAEIKDHJO)
			{
				JOCLPKEJGPM.gameObject.SetActive(value: false);
			}
			return;
		}
		if (JOCLPKEJGPM.state != PlayState.Playing)
		{
			if (NGLAEIKDHJO)
			{
				JOCLPKEJGPM.gameObject.SetActive(value: false);
			}
			return;
		}
		JHAPPEPODDK = 0f;
		FKMKLINIJPD = MKLGCENPBKL;
		Dictionary<string, AnimationTrack> dictionary = new Dictionary<string, AnimationTrack>();
		foreach (PlayableBinding output2 in JOCLPKEJGPM.playableAsset.outputs)
		{
			if (output2.sourceObject is AnimationTrack { muted: false } animationTrack)
			{
				Object genericBinding = JOCLPKEJGPM.GetGenericBinding(output2.sourceObject);
				if (genericBinding != null)
				{
					dictionary.Add(genericBinding.name, animationTrack);
				}
			}
		}
		PlayableGraph playableGraph = GCJPMPHCKAN.HJKDOLPNPHK.playableGraph;
		int outputCount = playableGraph.GetOutputCount();
		for (int i = 0; i < outputCount; i++)
		{
			PlayableOutput output = playableGraph.GetOutput(i);
			if (output.GetReferenceObject() is AnimationTrack key)
			{
				Object genericBinding2 = GCJPMPHCKAN.HJKDOLPNPHK.GetGenericBinding(key);
				if (genericBinding2 != null && dictionary.TryGetValue(genericBinding2.name, out var value))
				{
					int sourceOutputPort = output.GetSourceOutputPort();
					Playable input = output.GetSourcePlayable().GetInput(sourceOutputPort);
					Playable input2 = input.GetInput(0);
					Playable sourcePlayable = INPGFKECEEO(value, (float)JOCLPKEJGPM.time, playableGraph, GCJPMPHCKAN.HJKDOLPNPHK.gameObject);
					AnimationMixerPlayable animationMixerPlayable = AnimationMixerPlayable.Create(playableGraph, 2);
					input.DisconnectInput(0);
					animationMixerPlayable.ConnectInput(0, input2, 0);
					animationMixerPlayable.SetInputWeight(0, 0f);
					animationMixerPlayable.ConnectInput(1, sourcePlayable, 0);
					animationMixerPlayable.SetInputWeight(1, 1f);
					input.ConnectInput(0, animationMixerPlayable, 0);
					MAMENDHLNKP.Add(animationMixerPlayable);
				}
			}
		}
		if (MLEGFKBKHFC)
		{
			JOCLPKEJGPM.Stop();
		}
		if (NGLAEIKDHJO)
		{
			JOCLPKEJGPM.gameObject.SetActive(value: false);
		}
	}

	public bool Update()
	{
		if (JHAPPEPODDK < FKMKLINIJPD)
		{
			JHAPPEPODDK += Time.deltaTime;
			float num = Mathf.Clamp01(JHAPPEPODDK / FKMKLINIJPD);
			for (int i = 0; i < MAMENDHLNKP.Count; i++)
			{
				AnimationMixerPlayable playable = MAMENDHLNKP.get_Item(i);
				if (playable.IsValid() && !playable.IsNull())
				{
					playable.SetInputWeight(0, num);
					playable.SetInputWeight(1, 1f - num);
				}
			}
			if (!(JHAPPEPODDK >= FKMKLINIJPD))
			{
				return false;
			}
			NIJCKENBIHJ();
		}
		return true;
	}

	private Playable INPGFKECEEO(AnimationTrack BHOBCLLHOJA, float LMPKNNDBFFF, PlayableGraph AGPJGJBJACB, GameObject PJIBLJBPEAO)
	{
		//Discarded unreachable code: IL_0026, IL_003d, IL_0043, IL_0045, IL_0059, IL_005c, IL_0063, IL_0064, IL_0065, IL_0068, IL_006c, IL_0082, IL_008a, IL_008e, IL_008f, IL_00a0
		//IL_005a: Invalid comparison between Unknown and F4
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0068: Invalid comparison between Unknown and I4
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068->IL00a0: Incompatible stack heights: 1 vs 0
		//IL_0068->IL0068: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0059*/;
		}
		IEnumerator<TimelineClip> enumerator = (IEnumerator<TimelineClip>)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ <= 2)
		{
			/*Error: Could not find block for branch target IL_0043*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_003d*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ <= /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0063*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_006c*/;
		}
		Playable playable = (Playable)/*Error near IL_0012: Stack underflow*/;
		_ = 5;
		/*Error near IL_0013: Invalid branch target*/;
	}

	public void NIJCKENBIHJ()
	{
		FKMKLINIJPD = -1f;
		for (int i = 0; i < MAMENDHLNKP.Count; i++)
		{
			AnimationMixerPlayable playable = MAMENDHLNKP.get_Item(i);
			if (playable.IsValid() && !playable.IsNull())
			{
				Playable output = playable.GetOutput(0);
				Playable input = playable.GetInput(0);
				if (input.IsValid() && !input.IsNull() && output.IsValid() && !output.IsNull())
				{
					playable.DisconnectInput(0);
					output.DisconnectInput(0);
					output.ConnectInput(0, input, 0);
				}
			}
		}
		MAMENDHLNKP.Clear();
	}
}
