using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class MailAttachment : IMessage<MailAttachment>, IMessage, IEquatable<MailAttachment>, IDeepCloneable<MailAttachment>
{
	private static readonly MessageParser<MailAttachment> _parser = new MessageParser<MailAttachment>(() => new MailAttachment());

	private UnknownFieldSet _unknownFields;

	public const int DataFieldNumber = 1;

	private static readonly MapField<uint, uint>.Codec _map_data_codec = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 10u);

	private readonly MapField<uint, uint> data_ = new MapField<uint, uint>();

	public const int ExtraFieldNumber = 2;

	private static readonly MapField<uint, uint>.Codec _map_extra_codec = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> extra_ = new MapField<uint, uint>();

	public const int AttachStatusFieldNumber = 3;

	private uint attachStatus_;

	public const int AttachedMailIdFieldNumber = 4;

	private int attachedMailId_;

	[DebuggerNonUserCode]
	public static MessageParser<MailAttachment> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<uint, uint> Data => data_;

	[DebuggerNonUserCode]
	public MapField<uint, uint> Extra => extra_;

	[DebuggerNonUserCode]
	public uint AttachStatus
	{
		get
		{
			return attachStatus_;
		}
		set
		{
			attachStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttachedMailId
	{
		get
		{
			return attachedMailId_;
		}
		set
		{
			attachedMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailAttachment()
	{
	}

	[DebuggerNonUserCode]
	public MailAttachment(MailAttachment other)
		: this()
	{
		data_ = other.data_.Clone();
		extra_ = other.extra_.Clone();
		attachStatus_ = other.attachStatus_;
		attachedMailId_ = other.attachedMailId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailAttachment Clone()
	{
		return new MailAttachment(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailAttachment);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailAttachment other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Data.Equals(other.Data))
		{
			return false;
		}
		if (!Extra.Equals(other.Extra))
		{
			return false;
		}
		if (AttachStatus != other.AttachStatus)
		{
			return false;
		}
		if (AttachedMailId != other.AttachedMailId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Data.GetHashCode();
		num ^= Extra.GetHashCode();
		if (AttachStatus != 0)
		{
			num ^= AttachStatus.GetHashCode();
		}
		if (AttachedMailId != 0)
		{
			num ^= AttachedMailId.GetHashCode();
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
		data_.WriteTo(output, _map_data_codec);
		extra_.WriteTo(output, _map_extra_codec);
		if (AttachStatus != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(AttachStatus);
		}
		if (AttachedMailId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(AttachedMailId);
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
		num += data_.CalculateSize(_map_data_codec);
		num += extra_.CalculateSize(_map_extra_codec);
		if (AttachStatus != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AttachStatus);
		}
		if (AttachedMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttachedMailId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailAttachment other)
	{
		if (other != null)
		{
			data_.Add(other.data_);
			extra_.Add(other.extra_);
			if (other.AttachStatus != 0)
			{
				AttachStatus = other.AttachStatus;
			}
			if (other.AttachedMailId != 0)
			{
				AttachedMailId = other.AttachedMailId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				data_.AddEntriesFrom(input, _map_data_codec);
				break;
			case 18u:
				extra_.AddEntriesFrom(input, _map_extra_codec);
				break;
			case 24u:
				AttachStatus = input.ReadUInt32();
				break;
			case 32u:
				AttachedMailId = input.ReadInt32();
				break;
			}
		}
	}
}
