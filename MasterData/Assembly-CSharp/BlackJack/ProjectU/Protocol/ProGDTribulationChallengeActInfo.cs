using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGDTribulationChallengeActInfo : IMessage<ProGDTribulationChallengeActInfo>, IMessage, IEquatable<ProGDTribulationChallengeActInfo>, IDeepCloneable<ProGDTribulationChallengeActInfo>
{
	private static readonly MessageParser<ProGDTribulationChallengeActInfo> _parser = new MessageParser<ProGDTribulationChallengeActInfo>(() => new ProGDTribulationChallengeActInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int ActivityId_;

	public const int RewardGetFieldNumber = 2;

	private int RewardGet_;

	public const int HisTurnCountFieldNumber = 3;

	private int HisTurnCount_;

	public const int PassOneFieldNumber = 4;

	private bool PassOne_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGDTribulationChallengeActInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardGet
	{
		get
		{
			return RewardGet_;
		}
		set
		{
			RewardGet_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HisTurnCount
	{
		get
		{
			return HisTurnCount_;
		}
		set
		{
			HisTurnCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PassOne
	{
		get
		{
			return PassOne_;
		}
		set
		{
			PassOne_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGDTribulationChallengeActInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGDTribulationChallengeActInfo(ProGDTribulationChallengeActInfo _1)
		: this()
	{
		ActivityId_ = _1.ActivityId_;
		RewardGet_ = _1.RewardGet_;
		HisTurnCount_ = _1.HisTurnCount_;
		PassOne_ = _1.PassOne_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationChallengeActInfo Clone()
	{
		return new ProGDTribulationChallengeActInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGDTribulationChallengeActInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationChallengeActInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (RewardGet != _1.RewardGet)
		{
			return false;
		}
		if (HisTurnCount != _1.HisTurnCount)
		{
			return false;
		}
		if (PassOne != _1.PassOne)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (RewardGet != 0)
		{
			num ^= RewardGet.GetHashCode();
		}
		if (HisTurnCount != 0)
		{
			num ^= HisTurnCount.GetHashCode();
		}
		if (PassOne)
		{
			num ^= PassOne.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActivityId);
		}
		if (RewardGet != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RewardGet);
		}
		if (HisTurnCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(HisTurnCount);
		}
		if (PassOne)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(PassOne);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (RewardGet != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardGet);
		}
		if (HisTurnCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HisTurnCount);
		}
		if (PassOne)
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
	public void MergeFrom(ProGDTribulationChallengeActInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.RewardGet != 0)
			{
				RewardGet = _1.RewardGet;
			}
			if (_1.HisTurnCount != 0)
			{
				HisTurnCount = _1.HisTurnCount;
			}
			if (_1.PassOne)
			{
				PassOne = _1.PassOne;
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
			case 8u:
				ActivityId = _1.ReadInt32();
				break;
			case 16u:
				RewardGet = _1.ReadInt32();
				break;
			case 24u:
				HisTurnCount = _1.ReadInt32();
				break;
			case 32u:
				PassOne = _1.ReadBool();
				break;
			}
		}
	}
}
