using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PostEffectAnimationNameSpace;

[ExecuteInEditMode]
[AddComponentMenu("PostEffectAnimation/RollbackEffectAnimation")]
[RequireComponent(typeof(Volume))]
public class RollbackEffectAnimation : SerializedMonoBehaviour
{
	private Volume NGIIIJKBPKB;

	private RollbackEffect FKNNLLNKOKD;

	[SerializeField]
	public RollbackEffectSetting rollbackEffectSetting;

	private void LKEEJANCBBO()
	{
		if ((bool)FKNNLLNKOKD && rollbackEffectSetting.isActive.value)
		{
			if (rollbackEffectSetting.isActive.isEnabled)
			{
				FKNNLLNKOKD.active = rollbackEffectSetting.isActive.value;
			}
			if (rollbackEffectSetting.isEnabled.isEnabled)
			{
				FKNNLLNKOKD.isEnabled.Override(rollbackEffectSetting.isEnabled.value);
			}
			if (rollbackEffectSetting.intensity.isEnabled)
			{
				FKNNLLNKOKD.intensity.Override(rollbackEffectSetting.intensity.value);
			}
			if (rollbackEffectSetting.textureTiling.isEnabled)
			{
				FKNNLLNKOKD.textureTiling.Override(rollbackEffectSetting.textureTiling.value);
			}
			if (rollbackEffectSetting.texturePanner.isEnabled)
			{
				FKNNLLNKOKD.texturePanner.Override(rollbackEffectSetting.texturePanner.value);
			}
		}
	}

	private void OnEnable()
	{
		NGIIIJKBPKB = GetComponent<Volume>();
		if (Application.isPlaying)
		{
			NGIIIJKBPKB.profile.TryGet<RollbackEffect>(out FKNNLLNKOKD);
		}
		else
		{
			NGIIIJKBPKB.sharedProfile.TryGet<RollbackEffect>(out FKNNLLNKOKD);
		}
	}

	private void Update()
	{
		LKEEJANCBBO();
	}
}
