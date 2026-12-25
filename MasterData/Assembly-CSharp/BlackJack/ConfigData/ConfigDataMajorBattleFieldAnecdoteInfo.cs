using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldAnecdoteInfo : IMessage<ConfigDataMajorBattleFieldAnecdoteInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldAnecdoteInfo>, IDeepCloneable<ConfigDataMajorBattleFieldAnecdoteInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldAnecdoteInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldAnecdoteInfo>(() => new ConfigDataMajorBattleFieldAnecdoteInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int GroupIdFieldNumber = 4;

	private int GroupId_;

	public const int AchievementIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> AchievementIds_ = CommonFields.DefaultInts;

	public const int RewardDropIdFieldNumber = 6;

	private int RewardDropId_;

	public const int DialogueIdFieldNumber = 7;

	private int DialogueId_;

	public const int PerformanceIdFieldNumber = 8;

	private int PerformanceId_;

	public const int ContentStrKeyFieldNumber = 9;

	private string ContentStrKey_ = "";

	public const int LockContentStrKeyFieldNumber = 10;

	private string LockContentStrKey_ = "";

	public const int TitleStrKeyFieldNumber = 11;

	private string TitleStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldAnecdoteInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldAnecdoteInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public int RewardDropId
	{
		get
		{
			return RewardDropId_;
		}
		set
		{
			RewardDropId_ = value;
		}
	}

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
	public int PerformanceId
	{
		get
		{
			return PerformanceId_;
		}
		set
		{
			PerformanceId_ = value;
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
	public string LockContentStrKey
	{
		get
		{
			return LockContentStrKey_;
		}
		set
		{
			LockContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LockContent => ConfigDataUtils._0024Shb(LockContentStrKey);

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldAnecdoteInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldAnecdoteInfo(ConfigDataMajorBattleFieldAnecdoteInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EntryId_ = p1.EntryId_;
		GroupId_ = p1.GroupId_;
		AchievementIds_ = p1.AchievementIds_.Clone();
		RewardDropId_ = p1.RewardDropId_;
		DialogueId_ = p1.DialogueId_;
		PerformanceId_ = p1.PerformanceId_;
		ContentStrKey_ = p1.ContentStrKey_;
		LockContentStrKey_ = p1.LockContentStrKey_;
		TitleStrKey_ = p1.TitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldAnecdoteInfo Clone()
	{
		return new ConfigDataMajorBattleFieldAnecdoteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldAnecdoteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldAnecdoteInfo p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (!AchievementIds_.Equals(p1.AchievementIds_))
		{
			return false;
		}
		if (RewardDropId != p1.RewardDropId)
		{
			return false;
		}
		if (DialogueId != p1.DialogueId)
		{
			return false;
		}
		if (PerformanceId != p1.PerformanceId)
		{
			return false;
		}
		if (ContentStrKey != p1.ContentStrKey)
		{
			return false;
		}
		if (LockContentStrKey != p1.LockContentStrKey)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		num ^= AchievementIds_.GetHashCode();
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
		}
		if (DialogueId != 0)
		{
			num ^= DialogueId.GetHashCode();
		}
		if (PerformanceId != 0)
		{
			num ^= PerformanceId.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
		}
		if (LockContentStrKey.Length != 0)
		{
			num ^= LockContentStrKey.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryId);
		}
		if (GroupId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GroupId);
		}
		AchievementIds_.WriteTo(p1, _repeated_AchievementIds_codec);
		if (RewardDropId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RewardDropId);
		}
		if (DialogueId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DialogueId);
		}
		if (PerformanceId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(PerformanceId);
		}
		if (ContentStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(ContentStrKey);
		}
		if (LockContentStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(LockContentStrKey);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(TitleStrKey);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		if (DialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogueId);
		}
		if (PerformanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PerformanceId);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (LockContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LockContentStrKey);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldAnecdoteInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (AchievementIds_ == CommonFields.DefaultInts)
		{
			AchievementIds_ = CommonFields.TempInts;
			AchievementIds_.Add(p1.AchievementIds_);
			if (AchievementIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AchievementIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AchievementIds_.Add(p1.AchievementIds_);
		}
		if (p1.RewardDropId != 0)
		{
			RewardDropId = p1.RewardDropId;
		}
		if (p1.DialogueId != 0)
		{
			DialogueId = p1.DialogueId;
		}
		if (p1.PerformanceId != 0)
		{
			PerformanceId = p1.PerformanceId;
		}
		if (p1.ContentStrKey.Length != 0)
		{
			ContentStrKey = p1.ContentStrKey;
		}
		if (p1.LockContentStrKey.Length != 0)
		{
			LockContentStrKey = p1.LockContentStrKey;
		}
		if (p1.TitleStrKey.Length != 0)
		{
			TitleStrKey = p1.TitleStrKey;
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
				EntryId = p1.ReadInt32();
				break;
			case 32u:
				GroupId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (AchievementIds_ == CommonFields.DefaultInts)
				{
					AchievementIds_ = CommonFields.TempInts;
					AchievementIds_.AddEntriesFrom(p1, _repeated_AchievementIds_codec);
					if (AchievementIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AchievementIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AchievementIds_.AddEntriesFrom(p1, _repeated_AchievementIds_codec);
				}
				break;
			case 48u:
				RewardDropId = p1.ReadInt32();
				break;
			case 56u:
				DialogueId = p1.ReadInt32();
				break;
			case 64u:
				PerformanceId = p1.ReadInt32();
				break;
			case 74u:
				ContentStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				LockContentStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
