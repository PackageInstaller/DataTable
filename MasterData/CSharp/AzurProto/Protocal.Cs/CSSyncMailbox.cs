using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSyncMailbox : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__sinceVersion;

	private uint? __pbn__maxDeltas;

	[ProtoMember(1, Name = "since_version")]
	public ulong sinceVersion
	{
		get
		{
			return __pbn__sinceVersion.GetValueOrDefault();
		}
		set
		{
			__pbn__sinceVersion = value;
		}
	}

	[ProtoMember(2, Name = "max_deltas")]
	public uint maxDeltas
	{
		get
		{
			return __pbn__maxDeltas.GetValueOrDefault();
		}
		set
		{
			__pbn__maxDeltas = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSinceVersion(ulong sinceVersion)
	{
		if (!ProtoPoolBase.CheckDefault(sinceVersion))
		{
			this.sinceVersion = sinceVersion;
		}
	}

	public bool ShouldSerializeSinceVersion()
	{
		return __pbn__sinceVersion.HasValue;
	}

	public void ResetSinceVersion()
	{
		__pbn__sinceVersion = null;
	}

	public void SetMaxDeltas(uint maxDeltas)
	{
		if (!ProtoPoolBase.CheckDefault(maxDeltas))
		{
			this.maxDeltas = maxDeltas;
		}
	}

	public bool ShouldSerializeMaxDeltas()
	{
		return __pbn__maxDeltas.HasValue;
	}

	public void ResetMaxDeltas()
	{
		__pbn__maxDeltas = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSinceVersion();
		ResetMaxDeltas();
	}
}
