using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlayerCustomData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__name;

	[ProtoMember(1, Name = "name")]
	public byte[] name
	{
		get
		{
			return __pbn__name;
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(2, Name = "wardrobe_info")]
	public WardrobeInfo wardrobeInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetName(byte[] name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetName();
		if (wardrobeInfo != null)
		{
			ProtoFactory.Recycle(wardrobeInfo);
			wardrobeInfo = null;
		}
	}
}
