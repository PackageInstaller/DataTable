using UnityEngine;

namespace Pathfinding.Examples;

[RequireComponent(typeof(Seeker))]
[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_examples_1_1_mine_bot_a_i.php")]
public class MineBotAI : AIPath
{
	public Animation anim;

	public float sleepVelocity = 0.4f;

	public float animationSpeed = 0.2f;

	public GameObject endOfPathEffect;

	protected Vector3 lastTarget;

	public new void Start()
	{
		anim.get_Item("forward").layer = 10;
		anim.Play("awake");
		anim.Play("forward");
		anim.get_Item("awake").wrapMode = WrapMode.Once;
		anim.get_Item("awake").speed = 0f;
		anim.get_Item("awake").normalizedTime = 1f;
		base.Start();
	}

	public override void OnTargetReached()
	{
		if (endOfPathEffect != null && Vector3.Distance(tr.position, lastTarget) > 1f)
		{
			Object.Instantiate(endOfPathEffect, tr.position, tr.rotation);
			lastTarget = tr.position;
		}
	}

	protected override void Update()
	{
		base.Update();
		Vector3 vector = tr.InverseTransformDirection(velocity);
		vector.y = 0f;
		if (vector.sqrMagnitude <= sleepVelocity * sleepVelocity)
		{
			anim.Blend("forward", 0f, 0.2f);
			return;
		}
		anim.Blend("forward", 1f, 0.2f);
		AnimationState animationState = anim.get_Item("forward");
		float z = vector.z;
		animationState.speed = z * animationSpeed;
	}
}
