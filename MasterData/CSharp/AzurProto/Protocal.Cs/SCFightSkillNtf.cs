using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFightSkillNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "skills")]
	public List<SkillCD> skills { get; } = new List<SkillCD>();

	[ProtoMember(2, Name = "buffs")]
	public List<BuffInfo> buffs { get; } = new List<BuffInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SkillCD skill in skills)
		{
			if (skill != null)
			{
				ProtoFactory.Recycle(skill);
			}
		}
		skills.Clear();
		foreach (BuffInfo buff in buffs)
		{
			if (buff != null)
			{
				ProtoFactory.Recycle(buff);
			}
		}
		buffs.Clear();
	}
}
