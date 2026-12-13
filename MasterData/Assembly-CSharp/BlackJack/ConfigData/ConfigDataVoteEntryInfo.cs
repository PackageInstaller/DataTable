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

	public bool IsValidOrWillValid(DateTime _1)
	{
		return _1 < EndTimeDT;
	}

	[DebuggerNonUserCode]
	public ConfigDataVoteEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataVoteEntryInfo(ConfigDataVoteEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StartTime_ = _1.StartTime_;
		VoteEndTime_ = _1.VoteEndTime_;
		EndTime_ = _1.EndTime_;
		VoteItemId_ = _1.VoteItemId_;
		InitVoteNum_ = _1.InitVoteNum_;
		VoteLevel_ = _1.VoteLevel_;
		VoteItemIds_ = _1.VoteItemIds_.Clone();
		Description_ = _1.Description_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataVoteEntryInfo Clone()
	{
		return new ConfigDataVoteEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataVoteEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataVoteEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (VoteEndTime != _1.VoteEndTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (VoteItemId != _1.VoteItemId)
		{
			return false;
		}
		if (InitVoteNum != _1.InitVoteNum)
		{
			return false;
		}
		if (VoteLevel != _1.VoteLevel)
		{
			return false;
		}
		if (!VoteItemIds_.Equals(_1.VoteItemIds_))
		{
			return false;
		}
		if (Description != _1.Description)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StartTime.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(StartTime);
		}
		if (VoteEndTime.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(VoteEndTime);
		}
		if (EndTime.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(EndTime);
		}
		if (VoteItemId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(VoteItemId);
		}
		if (InitVoteNum != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(InitVoteNum);
		}
		if (VoteLevel != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(VoteLevel);
		}
		VoteItemIds_.WriteTo(_1, _repeated_VoteItemIds_codec);
		if (Description != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Description);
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
	public void MergeFrom(ConfigDataVoteEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.StartTime.Length != 0)
		{
			StartTime = _1.StartTime;
		}
		if (_1.VoteEndTime.Length != 0)
		{
			VoteEndTime = _1.VoteEndTime;
		}
		if (_1.EndTime.Length != 0)
		{
			EndTime = _1.EndTime;
		}
		if (_1.VoteItemId != 0)
		{
			VoteItemId = _1.VoteItemId;
		}
		if (_1.InitVoteNum != 0)
		{
			InitVoteNum = _1.InitVoteNum;
		}
		if (_1.VoteLevel != 0)
		{
			VoteLevel = _1.VoteLevel;
		}
		if (VoteItemIds_ == CommonFields.DefaultInts)
		{
			VoteItemIds_ = CommonFields.TempInts;
			VoteItemIds_.Add(_1.VoteItemIds_);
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
			VoteItemIds_.Add(_1.VoteItemIds_);
		}
		if (_1.Description != 0)
		{
			Description = _1.Description;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				StartTime = string.Intern(_1.ReadString());
				break;
			case 34u:
				VoteEndTime = string.Intern(_1.ReadString());
				break;
			case 42u:
				EndTime = string.Intern(_1.ReadString());
				break;
			case 48u:
				VoteItemId = _1.ReadInt32();
				break;
			case 56u:
				InitVoteNum = _1.ReadInt32();
				break;
			case 64u:
				VoteLevel = _1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (VoteItemIds_ == CommonFields.DefaultInts)
				{
					VoteItemIds_ = CommonFields.TempInts;
					VoteItemIds_.AddEntriesFrom(_1, _repeated_VoteItemIds_codec);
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
					VoteItemIds_.AddEntriesFrom(_1, _repeated_VoteItemIds_codec);
				}
				break;
			case 80u:
				Description = _1.ReadInt32();
				break;
			}
		}
	}
}
