using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class MethodDescriptorProto : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__name;

	private string __pbn__inputType;

	private string __pbn__outputType;

	private bool? __pbn__clientStreaming;

	private bool? __pbn__serverStreaming;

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

	[ProtoMember(2, Name = "input_type")]
	[DefaultValue("")]
	public string inputType
	{
		get
		{
			return __pbn__inputType ?? "";
		}
		set
		{
			__pbn__inputType = value;
		}
	}

	[ProtoMember(3, Name = "output_type")]
	[DefaultValue("")]
	public string outputType
	{
		get
		{
			return __pbn__outputType ?? "";
		}
		set
		{
			__pbn__outputType = value;
		}
	}

	[ProtoMember(4, Name = "options")]
	public MethodOptions options { get; set; }

	[ProtoMember(5, Name = "client_streaming")]
	[DefaultValue(false)]
	public bool clientStreaming
	{
		get
		{
			return __pbn__clientStreaming == true;
		}
		set
		{
			__pbn__clientStreaming = value;
		}
	}

	[ProtoMember(6, Name = "server_streaming")]
	[DefaultValue(false)]
	public bool serverStreaming
	{
		get
		{
			return __pbn__serverStreaming == true;
		}
		set
		{
			__pbn__serverStreaming = value;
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

	public void SetInputType(string inputType)
	{
		if (!ProtoPoolBase.CheckDefault(inputType))
		{
			this.inputType = inputType;
		}
	}

	public bool ShouldSerializeInputType()
	{
		return __pbn__inputType != null;
	}

	public void ResetInputType()
	{
		__pbn__inputType = null;
	}

	public void SetOutputType(string outputType)
	{
		if (!ProtoPoolBase.CheckDefault(outputType))
		{
			this.outputType = outputType;
		}
	}

	public bool ShouldSerializeOutputType()
	{
		return __pbn__outputType != null;
	}

	public void ResetOutputType()
	{
		__pbn__outputType = null;
	}

	public void SetClientStreaming(bool clientStreaming)
	{
		if (!ProtoPoolBase.CheckDefault(clientStreaming))
		{
			this.clientStreaming = clientStreaming;
		}
	}

	public bool ShouldSerializeClientStreaming()
	{
		return __pbn__clientStreaming.HasValue;
	}

	public void ResetClientStreaming()
	{
		__pbn__clientStreaming = null;
	}

	public void SetServerStreaming(bool serverStreaming)
	{
		if (!ProtoPoolBase.CheckDefault(serverStreaming))
		{
			this.serverStreaming = serverStreaming;
		}
	}

	public bool ShouldSerializeServerStreaming()
	{
		return __pbn__serverStreaming.HasValue;
	}

	public void ResetServerStreaming()
	{
		__pbn__serverStreaming = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetName();
		ResetInputType();
		ResetOutputType();
		if (options != null)
		{
			ProtoFactory.Recycle(options);
			options = null;
		}
		ResetClientStreaming();
		ResetServerStreaming();
	}
}
