using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class OperationActivityUpdateNtf : IMessage<OperationActivityUpdateNtf>, IMessage, IEquatable<OperationActivityUpdateNtf>, IDeepCloneable<OperationActivityUpdateNtf>
{
	private static readonly MessageParser<OperationActivityUpdateNtf> _parser = new MessageParser<OperationActivityUpdateNtf>(() => new OperationActivityUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int infoFieldNumber = 1;

	private ProOperationalActivityBasInfo info_;

	[DebuggerNonUserCode]
	public static MessageParser<OperationActivityUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProOperationalActivityBasInfo info
	{
		get
		{
			return info_;
		}
		set
		{
			info_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OperationActivityUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public OperationActivityUpdateNtf(OperationActivityUpdateNtf p1)
		: this()
	{
		info_ = ((p1.info_ != null) ? p1.info_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OperationActivityUpdateNtf Clone()
	{
		return new OperationActivityUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as OperationActivityUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(OperationActivityUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(info, p1.info))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (info_ != null)
		{
			num ^= info.GetHashCode();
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
		if (info_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(info);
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
		if (info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(info);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OperationActivityUpdateNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.info_ != null)
		{
			if (info_ == null)
			{
				info_ = new ProOperationalActivityBasInfo();
			}
			info.MergeFrom(p1.info);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (info_ == null)
			{
				info_ = new ProOperationalActivityBasInfo();
			}
			p1.ReadMessage(info_);
		}
	}
}
