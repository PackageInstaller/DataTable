using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DormHeroBackGround : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroId;

	private uint? __pbn__sceneid;

	private uint? __pbn__nightSceneid;

	private uint? __pbn__itemid;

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

	[ProtoMember(2, Name = "sceneid")]
	public uint sceneid
	{
		get
		{
			return __pbn__sceneid.GetValueOrDefault();
		}
		set
		{
			__pbn__sceneid = value;
		}
	}

	[ProtoMember(3, Name = "night_sceneid")]
	public uint nightSceneid
	{
		get
		{
			return __pbn__nightSceneid.GetValueOrDefault();
		}
		set
		{
			__pbn__nightSceneid = value;
		}
	}

	[ProtoMember(4, Name = "itemid")]
	public uint itemid
	{
		get
		{
			return __pbn__itemid.GetValueOrDefault();
		}
		set
		{
			__pbn__itemid = value;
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

	public void SetSceneid(uint sceneid)
	{
		if (!ProtoPoolBase.CheckDefault(sceneid))
		{
			this.sceneid = sceneid;
		}
	}

	public bool ShouldSerializeSceneid()
	{
		return __pbn__sceneid.HasValue;
	}

	public void ResetSceneid()
	{
		__pbn__sceneid = null;
	}

	public void SetNightSceneid(uint nightSceneid)
	{
		if (!ProtoPoolBase.CheckDefault(nightSceneid))
		{
			this.nightSceneid = nightSceneid;
		}
	}

	public bool ShouldSerializeNightSceneid()
	{
		return __pbn__nightSceneid.HasValue;
	}

	public void ResetNightSceneid()
	{
		__pbn__nightSceneid = null;
	}

	public void SetItemid(uint itemid)
	{
		if (!ProtoPoolBase.CheckDefault(itemid))
		{
			this.itemid = itemid;
		}
	}

	public bool ShouldSerializeItemid()
	{
		return __pbn__itemid.HasValue;
	}

	public void ResetItemid()
	{
		__pbn__itemid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		ResetSceneid();
		ResetNightSceneid();
		ResetItemid();
	}
}
