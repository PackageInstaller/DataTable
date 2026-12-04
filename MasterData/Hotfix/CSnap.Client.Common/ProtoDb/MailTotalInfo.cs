using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class MailTotalInfo : IMessage<MailTotalInfo>, IMessage, IEquatable<MailTotalInfo>, IDeepCloneable<MailTotalInfo>
{
	private static readonly MessageParser<MailTotalInfo> _parser = new MessageParser<MailTotalInfo>(() => new MailTotalInfo());

	private UnknownFieldSet _unknownFields;

	public const int BaseFieldNumber = 1;

	private MailBaseInfo base_;

	public const int DetailFieldNumber = 2;

	private MailDetail detail_;

	[DebuggerNonUserCode]
	public static MessageParser<MailTotalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MailBaseInfo Base
	{
		get
		{
			return base_;
		}
		set
		{
			base_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailDetail Detail
	{
		get
		{
			return detail_;
		}
		set
		{
			detail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailTotalInfo()
	{
	}

	[DebuggerNonUserCode]
	public MailTotalInfo(MailTotalInfo other)
		: this()
	{
		base_ = ((other.base_ != null) ? other.base_.Clone() : null);
		detail_ = ((other.detail_ != null) ? other.detail_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailTotalInfo Clone()
	{
		return new MailTotalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailTotalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailTotalInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Base, other.Base))
		{
			return false;
		}
		if (!object.Equals(Detail, other.Detail))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (base_ != null)
		{
			num ^= Base.GetHashCode();
		}
		if (detail_ != null)
		{
			num ^= Detail.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (base_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Base);
		}
		if (detail_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Detail);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (base_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Base);
		}
		if (detail_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Detail);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailTotalInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.base_ != null)
		{
			if (base_ == null)
			{
				Base = new MailBaseInfo();
			}
			Base.MergeFrom(other.Base);
		}
		if (other.detail_ != null)
		{
			if (detail_ == null)
			{
				Detail = new MailDetail();
			}
			Detail.MergeFrom(other.Detail);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				if (base_ == null)
				{
					Base = new MailBaseInfo();
				}
				input.ReadMessage(Base);
				break;
			case 18u:
				if (detail_ == null)
				{
					Detail = new MailDetail();
				}
				input.ReadMessage(Detail);
				break;
			}
		}
	}
}
