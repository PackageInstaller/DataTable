using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCObjAppear : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__agentUid;

	private uint? __pbn__agentType;

	private uint? __pbn__lv;

	private bool? __pbn__isClientCreate;

	[ProtoMember(4, Name = "agent_uid")]
	public ulong agentUid
	{
		get
		{
			return __pbn__agentUid.GetValueOrDefault();
		}
		set
		{
			__pbn__agentUid = value;
		}
	}

	[ProtoMember(5, Name = "agent_type")]
	public uint agentType
	{
		get
		{
			return __pbn__agentType.GetValueOrDefault();
		}
		set
		{
			__pbn__agentType = value;
		}
	}

	[ProtoMember(6, Name = "obj")]
	public ObjAppearData obj { get; set; }

	[ProtoMember(7, Name = "player")]
	public MapViewOtherPlayerInfo player { get; set; }

	[ProtoMember(8, Name = "lv")]
	public uint lv
	{
		get
		{
			return __pbn__lv.GetValueOrDefault();
		}
		set
		{
			__pbn__lv = value;
		}
	}

	[ProtoMember(9, Name = "is_client_create")]
	public bool isClientCreate
	{
		get
		{
			return __pbn__isClientCreate == true;
		}
		set
		{
			__pbn__isClientCreate = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAgentUid(ulong agentUid)
	{
		if (!ProtoPoolBase.CheckDefault(agentUid))
		{
			this.agentUid = agentUid;
		}
	}

	public bool ShouldSerializeAgentUid()
	{
		return __pbn__agentUid.HasValue;
	}

	public void ResetAgentUid()
	{
		__pbn__agentUid = null;
	}

	public void SetAgentType(uint agentType)
	{
		if (!ProtoPoolBase.CheckDefault(agentType))
		{
			this.agentType = agentType;
		}
	}

	public bool ShouldSerializeAgentType()
	{
		return __pbn__agentType.HasValue;
	}

	public void ResetAgentType()
	{
		__pbn__agentType = null;
	}

	public void SetLv(uint lv)
	{
		if (!ProtoPoolBase.CheckDefault(lv))
		{
			this.lv = lv;
		}
	}

	public bool ShouldSerializeLv()
	{
		return __pbn__lv.HasValue;
	}

	public void ResetLv()
	{
		__pbn__lv = null;
	}

	public void SetIsClientCreate(bool isClientCreate)
	{
		if (!ProtoPoolBase.CheckDefault(isClientCreate))
		{
			this.isClientCreate = isClientCreate;
		}
	}

	public bool ShouldSerializeIsClientCreate()
	{
		return __pbn__isClientCreate.HasValue;
	}

	public void ResetIsClientCreate()
	{
		__pbn__isClientCreate = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAgentUid();
		ResetAgentType();
		if (obj != null)
		{
			ProtoFactory.Recycle(obj);
			obj = null;
		}
		if (player != null)
		{
			ProtoFactory.Recycle(player);
			player = null;
		}
		ResetLv();
		ResetIsClientCreate();
	}
}
