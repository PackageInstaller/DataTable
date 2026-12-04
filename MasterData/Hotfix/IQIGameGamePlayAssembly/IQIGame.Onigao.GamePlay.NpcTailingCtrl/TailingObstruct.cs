using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl;

public class TailingObstruct : IReusableClass
{
	public Transform transform;

	public Transform modelTransform;

	public AnimatorAgent animatorAgent;

	private Collider obstructCollider;

	public uint MaxStore => 10u;

	public void Init(Transform obstructTransform)
	{
		transform = obstructTransform;
		modelTransform = obstructTransform.Find("model");
		GetAnimator();
		obstructCollider = transform.GetComponent<Collider>();
	}

	public void SetDoorOpen(bool isOpen)
	{
		PlayStateOpenClose(isOpen);
		obstructCollider.enabled = !isOpen;
	}

	private AnimatorAgent GetAnimator()
	{
		if (animatorAgent != null)
		{
			return animatorAgent;
		}
		animatorAgent = ClassPool<EventAnimator>.Get();
		Animator component = modelTransform.GetComponent<Animator>();
		if (component != null)
		{
			animatorAgent.animator = component;
		}
		return animatorAgent;
	}

	private void PlayStateOpenClose(bool isOpen)
	{
		if (animatorAgent == null)
		{
			return;
		}
		if (isOpen)
		{
			if (animatorAgent.HasState(0, AnimationConst.Name_State_Open1))
			{
				animatorAgent.Play(AnimationConst.Name_State_Open1);
			}
		}
		else if (animatorAgent.HasState(0, AnimationConst.Name_State_Close2))
		{
			animatorAgent.Play(AnimationConst.Name_State_Close2);
		}
	}

	public void OnReset()
	{
		transform = null;
		modelTransform = null;
		if (animatorAgent != null)
		{
			ClassPool.PutAutoType(animatorAgent);
			animatorAgent = null;
		}
		obstructCollider = null;
	}
}
