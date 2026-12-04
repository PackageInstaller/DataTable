using Animancer;
using UnityEngine;

namespace XProject.AI.Animation;

[CreateAssetMenu(menuName = "AnimationScriptObject/EnemyAnimationScriptObject_Spider")]
public class EnemyAnimationSriptObject : ScriptableObject
{
	[Header("敌人待机动画")]
	[SerializeField]
	public ClipTransition Idle;

	[Header("敌人行走动画")]
	[SerializeField]
	public ClipTransition Walk;

	[Header("敌人攻击动画")]
	[SerializeField]
	public ClipTransition Attack;
}
