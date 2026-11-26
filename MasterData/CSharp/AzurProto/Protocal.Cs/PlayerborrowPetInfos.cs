using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerborrowPetInfos : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "borrow_infos")]
	public List<BorrowPetInfo> borrowInfos { get; } = new List<BorrowPetInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (BorrowPetInfo borrowInfo in borrowInfos)
		{
			if (borrowInfo != null)
			{
				ProtoFactory.Recycle(borrowInfo);
			}
		}
		borrowInfos.Clear();
	}
}
