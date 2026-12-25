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
	public ProSecretsDailyCopyInfo(ProSecretsDailyCopyInfo p1)
		: this()
	{
		CopyType_ = p1.CopyType_;
		CompletedSections_ = p1.CompletedSections_.Clone();
		DailyCompletedTimes_ = p1.DailyCompletedTimes_;
		DailyChallengeTimes_ = p1.DailyChallengeTimes_;
		ArrestWarrantInfo_ = ((p1.ArrestWarrantInfo_ != null) ? p1.ArrestWarrantInfo_.Clone() : null);
		DailyRewardTimesNeverExpires_ = p1.DailyRewardTimesNeverExpires_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSecretsDailyCopyInfo Clone()
	{
		return new ProSecretsDailyCopyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSecretsDailyCopyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSecretsDailyCopyInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CopyType != p1.CopyType)
		{
			return false;
		}
		if (!CompletedSections_.Equals(p1.CompletedSections_))
		{
			return false;
		}
		if (DailyCompletedTimes != p1.DailyCompletedTimes)
		{
			return false;
		}
		if (DailyChallengeTimes != p1.DailyChallengeTimes)
		{
			return false;
		}
		if (!object.Equals(ArrestWarrantInfo, p1.ArrestWarrantInfo))
		{
			return false;
		}
		if (DailyRewardTimesNeverExpires != p1.DailyRewardTimesNeverExpires)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CopyType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CopyType);
		}
		CompletedSections_.WriteTo(p1, _repeated_CompletedSections_codec);
		if (DailyCompletedTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DailyCompletedTimes);
		}
		if (DailyChallengeTimes != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DailyChallengeTimes);
		}
		if (ArrestWarrantInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(ArrestWarrantInfo);
		}
		if (DailyRewardTimesNeverExpires != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DailyRewardTimesNeverExpires);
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
	public void MergeFrom(ProSecretsDailyCopyInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CopyType != 0)
		{
			CopyType = p1.CopyType;
		}
		CompletedSections_.Add(p1.CompletedSections_);
		if (p1.DailyCompletedTimes != 0)
		{
			DailyCompletedTimes = p1.DailyCompletedTimes;
		}
		if (p1.DailyChallengeTimes != 0)
		{
			DailyChallengeTimes = p1.DailyChallengeTimes;
		}
		if (p1.ArrestWarrantInfo_ != null)
		{
			if (ArrestWarrantInfo_ == null)
			{
				ArrestWarrantInfo_ = new ProArrestWarrantInfo();
			}
			ArrestWarrantInfo.MergeFrom(p1.ArrestWarrantInfo);
		}
		if (p1.DailyRewardTimesNeverExpires != 0)
		{
			DailyRewardTimesNeverExpires = p1.DailyRewardTimesNeverExpires;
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
				CopyType = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CompletedSections_.AddEntriesFrom(p1, _repeated_CompletedSections_codec);
				break;
			case 24u:
				DailyCompletedTimes = p1.ReadInt32();
				break;
			case 32u:
				DailyChallengeTimes = p1.ReadInt32();
				break;
			case 42u:
				if (ArrestWarrantInfo_ == null)
				{
					ArrestWarrantInfo_ = new ProArrestWarrantInfo();
				}
				p1.ReadMessage(ArrestWarrantInfo_);
				break;
			case 48u:
				DailyRewardTimesNeverExpires = p1.ReadInt32();
				break;
			}
		}
	}
}
