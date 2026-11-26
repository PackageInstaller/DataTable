using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HeroSkillInfos : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "skills")]
	public List<HeroSkillInfo> skills { get; } = new List<HeroSkillInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (HeroSkillInfo skill in skills)
		{
			if (skill != null)
			{
				ProtoFactory.Recycle(skill);
			}
		}
		skills.Clear();
	}
}
