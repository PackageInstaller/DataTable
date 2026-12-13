using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameGetSeasonAck : IMessage<BotGameGetSeasonAck>, IMessage, IEquatable<BotGameGetSeasonAck>, IDeepCloneable<BotGameGetSeasonAck>
{
	private static readonly MessageParser<BotGameGetSeasonAck> _parser = new MessageParser<BotGameGetSeasonAck>(() => new BotGameGetSeasonAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SeasonInfoFieldNumber = 2;

	private ProBotGameSeasonRedisInfo SeasonInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameGetSeasonAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(5);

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
	public ProBotGameSeasonRedisInfo SeasonInfo
	{
		get
		{
			return SeasonInfo_;
		}
		set
		{
			SeasonInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameGetSeasonAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameGetSeasonAck(BotGameGetSeasonAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SeasonInfo_ = ((_1.SeasonInfo_ != null) ? _1.SeasonInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetSeasonAck Clone()
	{
		return new BotGameGetSeasonAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameGetSeasonAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetSeasonAck _1)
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
		if (!object.Equals(SeasonInfo, _1.SeasonInfo))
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
		if (SeasonInfo_ != null)
		{
			num ^= SeasonInfo.GetHashCode();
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
		if (SeasonInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(SeasonInfo);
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
		if (SeasonInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SeasonInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameGetSeasonAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.SeasonInfo_ != null)
		{
			if (SeasonInfo_ == null)
			{
				SeasonInfo_ = new ProBotGameSeasonRedisInfo();
			}
			SeasonInfo.MergeFrom(_1.SeasonInfo);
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
				if (SeasonInfo_ == null)
				{
					SeasonInfo_ = new ProBotGameSeasonRedisInfo();
				}
				_1.ReadMessage(SeasonInfo_);
				break;
			}
		}
	}
}
