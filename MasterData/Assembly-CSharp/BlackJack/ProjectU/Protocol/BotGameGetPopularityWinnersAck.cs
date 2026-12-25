using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameGetPopularityWinnersAck : IMessage<BotGameGetPopularityWinnersAck>, IMessage, IEquatable<BotGameGetPopularityWinnersAck>, IDeepCloneable<BotGameGetPopularityWinnersAck>
{
	private static readonly MessageParser<BotGameGetPopularityWinnersAck> _parser = new MessageParser<BotGameGetPopularityWinnersAck>(() => new BotGameGetPopularityWinnersAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int WinnerInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBotGamePopularityWinnerInfo> _repeated_WinnerInfos_codec = FieldCodec.ForMessage(18u, ProBotGamePopularityWinnerInfo.Parser);

	private readonly RepeatedField<ProBotGamePopularityWinnerInfo> WinnerInfos_ = new RepeatedField<ProBotGamePopularityWinnerInfo>();

	public const int GameModeTypeFieldNumber = 3;

	private int GameModeType_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameGetPopularityWinnersAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(54);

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
	public RepeatedField<ProBotGamePopularityWinnerInfo> WinnerInfos => WinnerInfos_;

	[DebuggerNonUserCode]
	public int GameModeType
	{
		get
		{
			return GameModeType_;
		}
		set
		{
			GameModeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameGetPopularityWinnersAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameGetPopularityWinnersAck(BotGameGetPopularityWinnersAck p1)
		: this()
	{
		Result_ = p1.Result_;
		WinnerInfos_ = p1.WinnerInfos_.Clone();
		GameModeType_ = p1.GameModeType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetPopularityWinnersAck Clone()
	{
		return new BotGameGetPopularityWinnersAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameGetPopularityWinnersAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetPopularityWinnersAck p1)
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
		if (!WinnerInfos_.Equals(p1.WinnerInfos_))
		{
			return false;
		}
		if (GameModeType != p1.GameModeType)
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
		num ^= WinnerInfos_.GetHashCode();
		if (GameModeType != 0)
		{
			num ^= GameModeType.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		WinnerInfos_.WriteTo(p1, _repeated_WinnerInfos_codec);
		if (GameModeType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GameModeType);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += WinnerInfos_.CalculateSize(_repeated_WinnerInfos_codec);
		if (GameModeType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameModeType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameGetPopularityWinnersAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			WinnerInfos_.Add(p1.WinnerInfos_);
			if (p1.GameModeType != 0)
			{
				GameModeType = p1.GameModeType;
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				WinnerInfos_.AddEntriesFrom(p1, _repeated_WinnerInfos_codec);
				break;
			case 24u:
				GameModeType = p1.ReadInt32();
				break;
			}
		}
	}
}
