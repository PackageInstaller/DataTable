using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class AdjustToSuitablePositionProcessClip : ProcessClip
{
	public SceneActorBase attacker;

	public SceneActorBase hitter;

	public CharacterMotion characterMotion;

	protected override void OnStartClip()
	{
		float num = 0f;
		string empty = string.Empty;
		float num2 = Vector3.Distance(attacker.transform.position, hitter.transform.position);
		num2 -= (float)hitter.BattleActorInfo.CharacterShowInfo.ExtraTargetDistance;
		num2 -= (float)attacker.BattleActorInfo.CharacterShowInfo.ExtraTargetDistance;
		if (num2 > characterMotion.m_maxDistance)
		{
			num = num2 - characterMotion.SuitDistance;
			empty = ConstDefine.m_combatForwardClipName;
		}
		else
		{
			if (!(num2 < characterMotion.m_minDistance))
			{
				End();
				return;
			}
			num = characterMotion.SuitDistance - num2;
			empty = ConstDefine.m_combatBackClipName;
		}
		DramaTimeline dramaTimeline = MonoSingleton<DramaManager>.Instance.CreateDramaTimeline();
		DramaSequence dramaSequence = new DramaSequence();
		DramaPlayAnimation dramaPlayAnimation = (DramaPlayAnimation)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayAnimation);
		dramaPlayAnimation.actor = attacker;
		dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
		dramaPlayAnimation.replaceName = empty;
		dramaPlayAnimation.blendIdleTrigger = true;
		dramaPlayAnimation.xzRatioRootMotion = num;
		attacker.SetAnimatorSpeed(EActorAnimSpeedPriority.AdjustPos, Mathf.Clamp(1f / num, 0.5f, 1f));
		dramaTimeline.AddDramaSequence(dramaSequence);
		dramaTimeline.Start(OnTimeLineEnd);
	}

	private void OnTimeLineEnd()
	{
		attacker.ResetAnimatorSpeed(EActorAnimSpeedPriority.AdjustPos);
		End();
	}

	public override void OnRelease()
	{
		attacker = null;
		hitter = null;
		characterMotion = null;
		base.OnRelease();
	}
}
