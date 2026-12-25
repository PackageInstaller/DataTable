using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProcessingDelegateMissionCompletedNtf : IMessage<ProcessingDelegateMissionCompletedNtf>, IMessage, IEquatable<ProcessingDelegateMissionCompletedNtf>, IDeepCloneable<ProcessingDelegateMissionCompletedNtf>
{
	private static readonly MessageParser<ProcessingDelegateMissionCompletedNtf> _parser = new MessageParser<ProcessingDelegateMissionCompletedNtf>(() => new ProcessingDelegateMissionCompletedNtf());

	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int ConfigId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProcessingDelegateMissionCompletedNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ConfigId
	{
		get
		{
			return ConfigId_;
		}
		set
		{
			ConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProcessingDelegateMissionCompletedNtf()
	{
	}

	[DebuggerNonUserCode]
	public ProcessingDelegateMissionCompletedNtf(ProcessingDelegateMissionCompletedNtf p1)
		: this()
	{
		ConfigId_ = p1.ConfigId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProcessingDelegateMissionCompletedNtf Clone()
	{
		return new ProcessingDelegateMissionCompletedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProcessingDelegateMissionCompletedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProcessingDelegateMissionCompletedNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ConfigId != p1.ConfigId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (ConfigId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ConfigId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProcessingDelegateMissionCompletedNtf p1)
	{
		if (p1 != null)
		{
			if (p1.ConfigId != 0)
			{
				ConfigId = p1.ConfigId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ConfigId = p1.ReadInt32();
			}
		}
	}
}
