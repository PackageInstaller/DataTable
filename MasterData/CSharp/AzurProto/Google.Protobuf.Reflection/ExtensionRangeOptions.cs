using System.Collections.Generic;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class ExtensionRangeOptions : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(999, Name = "uninterpreted_option")]
	public List<UninterpretedOption> uninterpretedOptions { get; } = new List<UninterpretedOption>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (UninterpretedOption uninterpretedOption in uninterpretedOptions)
		{
			if (uninterpretedOption != null)
			{
				ProtoFactory.Recycle(uninterpretedOption);
			}
		}
		uninterpretedOptions.Clear();
	}
}
