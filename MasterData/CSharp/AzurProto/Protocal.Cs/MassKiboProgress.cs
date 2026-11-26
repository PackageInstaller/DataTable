using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MassKiboProgress : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__caughtCount;

	private uint? __pbn__generatedCount;

	private ulong? __pbn__clientTargetId;

	[ProtoMember(1, Name = "caught_count")]
	public uint caughtCount
	{
		get
		{
			return __pbn__caughtCount.GetValueOrDefault();
		}
		set
		{
			__pbn__caughtCount = value;
		}
	}

	[ProtoMember(2, Name = "generated_count")]
	public uint generatedCount
	{
		get
		{
			return __pbn__generatedCount.GetValueOrDefault();
		}
		set
		{
			__pbn__generatedCount = value;
		}
	}

	[ProtoMember(3, Name = "client_target_id")]
	public ulong clientTargetId
	{
		get
		{
			return __pbn__clientTargetId.GetValueOrDefault();
		}
		set
		{
			__pbn__clientTargetId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCaughtCount(uint caughtCount)
	{
		if (!ProtoPoolBase.CheckDefault(caughtCount))
		{
			this.caughtCount = caughtCount;
		}
	}

	public bool ShouldSerializeCaughtCount()
	{
		return __pbn__caughtCount.HasValue;
	}

	public void ResetCaughtCount()
	{
		__pbn__caughtCount = null;
	}

	public void SetGeneratedCount(uint generatedCount)
	{
		if (!ProtoPoolBase.CheckDefault(generatedCount))
		{
			this.generatedCount = generatedCount;
		}
	}

	public bool ShouldSerializeGeneratedCount()
	{
		return __pbn__generatedCount.HasValue;
	}

	public void ResetGeneratedCount()
	{
		__pbn__generatedCount = null;
	}

	public void SetClientTargetId(ulong clientTargetId)
	{
		if (!ProtoPoolBase.CheckDefault(clientTargetId))
		{
			this.clientTargetId = clientTargetId;
		}
	}

	public bool ShouldSerializeClientTargetId()
	{
		return __pbn__clientTargetId.HasValue;
	}

	public void ResetClientTargetId()
	{
		__pbn__clientTargetId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCaughtCount();
		ResetGeneratedCount();
		ResetClientTargetId();
	}
}
