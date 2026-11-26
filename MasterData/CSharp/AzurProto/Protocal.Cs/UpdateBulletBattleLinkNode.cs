using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class UpdateBulletBattleLinkNode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uid;

	private ulong? __pbn__bulletUid;

	private uint? __pbn__nodeId;

	[ProtoMember(1, Name = "uid")]
	public ulong uid
	{
		get
		{
			return __pbn__uid.GetValueOrDefault();
		}
		set
		{
			__pbn__uid = value;
		}
	}

	[ProtoMember(2, Name = "bullet_uid")]
	public ulong bulletUid
	{
		get
		{
			return __pbn__bulletUid.GetValueOrDefault();
		}
		set
		{
			__pbn__bulletUid = value;
		}
	}

	[ProtoMember(3, Name = "node_id")]
	public uint nodeId
	{
		get
		{
			return __pbn__nodeId.GetValueOrDefault();
		}
		set
		{
			__pbn__nodeId = value;
		}
	}

	[ProtoMember(4, Name = "data")]
	public BattleLinkNodeData data { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUid(ulong uid)
	{
		if (!ProtoPoolBase.CheckDefault(uid))
		{
			this.uid = uid;
		}
	}

	public bool ShouldSerializeUid()
	{
		return __pbn__uid.HasValue;
	}

	public void ResetUid()
	{
		__pbn__uid = null;
	}

	public void SetBulletUid(ulong bulletUid)
	{
		if (!ProtoPoolBase.CheckDefault(bulletUid))
		{
			this.bulletUid = bulletUid;
		}
	}

	public bool ShouldSerializeBulletUid()
	{
		return __pbn__bulletUid.HasValue;
	}

	public void ResetBulletUid()
	{
		__pbn__bulletUid = null;
	}

	public void SetNodeId(uint nodeId)
	{
		if (!ProtoPoolBase.CheckDefault(nodeId))
		{
			this.nodeId = nodeId;
		}
	}

	public bool ShouldSerializeNodeId()
	{
		return __pbn__nodeId.HasValue;
	}

	public void ResetNodeId()
	{
		__pbn__nodeId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUid();
		ResetBulletUid();
		ResetNodeId();
		if (data != null)
		{
			ProtoFactory.Recycle(data);
			data = null;
		}
	}
}
