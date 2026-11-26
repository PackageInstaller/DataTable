using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class FileDescriptorProto : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__name;

	private string __pbn__package;

	private string __pbn__syntax;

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

	[ProtoMember(2, Name = "package")]
	[DefaultValue("")]
	public string package
	{
		get
		{
			return __pbn__package ?? "";
		}
		set
		{
			__pbn__package = value;
		}
	}

	[ProtoMember(3, Name = "dependency")]
	public List<string> dependencies { get; } = new List<string>();

	[ProtoMember(10, Name = "public_dependency")]
	public int[] publicDependencies { get; set; }

	[ProtoMember(11, Name = "weak_dependency")]
	public int[] weakDependencies { get; set; }

	[ProtoMember(4, Name = "message_type")]
	public List<DescriptorProto> messageTypes { get; } = new List<DescriptorProto>();

	[ProtoMember(5, Name = "enum_type")]
	public List<EnumDescriptorProto> enumTypes { get; } = new List<EnumDescriptorProto>();

	[ProtoMember(6, Name = "service")]
	public List<ServiceDescriptorProto> services { get; } = new List<ServiceDescriptorProto>();

	[ProtoMember(7, Name = "extension")]
	public List<FieldDescriptorProto> extensions { get; } = new List<FieldDescriptorProto>();

	[ProtoMember(8, Name = "options")]
	public FileOptions options { get; set; }

	[ProtoMember(9, Name = "source_code_info")]
	public SourceCodeInfo sourceCodeInfo { get; set; }

	[ProtoMember(12, Name = "syntax")]
	[DefaultValue("")]
	public string syntax
	{
		get
		{
			return __pbn__syntax ?? "";
		}
		set
		{
			__pbn__syntax = value;
		}
	}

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

	public void SetPackage(string package)
	{
		if (!ProtoPoolBase.CheckDefault(package))
		{
			this.package = package;
		}
	}

	public bool ShouldSerializePackage()
	{
		return __pbn__package != null;
	}

	public void ResetPackage()
	{
		__pbn__package = null;
	}

	public void SetSyntax(string syntax)
	{
		if (!ProtoPoolBase.CheckDefault(syntax))
		{
			this.syntax = syntax;
		}
	}

	public bool ShouldSerializeSyntax()
	{
		return __pbn__syntax != null;
	}

	public void ResetSyntax()
	{
		__pbn__syntax = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetName();
		ResetPackage();
		dependencies.Clear();
		publicDependencies = null;
		weakDependencies = null;
		foreach (DescriptorProto messageType in messageTypes)
		{
			if (messageType != null)
			{
				ProtoFactory.Recycle(messageType);
			}
		}
		messageTypes.Clear();
		foreach (EnumDescriptorProto enumType in enumTypes)
		{
			if (enumType != null)
			{
				ProtoFactory.Recycle(enumType);
			}
		}
		enumTypes.Clear();
		foreach (ServiceDescriptorProto service in services)
		{
			if (service != null)
			{
				ProtoFactory.Recycle(service);
			}
		}
		services.Clear();
		foreach (FieldDescriptorProto extension in extensions)
		{
			if (extension != null)
			{
				ProtoFactory.Recycle(extension);
			}
		}
		extensions.Clear();
		if (options != null)
		{
			ProtoFactory.Recycle(options);
			options = null;
		}
		if (sourceCodeInfo != null)
		{
			ProtoFactory.Recycle(sourceCodeInfo);
			sourceCodeInfo = null;
		}
		ResetSyntax();
	}
}
