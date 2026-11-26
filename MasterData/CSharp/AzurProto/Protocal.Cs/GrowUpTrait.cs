using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpTrait : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__traitId;

	[ProtoMember(1, Name = "trait_id")]
	public uint traitId
	{
		get
		{
			return __pbn__traitId.GetValueOrDefault();
		}
		set
		{
			__pbn__traitId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTraitId(uint traitId)
	{
		if (!ProtoPoolBase.CheckDefault(traitId))
		{
			this.traitId = traitId;
		}
	}

	public bool ShouldSerializeTraitId()
	{
		return __pbn__traitId.HasValue;
	}

	public void ResetTraitId()
	{
		__pbn__traitId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTraitId();
	}
}
