using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameBattleFinishAck : IMessage<BotGameBattleFinishAck>, IMessage, IEquatable<BotGameBattleFinishAck>, IDeepCloneable<BotGameBattleFinishAck>
{
	private static readonly MessageParser<BotGameBattleFinishAck> _parser = new MessageParser<BotGameBattleFinishAck>(() => new BotGameBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	public const int ReportIdFieldNumber = 3;

	private ulong ReportId_;

	public const int BattleDisplayInfoFieldNumber = 4;

	private ProBotGameBattleDisplayInfo BattleDisplayInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(17);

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
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong ReportId
	{
		get
		{
			return ReportId_;
		}
		set
		{
			ReportId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameBattleDisplayInfo BattleDisplayInfo
	{
		get
		{
			return BattleDisplayInfo_;
		}
		set
		{
			BattleDisplayInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameBattleFinishAck(BotGameBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Score_ = _1.Score_;
		ReportId_ = _1.ReportId_;
		BattleDisplayInfo_ = ((_1.BattleDisplayInfo_ != null) ? _1.BattleDisplayInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameBattleFinishAck Clone()
	{
		return new BotGameBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameBattleFinishAck _1)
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
		if (Score != _1.Score)
		{
			return false;
		}
		if (ReportId != _1.ReportId)
		{
			return false;
		}
		if (!object.Equals(BattleDisplayInfo, _1.BattleDisplayInfo))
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
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (ReportId != 0L)
		{
			num ^= ReportId.GetHashCode();
		}
		if (BattleDisplayInfo_ != null)
		{
			num ^= BattleDisplayInfo.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Score);
		}
		if (ReportId != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteUInt64(ReportId);
		}
		if (BattleDisplayInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(BattleDisplayInfo);
		}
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (ReportId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ReportId);
		}
		if (BattleDisplayInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleDisplayInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameBattleFinishAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		if (_1.ReportId != 0L)
		{
			ReportId = _1.ReportId;
		}
		if (_1.BattleDisplayInfo_ != null)
		{
			if (BattleDisplayInfo_ == null)
			{
				BattleDisplayInfo_ = new ProBotGameBattleDisplayInfo();
			}
			BattleDisplayInfo.MergeFrom(_1.BattleDisplayInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Score = _1.ReadInt32();
				break;
			case 24u:
				ReportId = _1.ReadUInt64();
				break;
			case 34u:
				if (BattleDisplayInfo_ == null)
				{
					BattleDisplayInfo_ = new ProBotGameBattleDisplayInfo();
				}
				_1.ReadMessage(BattleDisplayInfo_);
				break;
			}
		}
	}
}
