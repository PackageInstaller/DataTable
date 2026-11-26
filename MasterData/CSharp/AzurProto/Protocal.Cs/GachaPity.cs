using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GachaPity : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pityId;

	private uint? __pbn__pityCount;

	private bool? __pbn__isCompleted;

	[ProtoMember(1, Name = "pity_id")]
	public uint pityId
	{
		get
		{
			return __pbn__pityId.GetValueOrDefault();
		}
		set
		{
			__pbn__pityId = value;
		}
	}

	[ProtoMember(2, Name = "pity_count")]
	public uint pityCount
	{
		get
		{
			return __pbn__pityCount.GetValueOrDefault();
		}
		set
		{
			__pbn__pityCount = value;
		}
	}

	[ProtoMember(3, Name = "is_completed")]
	public bool isCompleted
	{
		get
		{
			return __pbn__isCompleted == true;
		}
		set
		{
			__pbn__isCompleted = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPityId(uint pityId)
	{
		if (!ProtoPoolBase.CheckDefault(pityId))
		{
			this.pityId = pityId;
		}
	}

	public bool ShouldSerializePityId()
	{
		return __pbn__pityId.HasValue;
	}

	public void ResetPityId()
	{
		__pbn__pityId = null;
	}

	public void SetPityCount(uint pityCount)
	{
		if (!ProtoPoolBase.CheckDefault(pityCount))
		{
			this.pityCount = pityCount;
		}
	}

	public bool ShouldSerializePityCount()
	{
		return __pbn__pityCount.HasValue;
	}

	public void ResetPityCount()
	{
		__pbn__pityCount = null;
	}

	public void SetIsCompleted(bool isCompleted)
	{
		if (!ProtoPoolBase.CheckDefault(isCompleted))
		{
			this.isCompleted = isCompleted;
		}
	}

	public bool ShouldSerializeIsCompleted()
	{
		return __pbn__isCompleted.HasValue;
	}

	public void ResetIsCompleted()
	{
		__pbn__isCompleted = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPityId();
		ResetPityCount();
		ResetIsCompleted();
	}
}
