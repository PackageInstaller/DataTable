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
	public ProHotSpringRoleInfo(ProHotSpringRoleInfo _1)
		: this()
	{
		RoleId_ = _1.RoleId_;
		MeetCount_ = _1.MeetCount_;
		HeartCount_ = _1.HeartCount_;
		FinishWishCount_ = _1.FinishWishCount_;
		FinishTimeLimitWishCount_ = _1.FinishTimeLimitWishCount_;
		Feeling_ = _1.Feeling_;
		FeelingRewardRecords_ = _1.FeelingRewardRecords_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHotSpringRoleInfo Clone()
	{
		return new ProHotSpringRoleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHotSpringRoleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHotSpringRoleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RoleId != _1.RoleId)
		{
			return false;
		}
		if (MeetCount != _1.MeetCount)
		{
			return false;
		}
		if (HeartCount != _1.HeartCount)
		{
			return false;
		}
		if (FinishWishCount != _1.FinishWishCount)
		{
			return false;
		}
		if (FinishTimeLimitWishCount != _1.FinishTimeLimitWishCount)
		{
			return false;
		}
		if (Feeling != _1.Feeling)
		{
			return false;
		}
		if (!FeelingRewardRecords_.Equals(_1.FeelingRewardRecords_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (RoleId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RoleId);
		}
		if (MeetCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MeetCount);
		}
		if (HeartCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(HeartCount);
		}
		if (FinishWishCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FinishWishCount);
		}
		if (FinishTimeLimitWishCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FinishTimeLimitWishCount);
		}
		if (Feeling != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Feeling);
		}
		FeelingRewardRecords_.WriteTo(_1, _repeated_FeelingRewardRecords_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProHotSpringRoleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.RoleId != 0)
			{
				RoleId = _1.RoleId;
			}
			if (_1.MeetCount != 0)
			{
				MeetCount = _1.MeetCount;
			}
			if (_1.HeartCount != 0)
			{
				HeartCount = _1.HeartCount;
			}
			if (_1.FinishWishCount != 0)
			{
				FinishWishCount = _1.FinishWishCount;
			}
			if (_1.FinishTimeLimitWishCount != 0)
			{
				FinishTimeLimitWishCount = _1.FinishTimeLimitWishCount;
			}
			if (_1.Feeling != 0)
			{
				Feeling = _1.Feeling;
			}
			FeelingRewardRecords_.Add(_1.FeelingRewardRecords_);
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
				RoleId = _1.ReadInt32();
				break;
			case 16u:
				MeetCount = _1.ReadInt32();
				break;
			case 24u:
				HeartCount = _1.ReadInt32();
				break;
			case 32u:
				FinishWishCount = _1.ReadInt32();
				break;
			case 40u:
				FinishTimeLimitWishCount = _1.ReadInt32();
				break;
			case 48u:
				Feeling = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				FeelingRewardRecords_.AddEntriesFrom(_1, _repeated_FeelingRewardRecords_codec);
				break;
			}
		}
	}
}
