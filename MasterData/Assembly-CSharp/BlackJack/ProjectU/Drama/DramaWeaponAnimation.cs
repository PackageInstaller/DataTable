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

	public override bool TryGet(string _1, ref bool _1)
	{
		if (_1 != null && _1 == "autoIdle")
		{
			_1 = mbAutoIdle;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref int _1)
	{
		switch (_1)
		{
		case "animationType":
			_1 = (int)meAnimation;
			return true;
		case "weaponType":
			_1 = (int)meWeaponType;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override void Set(string _1, bool _1)
	{
		if (_1 != null && _1 == "autoIdle")
		{
			mbAutoIdle = _1;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, int _1)
	{
		switch (_1)
		{
		case "animationType":
			meAnimation = (E_ANIMATION)_1;
			break;
		case "weaponType":
			meWeaponType = (E_WEAPON_TYPE)_1;
			break;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		bool result = TryGet("actorRoot", ref mActor);
		int  = 0;
		TryGet("animationType", ref );
		meAnimation = (E_ANIMATION);
		int _2 = 0;
		TryGet("weaponType", ref _2);
		meWeaponType = (E_WEAPON_TYPE)_2;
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

	protected override void OnTick(float _1)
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

	private string AnimatorString(E_ANIMATION _1)
	{
		return _1 switch
		{
			E_ANIMATION.E_ATTACK => "Attack", 
			E_ANIMATION.E_IDLE => "Idle", 
			E_ANIMATION.E_SKILL => "Skill01", 
			E_ANIMATION.E_ONHIT => "OnHit", 
			_ => "", 
		};
	}
}
