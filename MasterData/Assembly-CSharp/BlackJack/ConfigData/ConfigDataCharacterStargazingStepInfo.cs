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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingStepInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingStepInfo(ConfigDataCharacterStargazingStepInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StepType_ = _1.StepType_;
		LevelNum_ = _1.LevelNum_;
		CharacterLevel_ = _1.CharacterLevel_;
		NeedCheckForRecycle_ = _1.NeedCheckForRecycle_;
		IsOneGrade_ = _1.IsOneGrade_;
		Comment_ = _1.Comment_;
		OrientDes_ = _1.OrientDes_;
		Icon_ = _1.Icon_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingStepInfo Clone()
	{
		return new ConfigDataCharacterStargazingStepInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterStargazingStepInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterStargazingStepInfo _1)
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
		if (StepType != _1.StepType)
		{
			return false;
		}
		if (LevelNum != _1.LevelNum)
		{
			return false;
		}
		if (CharacterLevel != _1.CharacterLevel)
		{
			return false;
		}
		if (NeedCheckForRecycle != _1.NeedCheckForRecycle)
		{
			return false;
		}
		if (IsOneGrade != _1.IsOneGrade)
		{
			return false;
		}
		if (Comment != _1.Comment)
		{
			return false;
		}
		if (OrientDes != _1.OrientDes)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StepType != StargazingStepType.StargazingStepType_Normal)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)StepType);
		}
		if (LevelNum != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LevelNum);
		}
		if (CharacterLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharacterLevel);
		}
		if (NeedCheckForRecycle)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(NeedCheckForRecycle);
		}
		if (IsOneGrade)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsOneGrade);
		}
		if (Comment.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(Comment);
		}
		if (OrientDes.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(OrientDes);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataCharacterStargazingStepInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StepType != StargazingStepType.StargazingStepType_Normal)
			{
				StepType = _1.StepType;
			}
			if (_1.LevelNum != 0)
			{
				LevelNum = _1.LevelNum;
			}
			if (_1.CharacterLevel != 0)
			{
				CharacterLevel = _1.CharacterLevel;
			}
			if (_1.NeedCheckForRecycle)
			{
				NeedCheckForRecycle = _1.NeedCheckForRecycle;
			}
			if (_1.IsOneGrade)
			{
				IsOneGrade = _1.IsOneGrade;
			}
			if (_1.Comment.Length != 0)
			{
				Comment = _1.Comment;
			}
			if (_1.OrientDes.Length != 0)
			{
				OrientDes = _1.OrientDes;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
				StepType_ = (StargazingStepType)_1.ReadEnum();
				break;
			case 32u:
				LevelNum = _1.ReadInt32();
				break;
			case 40u:
				CharacterLevel = _1.ReadInt32();
				break;
			case 48u:
				NeedCheckForRecycle = _1.ReadBool();
				break;
			case 56u:
				IsOneGrade = _1.ReadBool();
				break;
			case 66u:
				Comment = string.Intern(_1.ReadString());
				break;
			case 74u:
				OrientDes = string.Intern(_1.ReadString());
				break;
			case 82u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
