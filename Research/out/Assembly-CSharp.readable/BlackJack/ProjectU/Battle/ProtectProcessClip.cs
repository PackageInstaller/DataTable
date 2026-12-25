using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ProtectProcessClip : ProcessClip
{
	public int attackerId;

	public int protecterId;

	public Grid2D targetGridPos;

	private static string m_newProtectEfxRes = "Assets/GameProject/RuntimeAssets/FX/SkillFX42_ABS/Fx_CardSkill/Prefab/FX_CardSkill_0036.prefab";

	public override bool canStart => !isInstant;

	protected override void OnStartClip()
	{
		SceneActorBase protecter = BattleSceneActorManager.Instance.GetSceneActor(protecterId);
		Vector3 position = BattleSceneActorManager.Instance.GetSceneActor(attackerId).transform.position;
		Vector3 targetPos = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(targetGridPos);
		Singleton<EventManager>.Instance._0024cOb(EventID.CombatUIProtect, attackerId, protecterId);
		Grid2D rawLocation = protecter.BattleActorInfo.RawLocation;
		Vector3 p = position - targetPos;
		p.y = 0f;
		protecter.UpdateActorPhysicalDir(p, 0, p3: true);
		protecter.BattleActorInfo.RawLocation = targetGridPos;
		if (Math.Abs(rawLocation.X - targetGridPos.X) >= 5 || Math.Abs(rawLocation.Y - targetGridPos.Y) >= 5)
		{
			OnNewProtectClip(protecter, targetPos);
			return;
		}
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = protecter.DramaContainer._0024VUb("Guard");
		if (dramaSequenceAnimationWrap == null)
		{
			OnNewProtectClip(protecter, targetPos);
			return;
		}
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(protecter);
		DramaSequence dramaSequence = new DramaSequence();
		DramaPlaySound dramaPlaySound = new DramaPlaySound();
		dramaPlaySound.actorId = protecter.ActorId;
		dramaPlaySound.Set("path", "CB_Guard");
		dramaPlaySound.ParseData();
		dramaSequence.AppendDrama(dramaPlaySound);
		dramaTimeline.AddDramaSequence(dramaSequence);
		DramaPlayEfx dramaPlayEfx = dramaTimeline.FindDrama<DramaPlayEfx>();
		if (dramaPlayEfx != null)
		{
			dramaPlayEfx.Set("efxId", 900001001);
			dramaPlayEfx.AddActorId(protecter.ActorId);
			dramaPlayEfx.ParseData();
		}
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		if (dramaPlayAnimation != null)
		{
			dramaPlayAnimation.actor = protecter;
			dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
			dramaPlayAnimation.replaceName = ConstDefine.m_guardClipName;
			dramaPlayAnimation.blendIdleTrigger = true;
			dramaPlayAnimation.xzRatioRootMotion = 0f;
		}
		DramaBreak breakDrama = dramaTimeline.FindDrama<DramaBreak>();
		dramaTimeline.FindDrama<DramaCallFunction>().SetAction((Dictionary<string, object> dictionary) =>
		{
			DOTween.To(() => protecter.transform.position, (Vector3 position2) =>
			{
				protecter.transform.position = position2;
			}, targetPos, BattlePipelineTimeSetting.Instance.m_protectInTime).OnUpdate(() =>
			{
				protecter.AdjustActorPhysicsHeight();
			}).OnComplete(() =>
			{
				breakDrama.Continue();
			});
		});
		dramaTimeline.Start(End);
	}

	private void OnNewProtectClip(SceneActorBase p1, Vector3 p2)
	{
		DOTween.To(() => p1.transform.position, (Vector3 position) =>
		{
			p1.transform.position = position;
		}, p2, BattlePipelineTimeSetting.Instance.m_protectInTime).OnUpdate(p1.AdjustActorPhysicsHeight).OnComplete(() =>
		{
			Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
			{
				EfxPath = m_newProtectEfxRes,
				SocketType = CharacterSocketType.CharacterSocketType_Foot,
				IsFollow = true,
				IsLockRotation = false,
				IsBScale = false,
				ActorId = p1.ActorId,
				Offset = Vector3.zero,
				AddActorContainer = true
			});
			DelayEnd(1f);
		});
	}
}
