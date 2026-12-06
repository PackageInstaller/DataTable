using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PostEffectAnimationNameSpace;

[RequireComponent(typeof(Volume))]
[AddComponentMenu("PostEffectAnimation/PaniniProjectionAnimation")]
[ExecuteInEditMode]
public class PaniniProjectionAnimation : SerializedMonoBehaviour
{
	private Volume NGIIIJKBPKB;

	private PaniniProjection ODBKONIJHDP;

	[SerializeField]
	private PaniniProjectionSetting paniniProjectionSetting;

	private void OnEnable()
	{
		NGIIIJKBPKB = GetComponent<Volume>();
		if (Application.isPlaying)
		{
			NGIIIJKBPKB.profile.TryGet<PaniniProjection>(out ODBKONIJHDP);
		}
		else
		{
			NGIIIJKBPKB.sharedProfile.TryGet<PaniniProjection>(out ODBKONIJHDP);
		}
	}

	private void Update()
	{
		ANGPJIJBLPB();
	}

	private void ANGPJIJBLPB()
	{
		if ((bool)ODBKONIJHDP && paniniProjectionSetting.isActive.value)
		{
			if (paniniProjectionSetting.isActive.isEnabled)
			{
				ODBKONIJHDP.active = paniniProjectionSetting.isActive.value;
			}
			if (paniniProjectionSetting.distance.isEnabled)
			{
				ODBKONIJHDP.distance.Override(paniniProjectionSetting.distance.value);
			}
			if (paniniProjectionSetting.cropToFit.isEnabled)
			{
				ODBKONIJHDP.cropToFit.Override(paniniProjectionSetting.cropToFit.value);
			}
		}
	}
}
