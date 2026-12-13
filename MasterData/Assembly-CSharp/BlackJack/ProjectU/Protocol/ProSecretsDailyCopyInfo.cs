using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSecretsDailyCopyInfo : IMessage<ProSecretsDailyCopyInfo>, IMessage, IEquatable<ProSecretsDailyCopyInfo>, IDeepCloneable<ProSecretsDailyCopyInfo>
{
	private static readonly MessageParser<ProSecretsDailyCopyInfo> _parser = new MessageParser<ProSecretsDailyCopyInfo>(() => new ProSecretsDailyCopyInfo());

	private UnknownFieldSet _unknownFields;

	public const int CopyTypeFieldNumber = 1;

	private int CopyType_;

	public const int CompletedSectionsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CompletedSections_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CompletedSections_ = new RepeatedField<int>();

	public const int DailyCompletedTimesFieldNumber = 3;

	private int DailyCompletedTimes_;

	public const int DailyChallengeTimesFieldNumber = 4;

	private int DailyChallengeTimes_;

	public const int ArrestWarrantInfoFieldNumber = 5;

	private ProArrestWarrantInfo ArrestWarrantInfo_;

	public const int DailyRewardTimesNeverExpiresFieldNumber = 6;

	private int DailyRewardTimesNeverExpires_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSecretsDailyCopyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(116);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CopyType
	{
		get
		{
			return CopyType_;
		}
		set
		{
			CopyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedSections => CompletedSections_;

	[DebuggerNonUserCode]
	public int DailyCompletedTimes
	{
		get
		{
			return DailyCompletedTimes_;
		}
		set
		{
			DailyCompletedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyChallengeTimes
	{
		get
		{
			return DailyChallengeTimes_;
		}
		set
		{
			DailyChallengeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProArrestWarrantInfo ArrestWarrantInfo
	{
		get
		{
			return ArrestWarrantInfo_;
		}
		set
		{
			ArrestWarrantInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyRewardTimesNeverExpires
	{
		get
		{
			return DailyRewardTimesNeverExpires_;
		}
		set
		{
			DailyRewardTimesNeverExpires_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSecretsDailyCopyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSecretsDailyCopyInfo(ProSecretsDailyCopyInfo _1)
		: this()
	{
		CopyType_ = _1.CopyType_;
		CompletedSections_ = _1.CompletedSections_.Clone();
		DailyCompletedTimes_ = _1.DailyCompletedTimes_;
		DailyChallengeTimes_ = _1.DailyChallengeTimes_;
		ArrestWarrantInfo_ = ((_1.ArrestWarrantInfo_ != null) ? _1.ArrestWarrantInfo_.Clone() : null);
		DailyRewardTimesNeverExpires_ = _1.DailyRewardTimesNeverExpires_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSecretsDailyCopyInfo Clone()
	{
		return new ProSecretsDailyCopyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSecretsDailyCopyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSecretsDailyCopyInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CopyType != _1.CopyType)
		{
			return false;
		}
		if (!CompletedSections_.Equals(_1.CompletedSections_))
		{
			return false;
		}
		if (DailyCompletedTimes != _1.DailyCompletedTimes)
		{
			return false;
		}
		if (DailyChallengeTimes != _1.DailyChallengeTimes)
		{
			return false;
		}
		if (!object.Equals(ArrestWarrantInfo, _1.ArrestWarrantInfo))
		{
			return false;
		}
		if (DailyRewardTimesNeverExpires != _1.DailyRewardTimesNeverExpires)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CopyType != 0)
		{
			num ^= CopyType.GetHashCode();
		}
		num ^= CompletedSections_.GetHashCode();
		if (DailyCompletedTimes != 0)
		{
			num ^= DailyCompletedTimes.GetHashCode();
		}
		if (DailyChallengeTimes != 0)
		{
			num ^= DailyChallengeTimes.GetHashCode();
		}
		if (ArrestWarrantInfo_ != null)
		{
			num ^= ArrestWarrantInfo.GetHashCode();
		}
		if (DailyRewardTimesNeverExpires != 0)
		{
			num ^= DailyRewardTimesNeverExpires.GetHashCode();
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
		if (CopyType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CopyType);
		}
		CompletedSections_.WriteTo(_1, _repeated_CompletedSections_codec);
		if (DailyCompletedTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DailyCompletedTimes);
		}
		if (DailyChallengeTimes != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DailyChallengeTimes);
		}
		if (ArrestWarrantInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(ArrestWarrantInfo);
		}
		if (DailyRewardTimesNeverExpires != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DailyRewardTimesNeverExpires);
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
		if (CopyType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CopyType);
		}
		num += CompletedSections_.CalculateSize(_repeated_CompletedSections_codec);
		if (DailyCompletedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyCompletedTimes);
		}
		if (DailyChallengeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyChallengeTimes);
		}
		if (ArrestWarrantInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ArrestWarrantInfo);
		}
		if (DailyRewardTimesNeverExpires != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyRewardTimesNeverExpires);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSecretsDailyCopyInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CopyType != 0)
		{
			CopyType = _1.CopyType;
		}
		CompletedSections_.Add(_1.CompletedSections_);
		if (_1.DailyCompletedTimes != 0)
		{
			DailyCompletedTimes = _1.DailyCompletedTimes;
		}
		if (_1.DailyChallengeTimes != 0)
		{
			DailyChallengeTimes = _1.DailyChallengeTimes;
		}
		if (_1.ArrestWarrantInfo_ != null)
		{
			if (ArrestWarrantInfo_ == null)
			{
				ArrestWarrantInfo_ = new ProArrestWarrantInfo();
			}
			ArrestWarrantInfo.MergeFrom(_1.ArrestWarrantInfo);
		}
		if (_1.DailyRewardTimesNeverExpires != 0)
		{
			DailyRewardTimesNeverExpires = _1.DailyRewardTimesNeverExpires;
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
				CopyType = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CompletedSections_.AddEntriesFrom(_1, _repeated_CompletedSections_codec);
				break;
			case 24u:
				DailyCompletedTimes = _1.ReadInt32();
				break;
			case 32u:
				DailyChallengeTimes = _1.ReadInt32();
				break;
			case 42u:
				if (ArrestWarrantInfo_ == null)
				{
					ArrestWarrantInfo_ = new ProArrestWarrantInfo();
				}
				_1.ReadMessage(ArrestWarrantInfo_);
				break;
			case 48u:
				DailyRewardTimesNeverExpires = _1.ReadInt32();
				break;
			}
		}
	}
}
