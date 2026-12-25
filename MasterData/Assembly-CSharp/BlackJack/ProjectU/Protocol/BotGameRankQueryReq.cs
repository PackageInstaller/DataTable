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
	public BotGameRankQueryReq(BotGameRankQueryReq p1)
		: this()
	{
		RankType_ = p1.RankType_;
		P0_ = p1.P0_;
		UserIds_ = p1.UserIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameRankQueryReq Clone()
	{
		return new BotGameRankQueryReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameRankQueryReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameRankQueryReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RankType != p1.RankType)
		{
			return false;
		}
		if (P0 != p1.P0)
		{
			return false;
		}
		if (!UserIds_.Equals(p1.UserIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RankType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RankType);
		}
		if (P0 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(P0);
		}
		UserIds_.WriteTo(p1, _repeated_UserIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(BotGameRankQueryReq p1)
	{
		if (p1 != null)
		{
			if (p1.RankType != 0)
			{
				RankType = p1.RankType;
			}
			if (p1.P0 != 0)
			{
				P0 = p1.P0;
			}
			UserIds_.Add(p1.UserIds_);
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
			case 16u:
				RankType = p1.ReadInt32();
				break;
			case 24u:
				P0 = p1.ReadInt32();
				break;
			case 34u:
				UserIds_.AddEntriesFrom(p1, _repeated_UserIds_codec);
				break;
			}
		}
	}
}
