using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeNewHardTopDamageCompletedInfoAck : IMessage<AbysslChallengeNewHardTopDamageCompletedInfoAck>, IMessage, IEquatable<AbysslChallengeNewHardTopDamageCompletedInfoAck>, IDeepCloneable<AbysslChallengeNewHardTopDamageCompletedInfoAck>
{
	private static readonly MessageParser<AbysslChallengeNewHardTopDamageCompletedInfoAck> _parser = new MessageParser<AbysslChallengeNewHardTopDamageCompletedInfoAck>(() => new AbysslChallengeNewHardTopDamageCompletedInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int CompetedInfoFieldNumber = 4;

	private ProAbysslChallengeNewHardCompletedInfo CompetedInfo_;

	public const int RankTypeP1FieldNumber = 5;

	private int RankTypeP1_;

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeNewHardTopDamageCompletedInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(21);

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
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeNewHardCompletedInfo CompetedInfo
	{
		get
		{
			return CompetedInfo_;
		}
		set
		{
			CompetedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RankTypeP1
	{
		get
		{
			return RankTypeP1_;
		}
		set
		{
			RankTypeP1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardTopDamageCompletedInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardTopDamageCompletedInfoAck(AbysslChallengeNewHardTopDamageCompletedInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserId_ = _1.UserId_;
		CompetedInfo_ = ((_1.CompetedInfo_ != null) ? _1.CompetedInfo_.Clone() : null);
		RankTypeP1_ = _1.RankTypeP1_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardTopDamageCompletedInfoAck Clone()
	{
		return new AbysslChallengeNewHardTopDamageCompletedInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeNewHardTopDamageCompletedInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeNewHardTopDamageCompletedInfoAck _1)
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
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (!object.Equals(CompetedInfo, _1.CompetedInfo))
		{
			return false;
		}
		if (RankTypeP1 != _1.RankTypeP1)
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
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (CompetedInfo_ != null)
		{
			num ^= CompetedInfo.GetHashCode();
		}
		if (RankTypeP1 != 0)
		{
			num ^= RankTypeP1.GetHashCode();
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
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserId);
		}
		if (CompetedInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(CompetedInfo);
		}
		if (RankTypeP1 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RankTypeP1);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (CompetedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CompetedInfo);
		}
		if (RankTypeP1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankTypeP1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeNewHardTopDamageCompletedInfoAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.CompetedInfo_ != null)
		{
			if (CompetedInfo_ == null)
			{
				CompetedInfo_ = new ProAbysslChallengeNewHardCompletedInfo();
			}
			CompetedInfo.MergeFrom(_1.CompetedInfo);
		}
		if (_1.RankTypeP1 != 0)
		{
			RankTypeP1 = _1.RankTypeP1;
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
				UserId = _1.ReadString();
				break;
			case 34u:
				if (CompetedInfo_ == null)
				{
					CompetedInfo_ = new ProAbysslChallengeNewHardCompletedInfo();
				}
				_1.ReadMessage(CompetedInfo_);
				break;
			case 40u:
				RankTypeP1 = _1.ReadInt32();
				break;
			}
		}
	}
}
