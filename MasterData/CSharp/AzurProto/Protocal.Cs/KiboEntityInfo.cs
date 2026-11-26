using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboEntityInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__entityId;

	private int? __pbn__confId;

	[ProtoMember(1, Name = "entity_id")]
	public ulong entityId
	{
		get
		{
			return __pbn__entityId.GetValueOrDefault();
		}
		set
		{
			__pbn__entityId = value;
		}
	}

	[ProtoMember(2, Name = "conf_id")]
	public int confId
	{
		get
		{
			return __pbn__confId.GetValueOrDefault();
		}
		set
		{
			__pbn__confId = value;
		}
	}

	[ProtoMember(3, Name = "transform")]
	public EntityTransform transform { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEntityId(ulong entityId)
	{
		if (!ProtoPoolBase.CheckDefault(entityId))
		{
			this.entityId = entityId;
		}
	}

	public bool ShouldSerializeEntityId()
	{
		return __pbn__entityId.HasValue;
	}

	public void ResetEntityId()
	{
		__pbn__entityId = null;
	}

	public void SetConfId(int confId)
	{
		if (!ProtoPoolBase.CheckDefault(confId))
		{
			this.confId = confId;
		}
	}

	public bool ShouldSerializeConfId()
	{
		return __pbn__confId.HasValue;
	}

	public void ResetConfId()
	{
		__pbn__confId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEntityId();
		ResetConfId();
		if (transform != null)
		{
			ProtoFactory.Recycle(transform);
			transform = null;
		}
	}
}
