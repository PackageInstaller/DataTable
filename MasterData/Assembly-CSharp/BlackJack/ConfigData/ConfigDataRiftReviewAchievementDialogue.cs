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
	public ConfigDataRiftReviewAchievementDialogue(ConfigDataRiftReviewAchievementDialogue _1)
		: this()
	{
		ID_ = _1.ID_;
		InfoId_ = _1.InfoId_;
		UnlockAchievementCount_ = _1.UnlockAchievementCount_;
		StartDialogId_ = _1.StartDialogId_;
		BattleSceneId_ = _1.BattleSceneId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewAchievementDialogue Clone()
	{
		return new ConfigDataRiftReviewAchievementDialogue(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRiftReviewAchievementDialogue);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftReviewAchievementDialogue _1)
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
		if (InfoId != _1.InfoId)
		{
			return false;
		}
		if (UnlockAchievementCount != _1.UnlockAchievementCount)
		{
			return false;
		}
		if (StartDialogId != _1.StartDialogId)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (InfoId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(InfoId);
		}
		if (UnlockAchievementCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UnlockAchievementCount);
		}
		if (StartDialogId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StartDialogId);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleSceneId);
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
	public void MergeFrom(ConfigDataRiftReviewAchievementDialogue _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.InfoId != 0)
			{
				InfoId = _1.InfoId;
			}
			if (_1.UnlockAchievementCount != 0)
			{
				UnlockAchievementCount = _1.UnlockAchievementCount;
			}
			if (_1.StartDialogId != 0)
			{
				StartDialogId = _1.StartDialogId;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				InfoId = _1.ReadInt32();
				break;
			case 32u:
				UnlockAchievementCount = _1.ReadInt32();
				break;
			case 40u:
				StartDialogId = _1.ReadInt32();
				break;
			case 48u:
				BattleSceneId = _1.ReadInt32();
				break;
			}
		}
	}
}
