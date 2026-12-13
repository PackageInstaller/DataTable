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
	public BotGameBotReq(BotGameBotReq _1)
		: this()
	{
		BeBottedUserId_ = _1.BeBottedUserId_;
		BotPoints_ = _1.BotPoints_;
		AddBot_ = _1.AddBot_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameBotReq Clone()
	{
		return new BotGameBotReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameBotReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameBotReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BeBottedUserId != _1.BeBottedUserId)
		{
			return false;
		}
		if (BotPoints != _1.BotPoints)
		{
			return false;
		}
		if (AddBot != _1.AddBot)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BeBottedUserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(BeBottedUserId);
		}
		if (BotPoints != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BotPoints);
		}
		if (AddBot)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(AddBot);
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
	public void MergeFrom(BotGameBotReq _1)
	{
		if (_1 != null)
		{
			if (_1.BeBottedUserId.Length != 0)
			{
				BeBottedUserId = _1.BeBottedUserId;
			}
			if (_1.BotPoints != 0)
			{
				BotPoints = _1.BotPoints;
			}
			if (_1.AddBot)
			{
				AddBot = _1.AddBot;
			}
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
			case 18u:
				BeBottedUserId = _1.ReadString();
				break;
			case 24u:
				BotPoints = _1.ReadInt32();
				break;
			case 32u:
				AddBot = _1.ReadBool();
				break;
			}
		}
	}
}
