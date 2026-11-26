using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSClientCond : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "cond_list")]
	public List<ClientCond> condLists { get; } = new List<ClientCond>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ClientCond condList in condLists)
		{
			if (condList != null)
			{
				ProtoFactory.Recycle(condList);
			}
		}
		condLists.Clear();
	}
}
