using CSnap.Core;

namespace CustomGamePlay;

public class AISense
{
	protected World AttachedWorld;

	public virtual AISenseNotifyType NotifyType { get; private set; } = AISenseNotifyType.OnPerceptionChange;

	public virtual bool NeedsForgettingNotification { get; set; } = true;

	public virtual PerceptionSourceType SourceType { get; protected set; }

	public NamedIDUint<AISenseIDCounter> SenseID { get; private set; }

	public float TimeUntilNextUpdate { get; protected set; }

	public bool UpdateOnlyOnPerceptionValueChange => NotifyType == AISenseNotifyType.OnPerceptionChange;

	protected AISense()
	{
		SenseID = new NamedIDUint<AISenseIDCounter>(GetType().Name);
		TimeUntilNextUpdate = 0f;
	}

	public void Init(World world)
	{
		AttachedWorld = world;
	}

	public virtual float OnUpdate(float deltaTime)
	{
		return float.MaxValue;
	}

	public virtual void UpdateCheck(float deltaTime)
	{
		if (TimeUntilNextUpdate <= 0f)
		{
			TimeUntilNextUpdate = OnUpdate(deltaTime);
		}
	}

	public virtual bool StepTime(float interval)
	{
		TimeUntilNextUpdate -= interval;
		return TimeUntilNextUpdate <= 0f;
	}

	public bool HasSense(AIPerceptionListenerComponent listenerComponent, PerceptionSourceType sourceType)
	{
		return (listenerComponent.SourceType & sourceType) == sourceType;
	}

	public AISenseConfig GetSenseConfig(AIPerceptionComponent perceptionComponent, PerceptionSourceType sourceType)
	{
		foreach (AISenseConfig item in perceptionComponent.SensesConfig)
		{
			if (item.SourceType == sourceType)
			{
				return item;
			}
		}
		return null;
	}

	public virtual void OnListenerRemoved(uint listenerId)
	{
	}

	public virtual void OnListenerAdded(uint listenerId)
	{
	}

	public virtual void PreExecute()
	{
	}

	public virtual void OnListenerUpdate(uint listenerId)
	{
	}

	public virtual void OnListenerForgetAll(uint listenerId)
	{
	}

	public virtual void OnListenerForgetSource(uint listenerId, FAISenseSourceId forgetSourceId)
	{
	}

	public virtual void RegisterSource(uint inEntityId = 0u)
	{
	}

	public virtual void UnregisterSource(uint inEntityId = 0u)
	{
	}

	public void RequestImmediateUpdate()
	{
		TimeUntilNextUpdate = 0f;
	}

	public virtual void Clear()
	{
		AttachedWorld = null;
	}

	protected virtual void SetStimulusThreatValue(ref AIStimulus stimulus)
	{
	}

	public virtual void DrawDebugForPerceptionListener(uint listenerID)
	{
	}
}
