using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFightState : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "objs_state")]
	public List<FightStateInfo> objsStates { get; } = new List<FightStateInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (FightStateInfo objsState in objsStates)
		{
			if (objsState != null)
			{
				ProtoFactory.Recycle(objsState);
			}
		}
		objsStates.Clear();
	}
}
