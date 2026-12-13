using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBaoQingTianNoteInfo : IMessage<ConfigDataBaoQingTianNoteInfo>, IMessage, IEquatable<ConfigDataBaoQingTianNoteInfo>, IDeepCloneable<ConfigDataBaoQingTianNoteInfo>
{
	private static readonly MessageParser<ConfigDataBaoQingTianNoteInfo> _parser = new MessageParser<ConfigDataBaoQingTianNoteInfo>(() => new ConfigDataBaoQingTianNoteInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CaseIdFieldNumber = 3;

	private int CaseId_;

	public const int UnlockCondFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int ProcessCountFieldNumber = 5;

	private int ProcessCount_;

	public const int UnlockDialogueIdFieldNumber = 6;

	private int UnlockDialogueId_;

	public const int LockDialogueIdFieldNumber = 7;

	private int LockDialogueId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBaoQingTianNoteInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBaoQingTianNoteInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CaseId
	{
		get
		{
			return CaseId_;
		}
		set
		{
			CaseId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public int ProcessCount
	{
		get
		{
			return ProcessCount_;
		}
		set
		{
			ProcessCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockDialogueId
	{
		get
		{
			return UnlockDialogueId_;
		}
		set
		{
			UnlockDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LockDialogueId
	{
		get
		{
			return LockDialogueId_;
		}
		set
		{
			LockDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianNoteInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianNoteInfo(ConfigDataBaoQingTianNoteInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CaseId_ = _1.CaseId_;
		UnlockCond_ = _1.UnlockCond_.Clone();
		ProcessCount_ = _1.ProcessCount_;
		UnlockDialogueId_ = _1.UnlockDialogueId_;
		LockDialogueId_ = _1.LockDialogueId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianNoteInfo Clone()
	{
		return new ConfigDataBaoQingTianNoteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBaoQingTianNoteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBaoQingTianNoteInfo _1)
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
		if (CaseId != _1.CaseId)
		{
			return false;
		}
		if (!UnlockCond_.Equals(_1.UnlockCond_))
		{
			return false;
		}
		if (ProcessCount != _1.ProcessCount)
		{
			return false;
		}
		if (UnlockDialogueId != _1.UnlockDialogueId)
		{
			return false;
		}
		if (LockDialogueId != _1.LockDialogueId)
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
		if (CaseId != 0)
		{
			num ^= CaseId.GetHashCode();
		}
		num ^= UnlockCond_.GetHashCode();
		if (ProcessCount != 0)
		{
			num ^= ProcessCount.GetHashCode();
		}
		if (UnlockDialogueId != 0)
		{
			num ^= UnlockDialogueId.GetHashCode();
		}
		if (LockDialogueId != 0)
		{
			num ^= LockDialogueId.GetHashCode();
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
		if (CaseId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CaseId);
		}
		UnlockCond_.WriteTo(_1, _repeated_UnlockCond_codec);
		if (ProcessCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ProcessCount);
		}
		if (UnlockDialogueId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(UnlockDialogueId);
		}
		if (LockDialogueId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(LockDialogueId);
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
		if (CaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CaseId);
		}
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		if (ProcessCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProcessCount);
		}
		if (UnlockDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockDialogueId);
		}
		if (LockDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LockDialogueId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBaoQingTianNoteInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CaseId != 0)
		{
			CaseId = _1.CaseId;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(_1.UnlockCond_);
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
			UnlockCond_.Add(_1.UnlockCond_);
		}
		if (_1.ProcessCount != 0)
		{
			ProcessCount = _1.ProcessCount;
		}
		if (_1.UnlockDialogueId != 0)
		{
			UnlockDialogueId = _1.UnlockDialogueId;
		}
		if (_1.LockDialogueId != 0)
		{
			LockDialogueId = _1.LockDialogueId;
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
			case 24u:
				CaseId = _1.ReadInt32();
				break;
			case 34u:
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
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
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
				}
				break;
			case 40u:
				ProcessCount = _1.ReadInt32();
				break;
			case 48u:
				UnlockDialogueId = _1.ReadInt32();
				break;
			case 56u:
				LockDialogueId = _1.ReadInt32();
				break;
			}
		}
	}
}
