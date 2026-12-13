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
	public CliqueChallengeRankResultInfoAck(CliqueChallengeRankResultInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserId_ = _1.UserId_;
		EntryId_ = _1.EntryId_;
		ResultInfo_ = ((_1.ResultInfo_ != null) ? _1.ResultInfo_.Clone() : null);
		IsEnergy_ = _1.IsEnergy_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeRankResultInfoAck Clone()
	{
		return new CliqueChallengeRankResultInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CliqueChallengeRankResultInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeRankResultInfoAck _1)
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
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (!object.Equals(ResultInfo, _1.ResultInfo))
		{
			return false;
		}
		if (IsEnergy != _1.IsEnergy)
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EntryId);
		}
		if (ResultInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(ResultInfo);
		}
		if (IsEnergy)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsEnergy);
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
	public void MergeFrom(CliqueChallengeRankResultInfoAck _1)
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
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.ResultInfo_ != null)
		{
			if (ResultInfo_ == null)
			{
				ResultInfo_ = new ProCliqueChallengeScoreInfoFacade();
			}
			ResultInfo.MergeFrom(_1.ResultInfo);
		}
		if (_1.IsEnergy)
		{
			IsEnergy = _1.IsEnergy;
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
			case 24u:
				EntryId = _1.ReadInt32();
				break;
			case 34u:
				if (ResultInfo_ == null)
				{
					ResultInfo_ = new ProCliqueChallengeScoreInfoFacade();
				}
				_1.ReadMessage(ResultInfo_);
				break;
			case 40u:
				IsEnergy = _1.ReadBool();
				break;
			}
		}
	}
}
