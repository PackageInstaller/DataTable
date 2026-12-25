using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaWeaponAnimation : DramaBase
{
	public enum E_ANIMATION
	{
		E_IDLE,
		E_ATTACK,
		E_SKILL,
		E_ONHIT
	}

	public enum E_WEAPON_TYPE
	{
		E_PRIMARY,
		E_SECONDARY
	}

	private bool mbAutoIdle;

	private E_ANIMATION meAnimation;

	private E_WEAPON_TYPE meWeaponType;

	private GameObject mActor;

	private Animation mWeaponAnim;

	private Animator mWeaponAnimator;

	private string mCurrentClipName;

	private string mIdleClipName;

	private void SetWeaponAnimation()
	{
		if (mActor != null)
		{
			BattleSceneActor component = mActor.GetComponent<BattleSceneActor>();
			if (component != null)
			{
				if (meWeaponType == E_WEAPON_TYPE.E_PRIMARY && component.PrimaryWeaponObject != null)
				{
					Animation component2 = component.PrimaryWeaponObject.GetComponent<Animation>();
					if (component2 != null)
					{
						mWeaponAnim = component2;
					}
					mWeaponAnimator = component.PrimaryWeaponObject.GetComponentInChildren<Animator>();
				}
				if (meWeaponType == E_WEAPON_TYPE.E_SECONDARY && component.SecondaryWeaponObject != null)
				{
					Animation component3 = component.SecondaryWeaponObject.GetComponent<Animation>();
					if (component3 != null)
					{
						mWeaponAnim = component3;
					}
					mWeaponAnimator = component.SecondaryWeaponObject.GetComponentInChildren<Animator>();
				}
			}
		}
		if (mWeaponAnim == null)
		{
			Debug.LogError("武器Animation找不到，查看weaponType和Drama上的配置关系: " + ((mActor != null) ? mActor.name : string.Empty));
		}
	}

	public override bool TryGet(string p1, ref bool p2)
	{
		if (p1 != null && p1 == "autoIdle")
		{
			p2 = mbAutoIdle;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref int p2)
	{
		switch (p1)
		{
		case "animationType":
			p2 = (int)meAnimation;
			return true;
		case "weaponType":
			p2 = (int)meWeaponType;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override void Set(string p1, bool p2)
	{
		if (p1 != null && p1 == "autoIdle")
		{
			mbAutoIdle = p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, int p2)
	{
		switch (p1)
		{
		case "animationType":
			meAnimation = (E_ANIMATION)p2;
			break;
		case "weaponType":
			meWeaponType = (E_WEAPON_TYPE)p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		bool result = TryGet("actorRoot", ref mActor);
		int p = 0;
		TryGet("animationType", ref p);
		meAnimation = (E_ANIMATION)p;
		int p2 = 0;
		TryGet("weaponType", ref p2);
		meWeaponType = (E_WEAPON_TYPE)p2;
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		SetWeaponAnimation();
		int num = (int)meAnimation;
		AnimationState animationState = null;
		if (mWeaponAnim != null && mWeaponAnim.GetClipCount() > num)
		{
			int num2 = 0;
			foreach (AnimationState item in mWeaponAnim)
			{
				if (num2 == 0)
				{
					mIdleClipName = item.name;
				}
				if (num2 == num)
				{
					animationState = item;
					break;
				}
				num2++;
			}
		}
		if (animationState != null)
		{
			mCurrentClipName = animationState.name;
			mWeaponAnim.Play(mCurrentClipName);
		}
		if (mWeaponAnimator != null)
		{
			mWeaponAnimator.Play(AnimatorString(meAnimation));
		}
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		if (mWeaponAnim != null)
		{
			if (!mWeaponAnim.IsPlaying(mCurrentClipName))
			{
				mbCheckEnd = true;
				if (mbAutoIdle && !string.IsNullOrEmpty(mIdleClipName))
				{
					mWeaponAnim.Play(mIdleClipName);
				}
			}
		}
		else
		{
			mbCheckEnd = true;
		}
	}

	private string AnimatorString(E_ANIMATION p1)
	{
		return p1 switch
		{
			E_ANIMATION.E_ATTACK => "Attack", 
			E_ANIMATION.E_IDLE => "Idle", 
			E_ANIMATION.E_SKILL => "Skill01", 
			E_ANIMATION.E_ONHIT => "OnHit", 
			_ => "", 
		};
	}
}
