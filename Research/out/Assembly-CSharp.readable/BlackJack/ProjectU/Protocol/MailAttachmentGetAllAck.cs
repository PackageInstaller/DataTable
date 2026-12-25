using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MailAttachmentGetAllAck : IMessage<MailAttachmentGetAllAck>, IMessage, IEquatable<MailAttachmentGetAllAck>, IDeepCloneable<MailAttachmentGetAllAck>
{
	private static readonly MessageParser<MailAttachmentGetAllAck> _parser = new MessageParser<MailAttachmentGetAllAck>(() => new MailAttachmentGetAllAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InfosFieldNumber = 2;

	private static readonly FieldCodec<ProMailAttachmentInfo> _repeated_Infos_codec = FieldCodec.ForMessage(18u, ProMailAttachmentInfo.Parser);

	private readonly RepeatedField<ProMailAttachmentInfo> Infos_ = new RepeatedField<ProMailAttachmentInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<MailAttachmentGetAllAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(9);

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
	public RepeatedField<ProMailAttachmentInfo> Infos => Infos_;

	[DebuggerNonUserCode]
	public MailAttachmentGetAllAck()
	{
	}

	[DebuggerNonUserCode]
	public MailAttachmentGetAllAck(MailAttachmentGetAllAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Infos_ = p1.Infos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailAttachmentGetAllAck Clone()
	{
		return new MailAttachmentGetAllAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MailAttachmentGetAllAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailAttachmentGetAllAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!Infos_.Equals(p1.Infos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= Infos_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		Infos_.WriteTo(p1, _repeated_Infos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		num += Infos_.CalculateSize(_repeated_Infos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailAttachmentGetAllAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			Infos_.Add(p1.Infos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				Infos_.AddEntriesFrom(p1, _repeated_Infos_codec);
				break;
			}
		}
	}
}
