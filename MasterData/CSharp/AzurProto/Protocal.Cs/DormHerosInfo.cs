using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DormHerosInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroId;

	private uint? __pbn__dormIndex;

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

	[ProtoMember(2, Name = "dorm_index")]
	public uint dormIndex
	{
		get
		{
			return __pbn__dormIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__dormIndex = value;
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

	public void SetDormIndex(uint dormIndex)
	{
		if (!ProtoPoolBase.CheckDefault(dormIndex))
		{
			this.dormIndex = dormIndex;
		}
	}

	public bool ShouldSerializeDormIndex()
	{
		return __pbn__dormIndex.HasValue;
	}

	public void ResetDormIndex()
	{
		__pbn__dormIndex = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		ResetDormIndex();
	}
}
