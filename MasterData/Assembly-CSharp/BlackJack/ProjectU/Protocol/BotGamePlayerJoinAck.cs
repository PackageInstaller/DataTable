using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGamePlayerJoinAck : IMessage<BotGamePlayerJoinAck>, IMessage, IEquatable<BotGamePlayerJoinAck>, IDeepCloneable<BotGamePlayerJoinAck>
{
	private static readonly MessageParser<BotGamePlayerJoinAck> _parser = new MessageParser<BotGamePlayerJoinAck>(() => new BotGamePlayerJoinAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FormationIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_FormationIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> FormationIds_ = new RepeatedField<int>();

	public const int DisplayInfoFieldNumber = 3;

	private ProBotGameDisplayInfo DisplayInfo_;

	public const int SeasonInfoFieldNumber = 4;

	private ProBotGameSeasonRedisInfo SeasonInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGamePlayerJoinAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(1);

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
	public RepeatedField<int> FormationIds => FormationIds_;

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
	public BotGamePlayerJoinAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGamePlayerJoinAck(BotGamePlayerJoinAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FormationIds_ = _1.FormationIds_.Clone();
		DisplayInfo_ = ((_1.DisplayInfo_ != null) ? _1.DisplayInfo_.Clone() : null);
		SeasonInfo_ = ((_1.SeasonInfo_ != null) ? _1.SeasonInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGamePlayerJoinAck Clone()
	{
		return new BotGamePlayerJoinAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGamePlayerJoinAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGamePlayerJoinAck _1)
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
		if (!FormationIds_.Equals(_1.FormationIds_))
		{
			return false;
		}
		if (!object.Equals(DisplayInfo, _1.DisplayInfo))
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
		num ^= FormationIds_.GetHashCode();
		if (DisplayInfo_ != null)
		{
			num ^= DisplayInfo.GetHashCode();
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
		FormationIds_.WriteTo(_1, _repeated_FormationIds_codec);
		if (DisplayInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(DisplayInfo);
		}
		if (SeasonInfo_ != null)
		{
			_1.WriteRawTag(34);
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
		num += FormationIds_.CalculateSize(_repeated_FormationIds_codec);
		if (DisplayInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DisplayInfo);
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
	public void MergeFrom(BotGamePlayerJoinAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		FormationIds_.Add(_1.FormationIds_);
		if (_1.DisplayInfo_ != null)
		{
			if (DisplayInfo_ == null)
			{
				DisplayInfo_ = new ProBotGameDisplayInfo();
			}
			DisplayInfo.MergeFrom(_1.DisplayInfo);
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
			case 16u:
			case 18u:
				FormationIds_.AddEntriesFrom(_1, _repeated_FormationIds_codec);
				break;
			case 26u:
				if (DisplayInfo_ == null)
				{
					DisplayInfo_ = new ProBotGameDisplayInfo();
				}
				_1.ReadMessage(DisplayInfo_);
				break;
			case 34u:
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
