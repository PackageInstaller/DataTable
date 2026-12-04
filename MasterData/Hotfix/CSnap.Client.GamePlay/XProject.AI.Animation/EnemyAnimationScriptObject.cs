using System.Collections.Generic;
using Animancer;
using UnityEngine;

namespace XProject.AI.Animation;

[CreateAssetMenu(menuName = "AI/Animation/EnemyAnimationScriptObject")]
public class EnemyAnimationScriptObject : ScriptableObject
{
	[Header("敌人待机动画")]
	[SerializeField]
	public ClipTransition Idle;

	[Header("敌人行走动画")]
	[SerializeField]
	public ClipTransition Walk;

	[Header("走跑冲刺混合")]
	public LinearMixerTransition Locomotion;

	[Header("上半身动画_1")]
	public MotionTransition UpperBodyOverride;

	[Header("上半身动画_2")]
	public MotionTransition UpperBodyOverride2;

	[Header("全身蒙太奇动画")]
	public List<MotionTransition> FullbodyMontage;
}
