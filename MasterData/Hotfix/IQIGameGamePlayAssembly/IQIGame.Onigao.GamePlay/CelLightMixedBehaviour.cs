using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class CelLightMixedBehaviour : PlayableBehaviour
{
	private CelLight _celLight;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		CelLight celLight = playerData as CelLight;
		if (celLight == null)
		{
			return;
		}
		_celLight = celLight;
		int inputCount = playable.GetInputCount();
		if (inputCount <= 0)
		{
			return;
		}
		Color clear = Color.clear;
		float num = 0f;
		float num2 = 0f;
		Vector3 zero = Vector3.zero;
		float num3 = 0f;
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			CelLightClip clip = ((ScriptPlayable<CelLightBehaviour>)playable.GetInput(i)).GetBehaviour().clip;
			if (inputWeight > 0f)
			{
				clear += clip.directionalColor * inputWeight;
				num += clip.intensity * inputWeight;
				num2 += clip.range * inputWeight;
				zero += clip.rotate * inputWeight;
				num3 += inputWeight;
			}
		}
		if (num3 > 0f)
		{
			clear /= num3;
			num /= num3;
			num2 /= num3;
			zero /= num3;
			celLight.directionalColor = clear;
			celLight.intensity = num;
			celLight.range = num2;
			celLight.transform.localRotation = Quaternion.Euler(zero);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if ((bool)_celLight)
		{
			_celLight.directionalColor = Color.white;
			_celLight.intensity = 1f;
			_celLight.range = 1f;
			_celLight.transform.localRotation = Quaternion.identity;
		}
	}
}
