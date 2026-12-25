using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeRankResultInfoAck : IMessage<CliqueChallengeRankResultInfoAck>, IMessage, IEquatable<CliqueChallengeRankResultInfoAck>, IDeepCloneable<CliqueChallengeRankResultInfoAck>
{
	private static readonly MessageParser<CliqueChallengeRankResultInfoAck> _parser = new MessageParser<CliqueChallengeRankResultInfoAck>(() => new CliqueChallengeRankResultInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int ResultInfoFieldNumber = 4;

	private ProCliqueChallengeScoreInfoFacade ResultInfo_;

	public const int IsEnergyFieldNumber = 5;

	private bool IsEnergy_;

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeRankResultInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(16);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeScoreInfoFacade ResultInfo
	{
		get
		{
			return ResultInfo_;
		}
		set
		{
			ResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsEnergy
	{
		get
		{
			return IsEnergy_;
		}
		set
		{
			IsEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CliqueChallengeRankResultInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeRankResultInfoAck(CliqueChallengeRankResultInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserId_ = p1.UserId_;
		EntryId_ = p1.EntryId_;
		ResultInfo_ = ((p1.ResultInfo_ != null) ? p1.ResultInfo_.Clone() : null);
		IsEnergy_ = p1.IsEnergy_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeRankResultInfoAck Clone()
	{
		return new CliqueChallengeRankResultInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CliqueChallengeRankResultInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeRankResultInfoAck p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (!object.Equals(ResultInfo, p1.ResultInfo))
		{
			return false;
		}
		if (IsEnergy != p1.IsEnergy)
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (ResultInfo_ != null)
		{
			num ^= ResultInfo.GetHashCode();
		}
		if (IsEnergy)
		{
			num ^= IsEnergy.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryId);
		}
		if (ResultInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(ResultInfo);
		}
		if (IsEnergy)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsEnergy);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (ResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ResultInfo);
		}
		if (IsEnergy)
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
	public void MergeFrom(CliqueChallengeRankResultInfoAck p1)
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
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.ResultInfo_ != null)
		{
			if (ResultInfo_ == null)
			{
				ResultInfo_ = new ProCliqueChallengeScoreInfoFacade();
			}
			ResultInfo.MergeFrom(p1.ResultInfo);
		}
		if (p1.IsEnergy)
		{
			IsEnergy = p1.IsEnergy;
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
				EntryId = p1.ReadInt32();
				break;
			case 34u:
				if (ResultInfo_ == null)
				{
					ResultInfo_ = new ProCliqueChallengeScoreInfoFacade();
				}
				p1.ReadMessage(ResultInfo_);
				break;
			case 40u:
				IsEnergy = p1.ReadBool();
				break;
			}
		}
	}
}
