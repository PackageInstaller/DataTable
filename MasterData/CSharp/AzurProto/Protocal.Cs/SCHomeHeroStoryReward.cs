using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCHomeHeroStoryReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__favorability;

	[ProtoMember(1, Name = "storys")]
	public HomeHeroStoryInfo storys { get; set; }

	[ProtoMember(2, Name = "favorability")]
	public uint favorability
	{
		get
		{
			return __pbn__favorability.GetValueOrDefault();
		}
		set
		{
			__pbn__favorability = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFavorability(uint favorability)
	{
		if (!ProtoPoolBase.CheckDefault(favorability))
		{
			this.favorability = favorability;
		}
	}

	public bool ShouldSerializeFavorability()
	{
		return __pbn__favorability.HasValue;
	}

	public void ResetFavorability()
	{
		__pbn__favorability = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (storys != null)
		{
			ProtoFactory.Recycle(storys);
			storys = null;
		}
		ResetFavorability();
	}
}
