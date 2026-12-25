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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string AchieveDesc => ConfigDataUtils._0024Shb(AchieveDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterAchievementInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterAchievementInfo(ConfigDataCharacterAchievementInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		CompleteType_ = p1.CompleteType_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		P3_ = p1.P3_;
		P4_ = p1.P4_;
		Footprint_ = p1.Footprint_;
		DropReward_ = p1.DropReward_;
		GoToFunction_ = p1.GoToFunction_;
		GoToFunctionP1_ = p1.GoToFunctionP1_;
		GoToFunctionP2_ = p1.GoToFunctionP2_;
		SkipTicketNum_ = p1.SkipTicketNum_;
		NameStrKey_ = p1.NameStrKey_;
		AchieveDescStrKey_ = p1.AchieveDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterAchievementInfo Clone()
	{
		return new ConfigDataCharacterAchievementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterAchievementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterAchievementInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (CompleteType != p1.CompleteType)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (P2 != p1.P2)
		{
			return false;
		}
		if (P3 != p1.P3)
		{
			return false;
		}
		if (P4 != p1.P4)
		{
			return false;
		}
		if (Footprint != p1.Footprint)
		{
			return false;
		}
		if (DropReward != p1.DropReward)
		{
			return false;
		}
		if (GoToFunction != p1.GoToFunction)
		{
			return false;
		}
		if (GoToFunctionP1 != p1.GoToFunctionP1)
		{
			return false;
		}
		if (GoToFunctionP2 != p1.GoToFunctionP2)
		{
			return false;
		}
		if (SkipTicketNum != p1.SkipTicketNum)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (AchieveDescStrKey != p1.AchieveDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Type != CharacterAchievementType.CharacterAchievementType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (CompleteType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)CompleteType);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(P2);
		}
		if (P3 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(P3);
		}
		if (P4 != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(P4);
		}
		if (Footprint != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Footprint);
		}
		if (DropReward != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(DropReward);
		}
		if (GoToFunction != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(88);
			p1.WriteEnum((int)GoToFunction);
		}
		if (GoToFunctionP1 != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(GoToFunctionP1);
		}
		if (GoToFunctionP2 != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(GoToFunctionP2);
		}
		if (SkipTicketNum != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(SkipTicketNum);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(NameStrKey);
		}
		if (AchieveDescStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(AchieveDescStrKey);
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
	public void MergeFrom(ConfigDataCharacterAchievementInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Type != CharacterAchievementType.CharacterAchievementType_None)
			{
				Type = p1.Type;
			}
			if (p1.CompleteType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_None)
			{
				CompleteType = p1.CompleteType;
			}
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
			}
			if (p1.P2 != 0)
			{
				P2 = p1.P2;
			}
			if (p1.P3 != 0)
			{
				P3 = p1.P3;
			}
			if (p1.P4 != 0)
			{
				P4 = p1.P4;
			}
			if (p1.Footprint != 0)
			{
				Footprint = p1.Footprint;
			}
			if (p1.DropReward != 0)
			{
				DropReward = p1.DropReward;
			}
			if (p1.GoToFunction != GameFunctionType.GameFunctionType_None)
			{
				GoToFunction = p1.GoToFunction;
			}
			if (p1.GoToFunctionP1 != 0)
			{
				GoToFunctionP1 = p1.GoToFunctionP1;
			}
			if (p1.GoToFunctionP2 != 0)
			{
				GoToFunctionP2 = p1.GoToFunctionP2;
			}
			if (p1.SkipTicketNum != 0)
			{
				SkipTicketNum = p1.SkipTicketNum;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.AchieveDescStrKey.Length != 0)
			{
				AchieveDescStrKey = p1.AchieveDescStrKey;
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
				Type_ = (CharacterAchievementType)p1.ReadEnum();
				break;
			case 32u:
				CompleteType_ = (CharacterAchievementCompleteType)p1.ReadEnum();
				break;
			case 40u:
				P1 = p1.ReadInt32();
				break;
			case 48u:
				P2 = p1.ReadInt32();
				break;
			case 56u:
				P3 = p1.ReadInt32();
				break;
			case 64u:
				P4 = p1.ReadInt32();
				break;
			case 72u:
				Footprint = p1.ReadInt32();
				break;
			case 80u:
				DropReward = p1.ReadInt32();
				break;
			case 88u:
				GoToFunction_ = (GameFunctionType)p1.ReadEnum();
				break;
			case 96u:
				GoToFunctionP1 = p1.ReadInt32();
				break;
			case 104u:
				GoToFunctionP2 = p1.ReadInt32();
				break;
			case 112u:
				SkipTicketNum = p1.ReadInt32();
				break;
			case 122u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				AchieveDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
