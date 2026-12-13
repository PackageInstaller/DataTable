using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterAchievementInfo : IMessage<ConfigDataCharacterAchievementInfo>, IMessage, IEquatable<ConfigDataCharacterAchievementInfo>, IDeepCloneable<ConfigDataCharacterAchievementInfo>
{
	private static readonly MessageParser<ConfigDataCharacterAchievementInfo> _parser = new MessageParser<ConfigDataCharacterAchievementInfo>(() => new ConfigDataCharacterAchievementInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private CharacterAchievementType Type_;

	public const int CompleteTypeFieldNumber = 4;

	private CharacterAchievementCompleteType CompleteType_;

	public const int P1FieldNumber = 5;

	private int P1_;

	public const int P2FieldNumber = 6;

	private int P2_;

	public const int P3FieldNumber = 7;

	private int P3_;

	public const int P4FieldNumber = 8;

	private int P4_;

	public const int FootprintFieldNumber = 9;

	private int Footprint_;

	public const int DropRewardFieldNumber = 10;

	private int DropReward_;

	public const int GoToFunctionFieldNumber = 11;

	private GameFunctionType GoToFunction_;

	public const int GoToFunctionP1FieldNumber = 12;

	private int GoToFunctionP1_;

	public const int GoToFunctionP2FieldNumber = 13;

	private int GoToFunctionP2_;

	public const int SkipTicketNumFieldNumber = 14;

	private int SkipTicketNum_;

	public const int NameStrKeyFieldNumber = 15;

	private string NameStrKey_ = "";

	public const int AchieveDescStrKeyFieldNumber = 16;

	private string AchieveDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterAchievementInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterAchievementInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CharacterAchievementType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterAchievementCompleteType CompleteType
	{
		get
		{
			return CompleteType_;
		}
		set
		{
			CompleteType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P3
	{
		get
		{
			return P3_;
		}
		set
		{
			P3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P4
	{
		get
		{
			return P4_;
		}
		set
		{
			P4_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Footprint
	{
		get
		{
			return Footprint_;
		}
		set
		{
			Footprint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropReward
	{
		get
		{
			return DropReward_;
		}
		set
		{
			DropReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameFunctionType GoToFunction
	{
		get
		{
			return GoToFunction_;
		}
		set
		{
			GoToFunction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GoToFunctionP1
	{
		get
		{
			return GoToFunctionP1_;
		}
		set
		{
			GoToFunctionP1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GoToFunctionP2
	{
		get
		{
			return GoToFunctionP2_;
		}
		set
		{
			GoToFunctionP2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkipTicketNum
	{
		get
		{
			return SkipTicketNum_;
		}
		set
		{
			SkipTicketNum_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string AchieveDescStrKey
	{
		get
		{
			return AchieveDescStrKey_;
		}
		set
		{
			AchieveDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string AchieveDesc => ConfigDataUtils._0024MGb(AchieveDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterAchievementInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterAchievementInfo(ConfigDataCharacterAchievementInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		CompleteType_ = _1.CompleteType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		P3_ = _1.P3_;
		P4_ = _1.P4_;
		Footprint_ = _1.Footprint_;
		DropReward_ = _1.DropReward_;
		GoToFunction_ = _1.GoToFunction_;
		GoToFunctionP1_ = _1.GoToFunctionP1_;
		GoToFunctionP2_ = _1.GoToFunctionP2_;
		SkipTicketNum_ = _1.SkipTicketNum_;
		NameStrKey_ = _1.NameStrKey_;
		AchieveDescStrKey_ = _1.AchieveDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterAchievementInfo Clone()
	{
		return new ConfigDataCharacterAchievementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterAchievementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterAchievementInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (CompleteType != _1.CompleteType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (P3 != _1.P3)
		{
			return false;
		}
		if (P4 != _1.P4)
		{
			return false;
		}
		if (Footprint != _1.Footprint)
		{
			return false;
		}
		if (DropReward != _1.DropReward)
		{
			return false;
		}
		if (GoToFunction != _1.GoToFunction)
		{
			return false;
		}
		if (GoToFunctionP1 != _1.GoToFunctionP1)
		{
			return false;
		}
		if (GoToFunctionP2 != _1.GoToFunctionP2)
		{
			return false;
		}
		if (SkipTicketNum != _1.SkipTicketNum)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (AchieveDescStrKey != _1.AchieveDescStrKey)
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
		if (Type != CharacterAchievementType.CharacterAchievementType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (CompleteType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_None)
		{
			num ^= CompleteType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (P3 != 0)
		{
			num ^= P3.GetHashCode();
		}
		if (P4 != 0)
		{
			num ^= P4.GetHashCode();
		}
		if (Footprint != 0)
		{
			num ^= Footprint.GetHashCode();
		}
		if (DropReward != 0)
		{
			num ^= DropReward.GetHashCode();
		}
		if (GoToFunction != GameFunctionType.GameFunctionType_None)
		{
			num ^= GoToFunction.GetHashCode();
		}
		if (GoToFunctionP1 != 0)
		{
			num ^= GoToFunctionP1.GetHashCode();
		}
		if (GoToFunctionP2 != 0)
		{
			num ^= GoToFunctionP2.GetHashCode();
		}
		if (SkipTicketNum != 0)
		{
			num ^= SkipTicketNum.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (AchieveDescStrKey.Length != 0)
		{
			num ^= AchieveDescStrKey.GetHashCode();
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
		if (Type != CharacterAchievementType.CharacterAchievementType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (CompleteType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)CompleteType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(P2);
		}
		if (P3 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(P3);
		}
		if (P4 != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(P4);
		}
		if (Footprint != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Footprint);
		}
		if (DropReward != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DropReward);
		}
		if (GoToFunction != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(88);
			_1.WriteEnum((int)GoToFunction);
		}
		if (GoToFunctionP1 != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(GoToFunctionP1);
		}
		if (GoToFunctionP2 != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(GoToFunctionP2);
		}
		if (SkipTicketNum != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(SkipTicketNum);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(NameStrKey);
		}
		if (AchieveDescStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(AchieveDescStrKey);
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
		if (Type != CharacterAchievementType.CharacterAchievementType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (CompleteType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CompleteType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (P3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P3);
		}
		if (P4 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P4);
		}
		if (Footprint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Footprint);
		}
		if (DropReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropReward);
		}
		if (GoToFunction != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GoToFunction);
		}
		if (GoToFunctionP1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GoToFunctionP1);
		}
		if (GoToFunctionP2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GoToFunctionP2);
		}
		if (SkipTicketNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkipTicketNum);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (AchieveDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AchieveDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterAchievementInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Type != CharacterAchievementType.CharacterAchievementType_None)
			{
				Type = _1.Type;
			}
			if (_1.CompleteType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_None)
			{
				CompleteType = _1.CompleteType;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			if (_1.P2 != 0)
			{
				P2 = _1.P2;
			}
			if (_1.P3 != 0)
			{
				P3 = _1.P3;
			}
			if (_1.P4 != 0)
			{
				P4 = _1.P4;
			}
			if (_1.Footprint != 0)
			{
				Footprint = _1.Footprint;
			}
			if (_1.DropReward != 0)
			{
				DropReward = _1.DropReward;
			}
			if (_1.GoToFunction != GameFunctionType.GameFunctionType_None)
			{
				GoToFunction = _1.GoToFunction;
			}
			if (_1.GoToFunctionP1 != 0)
			{
				GoToFunctionP1 = _1.GoToFunctionP1;
			}
			if (_1.GoToFunctionP2 != 0)
			{
				GoToFunctionP2 = _1.GoToFunctionP2;
			}
			if (_1.SkipTicketNum != 0)
			{
				SkipTicketNum = _1.SkipTicketNum;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.AchieveDescStrKey.Length != 0)
			{
				AchieveDescStrKey = _1.AchieveDescStrKey;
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
				Type_ = (CharacterAchievementType)_1.ReadEnum();
				break;
			case 32u:
				CompleteType_ = (CharacterAchievementCompleteType)_1.ReadEnum();
				break;
			case 40u:
				P1 = _1.ReadInt32();
				break;
			case 48u:
				P2 = _1.ReadInt32();
				break;
			case 56u:
				P3 = _1.ReadInt32();
				break;
			case 64u:
				P4 = _1.ReadInt32();
				break;
			case 72u:
				Footprint = _1.ReadInt32();
				break;
			case 80u:
				DropReward = _1.ReadInt32();
				break;
			case 88u:
				GoToFunction_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 96u:
				GoToFunctionP1 = _1.ReadInt32();
				break;
			case 104u:
				GoToFunctionP2 = _1.ReadInt32();
				break;
			case 112u:
				SkipTicketNum = _1.ReadInt32();
				break;
			case 122u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				AchieveDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
