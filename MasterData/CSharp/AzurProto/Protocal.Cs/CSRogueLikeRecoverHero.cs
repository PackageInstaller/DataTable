using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRogueLikeRecoverHero : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroGuid;

	[ProtoMember(1, Name = "hero_guid")]
	public ulong heroGuid
	{
		get
		{
			return __pbn__heroGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__heroGuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroGuid(ulong heroGuid)
	{
		if (!ProtoPoolBase.CheckDefault(heroGuid))
		{
			this.heroGuid = heroGuid;
		}
	}

	public bool ShouldSerializeHeroGuid()
	{
		return __pbn__heroGuid.HasValue;
	}

	public void ResetHeroGuid()
	{
		__pbn__heroGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroGuid();
	}
}
