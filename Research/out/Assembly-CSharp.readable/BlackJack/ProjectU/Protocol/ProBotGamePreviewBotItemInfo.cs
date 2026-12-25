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
	public ProBotGamePreviewBotItemInfo(ProBotGamePreviewBotItemInfo p1)
		: this()
	{
		DisplayInfo_ = ((p1.DisplayInfo_ != null) ? p1.DisplayInfo_.Clone() : null);
		Rank_ = p1.Rank_;
		Score_ = p1.Score_;
		BeBotPoints_ = p1.BeBotPoints_;
		GetBotBonus_ = p1.GetBotBonus_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGamePreviewBotItemInfo Clone()
	{
		return new ProBotGamePreviewBotItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGamePreviewBotItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGamePreviewBotItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(DisplayInfo, p1.DisplayInfo))
		{
			return false;
		}
		if (Rank != p1.Rank)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (BeBotPoints != p1.BeBotPoints)
		{
			return false;
		}
		if (GetBotBonus != p1.GetBotBonus)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (DisplayInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(DisplayInfo);
		}
		if (Rank != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Rank);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Score);
		}
		if (BeBotPoints != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BeBotPoints);
		}
		if (GetBotBonus != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GetBotBonus);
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
	public void MergeFrom(ProBotGamePreviewBotItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.DisplayInfo_ != null)
		{
			if (DisplayInfo_ == null)
			{
				DisplayInfo_ = new ProBotGameDisplayInfo();
			}
			DisplayInfo.MergeFrom(p1.DisplayInfo);
		}
		if (p1.Rank != 0)
		{
			Rank = p1.Rank;
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
		}
		if (p1.BeBotPoints != 0)
		{
			BeBotPoints = p1.BeBotPoints;
		}
		if (p1.GetBotBonus != 0)
		{
			GetBotBonus = p1.GetBotBonus;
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
			case 10u:
				if (DisplayInfo_ == null)
				{
					DisplayInfo_ = new ProBotGameDisplayInfo();
				}
				p1.ReadMessage(DisplayInfo_);
				break;
			case 16u:
				Rank = p1.ReadInt32();
				break;
			case 24u:
				Score = p1.ReadInt32();
				break;
			case 32u:
				BeBotPoints = p1.ReadInt32();
				break;
			case 40u:
				GetBotBonus = p1.ReadInt32();
				break;
			}
		}
	}
}
