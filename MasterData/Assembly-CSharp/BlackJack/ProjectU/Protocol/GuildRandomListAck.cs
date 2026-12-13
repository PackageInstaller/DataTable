using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildRandomListAck : IMessage<GuildRandomListAck>, IMessage, IEquatable<GuildRandomListAck>, IDeepCloneable<GuildRandomListAck>
{
	private static readonly MessageParser<GuildRandomListAck> _parser = new MessageParser<GuildRandomListAck>(() => new GuildRandomListAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PageFieldNumber = 2;

	private int Page_;

	public const int GuildListFieldNumber = 3;

	private static readonly FieldCodec<ProGuildSummaryInfo> _repeated_GuildList_codec = FieldCodec.ForMessage(26u, ProGuildSummaryInfo.Parser);

	private readonly RepeatedField<ProGuildSummaryInfo> GuildList_ = new RepeatedField<ProGuildSummaryInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildRandomListAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(36);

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
	public int Page
	{
		get
		{
			return Page_;
		}
		set
		{
			Page_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildSummaryInfo> GuildList => GuildList_;

	[DebuggerNonUserCode]
	public GuildRandomListAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildRandomListAck(GuildRandomListAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Page_ = _1.Page_;
		GuildList_ = _1.GuildList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildRandomListAck Clone()
	{
		return new GuildRandomListAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildRandomListAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildRandomListAck _1)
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
		if (Page != _1.Page)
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
		if (Page != 0)
		{
			num ^= Page.GetHashCode();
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
		if (Page != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Page);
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
		if (Page != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Page);
		}
		num += GuildList_.CalculateSize(_repeated_GuildList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildRandomListAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Page != 0)
			{
				Page = _1.Page;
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
			case 16u:
				Page = _1.ReadInt32();
				break;
			case 26u:
				GuildList_.AddEntriesFrom(_1, _repeated_GuildList_codec);
				break;
			}
		}
	}
}
