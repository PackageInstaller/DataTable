using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RelativeRotation : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private float? __pbn__pitchDegree;

	private float? __pbn__yawDegree;

	private float? __pbn__rollDegree;

	[ProtoMember(1, Name = "pitch_degree")]
	public float pitchDegree
	{
		get
		{
			return __pbn__pitchDegree.GetValueOrDefault();
		}
		set
		{
			__pbn__pitchDegree = value;
		}
	}

	[ProtoMember(2, Name = "yaw_degree")]
	public float yawDegree
	{
		get
		{
			return __pbn__yawDegree.GetValueOrDefault();
		}
		set
		{
			__pbn__yawDegree = value;
		}
	}

	[ProtoMember(3, Name = "roll_degree")]
	public float rollDegree
	{
		get
		{
			return __pbn__rollDegree.GetValueOrDefault();
		}
		set
		{
			__pbn__rollDegree = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPitchDegree(float pitchDegree)
	{
		if (!ProtoPoolBase.CheckDefault(pitchDegree))
		{
			this.pitchDegree = pitchDegree;
		}
	}

	public bool ShouldSerializePitchDegree()
	{
		return __pbn__pitchDegree.HasValue;
	}

	public void ResetPitchDegree()
	{
		__pbn__pitchDegree = null;
	}

	public void SetYawDegree(float yawDegree)
	{
		if (!ProtoPoolBase.CheckDefault(yawDegree))
		{
			this.yawDegree = yawDegree;
		}
	}

	public bool ShouldSerializeYawDegree()
	{
		return __pbn__yawDegree.HasValue;
	}

	public void ResetYawDegree()
	{
		__pbn__yawDegree = null;
	}

	public void SetRollDegree(float rollDegree)
	{
		if (!ProtoPoolBase.CheckDefault(rollDegree))
		{
			this.rollDegree = rollDegree;
		}
	}

	public bool ShouldSerializeRollDegree()
	{
		return __pbn__rollDegree.HasValue;
	}

	public void ResetRollDegree()
	{
		__pbn__rollDegree = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPitchDegree();
		ResetYawDegree();
		ResetRollDegree();
	}
}
