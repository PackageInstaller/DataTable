using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetGuildSimpleInfoAck : IMessage<GetGuildSimpleInfoAck>, IMessage, IEquatable<GetGuildSimpleInfoAck>, IDeepCloneable<GetGuildSimpleInfoAck>
{
	private static readonly MessageParser<GetGuildSimpleInfoAck> _parser = new MessageParser<GetGuildSimpleInfoAck>(() => new GetGuildSimpleInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GuildInfosFieldNumber = 2;

	private static readonly FieldCodec<ProGuildSimpleInfo> _repeated_GuildInfos_codec = FieldCodec.ForMessage(18u, ProGuildSimpleInfo.Parser);

	private readonly RepeatedField<ProGuildSimpleInfo> GuildInfos_ = new RepeatedField<ProGuildSimpleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GetGuildSimpleInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(97);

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
	public RepeatedField<ProGuildSimpleInfo> GuildInfos => GuildInfos_;

	[DebuggerNonUserCode]
	public GetGuildSimpleInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public GetGuildSimpleInfoAck(GetGuildSimpleInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GuildInfos_ = p1.GuildInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetGuildSimpleInfoAck Clone()
	{
		return new GetGuildSimpleInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetGuildSimpleInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetGuildSimpleInfoAck p1)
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
		if (!GuildInfos_.Equals(p1.GuildInfos_))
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
		num ^= GuildInfos_.GetHashCode();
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
		GuildInfos_.WriteTo(p1, _repeated_GuildInfos_codec);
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
		num += GuildInfos_.CalculateSize(_repeated_GuildInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetGuildSimpleInfoAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			GuildInfos_.Add(p1.GuildInfos_);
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
				GuildInfos_.AddEntriesFrom(p1, _repeated_GuildInfos_codec);
				break;
			}
		}
	}
}
