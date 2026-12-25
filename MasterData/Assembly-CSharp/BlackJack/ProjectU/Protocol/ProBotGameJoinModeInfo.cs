using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameJoinModeInfo : IMessage<ProBotGameJoinModeInfo>, IMessage, IEquatable<ProBotGameJoinModeInfo>, IDeepCloneable<ProBotGameJoinModeInfo>
{
	private static readonly MessageParser<ProBotGameJoinModeInfo> _parser = new MessageParser<ProBotGameJoinModeInfo>(() => new ProBotGameJoinModeInfo());

	private UnknownFieldSet _unknownFields;

	public const int P0RankFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_P0Rank_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> P0Rank_ = new MapField<int, int>();

	public const int P0WeightFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_P0Weight_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> P0Weight_ = new MapField<int, int>();

	public const int IdFieldNumber = 3;

	private int Id_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameJoinModeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> P0Rank => P0Rank_;

	[DebuggerNonUserCode]
	public MapField<int, int> P0Weight => P0Weight_;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameJoinModeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameJoinModeInfo(ProBotGameJoinModeInfo p1)
		: this()
	{
		P0Rank_ = p1.P0Rank_.Clone();
		P0Weight_ = p1.P0Weight_.Clone();
		Id_ = p1.Id_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameJoinModeInfo Clone()
	{
		return new ProBotGameJoinModeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameJoinModeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameJoinModeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!P0Rank.Equals(p1.P0Rank))
		{
			return false;
		}
		if (!P0Weight.Equals(p1.P0Weight))
		{
			return false;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= P0Rank.GetHashCode();
		num ^= P0Weight.GetHashCode();
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		P0Rank_.WriteTo(p1, _map_P0Rank_codec);
		P0Weight_.WriteTo(p1, _map_P0Weight_codec);
		if (Id != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Id);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += P0Rank_.CalculateSize(_map_P0Rank_codec);
		num += P0Weight_.CalculateSize(_map_P0Weight_codec);
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameJoinModeInfo p1)
	{
		if (p1 != null)
		{
			P0Rank_.Add(p1.P0Rank_);
			P0Weight_.Add(p1.P0Weight_);
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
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
			case 10u:
				P0Rank_.AddEntriesFrom(p1, _map_P0Rank_codec);
				break;
			case 18u:
				P0Weight_.AddEntriesFrom(p1, _map_P0Weight_codec);
				break;
			case 24u:
				Id = p1.ReadInt32();
				break;
			}
		}
	}
}
