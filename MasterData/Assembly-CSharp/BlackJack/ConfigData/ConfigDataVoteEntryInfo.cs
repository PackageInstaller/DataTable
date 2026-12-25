using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataVoteEntryInfo : IMessage<ConfigDataVoteEntryInfo>, IMessage, IEquatable<ConfigDataVoteEntryInfo>, IDeepCloneable<ConfigDataVoteEntryInfo>
{
	private static readonly MessageParser<ConfigDataVoteEntryInfo> _parser = new MessageParser<ConfigDataVoteEntryInfo>(() => new ConfigDataVoteEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StartTimeFieldNumber = 3;

	private string StartTime_ = "";

	public const int VoteEndTimeFieldNumber = 4;

	private string VoteEndTime_ = "";

	public const int EndTimeFieldNumber = 5;

	private string EndTime_ = "";

	public const int VoteItemIdFieldNumber = 6;

	private int VoteItemId_;

	public const int InitVoteNumFieldNumber = 7;

	private int InitVoteNum_;

	public const int VoteLevelFieldNumber = 8;

	private int VoteLevel_;

	public const int VoteItemIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_VoteItemIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> VoteItemIds_ = CommonFields.DefaultInts;

	public const int DescriptionFieldNumber = 10;

	private int Description_;

	public DateTime StartTimeDT { get; set; }

	public DateTime VoteEndTimeDT { get; set; }

	public DateTime EndTimeDT { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataVoteEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataVoteEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string VoteEndTime
	{
		get
		{
			return VoteEndTime_;
		}
		set
		{
			VoteEndTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int VoteItemId
	{
		get
		{
			return VoteItemId_;
		}
		set
		{
			VoteItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitVoteNum
	{
		get
		{
			return InitVoteNum_;
		}
		set
		{
			InitVoteNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VoteLevel
	{
		get
		{
			return VoteLevel_;
		}
		set
		{
			VoteLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> VoteItemIds => VoteItemIds_;

	[DebuggerNonUserCode]
	public int Description
	{
		get
		{
			return Description_;
		}
		set
		{
			Description_ = value;
		}
	}

	public bool IsValidOrWillValid(DateTime p1)
	{
		return p1 < EndTimeDT;
	}

	[DebuggerNonUserCode]
	public ConfigDataVoteEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataVoteEntryInfo(ConfigDataVoteEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StartTime_ = p1.StartTime_;
		VoteEndTime_ = p1.VoteEndTime_;
		EndTime_ = p1.EndTime_;
		VoteItemId_ = p1.VoteItemId_;
		InitVoteNum_ = p1.InitVoteNum_;
		VoteLevel_ = p1.VoteLevel_;
		VoteItemIds_ = p1.VoteItemIds_.Clone();
		Description_ = p1.Description_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataVoteEntryInfo Clone()
	{
		return new ConfigDataVoteEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataVoteEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataVoteEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (VoteEndTime != p1.VoteEndTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (VoteItemId != p1.VoteItemId)
		{
			return false;
		}
		if (InitVoteNum != p1.InitVoteNum)
		{
			return false;
		}
		if (VoteLevel != p1.VoteLevel)
		{
			return false;
		}
		if (!VoteItemIds_.Equals(p1.VoteItemIds_))
		{
			return false;
		}
		if (Description != p1.Description)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (StartTime.Length != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (VoteEndTime.Length != 0)
		{
			num ^= VoteEndTime.GetHashCode();
		}
		if (EndTime.Length != 0)
		{
			num ^= EndTime.GetHashCode();
		}
		if (VoteItemId != 0)
		{
			num ^= VoteItemId.GetHashCode();
		}
		if (InitVoteNum != 0)
		{
			num ^= InitVoteNum.GetHashCode();
		}
		if (VoteLevel != 0)
		{
			num ^= VoteLevel.GetHashCode();
		}
		num ^= VoteItemIds_.GetHashCode();
		if (Description != 0)
		{
			num ^= Description.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (StartTime.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(StartTime);
		}
		if (VoteEndTime.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(VoteEndTime);
		}
		if (EndTime.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(EndTime);
		}
		if (VoteItemId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(VoteItemId);
		}
		if (InitVoteNum != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(InitVoteNum);
		}
		if (VoteLevel != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(VoteLevel);
		}
		VoteItemIds_.WriteTo(p1, _repeated_VoteItemIds_codec);
		if (Description != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Description);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (StartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTime);
		}
		if (VoteEndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(VoteEndTime);
		}
		if (EndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndTime);
		}
		if (VoteItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VoteItemId);
		}
		if (InitVoteNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitVoteNum);
		}
		if (VoteLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VoteLevel);
		}
		num += VoteItemIds_.CalculateSize(_repeated_VoteItemIds_codec);
		if (Description != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Description);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataVoteEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.StartTime.Length != 0)
		{
			StartTime = p1.StartTime;
		}
		if (p1.VoteEndTime.Length != 0)
		{
			VoteEndTime = p1.VoteEndTime;
		}
		if (p1.EndTime.Length != 0)
		{
			EndTime = p1.EndTime;
		}
		if (p1.VoteItemId != 0)
		{
			VoteItemId = p1.VoteItemId;
		}
		if (p1.InitVoteNum != 0)
		{
			InitVoteNum = p1.InitVoteNum;
		}
		if (p1.VoteLevel != 0)
		{
			VoteLevel = p1.VoteLevel;
		}
		if (VoteItemIds_ == CommonFields.DefaultInts)
		{
			VoteItemIds_ = CommonFields.TempInts;
			VoteItemIds_.Add(p1.VoteItemIds_);
			if (VoteItemIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				VoteItemIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			VoteItemIds_.Add(p1.VoteItemIds_);
		}
		if (p1.Description != 0)
		{
			Description = p1.Description;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				StartTime = string.Intern(p1.ReadString());
				break;
			case 34u:
				VoteEndTime = string.Intern(p1.ReadString());
				break;
			case 42u:
				EndTime = string.Intern(p1.ReadString());
				break;
			case 48u:
				VoteItemId = p1.ReadInt32();
				break;
			case 56u:
				InitVoteNum = p1.ReadInt32();
				break;
			case 64u:
				VoteLevel = p1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (VoteItemIds_ == CommonFields.DefaultInts)
				{
					VoteItemIds_ = CommonFields.TempInts;
					VoteItemIds_.AddEntriesFrom(p1, _repeated_VoteItemIds_codec);
					if (VoteItemIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						VoteItemIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					VoteItemIds_.AddEntriesFrom(p1, _repeated_VoteItemIds_codec);
				}
				break;
			case 80u:
				Description = p1.ReadInt32();
				break;
			}
		}
	}
}
