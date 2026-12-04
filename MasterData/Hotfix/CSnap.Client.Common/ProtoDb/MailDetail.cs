using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class MailDetail : IMessage<MailDetail>, IMessage, IEquatable<MailDetail>, IDeepCloneable<MailDetail>
{
	private static readonly MessageParser<MailDetail> _parser = new MessageParser<MailDetail>(() => new MailDetail());

	private UnknownFieldSet _unknownFields;

	public const int MailIdFieldNumber = 1;

	private ulong mailId_;

	public const int InfoFieldNumber = 2;

	private MailInfo info_;

	public const int AttFieldNumber = 3;

	private MailAttachment att_;

	public const int ContentParamFieldNumber = 4;

	private MailContentParam contentParam_;

	[DebuggerNonUserCode]
	public static MessageParser<MailDetail> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong MailId
	{
		get
		{
			return mailId_;
		}
		set
		{
			mailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailInfo Info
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
	public MailAttachment Att
	{
		get
		{
			return att_;
		}
		set
		{
			att_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailContentParam ContentParam
	{
		get
		{
			return contentParam_;
		}
		set
		{
			contentParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailDetail()
	{
	}

	[DebuggerNonUserCode]
	public MailDetail(MailDetail other)
		: this()
	{
		mailId_ = other.mailId_;
		info_ = ((other.info_ != null) ? other.info_.Clone() : null);
		att_ = ((other.att_ != null) ? other.att_.Clone() : null);
		contentParam_ = ((other.contentParam_ != null) ? other.contentParam_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailDetail Clone()
	{
		return new MailDetail(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailDetail);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailDetail other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MailId != other.MailId)
		{
			return false;
		}
		if (!object.Equals(Info, other.Info))
		{
			return false;
		}
		if (!object.Equals(Att, other.Att))
		{
			return false;
		}
		if (!object.Equals(ContentParam, other.ContentParam))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MailId != 0L)
		{
			num ^= MailId.GetHashCode();
		}
		if (info_ != null)
		{
			num ^= Info.GetHashCode();
		}
		if (att_ != null)
		{
			num ^= Att.GetHashCode();
		}
		if (contentParam_ != null)
		{
			num ^= ContentParam.GetHashCode();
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
		if (MailId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(MailId);
		}
		if (info_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Info);
		}
		if (att_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Att);
		}
		if (contentParam_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(ContentParam);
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
		if (MailId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MailId);
		}
		if (info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Info);
		}
		if (att_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Att);
		}
		if (contentParam_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ContentParam);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailDetail other)
	{
		if (other == null)
		{
			return;
		}
		if (other.MailId != 0L)
		{
			MailId = other.MailId;
		}
		if (other.info_ != null)
		{
			if (info_ == null)
			{
				Info = new MailInfo();
			}
			Info.MergeFrom(other.Info);
		}
		if (other.att_ != null)
		{
			if (att_ == null)
			{
				Att = new MailAttachment();
			}
			Att.MergeFrom(other.Att);
		}
		if (other.contentParam_ != null)
		{
			if (contentParam_ == null)
			{
				ContentParam = new MailContentParam();
			}
			ContentParam.MergeFrom(other.ContentParam);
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
			case 8u:
				MailId = input.ReadUInt64();
				break;
			case 18u:
				if (info_ == null)
				{
					Info = new MailInfo();
				}
				input.ReadMessage(Info);
				break;
			case 26u:
				if (att_ == null)
				{
					Att = new MailAttachment();
				}
				input.ReadMessage(Att);
				break;
			case 34u:
				if (contentParam_ == null)
				{
					ContentParam = new MailContentParam();
				}
				input.ReadMessage(ContentParam);
				break;
			}
		}
	}
}
