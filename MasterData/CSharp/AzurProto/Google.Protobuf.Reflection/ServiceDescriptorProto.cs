using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class ServiceDescriptorProto : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__name;

	[ProtoMember(1, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(2, Name = "method")]
	public List<MethodDescriptorProto> methods { get; } = new List<MethodDescriptorProto>();

	[ProtoMember(3, Name = "options")]
	public ServiceOptions options { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetName();
		foreach (MethodDescriptorProto method in methods)
		{
			if (method != null)
			{
				ProtoFactory.Recycle(method);
			}
		}
		methods.Clear();
		if (options != null)
		{
			ProtoFactory.Recycle(options);
			options = null;
		}
	}
}
