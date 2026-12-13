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
	public GetGuildSimpleInfoAck(GetGuildSimpleInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GuildInfos_ = _1.GuildInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetGuildSimpleInfoAck Clone()
	{
		return new GetGuildSimpleInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetGuildSimpleInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetGuildSimpleInfoAck _1)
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
		if (!GuildInfos_.Equals(_1.GuildInfos_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		GuildInfos_.WriteTo(_1, _repeated_GuildInfos_codec);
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
		num += GuildInfos_.CalculateSize(_repeated_GuildInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetGuildSimpleInfoAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			GuildInfos_.Add(_1.GuildInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 18u:
				GuildInfos_.AddEntriesFrom(_1, _repeated_GuildInfos_codec);
				break;
			}
		}
	}
}
