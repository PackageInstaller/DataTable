using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSDungeonBuffExtendNotify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__extendSeconds;

	private uint? __pbn__change;

	[ProtoMember(1, Name = "extend_seconds")]
	public uint extendSeconds
	{
		get
		{
			return __pbn__extendSeconds.GetValueOrDefault();
		}
		set
		{
			__pbn__extendSeconds = value;
		}
	}

	[ProtoMember(2, Name = "change")]
	public uint change
	{
		get
		{
			return __pbn__change.GetValueOrDefault();
		}
		set
		{
			__pbn__change = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetExtendSeconds(uint extendSeconds)
	{
		if (!ProtoPoolBase.CheckDefault(extendSeconds))
		{
			this.extendSeconds = extendSeconds;
		}
	}

	public bool ShouldSerializeExtendSeconds()
	{
		return __pbn__extendSeconds.HasValue;
	}

	public void ResetExtendSeconds()
	{
		__pbn__extendSeconds = null;
	}

	public void SetChange(uint change)
	{
		if (!ProtoPoolBase.CheckDefault(change))
		{
			this.change = change;
		}
	}

	public bool ShouldSerializeChange()
	{
		return __pbn__change.HasValue;
	}

	public void ResetChange()
	{
		__pbn__change = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetExtendSeconds();
		ResetChange();
	}
}
