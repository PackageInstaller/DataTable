using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerDmgInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "info")]
	public List<PlayerDmgInfo> infoes { get; } = new List<PlayerDmgInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PlayerDmgInfo info in infoes)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infoes.Clear();
	}
}
