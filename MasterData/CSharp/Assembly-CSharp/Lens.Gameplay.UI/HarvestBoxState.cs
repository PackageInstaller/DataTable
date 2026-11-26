using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.UI;

public abstract class HarvestBoxState : IStateNode
{
	protected Animator animator;

	protected StateMachine machine;

	public static readonly int st_key_harvest = Animator.StringToHash("Harvest");

	public static readonly int st_key_clickShake = Animator.StringToHash("Click_Shake");

	public static readonly int st_key_clickBomb = Animator.StringToHash("Click_Bomb");

	public static readonly int st_key_clickCabbird = Animator.StringToHash("Click_Cabbird");

	public static readonly int st_key_clickRirika = Animator.StringToHash("Click_Ririka");

	public static readonly int st_key_clickTiti = Animator.StringToHash("Click_Titi");

	public static int anim_homecenter_box_idle = Animator.StringToHash("anim_homecenter_box_idle");

	public static int anim_homecenter_box_to_harvest = Animator.StringToHash("anim_homecenter_box_to_harvest");

	public static int anim_homecenter_box_harvest = Animator.StringToHash("anim_homecenter_box_harvest");

	public static int anim_homecenter_box_shake = Animator.StringToHash("anim_homecenter_box_shake");

	public static int anim_homecenter_box_bomb = Animator.StringToHash("anim_homecenter_box_bomb");

	public static int anim_homecenter_box_ririka = Animator.StringToHash("anim_homecenter_box_ririka");

	public static int anim_homecenter_box_cabbird = Animator.StringToHash("anim_homecenter_box_cabbird");

	public static int anim_homecenter_box_titi = Animator.StringToHash("anim_homecenter_box_titi");

	public virtual bool CanBreak => true;

	public virtual void OnCreate(StateMachine machine)
	{
		this.machine = machine;
		if ((object)animator == null)
		{
			animator = machine.GetBlackboardValue("aniBox") as Animator;
		}
	}

	public virtual void OnEnter()
	{
	}

	public virtual void OnUpdate()
	{
	}

	public virtual void OnExit()
	{
	}
}
