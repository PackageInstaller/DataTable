using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeNewHardTopDamageCompletedInfoReq : IMessage<AbysslChallengeNewHardTopDamageCompletedInfoReq>, IMessage, IEquatable<AbysslChallengeNewHardTopDamageCompletedInfoReq>, IDeepCloneable<AbysslChallengeNewHardTopDamageCompletedInfoReq>
{
	private static readonly MessageParser<AbysslChallengeNewHardTopDamageCompletedInfoReq> _parser = new MessageParser<AbysslChallengeNewHardTopDamageCompletedInfoReq>(() => new AbysslChallengeNewHardTopDamageCompletedInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int RankTypeP1FieldNumber = 2;

	private int RankTypeP1_;

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeNewHardTopDamageCompletedInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(20);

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
	public AbysslChallengeNewHardTopDamageCompletedInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardTopDamageCompletedInfoReq(AbysslChallengeNewHardTopDamageCompletedInfoReq p1)
		: this()
	{
		UserId_ = p1.UserId_;
		RankTypeP1_ = p1.RankTypeP1_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardTopDamageCompletedInfoReq Clone()
	{
		return new AbysslChallengeNewHardTopDamageCompletedInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbysslChallengeNewHardTopDamageCompletedInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeNewHardTopDamageCompletedInfoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (RankTypeP1 != p1.RankTypeP1)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (RankTypeP1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RankTypeP1);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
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
	public void MergeFrom(AbysslChallengeNewHardTopDamageCompletedInfoReq p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.RankTypeP1 != 0)
			{
				RankTypeP1 = p1.RankTypeP1;
			}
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
			case 10u:
				UserId = p1.ReadString();
				break;
			case 16u:
				RankTypeP1 = p1.ReadInt32();
				break;
			}
		}
	}
}
