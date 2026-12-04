using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;

public class TriggerArea : BaseTailingArea
{
	private List<Animator> _animators;

	public override void Init(TailingAreaMono tailingAreaMono)
	{
		base.Init(tailingAreaMono);
		if (tailingAreaMono is TailingTriggerAreaMono tailingTriggerAreaMono)
		{
			_animators = new List<Animator>();
			{
				foreach (Transform item in tailingTriggerAreaMono.triggerTarget)
				{
					Animator component = item.Find("model").GetComponent<Animator>();
					if (component != null)
					{
						_animators.Add(component);
					}
				}
				return;
			}
		}
		LogGame.LogError("TriggerArea Init error, tailingAreaMono is " + tailingAreaMono.name);
	}

	public override void Restart()
	{
		base.Restart();
		foreach (Animator animator in _animators)
		{
			animator.Play(AnimationConst.Name_State_Close2);
		}
	}

	protected override void OnEnterArea(TEntity entity)
	{
		foreach (Animator animator in _animators)
		{
			animator.Play(AnimationConst.Name_State_Open1);
		}
	}

	protected override void OnExitArea(TEntity entity)
	{
	}

	protected override void OnDispose()
	{
		if (_animators != null)
		{
			_animators.Clear();
			_animators = null;
		}
	}
}
