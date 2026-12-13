using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeRankResultInfoReq : IMessage<CliqueChallengeRankResultInfoReq>, IMessage, IEquatable<CliqueChallengeRankResultInfoReq>, IDeepCloneable<CliqueChallengeRankResultInfoReq>
{
	private static readonly MessageParser<CliqueChallengeRankResultInfoReq> _parser = new MessageParser<CliqueChallengeRankResultInfoReq>(() => new CliqueChallengeRankResultInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int IsEnergyFieldNumber = 3;

	private bool IsEnergy_;

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeRankResultInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(15);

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
	public CliqueChallengeRankResultInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeRankResultInfoReq(CliqueChallengeRankResultInfoReq _1)
		: this()
	{
		UserId_ = _1.UserId_;
		EntryId_ = _1.EntryId_;
		IsEnergy_ = _1.IsEnergy_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeRankResultInfoReq Clone()
	{
		return new CliqueChallengeRankResultInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CliqueChallengeRankResultInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeRankResultInfoReq _1)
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
		if (EntryId != _1.EntryId)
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
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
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
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (IsEnergy)
		{
			_1.WriteRawTag(24);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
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
	public void MergeFrom(CliqueChallengeRankResultInfoReq _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.IsEnergy)
			{
				IsEnergy = _1.IsEnergy;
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
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				IsEnergy = _1.ReadBool();
				break;
			}
		}
	}
}
