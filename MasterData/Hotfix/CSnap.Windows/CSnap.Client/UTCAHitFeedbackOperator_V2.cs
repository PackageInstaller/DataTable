using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCAHitFeedbackOperator_V2 : IUTCAMonoOperator<UTCAHitFeedBackParam>, IUTCAMonoOperatorBase, IResetable, IUTCATickable, IUTCARequestData
{
	public enum HitAnimState
	{
		None,
		Hold,
		Fade
	}

	public enum CurAnimType
	{
		None,
		ArmorBreak,
		Kill,
		WeaknessKill,
		Reload
	}

	public UTCAHitFeedBackConfig Config;

	public UTCAReloadDataCollection ReloadDataCollection;

	public UTCAWeaponBaseDataCollection wpDataCollection;

	private Animation LastPlayingAnim;

	private CanvasGroup LastPlayingAnim_cg;

	private CurAnimType specialAnimType;

	private HitAnimState _animState;

	private float _animationAlphaTime;

	private float _animationMoveTime;

	public void Init()
	{
	}

	public void RequestProgressDataCollection(UTCAController controller)
	{
		ReloadDataCollection = controller.RequestProgressDataCollection<UTCAReloadDataCollection>(UpdateUIShowAndHide);
		wpDataCollection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
	}

	protected void UpdateUIShowAndHide()
	{
		_ = ReloadDataCollection.bIsReloading;
	}

	public void OperateMono(UTCAHitFeedBackParam param)
	{
		switch (param.HitType)
		{
		case UTCAHitFeedBackParam.FeedBackType.Hit:
			if (HitTypeMask.HitMaskHasEnum(param.hitInfo.HitTypeMask, EFireColliderHardness.Weak))
			{
				OnBulletHit_Weakness_DoTween();
			}
			else if (param.hitInfo.DamageWay != EDamageWay.RayBullet)
			{
				OnBulletHit_OtherHit_DoTween();
			}
			else
			{
				PlayAnimation_OnBulletHit_DoTween();
			}
			if (Bitwise.GetBit(param.hitInfo.DamageInfoMaskValue, ApplyDamageInfo.kArmorBrealMaskValue))
			{
				PlayAnimation_ArmorBreak();
			}
			break;
		case UTCAHitFeedBackParam.FeedBackType.Kill:
			if (HitTypeMask.HitMaskHasEnum(param.deathInfo.DamageInfo.HitTypeMask, EFireColliderHardness.Weak))
			{
				PlayAnimation_OnBulletWeaknessKill();
			}
			else
			{
				PlayAnimation_OnBulletKill();
			}
			break;
		case UTCAHitFeedBackParam.FeedBackType.None:
			ClearCache();
			break;
		}
	}

	public void TickProgress()
	{
		SpecialAnimLogic();
		switch (_animState)
		{
		case HitAnimState.None:
			TickWeaknessNoneTime();
			break;
		case HitAnimState.Hold:
			TickWeaknessHoldTime();
			break;
		case HitAnimState.Fade:
			TickWeaknessFadeTime();
			break;
		}
	}

	private void SpecialAnimLogic()
	{
		if (CheckReloading())
		{
			if (!CheckReloadingPlaying())
			{
				PlayAnimation_Reload();
			}
			WeaponReloadPercentComponent component = wpDataCollection.weapon.GetComponent<WeaponReloadPercentComponent>();
			if (component != null)
			{
				Config.ConfigData.reloadImgSlider.fillAmount = (component.ReloadCurTime - component.ReloadStartTime) / (component.ReloadNextTime - component.ReloadStartTime);
			}
		}
		else if (CheckReloadingPlaying())
		{
			LastPlayingAnim?.Stop();
			LastPlayingAnim_cg.alpha = 1f;
		}
		if (LastPlayingAnim != null && !LastPlayingAnim.isPlaying)
		{
			specialAnimType = CurAnimType.None;
			if (LastPlayingAnim_cg != null)
			{
				LastPlayingAnim_cg.alpha = 0f;
				LastPlayingAnim = null;
			}
		}
	}

	private void SetReloadFillAmount()
	{
		Config.ConfigData.reloadImgSlider.fillAmount = 1f;
	}

	public bool CheckReloading()
	{
		return ReloadDataCollection.bIsReloading;
	}

	private bool CheckReloadingPlaying()
	{
		if (specialAnimType == CurAnimType.Reload && LastPlayingAnim != null)
		{
			return LastPlayingAnim.isPlaying;
		}
		return false;
	}

	public void ClearCache()
	{
		_animState = HitAnimState.None;
		_animationAlphaTime = 0f;
		_animationMoveTime = 0f;
	}

	private void PlayAnimation_OnBulletHit_DoTween()
	{
		Config.ConfigData.NormalHit.CanvasGroup.alpha = 1f;
		Config.ConfigData.HeavyHit.CanvasGroup.alpha = 0f;
		Config.ConfigData.OtherHit.CanvasGroup.alpha = 0f;
		IntoHold();
	}

	private void OnBulletHit_Weakness_DoTween()
	{
		Config.ConfigData.NormalHit.CanvasGroup.alpha = 0f;
		Config.ConfigData.HeavyHit.CanvasGroup.alpha = 1f;
		Config.ConfigData.OtherHit.CanvasGroup.alpha = 0f;
		IntoHold();
	}

	private void OnBulletHit_OtherHit_DoTween()
	{
		Config.ConfigData.NormalHit.CanvasGroup.alpha = 0f;
		Config.ConfigData.HeavyHit.CanvasGroup.alpha = 0f;
		Config.ConfigData.OtherHit.CanvasGroup.alpha = 1f;
		IntoHold();
	}

	private void TickWeaknessNoneTime()
	{
		if (Config.ConfigData.AllHitCanvasGroup.alpha > 0f)
		{
			Config.ConfigData.AllHitCanvasGroup.alpha = 0f;
		}
	}

	private void TickWeaknessHoldTime()
	{
		_animationAlphaTime -= Time.deltaTime;
		_animationMoveTime -= Time.deltaTime;
		if (GetHitCanvasGroupVisible())
		{
			Config.ConfigData.AllHitCanvasGroup.alpha = 1f;
			MoveAllHitRect(Config.ConfigData.NormalHit);
			MoveAllHitRect(Config.ConfigData.HeavyHit);
			MoveAllHitRect(Config.ConfigData.OtherHit);
		}
		else
		{
			Config.ConfigData.AllHitCanvasGroup.alpha = 0f;
		}
		if (_animationAlphaTime < 0f)
		{
			IntoFade();
		}
	}

	private void TickWeaknessFadeTime()
	{
		_animationAlphaTime -= Time.deltaTime;
		FadeAllHitCanvasGroup();
		if (_animationAlphaTime < 0f)
		{
			Config.ConfigData.AllHitCanvasGroup.alpha = 0f;
			IntoNormal();
		}
	}

	private void MoveAllHitRect(FeedBackInfo feedBackInfo)
	{
		float num = Mathf.Clamp01(_animationMoveTime / Config.ConfigData.OffsetTime);
		float num2 = feedBackInfo.OffsetMax * num;
		feedBackInfo.MoveRect_leftdown.transform.localPosition = new Vector2(0f - num2, 0f - num2);
		feedBackInfo.MoveRect_leftup.transform.localPosition = new Vector2(0f - num2, num2);
		feedBackInfo.MoveRect_rightdown.transform.localPosition = new Vector2(num2, 0f - num2);
		feedBackInfo.MoveRect_rightup.transform.localPosition = new Vector2(num2, num2);
	}

	private bool FadeAllHitCanvasGroup()
	{
		if (GetHitCanvasGroupVisible())
		{
			Config.ConfigData.AllHitCanvasGroup.alpha = _animationAlphaTime / Config.ConfigData.HideTime;
			return true;
		}
		Config.ConfigData.AllHitCanvasGroup.alpha = 0f;
		return false;
	}

	private bool GetHitCanvasGroupVisible()
	{
		if (LastPlayingAnim != null && LastPlayingAnim.isPlaying && specialAnimType != CurAnimType.ArmorBreak)
		{
			return false;
		}
		return true;
	}

	private void IntoHold()
	{
		_animationMoveTime = Config.ConfigData.OffsetTime;
		float z = RandomUtil.worldRandomFloat(Config.ConfigData.RotateAngle.x, Config.ConfigData.RotateAngle.y);
		Vector3 localEulerAngles = new Vector3(0f, 0f, z);
		Config.ConfigData.NormalHit.RotateRect.localEulerAngles = localEulerAngles;
		Config.ConfigData.HeavyHit.RotateRect.localEulerAngles = localEulerAngles;
		Config.ConfigData.OtherHit.RotateRect.localEulerAngles = localEulerAngles;
		_animState = HitAnimState.Hold;
		_animationAlphaTime = Config.ConfigData.KeepTime;
	}

	private void IntoFade()
	{
		_animState = HitAnimState.Fade;
		_animationAlphaTime = Config.ConfigData.HideTime;
	}

	private void IntoNormal()
	{
		_animState = HitAnimState.None;
	}

	private void PlayAnimation_OnBulletKill()
	{
		BreakLastAnimationAndPlayNewAnimation(Config.ConfigData.KillAnim, Config.ConfigData.KillAnim_cg, CurAnimType.Kill);
	}

	private void PlayAnimation_OnBulletWeaknessKill()
	{
		BreakLastAnimationAndPlayNewAnimation(Config.ConfigData.WeaknessKillAnim, Config.ConfigData.WeaknessKillAnim_cg, CurAnimType.WeaknessKill);
	}

	private void PlayAnimation_ArmorBreak()
	{
		BreakLastAnimationAndPlayNewAnimation(Config.ConfigData.ArmorBreakAnim, Config.ConfigData.ArmorBreakAnim_cg, CurAnimType.ArmorBreak);
	}

	private void PlayAnimation_Reload()
	{
		BreakLastAnimationAndPlayNewAnimation(Config.ConfigData.ReloadAnim, Config.ConfigData.ReloadAnim_cg, CurAnimType.Reload);
	}

	private void BreakLastAnimationAndPlayNewAnimation(Animation newAnimation, CanvasGroup newCanvasGroup, CurAnimType newType)
	{
		if (newType >= specialAnimType && !(newAnimation == null) && !(newCanvasGroup == null))
		{
			LastPlayingAnim?.Stop();
			if (LastPlayingAnim_cg != null)
			{
				LastPlayingAnim_cg.alpha = 0f;
			}
			LastPlayingAnim = newAnimation;
			LastPlayingAnim_cg = newCanvasGroup;
			LastPlayingAnim_cg.alpha = 1f;
			LastPlayingAnim.Play();
			specialAnimType = newType;
		}
	}

	public void Dispose()
	{
		if (Config != null && Config.ConfigData != null && Config.ConfigData.AllHitCanvasGroup != null)
		{
			Config.ConfigData.AllHitCanvasGroup.alpha = 0f;
		}
		if (LastPlayingAnim != null)
		{
			LastPlayingAnim.Stop();
		}
		LastPlayingAnim = null;
		if (LastPlayingAnim_cg != null)
		{
			LastPlayingAnim_cg.alpha = 0f;
		}
		LastPlayingAnim_cg = null;
		specialAnimType = CurAnimType.None;
		_animState = HitAnimState.None;
		_animationAlphaTime = 0f;
		_animationMoveTime = 0f;
	}

	public void Reset()
	{
	}
}
