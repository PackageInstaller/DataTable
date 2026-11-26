using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HatredData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__id;

	[ProtoMember(1, Name = "id")]
	public ulong id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "target_obj_ids")]
	public ulong[] targetObjIds { get; set; }

	[ProtoMember(3, Name = "player_obj_ids")]
	public uint[] playerObjIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(ulong id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		targetObjIds = null;
		playerObjIds = null;
	}
}
