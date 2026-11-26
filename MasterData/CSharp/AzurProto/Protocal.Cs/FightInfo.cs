using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FightInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "entities")]
	public List<FightEntity> entities { get; } = new List<FightEntity>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (FightEntity entity in entities)
		{
			if (entity != null)
			{
				ProtoFactory.Recycle(entity);
			}
		}
		entities.Clear();
	}
}
