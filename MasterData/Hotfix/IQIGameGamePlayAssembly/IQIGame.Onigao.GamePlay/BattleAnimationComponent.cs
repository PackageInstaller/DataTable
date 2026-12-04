using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleAnimationComponent : TComponent
{
	public UnitView unit;

	private UnitViewComponent unitComp;

	private RuntimeAnimatorController defaultController;

	private Dictionary<int, bool> paramBoolCache = new Dictionary<int, bool>();

	private Dictionary<int, float> paramFloatCache = new Dictionary<int, float>();

	private float curSpeed;

	public bool enable { get; private set; }

	public Animator animator => unitComp?.animator;

	protected override void OnDispose()
	{
		MsgDispatcher.RemoveListener<UnitView, bool>(MsgEventType.BattleView_UnitActive, OnUnitActive);
		defaultController = null;
		unitComp = null;
	}

	public override void OnCreate(TEntity entity)
	{
		unit = (UnitView)entity;
		MsgDispatcher.AddListener<UnitView, bool>(MsgEventType.BattleView_UnitActive, OnUnitActive);
	}

	public void Initialize()
	{
		unitComp = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		if ((bool)animator)
		{
			defaultController = animator.runtimeAnimatorController;
		}
	}

	private void OnUnitActive(UnitView rUnit, bool active)
	{
		if (rUnit == unit)
		{
			if (active)
			{
				Enable();
			}
			else
			{
				Disable().Forget();
			}
		}
	}

	public void Enable(bool born = false)
	{
		enable = true;
		if (unitComp == null || unitComp.gameObject == null)
		{
			return;
		}
		if (animator == null)
		{
			LogGame.LogError("未获取到animator组件，确认资源加载是否成功");
			return;
		}
		if (!animator.GetBool(AnimationConst.Param_Charge))
		{
			animator.SetTrigger(AnimationConst.Param_Reset);
		}
		foreach (KeyValuePair<int, bool> item in paramBoolCache)
		{
			animator.SetBool(item.Key, item.Value);
		}
		paramBoolCache.Clear();
		foreach (KeyValuePair<int, float> item2 in paramFloatCache)
		{
			animator.SetFloat(item2.Key, item2.Value);
		}
		paramFloatCache.Clear();
		if (born)
		{
			SetTrigger(AnimationConst.Param_Born);
		}
	}

	private async UniTask Disable()
	{
		enable = false;
		if (unitComp != null && (bool)animator)
		{
			animator.SetTrigger(AnimationConst.Param_Reset);
			await UniTask.Yield();
		}
	}

	public void PlayAnime(int nHash)
	{
		if ((bool)animator && animator.runtimeAnimatorController != null)
		{
			animator.CrossFade(nHash, 0.1f);
		}
	}

	public void SetTrigger(int nHash)
	{
		if ((bool)animator && animator.runtimeAnimatorController != null)
		{
			animator.SetTrigger(nHash);
		}
	}

	private void SetBool(int hash, bool value)
	{
		if (!enable)
		{
			paramBoolCache.set_Item(hash, value);
		}
		else if ((bool)animator && animator.runtimeAnimatorController != null)
		{
			animator.SetBool(hash, value);
		}
	}

	private void SetFloat(int hash, float value)
	{
		if (!enable)
		{
			paramFloatCache.set_Item(hash, value);
		}
		else if ((bool)animator && animator.runtimeAnimatorController != null)
		{
			animator.SetFloat(hash, value);
		}
	}

	public void SetAnimeSpeed(float speed)
	{
		if (curSpeed <= 0f || Math.Abs(curSpeed - speed) > 0.005f)
		{
			curSpeed = speed;
			if (curSpeed < 0.01f)
			{
				curSpeed = 0f;
			}
			if (enable || curSpeed != 0f)
			{
				SetFloat(AnimationConst.Param_Speed, curSpeed);
			}
		}
	}

	public void Relive()
	{
		if ((bool)animator && animator.runtimeAnimatorController != null)
		{
			animator.ResetTrigger(AnimationConst.Param_Die);
			animator.Play(AnimationConst.Name_StandMove);
		}
	}

	public void SetCharge(bool bInCharge)
	{
		SetBool(AnimationConst.Param_Charge, bInCharge);
		if (!bInCharge)
		{
			ForceExitState();
		}
	}

	private void ForceExitState()
	{
		if ((bool)animator && !(animator.runtimeAnimatorController == null))
		{
			AnimatorGoActiveReset[] behaviours = animator.GetBehaviours<AnimatorGoActiveReset>();
			for (int i = 0; i < behaviours.Length; i++)
			{
				behaviours[i].ForceExit(animator);
			}
		}
	}

	public void SetRush(bool bRush)
	{
		SetBool(AnimationConst.Param_Rush, bRush);
	}
}
