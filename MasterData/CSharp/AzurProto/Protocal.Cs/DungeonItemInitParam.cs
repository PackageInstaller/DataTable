using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DungeonItemInitParam : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private DungeonItemType? __pbn__type;

	private uint? __pbn__configId;

	[ProtoMember(1, Name = "type")]
	[DefaultValue(DungeonItemType.DitInvalid)]
	public DungeonItemType type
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

	[ProtoMember(2, Name = "config_id")]
	public uint configId
	{
		get
		{
			return __pbn__configId.GetValueOrDefault();
		}
		set
		{
			__pbn__configId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(DungeonItemType type)
	{
		if (!ProtoPoolBase.CheckDefault(in type))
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

	public void SetConfigId(uint configId)
	{
		if (!ProtoPoolBase.CheckDefault(configId))
		{
			this.configId = configId;
		}
	}

	public bool ShouldSerializeConfigId()
	{
		return __pbn__configId.HasValue;
	}

	public void ResetConfigId()
	{
		__pbn__configId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetConfigId();
	}
}
