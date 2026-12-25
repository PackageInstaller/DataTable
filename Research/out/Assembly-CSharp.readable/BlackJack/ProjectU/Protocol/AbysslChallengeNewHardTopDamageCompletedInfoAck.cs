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
	public AbysslChallengeNewHardTopDamageCompletedInfoAck(AbysslChallengeNewHardTopDamageCompletedInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserId_ = p1.UserId_;
		CompetedInfo_ = ((p1.CompetedInfo_ != null) ? p1.CompetedInfo_.Clone() : null);
		RankTypeP1_ = p1.RankTypeP1_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardTopDamageCompletedInfoAck Clone()
	{
		return new AbysslChallengeNewHardTopDamageCompletedInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbysslChallengeNewHardTopDamageCompletedInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeNewHardTopDamageCompletedInfoAck p1)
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
		if (!object.Equals(CompetedInfo, p1.CompetedInfo))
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
		if (CompetedInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(CompetedInfo);
		}
		if (RankTypeP1 != 0)
		{
			p1.WriteRawTag(40);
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
	public void MergeFrom(AbysslChallengeNewHardTopDamageCompletedInfoAck p1)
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
		if (p1.CompetedInfo_ != null)
		{
			if (CompetedInfo_ == null)
			{
				CompetedInfo_ = new ProAbysslChallengeNewHardCompletedInfo();
			}
			CompetedInfo.MergeFrom(p1.CompetedInfo);
		}
		if (p1.RankTypeP1 != 0)
		{
			RankTypeP1 = p1.RankTypeP1;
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
			case 34u:
				if (CompetedInfo_ == null)
				{
					CompetedInfo_ = new ProAbysslChallengeNewHardCompletedInfo();
				}
				p1.ReadMessage(CompetedInfo_);
				break;
			case 40u:
				RankTypeP1 = p1.ReadInt32();
				break;
			}
		}
	}
}
