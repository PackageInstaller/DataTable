using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattleLinkNodeData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private ulong? __pbn__targetUid;

	[ProtoMember(1, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "target_uid")]
	public ulong targetUid
	{
		get
		{
			return __pbn__targetUid.GetValueOrDefault();
		}
		set
		{
			__pbn__targetUid = value;
		}
	}

	[ProtoMember(3, Name = "pos")]
	public Position pos { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetTargetUid(ulong targetUid)
	{
		if (!ProtoPoolBase.CheckDefault(targetUid))
		{
			this.targetUid = targetUid;
		}
	}

	public bool ShouldSerializeTargetUid()
	{
		return __pbn__targetUid.HasValue;
	}

	public void ResetTargetUid()
	{
		__pbn__targetUid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetTargetUid();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
	}
}
