using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameRankQueryReq : IMessage<BotGameRankQueryReq>, IMessage, IEquatable<BotGameRankQueryReq>, IDeepCloneable<BotGameRankQueryReq>
{
	private static readonly MessageParser<BotGameRankQueryReq> _parser = new MessageParser<BotGameRankQueryReq>(() => new BotGameRankQueryReq());

	private UnknownFieldSet _unknownFields;

	public const int RankTypeFieldNumber = 2;

	private int RankType_;

	public const int P0FieldNumber = 3;

	private int P0_;

	public const int UserIdsFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_UserIds_codec = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> UserIds_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameRankQueryReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RankType
	{
		get
		{
			return RankType_;
		}
		set
		{
			RankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P0
	{
		get
		{
			return P0_;
		}
		set
		{
			P0_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> UserIds => UserIds_;

	[DebuggerNonUserCode]
	public BotGameRankQueryReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameRankQueryReq(BotGameRankQueryReq _1)
		: this()
	{
		RankType_ = _1.RankType_;
		P0_ = _1.P0_;
		UserIds_ = _1.UserIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameRankQueryReq Clone()
	{
		return new BotGameRankQueryReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameRankQueryReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameRankQueryReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RankType != _1.RankType)
		{
			return false;
		}
		if (P0 != _1.P0)
		{
			return false;
		}
		if (!UserIds_.Equals(_1.UserIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RankType != 0)
		{
			num ^= RankType.GetHashCode();
		}
		if (P0 != 0)
		{
			num ^= P0.GetHashCode();
		}
		num ^= UserIds_.GetHashCode();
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
		if (RankType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RankType);
		}
		if (P0 != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(P0);
		}
		UserIds_.WriteTo(_1, _repeated_UserIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (RankType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankType);
		}
		if (P0 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P0);
		}
		num += UserIds_.CalculateSize(_repeated_UserIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameRankQueryReq _1)
	{
		if (_1 != null)
		{
			if (_1.RankType != 0)
			{
				RankType = _1.RankType;
			}
			if (_1.P0 != 0)
			{
				P0 = _1.P0;
			}
			UserIds_.Add(_1.UserIds_);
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
			case 16u:
				RankType = _1.ReadInt32();
				break;
			case 24u:
				P0 = _1.ReadInt32();
				break;
			case 34u:
				UserIds_.AddEntriesFrom(_1, _repeated_UserIds_codec);
				break;
			}
		}
	}
}
