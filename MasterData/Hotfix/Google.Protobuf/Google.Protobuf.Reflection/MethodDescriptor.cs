using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class MethodDescriptor : DescriptorBase
{
	private readonly MethodDescriptorProto proto;

	private readonly ServiceDescriptor service;

	private MessageDescriptor inputType;

	private MessageDescriptor outputType;

	public ServiceDescriptor Service => service;

	public MessageDescriptor InputType => inputType;

	public MessageDescriptor OutputType => outputType;

	public bool IsClientStreaming => proto.ClientStreaming;

	public bool IsServerStreaming => proto.ServerStreaming;

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions => new CustomOptions((IDictionary<int, IExtensionValue>)(object)Proto.Options?._extensions?.ValuesByNumber);

	internal MethodDescriptorProto Proto => proto;

	public override string Name => proto.Name;

	public MethodOptions GetOptions()
	{
		return Proto.Options?.Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<MethodOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<MethodOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}

	internal MethodDescriptor(MethodDescriptorProto proto, FileDescriptor file, ServiceDescriptor parent, int index)
		: base(file, String.Concat(parent.FullName, ".", proto.Name), index)
	{
		this.proto = proto;
		service = parent;
		file.DescriptorPool.AddSymbol(this);
	}

	public MethodDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	internal void CrossLink()
	{
		IDescriptor descriptor = File.DescriptorPool.LookupSymbol(Proto.InputType, this);
		if (!(descriptor is MessageDescriptor))
		{
			throw new DescriptorValidationException(this, String.Concat("\"", Proto.InputType, "\" is not a message type."));
		}
		inputType = (MessageDescriptor)descriptor;
		descriptor = File.DescriptorPool.LookupSymbol(Proto.OutputType, this);
		if (!(descriptor is MessageDescriptor))
		{
			throw new DescriptorValidationException(this, String.Concat("\"", Proto.OutputType, "\" is not a message type."));
		}
		outputType = (MessageDescriptor)descriptor;
	}
}
