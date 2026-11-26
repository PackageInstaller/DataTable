using System;
using Azur.Gameplay;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class HarvestBoxRandomAnim : HarvestBoxState
{
	private static readonly int[] random = new int[3]
	{
		HarvestBoxState.st_key_clickCabbird,
		HarvestBoxState.st_key_clickRirika,
		HarvestBoxState.st_key_clickTiti
	};

	public override bool CanBreak => false;

	public override void OnEnter()
	{
		int num = UnityEngine.Random.Range(0, random.Length);
		int num2 = random[num];
		if (num2 == HarvestBoxState.st_key_clickCabbird)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Box_Empty_Show_CJ");
		}
		else if (num2 == HarvestBoxState.st_key_clickRirika)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Box_Empty_Show_LLH");
		}
		else if (num2 == HarvestBoxState.st_key_clickTiti)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Box_Empty_Show_TT");
		}
		animator.SetTrigger(random[num]);
	}

	public override void OnUpdate()
	{
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		if (IsAnimFinished() || (currentAnimatorStateInfo.shortNameHash == HarvestBoxState.anim_homecenter_box_idle && currentAnimatorStateInfo.normalizedTime >= 0.3f))
		{
			if (machine.GetBlackboardValue("nextState") is Type nodeType)
			{
				machine.ChangeState(nodeType);
				machine.SetBlackboardValue("nextState", null);
				return;
			}
			machine.ChangeState<HarvestBoxIdle>();
		}
		base.OnUpdate();
	}

	private bool IsAnimFinished()
	{
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.shortNameHash == HarvestBoxState.anim_homecenter_box_titi || currentAnimatorStateInfo.shortNameHash == HarvestBoxState.anim_homecenter_box_ririka || currentAnimatorStateInfo.shortNameHash == HarvestBoxState.anim_homecenter_box_cabbird)
		{
			return currentAnimatorStateInfo.normalizedTime >= 1f;
		}
		return false;
	}
}
