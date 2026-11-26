using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSBlackboardUpdate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "infos")]
	public List<BlackboardUpdate> infos { get; } = new List<BlackboardUpdate>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (BlackboardUpdate info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
	}
}
