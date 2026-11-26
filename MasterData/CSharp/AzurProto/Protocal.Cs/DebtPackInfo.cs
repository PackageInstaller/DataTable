using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DebtPackInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "debt_list")]
	public List<DebtInfo> debtLists { get; } = new List<DebtInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (DebtInfo debtList in debtLists)
		{
			if (debtList != null)
			{
				ProtoFactory.Recycle(debtList);
			}
		}
		debtLists.Clear();
	}
}
