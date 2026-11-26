using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSQuickWear : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroGuid;

	private uint? __pbn__soulessenceGuid;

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

	[ProtoMember(2, Name = "soulessence_guid")]
	public uint soulessenceGuid
	{
		get
		{
			return __pbn__soulessenceGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__soulessenceGuid = value;
		}
	}

	[ProtoMember(3, Name = "ornament_guids")]
	public uint[] ornamentGuids { get; set; }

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

	public void SetSoulessenceGuid(uint soulessenceGuid)
	{
		if (!ProtoPoolBase.CheckDefault(soulessenceGuid))
		{
			this.soulessenceGuid = soulessenceGuid;
		}
	}

	public bool ShouldSerializeSoulessenceGuid()
	{
		return __pbn__soulessenceGuid.HasValue;
	}

	public void ResetSoulessenceGuid()
	{
		__pbn__soulessenceGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroGuid();
		ResetSoulessenceGuid();
		ornamentGuids = null;
	}
}
