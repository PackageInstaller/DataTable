using System.Collections.Generic;
using CriWare;
using UnityEngine;

public class AudioEffectSource : MonoBehaviour
{
	public enum APFBBFKLLEP
	{
		CriBGM,
		CriCharacter
	}

	public APFBBFKLLEP SourceType = APFBBFKLLEP.CriCharacter;

	[Range(0.1f, 1f)]
	public float Interval = 0.5f;

	public float MaxDt = 0.5f;

	public List<AudioCycleEffect> AudioEffects;

	private CriAtomExOutputAnalyzer LKMMAOAMIBE;

	private float[] KHIFHJHMNCH;

	private Vector4 JDKECNKNEHE;

	private Vector4 HIBGLOCNAFL;

	private float JEBDLCKEMNF;

	private Vector4 DNGMDKPPPOL;

	private void PMIGAONMEPK()
	{
		APFBBFKLLEP sourceType = SourceType;
		if ((uint)sourceType <= 1u && LKMMAOAMIBE != null)
		{
			LKMMAOAMIBE.GetSpectrumLevels(ref KHIFHJHMNCH);
		}
		if (KHIFHJHMNCH != null && KHIFHJHMNCH.Length == 4)
		{
			for (int i = 0; i < KHIFHJHMNCH.Length; i++)
			{
				float num = KHIFHJHMNCH[i];
				float num2 = num - JDKECNKNEHE.get_Item(i);
				HIBGLOCNAFL.set_Item(i, Mathf.Clamp(num2, 0f - MaxDt, MaxDt));
				JDKECNKNEHE.set_Item(i, num - (num2 - HIBGLOCNAFL.get_Item(i)));
			}
		}
	}

	private void Update()
	{
		if (AudioEffects == null)
		{
			return;
		}
		Vector4 vector = HHKBEJKLBNJ();
		for (int i = 0; i < AudioEffects.Count; i++)
		{
			if ((bool)AudioEffects.get_Item(i))
			{
				AudioEffects.get_Item(i).BFINFFIAGKK(Mathf.Clamp(vector.get_Item(i), 0.01f, 2f));
			}
		}
	}

	private void GLLNNHJBENF()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		KHIFHJHMNCH = new float[4];
		CriAtomExOutputAnalyzer.Config config = new CriAtomExOutputAnalyzer.Config
		{
			enableSpectrumAnalyzer = true,
			numSpectrumAnalyzerBands = 4,
			numCapturedPcmSamples = 2048
		};
		LKMMAOAMIBE = new CriAtomExOutputAnalyzer(config);
		if (!(CriWareAudioController.IMEHFOJFKKB == null))
		{
			switch (SourceType)
			{
			case APFBBFKLLEP.CriBGM:
				CriWareAudioController.IMEHFOJFKKB.AGFKHGCIBDL.BIOFEJMNAIB.AttachToAnalyzer(LKMMAOAMIBE);
				break;
			case APFBBFKLLEP.CriCharacter:
				CriWareAudioController.IMEHFOJFKKB.characterSource.BIOFEJMNAIB.AttachToAnalyzer(LKMMAOAMIBE);
				break;
			}
		}
	}

	private void Awake()
	{
		GLLNNHJBENF();
		KHIFHJHMNCH = new float[4];
		JDKECNKNEHE = default;
		HIBGLOCNAFL = default;
	}

	private void OnValidate()
	{
		if (AudioEffects != null && AudioEffects.Count >= 4)
		{
			AudioEffects.RemoveRange(4, AudioEffects.Count - 4);
		}
	}

	private Vector4 HHKBEJKLBNJ()
	{
		if (!Application.isPlaying)
		{
			return Vector4.one;
		}
		JEBDLCKEMNF += Time.deltaTime;
		DNGMDKPPPOL += Time.deltaTime / Interval * HIBGLOCNAFL;
		if (JEBDLCKEMNF > Interval)
		{
			PMIGAONMEPK();
			JEBDLCKEMNF -= Interval;
		}
		return Vector4.Scale(JDKECNKNEHE, DNGMDKPPPOL) + DNGMDKPPPOL;
	}
}
