namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public struct AnimatorBlendStateInfo
{
	public string name { get; set; }

	public string blendParameterName { get; set; }

	public string blendParameterName2 { get; set; }

	public BlendTreeType blendType { get; set; }

	public AnimatorBlendChildInfo[] blendChildInfos { get; set; }

	public AnimatorBlendStateInfo(State state)
	{
		name = state.stateName;
		BlendTree blendTree = state.motion as BlendTree;
		blendParameterName = blendTree.blendParameterName;
		blendParameterName2 = blendTree.blendParameterName2;
		blendType = blendTree.blendType;
		int count = blendTree.childMotionData.Count;
		blendChildInfos = new AnimatorBlendChildInfo[count];
		for (int i = 0; i < count; i++)
		{
			BlendTreeChildData blendTreeChildData = blendTree.childMotionData.get_Item(i);
			blendChildInfos[i] = new AnimatorBlendChildInfo
			{
				threshold = blendTreeChildData.threshold,
				position = blendTreeChildData.position
			};
		}
	}
}
