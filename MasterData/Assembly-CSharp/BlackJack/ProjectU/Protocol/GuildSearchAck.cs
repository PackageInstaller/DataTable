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
	public GuildSearchAck(GuildSearchAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SearchText_ = p1.SearchText_;
		GuildList_ = p1.GuildList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildSearchAck Clone()
	{
		return new GuildSearchAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildSearchAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildSearchAck p1)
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
		if (SearchText != p1.SearchText)
		{
			return false;
		}
		if (!GuildList_.Equals(p1.GuildList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (SearchText.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(SearchText);
		}
		GuildList_.WriteTo(p1, _repeated_GuildList_codec);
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
	public void MergeFrom(GuildSearchAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.SearchText.Length != 0)
			{
				SearchText = p1.SearchText;
			}
			GuildList_.Add(p1.GuildList_);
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
				SearchText = p1.ReadString();
				break;
			case 26u:
				GuildList_.AddEntriesFrom(p1, _repeated_GuildList_codec);
				break;
			}
		}
	}
}
