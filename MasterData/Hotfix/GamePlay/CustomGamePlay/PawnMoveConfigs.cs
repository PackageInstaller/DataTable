using System.Collections.Generic;
using UnityEngine;

namespace CustomGamePlay;

[CreateAssetMenu(fileName = "PawnMoveConfigs.asset", menuName = "移动配置/PawnMoveConfigs")]
public class PawnMoveConfigs : ScriptableObject
{
	public CommonBaseMoveConfig CommonBaseMoveConfig;

	public List<MovementConfigBase> Configs;

	public List<MovementConfigBase> AdditiveConfigs;

	[Header("角色奔跑动画移速")]
	public float RoleSprintAnimSpeed;

	[Header("角色开镜动画移速")]
	public float RoleAimingAnimSpeed;

	[Header("角色起步动画结束时长")]
	public float LocomoationStartEndTime = 0.66667f;
}
