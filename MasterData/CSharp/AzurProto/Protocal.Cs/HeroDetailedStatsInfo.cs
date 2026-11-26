using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HeroDetailedStatsInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "hero_info")]
	public EntityDetailedStatsInfo heroInfo { get; set; }

	[ProtoMember(2, Name = "kibo_info")]
	public EntityDetailedStatsInfo kiboInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (heroInfo != null)
		{
			ProtoFactory.Recycle(heroInfo);
			heroInfo = null;
		}
		if (kiboInfo != null)
		{
			ProtoFactory.Recycle(kiboInfo);
			kiboInfo = null;
		}
	}
}
