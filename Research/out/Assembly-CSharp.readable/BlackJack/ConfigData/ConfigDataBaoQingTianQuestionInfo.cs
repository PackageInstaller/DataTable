using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBaoQingTianQuestionInfo : IMessage<ConfigDataBaoQingTianQuestionInfo>, IMessage, IEquatable<ConfigDataBaoQingTianQuestionInfo>, IDeepCloneable<ConfigDataBaoQingTianQuestionInfo>
{
	private static readonly MessageParser<ConfigDataBaoQingTianQuestionInfo> _parser = new MessageParser<ConfigDataBaoQingTianQuestionInfo>(() => new ConfigDataBaoQingTianQuestionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CaseIdFieldNumber = 3;

	private int CaseId_;

	public const int PerQuestionListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_PerQuestionList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> PerQuestionList_ = CommonFields.DefaultInts;

	public const int UnlockCondFieldNumber = 5;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(42u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int AnswerListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AnswerList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> AnswerList_ = CommonFields.DefaultInts;

	public const int SuccessedDialogueIdFieldNumber = 7;

	private int SuccessedDialogueId_;

	public const int FailedOnceDialogueIdFieldNumber = 8;

	private int FailedOnceDialogueId_;

	public const int FailedThriceTimesDialogueIdFieldNumber = 9;

	private int FailedThriceTimesDialogueId_;

	public const int ContentStrKeyFieldNumber = 10;

	private string ContentStrKey_ = "";

	public const int SuccessedStrKeyFieldNumber = 11;

	private string SuccessedStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBaoQingTianQuestionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBaoQingTianQuestionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> PerQuestionList => PerQuestionList_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AnswerList => AnswerList_;

	[DebuggerNonUserCode]
	public int SuccessedDialogueId
	{
		get
		{
			return SuccessedDialogueId_;
		}
		set
		{
			SuccessedDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FailedOnceDialogueId
	{
		get
		{
			return FailedOnceDialogueId_;
		}
		set
		{
			FailedOnceDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FailedThriceTimesDialogueId
	{
		get
		{
			return FailedThriceTimesDialogueId_;
		}
		set
		{
			FailedThriceTimesDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ContentStrKey
	{
		get
		{
			return ContentStrKey_;
		}
		set
		{
			ContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Content => ConfigDataUtils._0024Shb(ContentStrKey);

	[DebuggerNonUserCode]
	public string SuccessedStrKey
	{
		get
		{
			return SuccessedStrKey_;
		}
		set
		{
			SuccessedStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SuccessedContent => ConfigDataUtils._0024Shb(SuccessedStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianQuestionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianQuestionInfo(ConfigDataBaoQingTianQuestionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CaseId_ = p1.CaseId_;
		PerQuestionList_ = p1.PerQuestionList_.Clone();
		UnlockCond_ = p1.UnlockCond_.Clone();
		AnswerList_ = p1.AnswerList_.Clone();
		SuccessedDialogueId_ = p1.SuccessedDialogueId_;
		FailedOnceDialogueId_ = p1.FailedOnceDialogueId_;
		FailedThriceTimesDialogueId_ = p1.FailedThriceTimesDialogueId_;
		ContentStrKey_ = p1.ContentStrKey_;
		SuccessedStrKey_ = p1.SuccessedStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianQuestionInfo Clone()
	{
		return new ConfigDataBaoQingTianQuestionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBaoQingTianQuestionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBaoQingTianQuestionInfo p1)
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
		if (CaseId != p1.CaseId)
		{
			return false;
		}
		if (!PerQuestionList_.Equals(p1.PerQuestionList_))
		{
			return false;
		}
		if (!UnlockCond_.Equals(p1.UnlockCond_))
		{
			return false;
		}
		if (!AnswerList_.Equals(p1.AnswerList_))
		{
			return false;
		}
		if (SuccessedDialogueId != p1.SuccessedDialogueId)
		{
			return false;
		}
		if (FailedOnceDialogueId != p1.FailedOnceDialogueId)
		{
			return false;
		}
		if (FailedThriceTimesDialogueId != p1.FailedThriceTimesDialogueId)
		{
			return false;
		}
		if (ContentStrKey != p1.ContentStrKey)
		{
			return false;
		}
		if (SuccessedStrKey != p1.SuccessedStrKey)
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
		if (CaseId != 0)
		{
			num ^= CaseId.GetHashCode();
		}
		num ^= PerQuestionList_.GetHashCode();
		num ^= UnlockCond_.GetHashCode();
		num ^= AnswerList_.GetHashCode();
		if (SuccessedDialogueId != 0)
		{
			num ^= SuccessedDialogueId.GetHashCode();
		}
		if (FailedOnceDialogueId != 0)
		{
			num ^= FailedOnceDialogueId.GetHashCode();
		}
		if (FailedThriceTimesDialogueId != 0)
		{
			num ^= FailedThriceTimesDialogueId.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
		}
		if (SuccessedStrKey.Length != 0)
		{
			num ^= SuccessedStrKey.GetHashCode();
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
		if (CaseId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CaseId);
		}
		PerQuestionList_.WriteTo(p1, _repeated_PerQuestionList_codec);
		UnlockCond_.WriteTo(p1, _repeated_UnlockCond_codec);
		AnswerList_.WriteTo(p1, _repeated_AnswerList_codec);
		if (SuccessedDialogueId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SuccessedDialogueId);
		}
		if (FailedOnceDialogueId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(FailedOnceDialogueId);
		}
		if (FailedThriceTimesDialogueId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(FailedThriceTimesDialogueId);
		}
		if (ContentStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(ContentStrKey);
		}
		if (SuccessedStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(SuccessedStrKey);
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
		if (CaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CaseId);
		}
		num += PerQuestionList_.CalculateSize(_repeated_PerQuestionList_codec);
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		num += AnswerList_.CalculateSize(_repeated_AnswerList_codec);
		if (SuccessedDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessedDialogueId);
		}
		if (FailedOnceDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailedOnceDialogueId);
		}
		if (FailedThriceTimesDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailedThriceTimesDialogueId);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (SuccessedStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SuccessedStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBaoQingTianQuestionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CaseId != 0)
		{
			CaseId = p1.CaseId;
		}
		if (PerQuestionList_ == CommonFields.DefaultInts)
		{
			PerQuestionList_ = CommonFields.TempInts;
			PerQuestionList_.Add(p1.PerQuestionList_);
			if (PerQuestionList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PerQuestionList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PerQuestionList_.Add(p1.PerQuestionList_);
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
		if (AnswerList_ == CommonFields.DefaultInts)
		{
			AnswerList_ = CommonFields.TempInts;
			AnswerList_.Add(p1.AnswerList_);
			if (AnswerList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AnswerList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AnswerList_.Add(p1.AnswerList_);
		}
		if (p1.SuccessedDialogueId != 0)
		{
			SuccessedDialogueId = p1.SuccessedDialogueId;
		}
		if (p1.FailedOnceDialogueId != 0)
		{
			FailedOnceDialogueId = p1.FailedOnceDialogueId;
		}
		if (p1.FailedThriceTimesDialogueId != 0)
		{
			FailedThriceTimesDialogueId = p1.FailedThriceTimesDialogueId;
		}
		if (p1.ContentStrKey.Length != 0)
		{
			ContentStrKey = p1.ContentStrKey;
		}
		if (p1.SuccessedStrKey.Length != 0)
		{
			SuccessedStrKey = p1.SuccessedStrKey;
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
			case 24u:
				CaseId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (PerQuestionList_ == CommonFields.DefaultInts)
				{
					PerQuestionList_ = CommonFields.TempInts;
					PerQuestionList_.AddEntriesFrom(p1, _repeated_PerQuestionList_codec);
					if (PerQuestionList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PerQuestionList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PerQuestionList_.AddEntriesFrom(p1, _repeated_PerQuestionList_codec);
				}
				break;
			case 42u:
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
			case 48u:
			case 50u:
				if (AnswerList_ == CommonFields.DefaultInts)
				{
					AnswerList_ = CommonFields.TempInts;
					AnswerList_.AddEntriesFrom(p1, _repeated_AnswerList_codec);
					if (AnswerList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AnswerList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AnswerList_.AddEntriesFrom(p1, _repeated_AnswerList_codec);
				}
				break;
			case 56u:
				SuccessedDialogueId = p1.ReadInt32();
				break;
			case 64u:
				FailedOnceDialogueId = p1.ReadInt32();
				break;
			case 72u:
				FailedThriceTimesDialogueId = p1.ReadInt32();
				break;
			case 82u:
				ContentStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				SuccessedStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
