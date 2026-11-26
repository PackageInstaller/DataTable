using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBattleEntitySyncInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "infos")]
	public List<BattleEntitySyncInfo> infos { get; } = new List<BattleEntitySyncInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (BattleEntitySyncInfo info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
	}
}
