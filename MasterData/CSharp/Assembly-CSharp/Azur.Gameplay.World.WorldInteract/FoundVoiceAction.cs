using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class FoundVoiceAction : WorldInteractActionBase
{
	public struct VoiceParams
	{
		public float dis;

		public float angle;

		public float dot;

		public float deltaTime;
	}

	private static bool TryGetVoiceParams(WorldInteractData data, out VoiceParams voiceParams)
	{
		voiceParams = new VoiceParams
		{
			dis = 0f,
			angle = 180f,
			deltaTime = 0f
		};
		if (int.TryParse(data.overrideParam, out var result))
		{
			TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule((AliveVoiceManager.VoiceType)result);
			if (voiceUnitRule == null)
			{
				return false;
			}
			List<int> eventParameter = voiceUnitRule.eventParameter;
			if (eventParameter.Count <= 0)
			{
				return false;
			}
			voiceParams.dis = eventParameter.get_Item(0);
			if (eventParameter.Count >= 2)
			{
				voiceParams.angle = eventParameter.get_Item(1);
			}
			if (eventParameter.Count >= 3)
			{
				voiceParams.deltaTime = eventParameter.get_Item(2);
			}
		}
		voiceParams.dot = math.cos(voiceParams.angle * (MathF.PI / 180f));
		return true;
	}

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		Data.btnName = null;
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		RelativeTransform relativeTransform = Host.GetWorldEntity()?.transform?.transform;
		if (relativeTransform == null)
		{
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
		if ((uint)(reason - 1) <= 1u && int.TryParse(data.overrideParam, out var result))
		{
			EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch((AliveVoiceManager.VoiceType)result);
		}
	}
}
