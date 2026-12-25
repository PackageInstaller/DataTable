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
	public ProProcessingDelegateMissionInfo(ProProcessingDelegateMissionInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Characters_ = p1.Characters_.Clone();
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		IsCompleted_ = p1.IsCompleted_;
		GuildSharedInfo_ = ((p1.GuildSharedInfo_ != null) ? p1.GuildSharedInfo_.Clone() : null);
		GuildCooperateInfo_ = ((p1.GuildCooperateInfo_ != null) ? p1.GuildCooperateInfo_.Clone() : null);
		IsPendingTransformed_ = p1.IsPendingTransformed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProProcessingDelegateMissionInfo Clone()
	{
		return new ProProcessingDelegateMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProProcessingDelegateMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProProcessingDelegateMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!Characters_.Equals(p1.Characters_))
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (IsCompleted != p1.IsCompleted)
		{
			return false;
		}
		if (!object.Equals(GuildSharedInfo, p1.GuildSharedInfo))
		{
			return false;
		}
		if (!object.Equals(GuildCooperateInfo, p1.GuildCooperateInfo))
		{
			return false;
		}
		if (IsPendingTransformed != p1.IsPendingTransformed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		if (StartTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(EndTime);
		}
		if (IsCompleted)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsCompleted);
		}
		if (GuildSharedInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(GuildSharedInfo);
		}
		if (GuildCooperateInfo_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(GuildCooperateInfo);
		}
		if (IsPendingTransformed)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(IsPendingTransformed);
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
	public void MergeFrom(ProProcessingDelegateMissionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Id != 0)
		{
			Id = p1.Id;
		}
		Characters_.Add(p1.Characters_);
		if (p1.StartTime != 0L)
		{
			StartTime = p1.StartTime;
		}
		if (p1.EndTime != 0L)
		{
			EndTime = p1.EndTime;
		}
		if (p1.IsCompleted)
		{
			IsCompleted = p1.IsCompleted;
		}
		if (p1.GuildSharedInfo_ != null)
		{
			if (GuildSharedInfo_ == null)
			{
				GuildSharedInfo_ = new ProDelegateMissionGuildSharedInfo();
			}
			GuildSharedInfo.MergeFrom(p1.GuildSharedInfo);
		}
		if (p1.GuildCooperateInfo_ != null)
		{
			if (GuildCooperateInfo_ == null)
			{
				GuildCooperateInfo_ = new ProDelegateMissionGuildCooperateInfo();
			}
			GuildCooperateInfo.MergeFrom(p1.GuildCooperateInfo);
		}
		if (p1.IsPendingTransformed)
		{
			IsPendingTransformed = p1.IsPendingTransformed;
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
				Id = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				break;
			case 32u:
				StartTime = p1.ReadInt64();
				break;
			case 40u:
				EndTime = p1.ReadInt64();
				break;
			case 48u:
				IsCompleted = p1.ReadBool();
				break;
			case 58u:
				if (GuildSharedInfo_ == null)
				{
					GuildSharedInfo_ = new ProDelegateMissionGuildSharedInfo();
				}
				p1.ReadMessage(GuildSharedInfo_);
				break;
			case 66u:
				if (GuildCooperateInfo_ == null)
				{
					GuildCooperateInfo_ = new ProDelegateMissionGuildCooperateInfo();
				}
				p1.ReadMessage(GuildCooperateInfo_);
				break;
			case 72u:
				IsPendingTransformed = p1.ReadBool();
				break;
			}
		}
	}
}
