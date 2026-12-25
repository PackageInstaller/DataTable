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
	public ProGDTribulationChallengeActInfo(ProGDTribulationChallengeActInfo p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		RewardGet_ = p1.RewardGet_;
		HisTurnCount_ = p1.HisTurnCount_;
		PassOne_ = p1.PassOne_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationChallengeActInfo Clone()
	{
		return new ProGDTribulationChallengeActInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGDTribulationChallengeActInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationChallengeActInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (RewardGet != p1.RewardGet)
		{
			return false;
		}
		if (HisTurnCount != p1.HisTurnCount)
		{
			return false;
		}
		if (PassOne != p1.PassOne)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ActivityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActivityId);
		}
		if (RewardGet != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RewardGet);
		}
		if (HisTurnCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HisTurnCount);
		}
		if (PassOne)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(PassOne);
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
	public void MergeFrom(ProGDTribulationChallengeActInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.RewardGet != 0)
			{
				RewardGet = p1.RewardGet;
			}
			if (p1.HisTurnCount != 0)
			{
				HisTurnCount = p1.HisTurnCount;
			}
			if (p1.PassOne)
			{
				PassOne = p1.PassOne;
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
			case 8u:
				ActivityId = p1.ReadInt32();
				break;
			case 16u:
				RewardGet = p1.ReadInt32();
				break;
			case 24u:
				HisTurnCount = p1.ReadInt32();
				break;
			case 32u:
				PassOne = p1.ReadBool();
				break;
			}
		}
	}
}
