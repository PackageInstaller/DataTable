using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleReportWallShowInfo : IMessage<ProBattleReportWallShowInfo>, IMessage, IEquatable<ProBattleReportWallShowInfo>, IDeepCloneable<ProBattleReportWallShowInfo>
{
	private static readonly MessageParser<ProBattleReportWallShowInfo> _parser = new MessageParser<ProBattleReportWallShowInfo>(() => new ProBattleReportWallShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int WinCharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_WinCharIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> WinCharIds_ = new RepeatedField<int>();

	public const int LoseCharIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LoseCharIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> LoseCharIds_ = new RepeatedField<int>();

	public const int TagsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Tags_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> Tags_ = new RepeatedField<int>();

	public const int CreatedTimeFieldNumber = 6;

	private long CreatedTime_;

	public const int WatchCountFieldNumber = 7;

	private long WatchCount_;

	public const int IsLikeFieldNumber = 8;

	private bool IsLike_;

	public const int LikeCountFieldNumber = 9;

	private long LikeCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleReportWallShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(241);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> WinCharIds => WinCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LoseCharIds => LoseCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Tags => Tags_;

	[DebuggerNonUserCode]
	public long CreatedTime
	{
		get
		{
			return CreatedTime_;
		}
		set
		{
			CreatedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long WatchCount
	{
		get
		{
			return WatchCount_;
		}
		set
		{
			WatchCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsLike
	{
		get
		{
			return IsLike_;
		}
		set
		{
			IsLike_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LikeCount
	{
		get
		{
			return LikeCount_;
		}
		set
		{
			LikeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallShowInfo(ProBattleReportWallShowInfo p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		WinCharIds_ = p1.WinCharIds_.Clone();
		LoseCharIds_ = p1.LoseCharIds_.Clone();
		Tags_ = p1.Tags_.Clone();
		CreatedTime_ = p1.CreatedTime_;
		WatchCount_ = p1.WatchCount_;
		IsLike_ = p1.IsLike_;
		LikeCount_ = p1.LikeCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallShowInfo Clone()
	{
		return new ProBattleReportWallShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleReportWallShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleReportWallShowInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (!WinCharIds_.Equals(p1.WinCharIds_))
		{
			return false;
		}
		if (!LoseCharIds_.Equals(p1.LoseCharIds_))
		{
			return false;
		}
		if (!Tags_.Equals(p1.Tags_))
		{
			return false;
		}
		if (CreatedTime != p1.CreatedTime)
		{
			return false;
		}
		if (WatchCount != p1.WatchCount)
		{
			return false;
		}
		if (IsLike != p1.IsLike)
		{
			return false;
		}
		if (LikeCount != p1.LikeCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		num ^= WinCharIds_.GetHashCode();
		num ^= LoseCharIds_.GetHashCode();
		num ^= Tags_.GetHashCode();
		if (CreatedTime != 0L)
		{
			num ^= CreatedTime.GetHashCode();
		}
		if (WatchCount != 0L)
		{
			num ^= WatchCount.GetHashCode();
		}
		if (IsLike)
		{
			num ^= IsLike.GetHashCode();
		}
		if (LikeCount != 0L)
		{
			num ^= LikeCount.GetHashCode();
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
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		WinCharIds_.WriteTo(p1, _repeated_WinCharIds_codec);
		LoseCharIds_.WriteTo(p1, _repeated_LoseCharIds_codec);
		Tags_.WriteTo(p1, _repeated_Tags_codec);
		if (CreatedTime != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(CreatedTime);
		}
		if (WatchCount != 0L)
		{
			p1.WriteRawTag(56);
			p1.WriteInt64(WatchCount);
		}
		if (IsLike)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsLike);
		}
		if (LikeCount != 0L)
		{
			p1.WriteRawTag(72);
			p1.WriteInt64(LikeCount);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		num += WinCharIds_.CalculateSize(_repeated_WinCharIds_codec);
		num += LoseCharIds_.CalculateSize(_repeated_LoseCharIds_codec);
		num += Tags_.CalculateSize(_repeated_Tags_codec);
		if (CreatedTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreatedTime);
		}
		if (WatchCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(WatchCount);
		}
		if (IsLike)
		{
			num += 2;
		}
		if (LikeCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LikeCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleReportWallShowInfo p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			WinCharIds_.Add(p1.WinCharIds_);
			LoseCharIds_.Add(p1.LoseCharIds_);
			Tags_.Add(p1.Tags_);
			if (p1.CreatedTime != 0L)
			{
				CreatedTime = p1.CreatedTime;
			}
			if (p1.WatchCount != 0L)
			{
				WatchCount = p1.WatchCount;
			}
			if (p1.IsLike)
			{
				IsLike = p1.IsLike;
			}
			if (p1.LikeCount != 0L)
			{
				LikeCount = p1.LikeCount;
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
				InstanceId = p1.ReadUInt64();
				break;
			case 24u:
			case 26u:
				WinCharIds_.AddEntriesFrom(p1, _repeated_WinCharIds_codec);
				break;
			case 32u:
			case 34u:
				LoseCharIds_.AddEntriesFrom(p1, _repeated_LoseCharIds_codec);
				break;
			case 40u:
			case 42u:
				Tags_.AddEntriesFrom(p1, _repeated_Tags_codec);
				break;
			case 48u:
				CreatedTime = p1.ReadInt64();
				break;
			case 56u:
				WatchCount = p1.ReadInt64();
				break;
			case 64u:
				IsLike = p1.ReadBool();
				break;
			case 72u:
				LikeCount = p1.ReadInt64();
				break;
			}
		}
	}
}
