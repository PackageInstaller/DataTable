using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeQueryTopDamageCompletedInfoAck : IMessage<AbysslChallengeQueryTopDamageCompletedInfoAck>, IMessage, IEquatable<AbysslChallengeQueryTopDamageCompletedInfoAck>, IDeepCloneable<AbysslChallengeQueryTopDamageCompletedInfoAck>
{
	private static readonly MessageParser<AbysslChallengeQueryTopDamageCompletedInfoAck> _parser = new MessageParser<AbysslChallengeQueryTopDamageCompletedInfoAck>(() => new AbysslChallengeQueryTopDamageCompletedInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int LevelIdFieldNumber = 3;

	private int LevelId_;

	public const int OldRankFieldNumber = 4;

	private bool OldRank_;

	public const int CompetedInfoFieldNumber = 5;

	private ProAbysslChallengeLevelCompletedInfo CompetedInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeQueryTopDamageCompletedInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(8);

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
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OldRank
	{
		get
		{
			return OldRank_;
		}
		set
		{
			OldRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeLevelCompletedInfo CompetedInfo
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
	public AbysslChallengeQueryTopDamageCompletedInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeQueryTopDamageCompletedInfoAck(AbysslChallengeQueryTopDamageCompletedInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserId_ = p1.UserId_;
		LevelId_ = p1.LevelId_;
		OldRank_ = p1.OldRank_;
		CompetedInfo_ = ((p1.CompetedInfo_ != null) ? p1.CompetedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeQueryTopDamageCompletedInfoAck Clone()
	{
		return new AbysslChallengeQueryTopDamageCompletedInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbysslChallengeQueryTopDamageCompletedInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeQueryTopDamageCompletedInfoAck p1)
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
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (OldRank != p1.OldRank)
		{
			return false;
		}
		if (!object.Equals(CompetedInfo, p1.CompetedInfo))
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
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (OldRank)
		{
			num ^= OldRank.GetHashCode();
		}
		if (CompetedInfo_ != null)
		{
			num ^= CompetedInfo.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelId);
		}
		if (OldRank)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(OldRank);
		}
		if (CompetedInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(CompetedInfo);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (OldRank)
		{
			num += 2;
		}
		if (CompetedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CompetedInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeQueryTopDamageCompletedInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.OldRank)
		{
			OldRank = p1.OldRank;
		}
		if (p1.CompetedInfo_ != null)
		{
			if (CompetedInfo_ == null)
			{
				CompetedInfo_ = new ProAbysslChallengeLevelCompletedInfo();
			}
			CompetedInfo.MergeFrom(p1.CompetedInfo);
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
				UserId = p1.ReadString();
				break;
			case 24u:
				LevelId = p1.ReadInt32();
				break;
			case 32u:
				OldRank = p1.ReadBool();
				break;
			case 42u:
				if (CompetedInfo_ == null)
				{
					CompetedInfo_ = new ProAbysslChallengeLevelCompletedInfo();
				}
				p1.ReadMessage(CompetedInfo_);
				break;
			}
		}
	}
}
