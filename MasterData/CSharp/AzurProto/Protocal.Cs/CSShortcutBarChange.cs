using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSShortcutBarChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "shortcut_bar")]
	public List<ShortcutBar> shortcutBars { get; } = new List<ShortcutBar>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ShortcutBar shortcutBar in shortcutBars)
		{
			if (shortcutBar != null)
			{
				ProtoFactory.Recycle(shortcutBar);
			}
		}
		shortcutBars.Clear();
	}
}
