using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeToMontageState : IClass
{
	public delegate bool ToEventDelegate(RuntimeToMontageState toState);

	private ToEventDelegate m_ToEvent;

	private static int count;

	public ClassHandler<RuntimeMontage> runtimeMontageHandler { get; private set; }

	public float dValue { get; private set; }

	public float offsetTime { get; private set; }

	public float transitionTime { get; private set; }

	public bool isNormalizedTime { get; private set; }

	public bool autoExit { get; private set; }

	public float exitTime { get; private set; }

	public float exitDuration { get; private set; }

	public bool hasValue => runtimeMontageHandler.IsValid();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public static RuntimeToMontageState New(ToEventDelegate toEvent)
	{
		RuntimeToMontageState runtimeToMontageState = ClassManager.Get<RuntimeToMontageState>();
		runtimeToMontageState.Initialize(toEvent);
		return runtimeToMontageState;
	}

	private void Initialize(ToEventDelegate toEvent)
	{
		m_ToEvent = toEvent;
	}

	public void SetValue(bool isNormalizedTime, RuntimeMontage toMontage, float dValue, float offsetTime, float transitionTime, bool autoExit, float exitTime, float exitDuration)
	{
		runtimeMontageHandler = new ClassHandler<RuntimeMontage>(toMontage);
		this.dValue = dValue;
		this.offsetTime = offsetTime;
		this.transitionTime = transitionTime;
		this.isNormalizedTime = isNormalizedTime;
		this.autoExit = autoExit;
		this.exitTime = exitTime;
		this.exitDuration = exitDuration;
	}

	public void SetToEvent(ToEventDelegate toEvent)
	{
		m_ToEvent = toEvent;
	}

	public bool Switch()
	{
		if (!runtimeMontageHandler.IsValid() || m_ToEvent == null)
		{
			return false;
		}
		if (m_ToEvent(this))
		{
			ClearValue();
			return true;
		}
		return false;
	}

	public void ClearValue()
	{
		runtimeMontageHandler = default;
		dValue = 0f;
		offsetTime = 0f;
		transitionTime = 0f;
		isNormalizedTime = false;
	}

	public void OnReset()
	{
		ClearValue();
	}
}
