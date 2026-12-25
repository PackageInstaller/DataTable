using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameBotAck : IMessage<BotGameBotAck>, IMessage, IEquatable<BotGameBotAck>, IDeepCloneable<BotGameBotAck>
{
	private static readonly MessageParser<BotGameBotAck> _parser = new MessageParser<BotGameBotAck>(() => new BotGameBotAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BeBottedUserIdFieldNumber = 2;

	private string BeBottedUserId_ = "";

	public const int BotPointsFieldNumber = 3;

	private int BotPoints_;

	public const int AddBotFieldNumber = 4;

	private bool AddBot_;

	public const int BottedInfoFieldNumber = 5;

	private ProBotGameBottedInfo BottedInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameBotAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(11);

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
	public string BeBottedUserId
	{
		get
		{
			return BeBottedUserId_;
		}
		set
		{
			BeBottedUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BotPoints
	{
		get
		{
			return BotPoints_;
		}
		set
		{
			BotPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AddBot
	{
		get
		{
			return AddBot_;
		}
		set
		{
			AddBot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameBottedInfo BottedInfo
	{
		get
		{
			return BottedInfo_;
		}
		set
		{
			BottedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameBotAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameBotAck(BotGameBotAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BeBottedUserId_ = p1.BeBottedUserId_;
		BotPoints_ = p1.BotPoints_;
		AddBot_ = p1.AddBot_;
		BottedInfo_ = ((p1.BottedInfo_ != null) ? p1.BottedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameBotAck Clone()
	{
		return new BotGameBotAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameBotAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameBotAck p1)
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
		if (BeBottedUserId != p1.BeBottedUserId)
		{
			return false;
		}
		if (BotPoints != p1.BotPoints)
		{
			return false;
		}
		if (AddBot != p1.AddBot)
		{
			return false;
		}
		if (!object.Equals(BottedInfo, p1.BottedInfo))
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
		if (BeBottedUserId.Length != 0)
		{
			num ^= BeBottedUserId.GetHashCode();
		}
		if (BotPoints != 0)
		{
			num ^= BotPoints.GetHashCode();
		}
		if (AddBot)
		{
			num ^= AddBot.GetHashCode();
		}
		if (BottedInfo_ != null)
		{
			num ^= BottedInfo.GetHashCode();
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
		if (BeBottedUserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(BeBottedUserId);
		}
		if (BotPoints != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BotPoints);
		}
		if (AddBot)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(AddBot);
		}
		if (BottedInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(BottedInfo);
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
		if (BeBottedUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BeBottedUserId);
		}
		if (BotPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BotPoints);
		}
		if (AddBot)
		{
			num += 2;
		}
		if (BottedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BottedInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameBotAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.BeBottedUserId.Length != 0)
		{
			BeBottedUserId = p1.BeBottedUserId;
		}
		if (p1.BotPoints != 0)
		{
			BotPoints = p1.BotPoints;
		}
		if (p1.AddBot)
		{
			AddBot = p1.AddBot;
		}
		if (p1.BottedInfo_ != null)
		{
			if (BottedInfo_ == null)
			{
				BottedInfo_ = new ProBotGameBottedInfo();
			}
			BottedInfo.MergeFrom(p1.BottedInfo);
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
			case 18u:
				BeBottedUserId = p1.ReadString();
				break;
			case 24u:
				BotPoints = p1.ReadInt32();
				break;
			case 32u:
				AddBot = p1.ReadBool();
				break;
			case 42u:
				if (BottedInfo_ == null)
				{
					BottedInfo_ = new ProBotGameBottedInfo();
				}
				p1.ReadMessage(BottedInfo_);
				break;
			}
		}
	}
}
