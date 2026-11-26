using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions.QTE;

[Serializable]
public class QTEBattleUIClipBehaviour : PlayableBehaviour
{
	public QTEBattleUIConfig config = new QTEBattleUIConfig();

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		if (Application.isPlaying)
		{
			EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.QTEShowBattleUI, VarList.Get() < config.showBossHp < config.showMonsterHp < config.showTeamHp < config.showSkillBtn < config.showComboBtn < config.showComboCount < config.comboCooldown < config.showDamageNum);
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (Application.isPlaying)
		{
			EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.QTERemoveBattleUI);
		}
	}
}
