using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCActivityGet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "confs")]
	public List<ActivityConf> confs { get; } = new List<ActivityConf>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ActivityConf conf in confs)
		{
			if (conf != null)
			{
				ProtoFactory.Recycle(conf);
			}
		}
		confs.Clear();
	}
}
