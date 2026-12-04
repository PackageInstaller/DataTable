using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine.Playables;

namespace CSnap.Client;

public abstract class PlayableBehaviorBase : PlayableBehaviour
{
	private World _world;

	protected float TotalTime;

	private bool HasTriggered;

	public World _World
	{
		get
		{
			return _world;
		}
		set
		{
			_world = value;
		}
	}

	protected Entity TryGetMonsterEntity(int instanceId, string eventName)
	{
		IAllOfMatcher matcher = Matcher<Game>.AllOf<MonsterInstanceIdComponent>();
		Entity[] entities = _world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		Entity result = null;
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			MonsterInstanceIdComponent component = entity.GetComponent<MonsterInstanceIdComponent>();
			if (component != null && component.InstanceId == instanceId && component.EventName == eventName)
			{
				result = entity;
				break;
			}
		}
		return result;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		TotalTime = (float)playable.GetDuration();
		if (info.evaluationType == FrameData.EvaluationType.Playback)
		{
			HasTriggered = true;
			OnTrigger();
		}
	}

	protected virtual void OnTrigger()
	{
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (info.evaluationType == FrameData.EvaluationType.Playback && HasTriggered)
		{
			HasTriggered = false;
			if (LevelUtils.ChecKWorldValid(_world))
			{
				OnFinish();
			}
		}
	}

	protected virtual void OnFinish()
	{
	}
}
