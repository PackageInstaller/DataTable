using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameGetChampionsAck : IMessage<BotGameGetChampionsAck>, IMessage, IEquatable<BotGameGetChampionsAck>, IDeepCloneable<BotGameGetChampionsAck>
{
	private static readonly MessageParser<BotGameGetChampionsAck> _parser = new MessageParser<BotGameGetChampionsAck>(() => new BotGameGetChampionsAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ChampionInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBotGameChampionRedisInfo> _repeated_ChampionInfos_codec = FieldCodec.ForMessage(18u, ProBotGameChampionRedisInfo.Parser);

	private readonly RepeatedField<ProBotGameChampionRedisInfo> ChampionInfos_ = new RepeatedField<ProBotGameChampionRedisInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameGetChampionsAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(31);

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
	public RepeatedField<ProBotGameChampionRedisInfo> ChampionInfos => ChampionInfos_;

	[DebuggerNonUserCode]
	public BotGameGetChampionsAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameGetChampionsAck(BotGameGetChampionsAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ChampionInfos_ = p1.ChampionInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetChampionsAck Clone()
	{
		return new BotGameGetChampionsAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameGetChampionsAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetChampionsAck p1)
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
		if (!ChampionInfos_.Equals(p1.ChampionInfos_))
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
		num ^= ChampionInfos_.GetHashCode();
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
		ChampionInfos_.WriteTo(p1, _repeated_ChampionInfos_codec);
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
		num += ChampionInfos_.CalculateSize(_repeated_ChampionInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameGetChampionsAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			ChampionInfos_.Add(p1.ChampionInfos_);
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
				ChampionInfos_.AddEntriesFrom(p1, _repeated_ChampionInfos_codec);
				break;
			}
		}
	}
}
