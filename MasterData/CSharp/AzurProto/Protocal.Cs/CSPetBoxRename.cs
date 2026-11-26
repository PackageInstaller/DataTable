using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPetBoxRename : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__boxName;

	private uint? __pbn__boxId;

	[ProtoMember(1, Name = "box_name")]
	public byte[] boxName
	{
		get
		{
			return __pbn__boxName;
		}
		set
		{
			__pbn__boxName = value;
		}
	}

	[ProtoMember(2, Name = "box_id")]
	public uint boxId
	{
		get
		{
			return __pbn__boxId.GetValueOrDefault();
		}
		set
		{
			__pbn__boxId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBoxName(byte[] boxName)
	{
		if (!ProtoPoolBase.CheckDefault(boxName))
		{
			this.boxName = boxName;
		}
	}

	public bool ShouldSerializeBoxName()
	{
		return __pbn__boxName != null;
	}

	public void ResetBoxName()
	{
		__pbn__boxName = null;
	}

	public void SetBoxId(uint boxId)
	{
		if (!ProtoPoolBase.CheckDefault(boxId))
		{
			this.boxId = boxId;
		}
	}

	public bool ShouldSerializeBoxId()
	{
		return __pbn__boxId.HasValue;
	}

	public void ResetBoxId()
	{
		__pbn__boxId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBoxName();
		ResetBoxId();
	}
}
