using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboDuelArenaFirstConfirmInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "confirm_infos")]
	public List<KiboDuelArenaFirstConfirmInfo> confirmInfos { get; } = new List<KiboDuelArenaFirstConfirmInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (KiboDuelArenaFirstConfirmInfo confirmInfo in confirmInfos)
		{
			if (confirmInfo != null)
			{
				ProtoFactory.Recycle(confirmInfo);
			}
		}
		confirmInfos.Clear();
	}
}
