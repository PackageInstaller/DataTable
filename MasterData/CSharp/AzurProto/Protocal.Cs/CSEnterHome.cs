using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSEnterHome : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__creatorId;

	[ProtoMember(1, Name = "creator_id")]
	public uint creatorId
	{
		get
		{
			return __pbn__creatorId.GetValueOrDefault();
		}
		set
		{
			__pbn__creatorId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCreatorId(uint creatorId)
	{
		if (!ProtoPoolBase.CheckDefault(creatorId))
		{
			this.creatorId = creatorId;
		}
	}

	public bool ShouldSerializeCreatorId()
	{
		return __pbn__creatorId.HasValue;
	}

	public void ResetCreatorId()
	{
		__pbn__creatorId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCreatorId();
	}
}
