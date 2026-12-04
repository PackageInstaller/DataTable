using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class MailBox : IMessage<MailBox>, IMessage, IEquatable<MailBox>, IDeepCloneable<MailBox>
{
	private static readonly MessageParser<MailBox> _parser = new MessageParser<MailBox>(() => new MailBox());

	private UnknownFieldSet _unknownFields;

	public const int SystemMailDataFieldNumber = 1;

	private static readonly MapField<ulong, MailDetail>.Codec _map_systemMailData_codec = new MapField<ulong, MailDetail>.Codec(FieldCodec.ForUInt64(8u), FieldCodec.ForMessage(18u, MailDetail.Parser), 10u);

	private readonly MapField<ulong, MailDetail> systemMailData_ = new MapField<ulong, MailDetail>();

	public const int UnionMailDataFieldNumber = 2;

	private static readonly MapField<ulong, MailDetail>.Codec _map_unionMailData_codec = new MapField<ulong, MailDetail>.Codec(FieldCodec.ForUInt64(8u), FieldCodec.ForMessage(18u, MailDetail.Parser), 18u);

	private readonly MapField<ulong, MailDetail> unionMailData_ = new MapField<ulong, MailDetail>();

	public const int OpseqFieldNumber = 3;

	private ulong opseq_;

	public const int RecentContactFieldNumber = 4;

	private static readonly MapField<ulong, long>.Codec _map_recentContact_codec = new MapField<ulong, long>.Codec(FieldCodec.ForUInt64(8u), FieldCodec.ForInt64(16u), 34u);

	private readonly MapField<ulong, long> recentContact_ = new MapField<ulong, long>();

	[DebuggerNonUserCode]
	public static MessageParser<MailBox> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<ulong, MailDetail> SystemMailData => systemMailData_;

	[DebuggerNonUserCode]
	public MapField<ulong, MailDetail> UnionMailData => unionMailData_;

	[DebuggerNonUserCode]
	public ulong Opseq
	{
		get
		{
			return opseq_;
		}
		set
		{
			opseq_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<ulong, long> RecentContact => recentContact_;

	[DebuggerNonUserCode]
	public MailBox()
	{
	}

	[DebuggerNonUserCode]
	public MailBox(MailBox other)
		: this()
	{
		systemMailData_ = other.systemMailData_.Clone();
		unionMailData_ = other.unionMailData_.Clone();
		opseq_ = other.opseq_;
		recentContact_ = other.recentContact_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailBox Clone()
	{
		return new MailBox(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailBox);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailBox other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!SystemMailData.Equals(other.SystemMailData))
		{
			return false;
		}
		if (!UnionMailData.Equals(other.UnionMailData))
		{
			return false;
		}
		if (Opseq != other.Opseq)
		{
			return false;
		}
		if (!RecentContact.Equals(other.RecentContact))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= SystemMailData.GetHashCode();
		num ^= UnionMailData.GetHashCode();
		if (Opseq != 0L)
		{
			num ^= Opseq.GetHashCode();
		}
		num ^= RecentContact.GetHashCode();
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
		systemMailData_.WriteTo(output, _map_systemMailData_codec);
		unionMailData_.WriteTo(output, _map_unionMailData_codec);
		if (Opseq != 0L)
		{
			output.WriteRawTag(24);
			output.WriteUInt64(Opseq);
		}
		recentContact_.WriteTo(output, _map_recentContact_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += systemMailData_.CalculateSize(_map_systemMailData_codec);
		num += unionMailData_.CalculateSize(_map_unionMailData_codec);
		if (Opseq != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Opseq);
		}
		num += recentContact_.CalculateSize(_map_recentContact_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailBox other)
	{
		if (other != null)
		{
			systemMailData_.Add(other.systemMailData_);
			unionMailData_.Add(other.unionMailData_);
			if (other.Opseq != 0L)
			{
				Opseq = other.Opseq;
			}
			recentContact_.Add(other.recentContact_);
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
				systemMailData_.AddEntriesFrom(input, _map_systemMailData_codec);
				break;
			case 18u:
				unionMailData_.AddEntriesFrom(input, _map_unionMailData_codec);
				break;
			case 24u:
				Opseq = input.ReadUInt64();
				break;
			case 34u:
				recentContact_.AddEntriesFrom(input, _map_recentContact_codec);
				break;
			}
		}
	}
}
