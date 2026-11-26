using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GMCommand : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__command;

	[ProtoMember(1, Name = "command")]
	public byte[] command
	{
		get
		{
			return __pbn__command;
		}
		set
		{
			__pbn__command = value;
		}
	}

	[ProtoMember(2, Name = "args")]
	public List<byte[]> args { get; } = new List<byte[]>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCommand(byte[] command)
	{
		if (!ProtoPoolBase.CheckDefault(command))
		{
			this.command = command;
		}
	}

	public bool ShouldSerializeCommand()
	{
		return __pbn__command != null;
	}

	public void ResetCommand()
	{
		__pbn__command = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCommand();
		args.Clear();
	}
}
