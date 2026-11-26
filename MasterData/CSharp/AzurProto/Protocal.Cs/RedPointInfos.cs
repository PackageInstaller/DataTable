using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RedPointInfos : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "redpoints")]
	public List<PlayerRedPointBase> redpoints { get; } = new List<PlayerRedPointBase>();

	[ProtoMember(2, Name = "dredpoints")]
	public List<PlayerRedPointBase> dredpoints { get; } = new List<PlayerRedPointBase>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PlayerRedPointBase redpoint in redpoints)
		{
			if (redpoint != null)
			{
				ProtoFactory.Recycle(redpoint);
			}
		}
		redpoints.Clear();
		foreach (PlayerRedPointBase dredpoint in dredpoints)
		{
			if (dredpoint != null)
			{
				ProtoFactory.Recycle(dredpoint);
			}
		}
		dredpoints.Clear();
	}
}
