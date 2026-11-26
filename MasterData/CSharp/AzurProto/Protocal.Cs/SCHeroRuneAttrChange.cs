using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCHeroRuneAttrChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "atrrs")]
	public List<RuneAttrChange> atrrs { get; } = new List<RuneAttrChange>();

	[ProtoMember(2, Name = "skills")]
	public List<RuneSkillLevelChange> skills { get; } = new List<RuneSkillLevelChange>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RuneAttrChange atrr in atrrs)
		{
			if (atrr != null)
			{
				ProtoFactory.Recycle(atrr);
			}
		}
		atrrs.Clear();
		foreach (RuneSkillLevelChange skill in skills)
		{
			if (skill != null)
			{
				ProtoFactory.Recycle(skill);
			}
		}
		skills.Clear();
	}
}
