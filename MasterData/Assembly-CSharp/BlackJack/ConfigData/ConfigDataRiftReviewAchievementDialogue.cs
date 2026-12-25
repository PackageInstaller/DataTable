using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftReviewAchievementDialogue : IMessage<ConfigDataRiftReviewAchievementDialogue>, IMessage, IEquatable<ConfigDataRiftReviewAchievementDialogue>, IDeepCloneable<ConfigDataRiftReviewAchievementDialogue>
{
	private static readonly MessageParser<ConfigDataRiftReviewAchievementDialogue> _parser = new MessageParser<ConfigDataRiftReviewAchievementDialogue>(() => new ConfigDataRiftReviewAchievementDialogue());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InfoIdFieldNumber = 3;

	private int InfoId_;

	public const int UnlockAchievementCountFieldNumber = 4;

	private int UnlockAchievementCount_;

	public const int StartDialogIdFieldNumber = 5;

	private int StartDialogId_;

	public const int BattleSceneIdFieldNumber = 6;

	private int BattleSceneId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftReviewAchievementDialogue> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftReviewAchievementDialogueReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int InfoId
	{
		get
		{
			return InfoId_;
		}
		set
		{
			InfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockAchievementCount
	{
		get
		{
			return UnlockAchievementCount_;
		}
		set
		{
			UnlockAchievementCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartDialogId
	{
		get
		{
			return StartDialogId_;
		}
		set
		{
			StartDialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewAchievementDialogue()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewAchievementDialogue(ConfigDataRiftReviewAchievementDialogue p1)
		: this()
	{
		ID_ = p1.ID_;
		InfoId_ = p1.InfoId_;
		UnlockAchievementCount_ = p1.UnlockAchievementCount_;
		StartDialogId_ = p1.StartDialogId_;
		BattleSceneId_ = p1.BattleSceneId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewAchievementDialogue Clone()
	{
		return new ConfigDataRiftReviewAchievementDialogue(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRiftReviewAchievementDialogue);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftReviewAchievementDialogue p1)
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
		if (InfoId != p1.InfoId)
		{
			return false;
		}
		if (UnlockAchievementCount != p1.UnlockAchievementCount)
		{
			return false;
		}
		if (StartDialogId != p1.StartDialogId)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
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
		if (InfoId != 0)
		{
			num ^= InfoId.GetHashCode();
		}
		if (UnlockAchievementCount != 0)
		{
			num ^= UnlockAchievementCount.GetHashCode();
		}
		if (StartDialogId != 0)
		{
			num ^= StartDialogId.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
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
		if (InfoId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InfoId);
		}
		if (UnlockAchievementCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnlockAchievementCount);
		}
		if (StartDialogId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(StartDialogId);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleSceneId);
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
		if (InfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InfoId);
		}
		if (UnlockAchievementCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockAchievementCount);
		}
		if (StartDialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartDialogId);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRiftReviewAchievementDialogue p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.InfoId != 0)
			{
				InfoId = p1.InfoId;
			}
			if (p1.UnlockAchievementCount != 0)
			{
				UnlockAchievementCount = p1.UnlockAchievementCount;
			}
			if (p1.StartDialogId != 0)
			{
				StartDialogId = p1.StartDialogId;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				InfoId = p1.ReadInt32();
				break;
			case 32u:
				UnlockAchievementCount = p1.ReadInt32();
				break;
			case 40u:
				StartDialogId = p1.ReadInt32();
				break;
			case 48u:
				BattleSceneId = p1.ReadInt32();
				break;
			}
		}
	}
}
