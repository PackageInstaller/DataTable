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
	public BotGamePlayerJoinAck(BotGamePlayerJoinAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FormationIds_ = p1.FormationIds_.Clone();
		DisplayInfo_ = ((p1.DisplayInfo_ != null) ? p1.DisplayInfo_.Clone() : null);
		SeasonInfo_ = ((p1.SeasonInfo_ != null) ? p1.SeasonInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGamePlayerJoinAck Clone()
	{
		return new BotGamePlayerJoinAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGamePlayerJoinAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGamePlayerJoinAck p1)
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
		if (!FormationIds_.Equals(p1.FormationIds_))
		{
			return false;
		}
		if (!object.Equals(DisplayInfo, p1.DisplayInfo))
		{
			return false;
		}
		if (!object.Equals(SeasonInfo, p1.SeasonInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		FormationIds_.WriteTo(p1, _repeated_FormationIds_codec);
		if (DisplayInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(DisplayInfo);
		}
		if (SeasonInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(SeasonInfo);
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
	public void MergeFrom(BotGamePlayerJoinAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		FormationIds_.Add(p1.FormationIds_);
		if (p1.DisplayInfo_ != null)
		{
			if (DisplayInfo_ == null)
			{
				DisplayInfo_ = new ProBotGameDisplayInfo();
			}
			DisplayInfo.MergeFrom(p1.DisplayInfo);
		}
		if (p1.SeasonInfo_ != null)
		{
			if (SeasonInfo_ == null)
			{
				SeasonInfo_ = new ProBotGameSeasonRedisInfo();
			}
			SeasonInfo.MergeFrom(p1.SeasonInfo);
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
			case 18u:
				FormationIds_.AddEntriesFrom(p1, _repeated_FormationIds_codec);
				break;
			case 26u:
				if (DisplayInfo_ == null)
				{
					DisplayInfo_ = new ProBotGameDisplayInfo();
				}
				p1.ReadMessage(DisplayInfo_);
				break;
			case 34u:
				if (SeasonInfo_ == null)
				{
					SeasonInfo_ = new ProBotGameSeasonRedisInfo();
				}
				p1.ReadMessage(SeasonInfo_);
				break;
			}
		}
	}
}
