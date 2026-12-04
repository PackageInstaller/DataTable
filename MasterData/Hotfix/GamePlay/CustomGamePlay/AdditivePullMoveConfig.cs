using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "AdditivePullMoveConfig.asset", menuName = "移动配置/Additive移动配置/AdditivePullMoveConfig")]
public class AdditivePullMoveConfig : AdditiveMovementConfigBase
{
	public uint casterEntityId;

	public float pullSpeed;

	[Header("吸引基于哪个平面，如果是0,0,0则直接基于空间位置")]
	public Vector3 baseOnPlaneNormal = Vector3.up;

	public override byte eMoveState => 3;
}
