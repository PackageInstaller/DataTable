using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FightOrnamentSuitInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "attrs")]
	public FightAttr attrs { get; set; }

	[ProtoMember(2, Name = "skills")]
	public HeroSkillInfos skills { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (attrs != null)
		{
			ProtoFactory.Recycle(attrs);
			attrs = null;
		}
		if (skills != null)
		{
			ProtoFactory.Recycle(skills);
			skills = null;
		}
	}
}
