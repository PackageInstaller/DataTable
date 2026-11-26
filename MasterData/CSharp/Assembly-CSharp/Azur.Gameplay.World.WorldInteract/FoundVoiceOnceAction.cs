using System;
using Azur.Core.Collection;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.InsertionDialogue;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class FoundVoiceOnceAction : WorldInteractActionBase
{
	public struct VoiceParams
	{
		public float dis;

		public float angle;

		public float dot;

		public float deltaTime;
	}

	private bool m_Played;

	private bool m_CurWord;

	private float m_VoiceWaitTime = 1f;

	private static bool TryGetVoiceParams(WorldInteractData data, out VoiceParams voiceParams)
	{
		voiceParams = new VoiceParams
		{
			dis = 0f,
			angle = 180f,
			deltaTime = 0f
		};
		StringIntsEnumerator stringIntsEnumerator = data.overrideParam.SplitAsIntArrayEnumerator(',');
		if (stringIntsEnumerator.MoveNext())
		{
			if (AliveVoiceManager.GetVoiceUnitRule((AliveVoiceManager.VoiceType)stringIntsEnumerator.Current) == null)
			{
				return false;
			}
			if (stringIntsEnumerator.MoveNext())
			{
				voiceParams.dis = stringIntsEnumerator.Current;
				if (stringIntsEnumerator.MoveNext())
				{
					voiceParams.angle = stringIntsEnumerator.Current;
				}
			}
		}
		voiceParams.dot = math.cos(voiceParams.angle * (MathF.PI / 180f));
		return true;
	}

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		Data.btnName = null;
		m_Played = false;
		m_CurWord = false;
		m_VoiceWaitTime = 1f;
		if (!AliveVoiceGreetingTime.IsOver())
		{
			AzurWorld.InsertionDialogueCoordinator.RegisterEvent(EInsertionDialogueEvent.TryPlay, OnEInsertionDialogueEventTryPlay);
		}
	}

	protected override void OnDestroy()
	{
		AzurWorld.InsertionDialogueCoordinator.UnregisterEvent(EInsertionDialogueEvent.TryPlay, OnEInsertionDialogueEventTryPlay);
		base.OnDestroy();
	}

	private void OnEInsertionDialogueEventTryPlay(EInsertionDialogueEvent evt, VarList args)
	{
		if (args.GetObject(0) is BattleInsertionDialogueArg battleInsertionDialogueArg && (battleInsertionDialogueArg.rule.eventType == 203 || battleInsertionDialogueArg.rule.eventType == 204 || battleInsertionDialogueArg.rule.eventType == 205))
		{
			m_VoiceWaitTime = (float)battleInsertionDialogueArg.rule.blockTriggerDuration * 0.001f;
			AzurWorld.InsertionDialogueCoordinator.UnregisterEvent(EInsertionDialogueEvent.TryPlay, OnEInsertionDialogueEventTryPlay);
		}
	}

	public bool IsGreetingCanStart()
	{
		bool flag = false;
		if (AliveVoiceDefine.voiceControlDic.TryGetValue(203, out var value))
		{
			flag = ((AliveVoiceGreetingTime)value).CanStart();
		}
		if (!flag && AliveVoiceDefine.voiceControlDic.TryGetValue(204, out var value2))
		{
			flag = ((AliveVoiceGreetingTime)value2).CanStart();
		}
		if (!flag && AliveVoiceDefine.voiceControlDic.TryGetValue(205, out var value3))
		{
			flag = ((AliveVoiceGreetingTime)value3).CanStart();
		}
		return flag;
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (m_Played || (!AliveVoiceGreetingTime.IsOver() && IsGreetingCanStart()) || GameFlow.inLoading)
		{
			return false;
		}
		RelativeTransform relativeTransform = Host.GetWorldEntity()?.transform?.transform;
		if (relativeTransform == null)
		{
			return false;
		}
		if (FoundVoiceOnceManager.Instance.IsPlayed(Host.GetWorldEntity().worldData.worldMapId))
		{
			return false;
		}
		if (m_VoiceWaitTime >= 1E-06f)
		{
			m_VoiceWaitTime -= TimeManager.globalDeltaTime;
			return false;
		}
		RelativeTransform relativeTransform2 = EntityManager.ControllingEntity?.entity?.transform?.transform;
		if (relativeTransform2 == null)
		{
			return false;
		}
		if (!TryGetVoiceParams(data, out var voiceParams))
		{
			return false;
		}
		Vector3 position = relativeTransform2.position;
		Vector3 forward = relativeTransform2.forward;
		Vector3 rhs = relativeTransform.position - position;
		float magnitude = rhs.magnitude;
		bool flag = magnitude <= 0f;
		if (!flag)
		{
			rhs /= magnitude;
			if (magnitude <= voiceParams.dis && Vector3.Dot(forward, rhs) >= voiceParams.dot)
			{
				flag = true;
			}
		}
		return flag;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		WorldInteractData data = Data;
		if ((uint)(reason - 1) <= 1u && int.TryParse(data.overrideParam.Split(',')[0], out var result))
		{
			EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch((AliveVoiceManager.VoiceType)result);
			m_Played = true;
			FoundVoiceOnceManager.Instance.AddPlayed(Host.GetWorldEntity().worldData.worldMapId);
		}
	}
}
