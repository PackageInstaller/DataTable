using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GMCommands : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "cmds")]
	public List<GMCommand> cmds { get; } = new List<GMCommand>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (GMCommand cmd in cmds)
		{
			if (cmd != null)
			{
				ProtoFactory.Recycle(cmd);
			}
		}
		cmds.Clear();
	}
}
