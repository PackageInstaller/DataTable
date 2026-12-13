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
	public BotGameGetChampionsAck(BotGameGetChampionsAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ChampionInfos_ = _1.ChampionInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetChampionsAck Clone()
	{
		return new BotGameGetChampionsAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameGetChampionsAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetChampionsAck _1)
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
		if (!ChampionInfos_.Equals(_1.ChampionInfos_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		ChampionInfos_.WriteTo(_1, _repeated_ChampionInfos_codec);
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
		num += ChampionInfos_.CalculateSize(_repeated_ChampionInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameGetChampionsAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			ChampionInfos_.Add(_1.ChampionInfos_);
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
				ChampionInfos_.AddEntriesFrom(_1, _repeated_ChampionInfos_codec);
				break;
			}
		}
	}
}
