using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPamiMailSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "mail_tab")]
	public List<PamiMailTab> mailTabs { get; } = new List<PamiMailTab>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PamiMailTab mailTab in mailTabs)
		{
			if (mailTab != null)
			{
				ProtoFactory.Recycle(mailTab);
			}
		}
		mailTabs.Clear();
	}
}
