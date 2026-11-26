using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueLikeScore : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__scoreType;

	private uint? __pbn__scoreValue;

	[ProtoMember(1, Name = "score_type")]
	public uint scoreType
	{
		get
		{
			return __pbn__scoreType.GetValueOrDefault();
		}
		set
		{
			__pbn__scoreType = value;
		}
	}

	[ProtoMember(2, Name = "score_value")]
	public uint scoreValue
	{
		get
		{
			return __pbn__scoreValue.GetValueOrDefault();
		}
		set
		{
			__pbn__scoreValue = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetScoreType(uint scoreType)
	{
		if (!ProtoPoolBase.CheckDefault(scoreType))
		{
			this.scoreType = scoreType;
		}
	}

	public bool ShouldSerializeScoreType()
	{
		return __pbn__scoreType.HasValue;
	}

	public void ResetScoreType()
	{
		__pbn__scoreType = null;
	}

	public void SetScoreValue(uint scoreValue)
	{
		if (!ProtoPoolBase.CheckDefault(scoreValue))
		{
			this.scoreValue = scoreValue;
		}
	}

	public bool ShouldSerializeScoreValue()
	{
		return __pbn__scoreValue.HasValue;
	}

	public void ResetScoreValue()
	{
		__pbn__scoreValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetScoreType();
		ResetScoreValue();
	}
}
