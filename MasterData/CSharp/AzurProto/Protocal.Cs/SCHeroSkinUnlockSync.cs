using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCHeroSkinUnlockSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__skinId;

	[ProtoMember(1, Name = "skin_id")]
	public uint skinId
	{
		get
		{
			return __pbn__skinId.GetValueOrDefault();
		}
		set
		{
			__pbn__skinId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSkinId(uint skinId)
	{
		if (!ProtoPoolBase.CheckDefault(skinId))
		{
			this.skinId = skinId;
		}
	}

	public bool ShouldSerializeSkinId()
	{
		return __pbn__skinId.HasValue;
	}

	public void ResetSkinId()
	{
		__pbn__skinId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSkinId();
	}
}
