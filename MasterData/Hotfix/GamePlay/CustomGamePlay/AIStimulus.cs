using CSnap.Math;

namespace CustomGamePlay;

public struct AIStimulus
{
	private float m_Age;

	public bool CloseSightTag;

	public int Flags;

	private float _InitThreatValue;

	public NamedIDUint<AISenseIDCounter> SenseID { get; set; }

	public float Age
	{
		get
		{
			if (!(Strength > 0f))
			{
				return NeverHappenedAge;
			}
			return m_Age;
		}
	}

	public float ExpirationAge { get; set; }

	public float Strength { get; set; }

	public float3 StimulusLocation { get; set; }

	public float3 ReceiverLocation { get; set; }

	public PerceptionSourceType SenseSourceType { get; set; }

	public bool NotifyOnlyValueChange { get; set; }

	public bool SuccessfullySensed { get; set; }

	public bool Expired { get; set; }

	public float NeverHappenedAge { get; private set; }

	public bool Initialized { get; private set; }

	public float ThreatValue
	{
		get
		{
			if (!(_InitThreatValue > 0f) || !(m_Age < NeverHappenedAge))
			{
				return 0f;
			}
			return _InitThreatValue * math.exp((0f - AIPerceptionUtility.ThreatDecayK) * m_Age);
		}
	}

	public bool IsValid
	{
		get
		{
			if (Initialized)
			{
				return Age < NeverHappenedAge;
			}
			return false;
		}
	}

	public bool ActiveAndSuccessfullySensed
	{
		get
		{
			if (SuccessfullySensed && !Expired)
			{
				return IsValid;
			}
			return false;
		}
	}

	public AIStimulus(AISense inSense, float inStrength, float3 inStimulusLocation, float3 inReceiverLocation, AIStimulusResult inResult = AIStimulusResult.Success, float inInitThreatValue = 0f, bool closeSightTag = false, int flags = 0)
	{
		NeverHappenedAge = float.MaxValue;
		SenseID = inSense.SenseID;
		SenseSourceType = inSense.SourceType;
		Strength = ((inResult == AIStimulusResult.Success) ? inStrength : (-1f));
		StimulusLocation = inStimulusLocation;
		ReceiverLocation = inReceiverLocation;
		SuccessfullySensed = inResult == AIStimulusResult.Success;
		CloseSightTag = closeSightTag;
		NotifyOnlyValueChange = inSense.UpdateOnlyOnPerceptionValueChange;
		Expired = false;
		ExpirationAge = NeverHappenedAge;
		m_Age = 0f;
		Initialized = true;
		_InitThreatValue = inInitThreatValue;
		Flags = flags;
	}

	public void SetThreatValue(float newThreatValue)
	{
		_InitThreatValue = newThreatValue;
	}

	public void SetExpirationAge(float inExpirationAge)
	{
		if (inExpirationAge <= 0f)
		{
			inExpirationAge = NeverHappenedAge;
		}
		ExpirationAge = inExpirationAge;
	}

	public void SetStimulusAge(float inAge, out AIStimulus result)
	{
		m_Age = inAge;
		result = this;
	}

	public void SetNotifyOnlyOnValueChange(bool inEnable, out AIStimulus result)
	{
		NotifyOnlyValueChange = inEnable;
		result = this;
	}

	public bool IsAgeExpiredAfterDuration(float afterDuration)
	{
		if (NeverHappenedAge - Age < 1E-05f)
		{
			return false;
		}
		return Age + afterDuration < ExpirationAge;
	}

	public bool StepAge(float duration)
	{
		m_Age += duration;
		return Age < ExpirationAge;
	}

	public void MarkNoLongerSensed()
	{
		SuccessfullySensed = false;
	}

	public void MarkExpired()
	{
		Expired = true;
		MarkNoLongerSensed();
	}
}
