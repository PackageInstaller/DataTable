using Azur.Gameplay;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class HarvestBoxBomb : HarvestBoxState
{
	public override void OnEnter()
	{
		animator.SetTrigger(HarvestBoxState.st_key_clickBomb);
		GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Box_Empty_Show_Blast");
	}

	public override void OnUpdate()
	{
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.shortNameHash == HarvestBoxState.anim_homecenter_box_bomb && currentAnimatorStateInfo.normalizedTime >= currentAnimatorStateInfo.length)
		{
			machine.ChangeState<HarvestBoxIdle>();
		}
	}

	public override void OnExit()
	{
	}
}
