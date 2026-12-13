using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProProcessingDelegateMissionInfo : IMessage<ProProcessingDelegateMissionInfo>, IMessage, IEquatable<ProProcessingDelegateMissionInfo>, IDeepCloneable<ProProcessingDelegateMissionInfo>
{
	private static readonly MessageParser<ProProcessingDelegateMissionInfo> _parser = new MessageParser<ProProcessingDelegateMissionInfo>(() => new ProProcessingDelegateMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int CharactersFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Characters_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> Characters_ = new RepeatedField<int>();

	public const int StartTimeFieldNumber = 4;

	private long StartTime_;

	public const int EndTimeFieldNumber = 5;

	private long EndTime_;

	public const int IsCompletedFieldNumber = 6;

	private bool IsCompleted_;

	public const int GuildSharedInfoFieldNumber = 7;

	private ProDelegateMissionGuildSharedInfo GuildSharedInfo_;

	public const int GuildCooperateInfoFieldNumber = 8;

	private ProDelegateMissionGuildCooperateInfo GuildCooperateInfo_;

	public const int IsPendingTransformedFieldNumber = 9;

	private bool IsPendingTransformed_;

	[DebuggerNonUserCode]
	public static MessageParser<ProProcessingDelegateMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(97);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Characters => Characters_;

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCompleted
	{
		get
		{
			return IsCompleted_;
		}
		set
		{
			IsCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionGuildSharedInfo GuildSharedInfo
	{
		get
		{
			return GuildSharedInfo_;
		}
		set
		{
			GuildSharedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionGuildCooperateInfo GuildCooperateInfo
	{
		get
		{
			return GuildCooperateInfo_;
		}
		set
		{
			GuildCooperateInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsPendingTransformed
	{
		get
		{
			return IsPendingTransformed_;
		}
		set
		{
			IsPendingTransformed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProProcessingDelegateMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProProcessingDelegateMissionInfo(ProProcessingDelegateMissionInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Characters_ = _1.Characters_.Clone();
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		IsCompleted_ = _1.IsCompleted_;
		GuildSharedInfo_ = ((_1.GuildSharedInfo_ != null) ? _1.GuildSharedInfo_.Clone() : null);
		GuildCooperateInfo_ = ((_1.GuildCooperateInfo_ != null) ? _1.GuildCooperateInfo_.Clone() : null);
		IsPendingTransformed_ = _1.IsPendingTransformed_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProProcessingDelegateMissionInfo Clone()
	{
		return new ProProcessingDelegateMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProProcessingDelegateMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProProcessingDelegateMissionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!Characters_.Equals(_1.Characters_))
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (IsCompleted != _1.IsCompleted)
		{
			return false;
		}
		if (!object.Equals(GuildSharedInfo, _1.GuildSharedInfo))
		{
			return false;
		}
		if (!object.Equals(GuildCooperateInfo, _1.GuildCooperateInfo))
		{
			return false;
		}
		if (IsPendingTransformed != _1.IsPendingTransformed)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= Characters_.GetHashCode();
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (IsCompleted)
		{
			num ^= IsCompleted.GetHashCode();
		}
		if (GuildSharedInfo_ != null)
		{
			num ^= GuildSharedInfo.GetHashCode();
		}
		if (GuildCooperateInfo_ != null)
		{
			num ^= GuildCooperateInfo.GetHashCode();
		}
		if (IsPendingTransformed)
		{
			num ^= IsPendingTransformed.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		Characters_.WriteTo(_1, _repeated_Characters_codec);
		if (StartTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(EndTime);
		}
		if (IsCompleted)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsCompleted);
		}
		if (GuildSharedInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(GuildSharedInfo);
		}
		if (GuildCooperateInfo_ != null)
		{
			_1.WriteRawTag(66);
			_1.WriteMessage(GuildCooperateInfo);
		}
		if (IsPendingTransformed)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(IsPendingTransformed);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (IsCompleted)
		{
			num += 2;
		}
		if (GuildSharedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildSharedInfo);
		}
		if (GuildCooperateInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildCooperateInfo);
		}
		if (IsPendingTransformed)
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
	public void MergeFrom(ProProcessingDelegateMissionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Id != 0)
		{
			Id = _1.Id;
		}
		Characters_.Add(_1.Characters_);
		if (_1.StartTime != 0L)
		{
			StartTime = _1.StartTime;
		}
		if (_1.EndTime != 0L)
		{
			EndTime = _1.EndTime;
		}
		if (_1.IsCompleted)
		{
			IsCompleted = _1.IsCompleted;
		}
		if (_1.GuildSharedInfo_ != null)
		{
			if (GuildSharedInfo_ == null)
			{
				GuildSharedInfo_ = new ProDelegateMissionGuildSharedInfo();
			}
			GuildSharedInfo.MergeFrom(_1.GuildSharedInfo);
		}
		if (_1.GuildCooperateInfo_ != null)
		{
			if (GuildCooperateInfo_ == null)
			{
				GuildCooperateInfo_ = new ProDelegateMissionGuildCooperateInfo();
			}
			GuildCooperateInfo.MergeFrom(_1.GuildCooperateInfo);
		}
		if (_1.IsPendingTransformed)
		{
			IsPendingTransformed = _1.IsPendingTransformed;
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
				Id = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				Characters_.AddEntriesFrom(_1, _repeated_Characters_codec);
				break;
			case 32u:
				StartTime = _1.ReadInt64();
				break;
			case 40u:
				EndTime = _1.ReadInt64();
				break;
			case 48u:
				IsCompleted = _1.ReadBool();
				break;
			case 58u:
				if (GuildSharedInfo_ == null)
				{
					GuildSharedInfo_ = new ProDelegateMissionGuildSharedInfo();
				}
				_1.ReadMessage(GuildSharedInfo_);
				break;
			case 66u:
				if (GuildCooperateInfo_ == null)
				{
					GuildCooperateInfo_ = new ProDelegateMissionGuildCooperateInfo();
				}
				_1.ReadMessage(GuildCooperateInfo_);
				break;
			case 72u:
				IsPendingTransformed = _1.ReadBool();
				break;
			}
		}
	}
}
