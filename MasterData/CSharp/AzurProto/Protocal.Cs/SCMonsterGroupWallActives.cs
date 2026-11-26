using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCMonsterGroupWallActives : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "wall")]
	public List<MonsterGrorpWallActive> walls { get; } = new List<MonsterGrorpWallActive>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (MonsterGrorpWallActive wall in walls)
		{
			if (wall != null)
			{
				ProtoFactory.Recycle(wall);
			}
		}
		walls.Clear();
	}
}
