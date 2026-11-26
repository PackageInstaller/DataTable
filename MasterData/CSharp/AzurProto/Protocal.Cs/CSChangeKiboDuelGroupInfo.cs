using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChangeKiboDuelGroupInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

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

	[ProtoMember(4, Name = "group")]
	public PetDuelGroupInfo group { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		if (group != null)
		{
			ProtoFactory.Recycle(group);
			group = null;
		}
	}
}
