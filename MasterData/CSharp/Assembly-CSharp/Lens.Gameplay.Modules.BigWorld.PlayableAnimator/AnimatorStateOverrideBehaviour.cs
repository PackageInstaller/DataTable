using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class AnimatorStateOverrideBehaviour : StateMachineBehaviour
{
	public List<AnimatorControllerOverrideLayerData> layerDatas = new List<AnimatorControllerOverrideLayerData>();

	public AnimatorControllerOverrideLayerData GetOrAddOverrideLayerData(int layerIndex)
	{
		foreach (AnimatorControllerOverrideLayerData layerData in layerDatas)
		{
			if (layerData.layerIndex == layerIndex)
			{
				return layerData;
			}
		}
		AnimatorControllerOverrideLayerData animatorControllerOverrideLayerData = new AnimatorControllerOverrideLayerData();
		animatorControllerOverrideLayerData.layerIndex = layerIndex;
		layerDatas.Add(animatorControllerOverrideLayerData);
		return animatorControllerOverrideLayerData;
	}
}
