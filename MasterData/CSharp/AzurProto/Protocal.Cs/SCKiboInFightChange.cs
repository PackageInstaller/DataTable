using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboInFightChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "changes")]
	public List<KiboInFight> changes { get; } = new List<KiboInFight>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (KiboInFight change in changes)
		{
			if (change != null)
			{
				ProtoFactory.Recycle(change);
			}
		}
		changes.Clear();
	}
}
