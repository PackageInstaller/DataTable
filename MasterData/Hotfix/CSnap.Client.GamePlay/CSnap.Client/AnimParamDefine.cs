using UnityEngine;

namespace CSnap.Client;

public static class AnimParamDefine
{
	public static readonly int IsFire = Animator.StringToHash("IsFire");

	public static readonly int IsAim = Animator.StringToHash("IsAim");

	public static readonly int IsZooming = Animator.StringToHash("IsZooming");

	public static readonly int IsAds = Animator.StringToHash("IsAds");

	public static readonly int IsSprint = Animator.StringToHash("IsSprint");

	public static readonly int IsGallop = Animator.StringToHash("IsGallop");

	public static readonly int IsCasual = Animator.StringToHash("IsCasual");

	public static readonly int IsJump = Animator.StringToHash("IsJump");

	public static readonly int IsDead = Animator.StringToHash("IsDead");

	public static readonly int AlreadyDead = Animator.StringToHash("AlreadyDead");
}
