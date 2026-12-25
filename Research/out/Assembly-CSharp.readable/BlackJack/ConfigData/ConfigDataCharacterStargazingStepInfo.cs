using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterStargazingStepInfo : IMessage<ConfigDataCharacterStargazingStepInfo>, IMessage, IEquatable<ConfigDataCharacterStargazingStepInfo>, IDeepCloneable<ConfigDataCharacterStargazingStepInfo>
{
	private static readonly MessageParser<ConfigDataCharacterStargazingStepInfo> _parser = new MessageParser<ConfigDataCharacterStargazingStepInfo>(() => new ConfigDataCharacterStargazingStepInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StepTypeFieldNumber = 3;

	private StargazingStepType StepType_;

	public const int LevelNumFieldNumber = 4;

	private int LevelNum_;

	public const int CharacterLevelFieldNumber = 5;

	private int CharacterLevel_;

	public const int NeedCheckForRecycleFieldNumber = 6;

	private bool NeedCheckForRecycle_;

	public const int IsOneGradeFieldNumber = 7;

	private bool IsOneGrade_;

	public const int CommentFieldNumber = 8;

	private string Comment_ = "";

	public const int OrientDesFieldNumber = 9;

	private string OrientDes_ = "";

	public const int IconFieldNumber = 10;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterStargazingStepInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterStargazingStepInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public StargazingStepType StepType
	{
		get
		{
			return StepType_;
		}
		set
		{
			StepType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelNum
	{
		get
		{
			return LevelNum_;
		}
		set
		{
			LevelNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterLevel
	{
		get
		{
			return CharacterLevel_;
		}
		set
		{
			CharacterLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NeedCheckForRecycle
	{
		get
		{
			return NeedCheckForRecycle_;
		}
		set
		{
			NeedCheckForRecycle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsOneGrade
	{
		get
		{
			return IsOneGrade_;
		}
		set
		{
			IsOneGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Comment
	{
		get
		{
			return Comment_;
		}
		set
		{
			Comment_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OrientDes
	{
		get
		{
			return OrientDes_;
		}
		set
		{
			OrientDes_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingStepInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingStepInfo(ConfigDataCharacterStargazingStepInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StepType_ = p1.StepType_;
		LevelNum_ = p1.LevelNum_;
		CharacterLevel_ = p1.CharacterLevel_;
		NeedCheckForRecycle_ = p1.NeedCheckForRecycle_;
		IsOneGrade_ = p1.IsOneGrade_;
		Comment_ = p1.Comment_;
		OrientDes_ = p1.OrientDes_;
		Icon_ = p1.Icon_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingStepInfo Clone()
	{
		return new ConfigDataCharacterStargazingStepInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterStargazingStepInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterStargazingStepInfo p1)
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
		if (StepType != p1.StepType)
		{
			return false;
		}
		if (LevelNum != p1.LevelNum)
		{
			return false;
		}
		if (CharacterLevel != p1.CharacterLevel)
		{
			return false;
		}
		if (NeedCheckForRecycle != p1.NeedCheckForRecycle)
		{
			return false;
		}
		if (IsOneGrade != p1.IsOneGrade)
		{
			return false;
		}
		if (Comment != p1.Comment)
		{
			return false;
		}
		if (OrientDes != p1.OrientDes)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (StepType != StargazingStepType.StargazingStepType_Normal)
		{
			num ^= StepType.GetHashCode();
		}
		if (LevelNum != 0)
		{
			num ^= LevelNum.GetHashCode();
		}
		if (CharacterLevel != 0)
		{
			num ^= CharacterLevel.GetHashCode();
		}
		if (NeedCheckForRecycle)
		{
			num ^= NeedCheckForRecycle.GetHashCode();
		}
		if (IsOneGrade)
		{
			num ^= IsOneGrade.GetHashCode();
		}
		if (Comment.Length != 0)
		{
			num ^= Comment.GetHashCode();
		}
		if (OrientDes.Length != 0)
		{
			num ^= OrientDes.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (StepType != StargazingStepType.StargazingStepType_Normal)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)StepType);
		}
		if (LevelNum != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LevelNum);
		}
		if (CharacterLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CharacterLevel);
		}
		if (NeedCheckForRecycle)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(NeedCheckForRecycle);
		}
		if (IsOneGrade)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsOneGrade);
		}
		if (Comment.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Comment);
		}
		if (OrientDes.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(OrientDes);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(NameStrKey);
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
		if (StepType != StargazingStepType.StargazingStepType_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StepType);
		}
		if (LevelNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelNum);
		}
		if (CharacterLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterLevel);
		}
		if (NeedCheckForRecycle)
		{
			num += 2;
		}
		if (IsOneGrade)
		{
			num += 2;
		}
		if (Comment.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Comment);
		}
		if (OrientDes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OrientDes);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterStargazingStepInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.StepType != StargazingStepType.StargazingStepType_Normal)
			{
				StepType = p1.StepType;
			}
			if (p1.LevelNum != 0)
			{
				LevelNum = p1.LevelNum;
			}
			if (p1.CharacterLevel != 0)
			{
				CharacterLevel = p1.CharacterLevel;
			}
			if (p1.NeedCheckForRecycle)
			{
				NeedCheckForRecycle = p1.NeedCheckForRecycle;
			}
			if (p1.IsOneGrade)
			{
				IsOneGrade = p1.IsOneGrade;
			}
			if (p1.Comment.Length != 0)
			{
				Comment = p1.Comment;
			}
			if (p1.OrientDes.Length != 0)
			{
				OrientDes = p1.OrientDes;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				StepType_ = (StargazingStepType)p1.ReadEnum();
				break;
			case 32u:
				LevelNum = p1.ReadInt32();
				break;
			case 40u:
				CharacterLevel = p1.ReadInt32();
				break;
			case 48u:
				NeedCheckForRecycle = p1.ReadBool();
				break;
			case 56u:
				IsOneGrade = p1.ReadBool();
				break;
			case 66u:
				Comment = string.Intern(p1.ReadString());
				break;
			case 74u:
				OrientDes = string.Intern(p1.ReadString());
				break;
			case 82u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 90u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
