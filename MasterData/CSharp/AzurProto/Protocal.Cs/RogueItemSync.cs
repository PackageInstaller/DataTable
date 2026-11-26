using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueItemSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "dragon_data")]
	public List<RogueDragonData> dragonDatas { get; } = new List<RogueDragonData>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RogueDragonData dragonData in dragonDatas)
		{
			if (dragonData != null)
			{
				ProtoFactory.Recycle(dragonData);
			}
		}
		dragonDatas.Clear();
	}
}
