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
	public BotGameBattleFinishAck(BotGameBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Score_ = p1.Score_;
		ReportId_ = p1.ReportId_;
		BattleDisplayInfo_ = ((p1.BattleDisplayInfo_ != null) ? p1.BattleDisplayInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameBattleFinishAck Clone()
	{
		return new BotGameBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameBattleFinishAck p1)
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
		if (Score != p1.Score)
		{
			return false;
		}
		if (ReportId != p1.ReportId)
		{
			return false;
		}
		if (!object.Equals(BattleDisplayInfo, p1.BattleDisplayInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Score);
		}
		if (ReportId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt64(ReportId);
		}
		if (BattleDisplayInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(BattleDisplayInfo);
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
	public void MergeFrom(BotGameBattleFinishAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
		}
		if (p1.ReportId != 0L)
		{
			ReportId = p1.ReportId;
		}
		if (p1.BattleDisplayInfo_ != null)
		{
			if (BattleDisplayInfo_ == null)
			{
				BattleDisplayInfo_ = new ProBotGameBattleDisplayInfo();
			}
			BattleDisplayInfo.MergeFrom(p1.BattleDisplayInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				Score = p1.ReadInt32();
				break;
			case 24u:
				ReportId = p1.ReadUInt64();
				break;
			case 34u:
				if (BattleDisplayInfo_ == null)
				{
					BattleDisplayInfo_ = new ProBotGameBattleDisplayInfo();
				}
				p1.ReadMessage(BattleDisplayInfo_);
				break;
			}
		}
	}
}
