using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameGetMyBotInfoAck : IMessage<BotGameGetMyBotInfoAck>, IMessage, IEquatable<BotGameGetMyBotInfoAck>, IDeepCloneable<BotGameGetMyBotInfoAck>
{
	private static readonly MessageParser<BotGameGetMyBotInfoAck> _parser = new MessageParser<BotGameGetMyBotInfoAck>(() => new BotGameGetMyBotInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BotInfoFieldNumber = 2;

	private ProBotGameBottedInfo BotInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameGetMyBotInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(7);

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
	public ProBotGameBottedInfo BotInfo
	{
		get
		{
			return BotInfo_;
		}
		set
		{
			BotInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameGetMyBotInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameGetMyBotInfoAck(BotGameGetMyBotInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BotInfo_ = ((_1.BotInfo_ != null) ? _1.BotInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetMyBotInfoAck Clone()
	{
		return new BotGameGetMyBotInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameGetMyBotInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetMyBotInfoAck _1)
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
		if (!object.Equals(BotInfo, _1.BotInfo))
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
		if (BotInfo_ != null)
		{
			num ^= BotInfo.GetHashCode();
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
		if (BotInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(BotInfo);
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
		if (BotInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BotInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameGetMyBotInfoAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.BotInfo_ != null)
		{
			if (BotInfo_ == null)
			{
				BotInfo_ = new ProBotGameBottedInfo();
			}
			BotInfo.MergeFrom(_1.BotInfo);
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
			case 18u:
				if (BotInfo_ == null)
				{
					BotInfo_ = new ProBotGameBottedInfo();
				}
				_1.ReadMessage(BotInfo_);
				break;
			}
		}
	}
}
