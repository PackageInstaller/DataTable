using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MailAttachmentGetAck : IMessage<MailAttachmentGetAck>, IMessage, IEquatable<MailAttachmentGetAck>, IDeepCloneable<MailAttachmentGetAck>
{
	private static readonly MessageParser<MailAttachmentGetAck> _parser = new MessageParser<MailAttachmentGetAck>(() => new MailAttachmentGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstanceIdFieldNumber = 2;

	private ulong InstanceId_;

	public const int InfoFieldNumber = 3;

	private ProMailAttachmentInfo Info_;

	[DebuggerNonUserCode]
	public static MessageParser<MailAttachmentGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMailAttachmentInfo Info
	{
		get
		{
			return Info_;
		}
		set
		{
			Info_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailAttachmentGetAck()
	{
	}

	[DebuggerNonUserCode]
	public MailAttachmentGetAck(MailAttachmentGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		InstanceId_ = _1.InstanceId_;
		Info_ = ((_1.Info_ != null) ? _1.Info_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailAttachmentGetAck Clone()
	{
		return new MailAttachmentGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MailAttachmentGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailAttachmentGetAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(Info, _1.Info))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (Info_ != null)
		{
			num ^= Info.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(InstanceId);
		}
		if (Info_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Info);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (Info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Info);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailAttachmentGetAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.Info_ != null)
		{
			if (Info_ == null)
			{
				Info_ = new ProMailAttachmentInfo();
			}
			Info.MergeFrom(_1.Info);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				InstanceId = _1.ReadUInt64();
				break;
			case 26u:
				if (Info_ == null)
				{
					Info_ = new ProMailAttachmentInfo();
				}
				_1.ReadMessage(Info_);
				break;
			}
		}
	}
}
