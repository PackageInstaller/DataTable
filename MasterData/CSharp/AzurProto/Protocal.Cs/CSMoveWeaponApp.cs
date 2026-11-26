using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSMoveWeaponApp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroId;

	private uint? __pbn__appGuid;

	[ProtoMember(1, Name = "hero_id")]
	public ulong heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(2, Name = "app_guid")]
	public uint appGuid
	{
		get
		{
			return __pbn__appGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__appGuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroId(ulong heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
	}

	public void SetAppGuid(uint appGuid)
	{
		if (!ProtoPoolBase.CheckDefault(appGuid))
		{
			this.appGuid = appGuid;
		}
	}

	public bool ShouldSerializeAppGuid()
	{
		return __pbn__appGuid.HasValue;
	}

	public void ResetAppGuid()
	{
		__pbn__appGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		ResetAppGuid();
	}
}
