using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGamePreviewBotItemInfo : IMessage<ProBotGamePreviewBotItemInfo>, IMessage, IEquatable<ProBotGamePreviewBotItemInfo>, IDeepCloneable<ProBotGamePreviewBotItemInfo>
{
	private static readonly MessageParser<ProBotGamePreviewBotItemInfo> _parser = new MessageParser<ProBotGamePreviewBotItemInfo>(() => new ProBotGamePreviewBotItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int DisplayInfoFieldNumber = 1;

	private ProBotGameDisplayInfo DisplayInfo_;

	public const int RankFieldNumber = 2;

	private int Rank_;

	public const int ScoreFieldNumber = 3;

	private int Score_;

	public const int BeBotPointsFieldNumber = 4;

	private int BeBotPoints_;

	public const int GetBotBonusFieldNumber = 5;

	private int GetBotBonus_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGamePreviewBotItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProBotGameDisplayInfo DisplayInfo
	{
		get
		{
			return DisplayInfo_;
		}
		set
		{
			DisplayInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rank
	{
		get
		{
			return Rank_;
		}
		set
		{
			Rank_ = value;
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
	public int BeBotPoints
	{
		get
		{
			return BeBotPoints_;
		}
		set
		{
			BeBotPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GetBotBonus
	{
		get
		{
			return GetBotBonus_;
		}
		set
		{
			GetBotBonus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGamePreviewBotItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGamePreviewBotItemInfo(ProBotGamePreviewBotItemInfo _1)
		: this()
	{
		DisplayInfo_ = ((_1.DisplayInfo_ != null) ? _1.DisplayInfo_.Clone() : null);
		Rank_ = _1.Rank_;
		Score_ = _1.Score_;
		BeBotPoints_ = _1.BeBotPoints_;
		GetBotBonus_ = _1.GetBotBonus_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGamePreviewBotItemInfo Clone()
	{
		return new ProBotGamePreviewBotItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGamePreviewBotItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGamePreviewBotItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(DisplayInfo, _1.DisplayInfo))
		{
			return false;
		}
		if (Rank != _1.Rank)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (BeBotPoints != _1.BeBotPoints)
		{
			return false;
		}
		if (GetBotBonus != _1.GetBotBonus)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DisplayInfo_ != null)
		{
			num ^= DisplayInfo.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (BeBotPoints != 0)
		{
			num ^= BeBotPoints.GetHashCode();
		}
		if (GetBotBonus != 0)
		{
			num ^= GetBotBonus.GetHashCode();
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
		if (DisplayInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(DisplayInfo);
		}
		if (Rank != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Rank);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Score);
		}
		if (BeBotPoints != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BeBotPoints);
		}
		if (GetBotBonus != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GetBotBonus);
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
		if (DisplayInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DisplayInfo);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (BeBotPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeBotPoints);
		}
		if (GetBotBonus != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GetBotBonus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGamePreviewBotItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.DisplayInfo_ != null)
		{
			if (DisplayInfo_ == null)
			{
				DisplayInfo_ = new ProBotGameDisplayInfo();
			}
			DisplayInfo.MergeFrom(_1.DisplayInfo);
		}
		if (_1.Rank != 0)
		{
			Rank = _1.Rank;
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		if (_1.BeBotPoints != 0)
		{
			BeBotPoints = _1.BeBotPoints;
		}
		if (_1.GetBotBonus != 0)
		{
			GetBotBonus = _1.GetBotBonus;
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
			case 10u:
				if (DisplayInfo_ == null)
				{
					DisplayInfo_ = new ProBotGameDisplayInfo();
				}
				_1.ReadMessage(DisplayInfo_);
				break;
			case 16u:
				Rank = _1.ReadInt32();
				break;
			case 24u:
				Score = _1.ReadInt32();
				break;
			case 32u:
				BeBotPoints = _1.ReadInt32();
				break;
			case 40u:
				GetBotBonus = _1.ReadInt32();
				break;
			}
		}
	}
}
