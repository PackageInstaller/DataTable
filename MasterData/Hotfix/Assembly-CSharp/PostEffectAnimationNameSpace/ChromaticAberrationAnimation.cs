using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PostEffectAnimationNameSpace;

[AddComponentMenu("PostEffectAnimation/ChromaticAberrationAnimation")]
[ExecuteInEditMode]
[RequireComponent(typeof(Volume))]
public class ChromaticAberrationAnimation : SerializedMonoBehaviour
{
	private Volume NGIIIJKBPKB;

	private ChromaticAberration PCJGEKCKLMP;

	[SerializeField]
	public ChromaticAberrationSetting chromaticAberrationSetting;

	private void MAPHGEFAJPE()
	{
		if ((bool)PCJGEKCKLMP && chromaticAberrationSetting.isActive.value)
		{
			if (chromaticAberrationSetting.isActive.isEnabled)
			{
				PCJGEKCKLMP.active = chromaticAberrationSetting.isActive.value;
			}
			if (chromaticAberrationSetting.intensity.isEnabled)
			{
				PCJGEKCKLMP.intensity.Override(chromaticAberrationSetting.intensity.value);
			}
		}
	}

	private void OnEnable()
	{
		NGIIIJKBPKB = GetComponent<Volume>();
		if (Application.isPlaying)
		{
			NGIIIJKBPKB.profile.TryGet<ChromaticAberration>(out PCJGEKCKLMP);
		}
		else
		{
			NGIIIJKBPKB.sharedProfile.TryGet<ChromaticAberration>(out PCJGEKCKLMP);
		}
	}

	private void Update()
	{
		MAPHGEFAJPE();
	}
}
