using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameBotReq : IMessage<BotGameBotReq>, IMessage, IEquatable<BotGameBotReq>, IDeepCloneable<BotGameBotReq>
{
	private static readonly MessageParser<BotGameBotReq> _parser = new MessageParser<BotGameBotReq>(() => new BotGameBotReq());

	private UnknownFieldSet _unknownFields;

	public const int BeBottedUserIdFieldNumber = 2;

	private string BeBottedUserId_ = "";

	public const int BotPointsFieldNumber = 3;

	private int BotPoints_;

	public const int AddBotFieldNumber = 4;

	private bool AddBot_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameBotReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public BotGameBotReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameBotReq(BotGameBotReq p1)
		: this()
	{
		BeBottedUserId_ = p1.BeBottedUserId_;
		BotPoints_ = p1.BotPoints_;
		AddBot_ = p1.AddBot_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameBotReq Clone()
	{
		return new BotGameBotReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameBotReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameBotReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameBotReq p1)
	{
		if (p1 != null)
		{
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
			case 18u:
				BeBottedUserId = p1.ReadString();
				break;
			case 24u:
				BotPoints = p1.ReadInt32();
				break;
			case 32u:
				AddBot = p1.ReadBool();
				break;
			}
		}
	}
}
