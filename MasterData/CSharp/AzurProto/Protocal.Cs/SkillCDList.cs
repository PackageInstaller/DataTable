using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SkillCDList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "cds")]
	public List<SkillCD> cds { get; } = new List<SkillCD>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SkillCD cd in cds)
		{
			if (cd != null)
			{
				ProtoFactory.Recycle(cd);
			}
		}
		cds.Clear();
	}
}
