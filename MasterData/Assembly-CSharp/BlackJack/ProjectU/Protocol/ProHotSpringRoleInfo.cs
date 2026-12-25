using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHotSpringRoleInfo : IMessage<ProHotSpringRoleInfo>, IMessage, IEquatable<ProHotSpringRoleInfo>, IDeepCloneable<ProHotSpringRoleInfo>
{
	private static readonly MessageParser<ProHotSpringRoleInfo> _parser = new MessageParser<ProHotSpringRoleInfo>(() => new ProHotSpringRoleInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int RoleId_;

	public const int MeetCountFieldNumber = 2;

	private int MeetCount_;

	public const int HeartCountFieldNumber = 3;

	private int HeartCount_;

	public const int FinishWishCountFieldNumber = 4;

	private int FinishWishCount_;

	public const int FinishTimeLimitWishCountFieldNumber = 5;

	private int FinishTimeLimitWishCount_;

	public const int FeelingFieldNumber = 6;

	private int Feeling_;

	public const int FeelingRewardRecordsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_FeelingRewardRecords_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> FeelingRewardRecords_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProHotSpringRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(90);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RoleId
	{
		get
		{
			return RoleId_;
		}
		set
		{
			RoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MeetCount
	{
		get
		{
			return MeetCount_;
		}
		set
		{
			MeetCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeartCount
	{
		get
		{
			return HeartCount_;
		}
		set
		{
			HeartCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FinishWishCount
	{
		get
		{
			return FinishWishCount_;
		}
		set
		{
			FinishWishCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FinishTimeLimitWishCount
	{
		get
		{
			return FinishTimeLimitWishCount_;
		}
		set
		{
			FinishTimeLimitWishCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Feeling
	{
		get
		{
			return Feeling_;
		}
		set
		{
			Feeling_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FeelingRewardRecords => FeelingRewardRecords_;

	[DebuggerNonUserCode]
	public ProHotSpringRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHotSpringRoleInfo(ProHotSpringRoleInfo p1)
		: this()
	{
		RoleId_ = p1.RoleId_;
		MeetCount_ = p1.MeetCount_;
		HeartCount_ = p1.HeartCount_;
		FinishWishCount_ = p1.FinishWishCount_;
		FinishTimeLimitWishCount_ = p1.FinishTimeLimitWishCount_;
		Feeling_ = p1.Feeling_;
		FeelingRewardRecords_ = p1.FeelingRewardRecords_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHotSpringRoleInfo Clone()
	{
		return new ProHotSpringRoleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHotSpringRoleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHotSpringRoleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RoleId != p1.RoleId)
		{
			return false;
		}
		if (MeetCount != p1.MeetCount)
		{
			return false;
		}
		if (HeartCount != p1.HeartCount)
		{
			return false;
		}
		if (FinishWishCount != p1.FinishWishCount)
		{
			return false;
		}
		if (FinishTimeLimitWishCount != p1.FinishTimeLimitWishCount)
		{
			return false;
		}
		if (Feeling != p1.Feeling)
		{
			return false;
		}
		if (!FeelingRewardRecords_.Equals(p1.FeelingRewardRecords_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (MeetCount != 0)
		{
			num ^= MeetCount.GetHashCode();
		}
		if (HeartCount != 0)
		{
			num ^= HeartCount.GetHashCode();
		}
		if (FinishWishCount != 0)
		{
			num ^= FinishWishCount.GetHashCode();
		}
		if (FinishTimeLimitWishCount != 0)
		{
			num ^= FinishTimeLimitWishCount.GetHashCode();
		}
		if (Feeling != 0)
		{
			num ^= Feeling.GetHashCode();
		}
		num ^= FeelingRewardRecords_.GetHashCode();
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
		if (RoleId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RoleId);
		}
		if (MeetCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MeetCount);
		}
		if (HeartCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HeartCount);
		}
		if (FinishWishCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FinishWishCount);
		}
		if (FinishTimeLimitWishCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FinishTimeLimitWishCount);
		}
		if (Feeling != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Feeling);
		}
		FeelingRewardRecords_.WriteTo(p1, _repeated_FeelingRewardRecords_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (MeetCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MeetCount);
		}
		if (HeartCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeartCount);
		}
		if (FinishWishCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinishWishCount);
		}
		if (FinishTimeLimitWishCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinishTimeLimitWishCount);
		}
		if (Feeling != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Feeling);
		}
		num += FeelingRewardRecords_.CalculateSize(_repeated_FeelingRewardRecords_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHotSpringRoleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.RoleId != 0)
			{
				RoleId = p1.RoleId;
			}
			if (p1.MeetCount != 0)
			{
				MeetCount = p1.MeetCount;
			}
			if (p1.HeartCount != 0)
			{
				HeartCount = p1.HeartCount;
			}
			if (p1.FinishWishCount != 0)
			{
				FinishWishCount = p1.FinishWishCount;
			}
			if (p1.FinishTimeLimitWishCount != 0)
			{
				FinishTimeLimitWishCount = p1.FinishTimeLimitWishCount;
			}
			if (p1.Feeling != 0)
			{
				Feeling = p1.Feeling;
			}
			FeelingRewardRecords_.Add(p1.FeelingRewardRecords_);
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
				RoleId = p1.ReadInt32();
				break;
			case 16u:
				MeetCount = p1.ReadInt32();
				break;
			case 24u:
				HeartCount = p1.ReadInt32();
				break;
			case 32u:
				FinishWishCount = p1.ReadInt32();
				break;
			case 40u:
				FinishTimeLimitWishCount = p1.ReadInt32();
				break;
			case 48u:
				Feeling = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				FeelingRewardRecords_.AddEntriesFrom(p1, _repeated_FeelingRewardRecords_codec);
				break;
			}
		}
	}
}
