using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBaoQingTianBookDialogueInfo : IMessage<ConfigDataBaoQingTianBookDialogueInfo>, IMessage, IEquatable<ConfigDataBaoQingTianBookDialogueInfo>, IDeepCloneable<ConfigDataBaoQingTianBookDialogueInfo>
{
	private static readonly MessageParser<ConfigDataBaoQingTianBookDialogueInfo> _parser = new MessageParser<ConfigDataBaoQingTianBookDialogueInfo>(() => new ConfigDataBaoQingTianBookDialogueInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockCondFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int DialogueIdFieldNumber = 4;

	private int DialogueId_;

	public const int CutInVideoIDFieldNumber = 5;

	private int CutInVideoID_;

	public const int ActivityIdFieldNumber = 6;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBaoQingTianBookDialogueInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBaoQingTianBookDialogueInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public int DialogueId
	{
		get
		{
			return DialogueId_;
		}
		set
		{
			DialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CutInVideoID
	{
		get
		{
			return CutInVideoID_;
		}
		set
		{
			CutInVideoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianBookDialogueInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianBookDialogueInfo(ConfigDataBaoQingTianBookDialogueInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockCond_ = p1.UnlockCond_.Clone();
		DialogueId_ = p1.DialogueId_;
		CutInVideoID_ = p1.CutInVideoID_;
		ActivityId_ = p1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianBookDialogueInfo Clone()
	{
		return new ConfigDataBaoQingTianBookDialogueInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBaoQingTianBookDialogueInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBaoQingTianBookDialogueInfo p1)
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
		if (!UnlockCond_.Equals(p1.UnlockCond_))
		{
			return false;
		}
		if (DialogueId != p1.DialogueId)
		{
			return false;
		}
		if (CutInVideoID != p1.CutInVideoID)
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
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
		num ^= UnlockCond_.GetHashCode();
		if (DialogueId != 0)
		{
			num ^= DialogueId.GetHashCode();
		}
		if (CutInVideoID != 0)
		{
			num ^= CutInVideoID.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		UnlockCond_.WriteTo(p1, _repeated_UnlockCond_codec);
		if (DialogueId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DialogueId);
		}
		if (CutInVideoID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CutInVideoID);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ActivityId);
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
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		if (DialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogueId);
		}
		if (CutInVideoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CutInVideoID);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBaoQingTianBookDialogueInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(p1.UnlockCond_);
			if (UnlockCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCond_.Add(p1.UnlockCond_);
		}
		if (p1.DialogueId != 0)
		{
			DialogueId = p1.DialogueId;
		}
		if (p1.CutInVideoID != 0)
		{
			CutInVideoID = p1.CutInVideoID;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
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
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
					if (UnlockCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
				}
				break;
			case 32u:
				DialogueId = p1.ReadInt32();
				break;
			case 40u:
				CutInVideoID = p1.ReadInt32();
				break;
			case 48u:
				ActivityId = p1.ReadInt32();
				break;
			}
		}
	}
}
