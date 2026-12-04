using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using UnityEngine;

namespace Flux;

public class SkillLauncher
{
	public static bool StartPlayerSkill(World world, SkillEventData skillData, SkillOwner owner, Vector3 castEuler, Vector3 castPos, ref XCEventsRunner runner)
	{
		XCEventsRunnerContext oneObject = CommonObjectPool.Instance().GetOneObject<XCEventsRunnerContext>();
		bool flag = StartRuner(world, oneObject, owner, skillData, castEuler, castPos, ref runner);
		if (!flag)
		{
			return false;
		}
		runner.isMainSkill = true;
		foreach (SkillEventData subSkillDatum in skillData.subSkillData)
		{
			if (!(subSkillDatum == null))
			{
				XCEventsRunner runner2 = null;
				if (!StartRuner(world, oneObject, owner, subSkillDatum, castEuler, castPos, ref runner2))
				{
					flag = false;
					break;
				}
				if ((bool)runner2)
				{
					runner2.isMainSkill = false;
					runner.subRuners.Add(runner2);
				}
			}
		}
		return flag;
	}

	public static bool StartRuner(World world, XCEventsRunnerContext inContext, SkillOwner skillOwner, SkillEventData skillData, Vector3 castEuler, Vector3 castPos, ref XCEventsRunner runner)
	{
		runner = (world.GetService<IService>("NewPoolService") as PoolService)?.GetDefault().Spawn("XCEventsRunner", null).GetGameObject()?.GetComponent<XCEventsRunner>();
		if (!runner)
		{
			return false;
		}
		runner.InitData(skillData, inContext, castEuler, castPos);
		if (skillData.HasObjEvent)
		{
			skillOwner = SkillOwner.CopyNew(skillOwner);
			runner.objEvent = skillData.ObjEvent;
			AddTrackToRunner(runner, skillOwner, new List<XCEvent> { skillData.ObjEvent }, skillData.skillName);
		}
		AddTrackToRunner(runner, skillOwner, skillData.TriggerEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.AnimEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.MoveEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.ScaleEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.RotateEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.MsgEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.SwitchEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.CreatureEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.CreatureV2Events.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.AudioEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.CreateCameraEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.CameraEffectEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.PointDistributionEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.ProceduralMovementEvents.ToXCEventList(), skillData.skillName);
		AddTrackToRunner(runner, skillOwner, skillData.ShaderEffectEvents.ToXCEventList(), skillData.skillName);
		return runner;
	}

	private static XCEventsTrack AddTrackToRunner(XCEventsRunner runner, SkillOwner owner, List<XCEvent> xceventsHolder, string skillName)
	{
		if (xceventsHolder == null || xceventsHolder.Count == 0)
		{
			return null;
		}
		XCEventsTrack oneObject = CommonObjectPool.Instance().GetOneObject<XCEventsTrack>();
		oneObject.Init(runner, xceventsHolder, owner, runner.DataContext, skillName);
		runner.AddTrack(oneObject);
		return oneObject;
	}

	private static bool IsRemoveLocalTrue(bool IsLocalTruePlayer, XCEvent xcevent)
	{
		if (xcevent.isLocalTrueOnly)
		{
			return !IsLocalTruePlayer;
		}
		return false;
	}

	public static void RecycleSkillRunner(World world, XCEventsRunner runner)
	{
		if (!runner)
		{
			return;
		}
		PoolService poolService = world.GetService<IService>("NewPoolService") as PoolService;
		CommonObjectPool.Instance().RecycleToPool(ref runner.DataContext);
		runner.CheckRecyle();
		foreach (XCEventsRunner subRuner in runner.subRuners)
		{
			if (subRuner != null)
			{
				subRuner.CheckRecyle();
				poolService?.GetDefault().Release(subRuner.gameObject);
			}
		}
		poolService?.GetDefault().Release(runner.skillData.gameObject);
		poolService?.GetDefault().Release(runner.gameObject);
	}
}
