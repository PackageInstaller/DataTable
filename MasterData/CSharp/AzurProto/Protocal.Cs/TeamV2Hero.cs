using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2Hero : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__heroId;

	private uint? __pbn__heroLevel;

	private uint? __pbn__heroSkinId;

	[ProtoMember(1, Name = "hero_id")]
	public uint heroId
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

	[ProtoMember(2, Name = "pet")]
	public TeamV2Pet pet { get; set; }

	[ProtoMember(3, Name = "hero_level")]
	public uint heroLevel
	{
		get
		{
			return __pbn__heroLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__heroLevel = value;
		}
	}

	[ProtoMember(4, Name = "hero_skin_id")]
	public uint heroSkinId
	{
		get
		{
			return __pbn__heroSkinId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroSkinId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroId(uint heroId)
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

	public void SetHeroLevel(uint heroLevel)
	{
		if (!ProtoPoolBase.CheckDefault(heroLevel))
		{
			this.heroLevel = heroLevel;
		}
	}

	public bool ShouldSerializeHeroLevel()
	{
		return __pbn__heroLevel.HasValue;
	}

	public void ResetHeroLevel()
	{
		__pbn__heroLevel = null;
	}

	public void SetHeroSkinId(uint heroSkinId)
	{
		if (!ProtoPoolBase.CheckDefault(heroSkinId))
		{
			this.heroSkinId = heroSkinId;
		}
	}

	public bool ShouldSerializeHeroSkinId()
	{
		return __pbn__heroSkinId.HasValue;
	}

	public void ResetHeroSkinId()
	{
		__pbn__heroSkinId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		if (pet != null)
		{
			ProtoFactory.Recycle(pet);
			pet = null;
		}
		ResetHeroLevel();
		ResetHeroSkinId();
	}
}
