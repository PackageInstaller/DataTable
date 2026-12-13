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
	public ProBattleReportWallShowInfo(ProBattleReportWallShowInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		WinCharIds_ = _1.WinCharIds_.Clone();
		LoseCharIds_ = _1.LoseCharIds_.Clone();
		Tags_ = _1.Tags_.Clone();
		CreatedTime_ = _1.CreatedTime_;
		WatchCount_ = _1.WatchCount_;
		IsLike_ = _1.IsLike_;
		LikeCount_ = _1.LikeCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallShowInfo Clone()
	{
		return new ProBattleReportWallShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleReportWallShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleReportWallShowInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!WinCharIds_.Equals(_1.WinCharIds_))
		{
			return false;
		}
		if (!LoseCharIds_.Equals(_1.LoseCharIds_))
		{
			return false;
		}
		if (!Tags_.Equals(_1.Tags_))
		{
			return false;
		}
		if (CreatedTime != _1.CreatedTime)
		{
			return false;
		}
		if (WatchCount != _1.WatchCount)
		{
			return false;
		}
		if (IsLike != _1.IsLike)
		{
			return false;
		}
		if (LikeCount != _1.LikeCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		WinCharIds_.WriteTo(_1, _repeated_WinCharIds_codec);
		LoseCharIds_.WriteTo(_1, _repeated_LoseCharIds_codec);
		Tags_.WriteTo(_1, _repeated_Tags_codec);
		if (CreatedTime != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(CreatedTime);
		}
		if (WatchCount != 0L)
		{
			_1.WriteRawTag(56);
			_1.WriteInt64(WatchCount);
		}
		if (IsLike)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsLike);
		}
		if (LikeCount != 0L)
		{
			_1.WriteRawTag(72);
			_1.WriteInt64(LikeCount);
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
	public void MergeFrom(ProBattleReportWallShowInfo _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			WinCharIds_.Add(_1.WinCharIds_);
			LoseCharIds_.Add(_1.LoseCharIds_);
			Tags_.Add(_1.Tags_);
			if (_1.CreatedTime != 0L)
			{
				CreatedTime = _1.CreatedTime;
			}
			if (_1.WatchCount != 0L)
			{
				WatchCount = _1.WatchCount;
			}
			if (_1.IsLike)
			{
				IsLike = _1.IsLike;
			}
			if (_1.LikeCount != 0L)
			{
				LikeCount = _1.LikeCount;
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
				InstanceId = _1.ReadUInt64();
				break;
			case 24u:
			case 26u:
				WinCharIds_.AddEntriesFrom(_1, _repeated_WinCharIds_codec);
				break;
			case 32u:
			case 34u:
				LoseCharIds_.AddEntriesFrom(_1, _repeated_LoseCharIds_codec);
				break;
			case 40u:
			case 42u:
				Tags_.AddEntriesFrom(_1, _repeated_Tags_codec);
				break;
			case 48u:
				CreatedTime = _1.ReadInt64();
				break;
			case 56u:
				WatchCount = _1.ReadInt64();
				break;
			case 64u:
				IsLike = _1.ReadBool();
				break;
			case 72u:
				LikeCount = _1.ReadInt64();
				break;
			}
		}
	}
}
