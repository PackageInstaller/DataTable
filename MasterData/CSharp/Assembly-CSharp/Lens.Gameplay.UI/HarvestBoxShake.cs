using Azur.Gameplay;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class HarvestBoxShake : HarvestBoxState
{
	public static int countor;

	private static float clearTime = 10f;

	private static float lastClickTime = -999f;

	private int maxCount = 200;

	private int spaceCount = 5;

	public HarvestBoxShake()
	{
		maxCount = TDGameTable.GetDataByDefaultInt("CHEST_EXPLOSION_COUNT", 200);
		spaceCount = TDGameTable.GetDataByDefaultInt("CHEST_EXPLOSION_SPACE", 5);
	}

	public override void OnEnter()
	{
		countor++;
		lastClickTime = Time.time;
		animator.Play(HarvestBoxState.anim_homecenter_box_shake, 0, 0f);
		if (countor >= maxCount)
		{
			countor = 0;
			machine.ChangeState<HarvestBoxBomb>();
		}
		else if (countor % spaceCount == 0)
		{
			machine.ChangeState<HarvestBoxRandomAnim>();
		}
		else
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Box_Empty_Show");
		}
	}

	public override void OnUpdate()
	{
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		if ((currentAnimatorStateInfo.shortNameHash == HarvestBoxState.anim_homecenter_box_shake && !animator.IsInTransition(0) && currentAnimatorStateInfo.normalizedTime >= 1f) || currentAnimatorStateInfo.shortNameHash == HarvestBoxState.anim_homecenter_box_idle)
		{
			machine.ChangeState<HarvestBoxIdle>();
		}
	}
}
