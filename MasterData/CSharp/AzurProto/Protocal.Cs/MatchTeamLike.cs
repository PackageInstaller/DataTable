using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MatchTeamLike : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__from;

	private uint? __pbn__to;

	[ProtoMember(1, Name = "from")]
	public uint from
	{
		get
		{
			return __pbn__from.GetValueOrDefault();
		}
		set
		{
			__pbn__from = value;
		}
	}

	[ProtoMember(2, Name = "to")]
	public uint to
	{
		get
		{
			return __pbn__to.GetValueOrDefault();
		}
		set
		{
			__pbn__to = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFrom(uint from)
	{
		if (!ProtoPoolBase.CheckDefault(from))
		{
			this.from = from;
		}
	}

	public bool ShouldSerializeFrom()
	{
		return __pbn__from.HasValue;
	}

	public void ResetFrom()
	{
		__pbn__from = null;
	}

	public void SetTo(uint to)
	{
		if (!ProtoPoolBase.CheckDefault(to))
		{
			this.to = to;
		}
	}

	public bool ShouldSerializeTo()
	{
		return __pbn__to.HasValue;
	}

	public void ResetTo()
	{
		__pbn__to = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFrom();
		ResetTo();
	}
}
