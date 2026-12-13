using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeQueryTopDamageCompletedInfoReq : IMessage<AbysslChallengeQueryTopDamageCompletedInfoReq>, IMessage, IEquatable<AbysslChallengeQueryTopDamageCompletedInfoReq>, IDeepCloneable<AbysslChallengeQueryTopDamageCompletedInfoReq>
{
	private static readonly MessageParser<AbysslChallengeQueryTopDamageCompletedInfoReq> _parser = new MessageParser<AbysslChallengeQueryTopDamageCompletedInfoReq>(() => new AbysslChallengeQueryTopDamageCompletedInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int OldRankFieldNumber = 3;

	private bool OldRank_;

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeQueryTopDamageCompletedInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public AbysslChallengeQueryTopDamageCompletedInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeQueryTopDamageCompletedInfoReq(AbysslChallengeQueryTopDamageCompletedInfoReq _1)
		: this()
	{
		UserId_ = _1.UserId_;
		LevelId_ = _1.LevelId_;
		OldRank_ = _1.OldRank_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeQueryTopDamageCompletedInfoReq Clone()
	{
		return new AbysslChallengeQueryTopDamageCompletedInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeQueryTopDamageCompletedInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeQueryTopDamageCompletedInfoReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (OldRank != _1.OldRank)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		if (OldRank)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(OldRank);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeQueryTopDamageCompletedInfoReq _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.OldRank)
			{
				OldRank = _1.OldRank;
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
			case 10u:
				UserId = _1.ReadString();
				break;
			case 16u:
				LevelId = _1.ReadInt32();
				break;
			case 24u:
				OldRank = _1.ReadBool();
				break;
			}
		}
	}
}
