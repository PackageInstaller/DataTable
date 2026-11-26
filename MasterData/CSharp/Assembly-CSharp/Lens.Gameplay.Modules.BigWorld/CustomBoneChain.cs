using System;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CustomBoneChain
{
	[Tooltip("根节点 effector，该关系链的起始点")]
	public FullBodyBipedEffector rootEffector;

	[Tooltip("骨骼节点列表，按层级顺序排列（第一个是根节点，后续是子节点）")]
	public List<Transform> boneTransforms = new List<Transform>();

	[Tooltip("关系链名称（可选，用于调试）")]
	public string chainName = "";
}
