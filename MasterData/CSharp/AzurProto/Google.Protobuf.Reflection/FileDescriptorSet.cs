using System.Collections.Generic;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class FileDescriptorSet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "file")]
	public List<FileDescriptorProto> files { get; } = new List<FileDescriptorProto>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (FileDescriptorProto file in files)
		{
			if (file != null)
			{
				ProtoFactory.Recycle(file);
			}
		}
		files.Clear();
	}
}
