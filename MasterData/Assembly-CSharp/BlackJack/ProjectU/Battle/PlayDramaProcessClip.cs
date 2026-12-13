using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class PlayDramaProcessClip : ActionProcessClip
{
	public Grid2D? m_grid2D;

	private int m_actorId;

	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		if (!(m_actionProcess is ActionProcessPlayDrama actionProcessPlayDrama))
		{
			End();
			return;
		}
		ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(actionProcessPlayDrama.m_dramaId);
		if (configDataDramaBehavior == null)
		{
			End();
			return;
		}
		m_actorId = actionProcessPlayDrama.m_actorId;
		if (!PlayDrama(actionProcessPlayDrama.m_actorId, configDataDramaBehavior, isScenePerformance, End))
		{
			End();
		}
	}

	private bool PlayDrama(int _1, ConfigDataDramaBehavior _1, bool _1, Action _1)
	{
		try
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1);
			DramaTimeline dramaTimeline = null;
			DramaSequenceAnimationWrap dramaSequenceAnimationWrap = sceneActor.DramaContainer._0024oub(_1.Animation);
			if (dramaSequenceAnimationWrap != null)
			{
				dramaTimeline = dramaSequenceAnimationWrap.Register(sceneActor);
			}
			if (dramaTimeline == null)
			{
				return false;
			}
			DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
			if (dramaPlayAnimation == null)
			{
				DramaSequence dramaSequence = new DramaSequence();
				dramaPlayAnimation = (DramaPlayAnimation)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayAnimation);
				dramaTimeline.AddDramaSequence(dramaSequence);
			}
			if (dramaPlayAnimation != null)
			{
				dramaPlayAnimation.blendIdleTrigger = _1.ReturnToIdle;
			}
			List<DramaPlayEfx> list = dramaTimeline.FindDramas<DramaPlayEfx>();
			for (int i = 0; i < list.Count; i++)
			{
				DramaPlayEfx dramaPlayEfx = list.get_Item(i);
				dramaPlayEfx.isScenePerformance = _1;
				DramaAttachType _2 = DramaAttachType.Self;
				dramaPlayEfx.TryGet("attachType", ref _2);
				if (_2 == DramaAttachType.Self)
				{
					dramaPlayEfx.AddActorId(sceneActor.ActorId);
				}
				else
				{
					dramaPlayEfx.Set("mute", _1: true);
				}
				dramaPlayEfx.ParseData();
			}
			DramaPassiveMove dramaPassiveMove = dramaTimeline.FindDrama<DramaPassiveMove>();
			if (dramaPassiveMove != null && m_grid2D.HasValue)
			{
				PassiveMoveHandler passiveMoveHandler = dramaPassiveMove.CreateInstance();
				passiveMoveHandler.actorId = _1;
				passiveMoveHandler.targetGridPos = m_grid2D.Value;
			}
			dramaPlayAnimation.actor = sceneActor;
			dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
			dramaTimeline.Start(_1);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return false;
		}
	}

	protected override void OnEndClip()
	{
		if (!isInstant && m_grid2D.HasValue && m_actorId > 0)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_actorId);
			if (sceneActor != null)
			{
				Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(m_grid2D.Value);
				sceneActor.transform.position = posFollowGrid2D;
				sceneActor.BattleActorInfo.RawLocation = m_grid2D.Value;
				sceneActor.BattleActorInfo._0024Ntb(m_grid2D.Value);
				Singleton<BattleSceneEffectManager>.Instance.UpdateChainEffectById(m_actorId);
			}
		}
		m_grid2D = null;
		base.OnEndClip();
	}
}
