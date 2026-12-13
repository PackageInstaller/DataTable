using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildSearchAck : IMessage<GuildSearchAck>, IMessage, IEquatable<GuildSearchAck>, IDeepCloneable<GuildSearchAck>
{
	private static readonly MessageParser<GuildSearchAck> _parser = new MessageParser<GuildSearchAck>(() => new GuildSearchAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SearchTextFieldNumber = 2;

	private string SearchText_ = "";

	public const int GuildListFieldNumber = 3;

	private static readonly FieldCodec<ProGuildSummaryInfo> _repeated_GuildList_codec = FieldCodec.ForMessage(26u, ProGuildSummaryInfo.Parser);

	private readonly RepeatedField<ProGuildSummaryInfo> GuildList_ = new RepeatedField<ProGuildSummaryInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildSearchAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(34);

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
	public string SearchText
	{
		get
		{
			return SearchText_;
		}
		set
		{
			SearchText_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildSummaryInfo> GuildList => GuildList_;

	[DebuggerNonUserCode]
	public GuildSearchAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildSearchAck(GuildSearchAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SearchText_ = _1.SearchText_;
		GuildList_ = _1.GuildList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildSearchAck Clone()
	{
		return new GuildSearchAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildSearchAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildSearchAck _1)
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
		if (SearchText != _1.SearchText)
		{
			return false;
		}
		if (!GuildList_.Equals(_1.GuildList_))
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
		if (SearchText.Length != 0)
		{
			num ^= SearchText.GetHashCode();
		}
		num ^= GuildList_.GetHashCode();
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
		if (SearchText.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(SearchText);
		}
		GuildList_.WriteTo(_1, _repeated_GuildList_codec);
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
		if (SearchText.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SearchText);
		}
		num += GuildList_.CalculateSize(_repeated_GuildList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildSearchAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.SearchText.Length != 0)
			{
				SearchText = _1.SearchText;
			}
			GuildList_.Add(_1.GuildList_);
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
				SearchText = _1.ReadString();
				break;
			case 26u:
				GuildList_.AddEntriesFrom(_1, _repeated_GuildList_codec);
				break;
			}
		}
	}
}
