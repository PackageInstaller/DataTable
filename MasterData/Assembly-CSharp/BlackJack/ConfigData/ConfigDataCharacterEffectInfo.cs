using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterEffectInfo : IMessage<ConfigDataCharacterEffectInfo>, IMessage, IEquatable<ConfigDataCharacterEffectInfo>, IDeepCloneable<ConfigDataCharacterEffectInfo>
{
	private static readonly MessageParser<ConfigDataCharacterEffectInfo> _parser = new MessageParser<ConfigDataCharacterEffectInfo>(() => new ConfigDataCharacterEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ResPathFieldNumber = 3;

	private string ResPath_ = "";

	public const int CharacterSocketTypeFieldNumber = 4;

	private CharacterSocketType CharacterSocketType_;

	public const int IsFollowFieldNumber = 5;

	private bool IsFollow_;

	public const int IsLoopFieldNumber = 6;

	private bool IsLoop_;

	public const int IsLockRotationFieldNumber = 7;

	private bool IsLockRotation_;

	public const int IsBScaleFieldNumber = 8;

	private bool IsBScale_;

	public const int IsPreloadFieldNumber = 9;

	private bool IsPreload_;

	public const int HoldTimeFieldNumber = 10;

	private float HoldTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ResPath
	{
		get
		{
			return ResPath_;
		}
		set
		{
			ResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CharacterSocketType CharacterSocketType
	{
		get
		{
			return CharacterSocketType_;
		}
		set
		{
			CharacterSocketType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFollow
	{
		get
		{
			return IsFollow_;
		}
		set
		{
			IsFollow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsLoop
	{
		get
		{
			return IsLoop_;
		}
		set
		{
			IsLoop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsLockRotation
	{
		get
		{
			return IsLockRotation_;
		}
		set
		{
			IsLockRotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsBScale
	{
		get
		{
			return IsBScale_;
		}
		set
		{
			IsBScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsPreload
	{
		get
		{
			return IsPreload_;
		}
		set
		{
			IsPreload_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float HoldTime
	{
		get
		{
			return HoldTime_;
		}
		set
		{
			HoldTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEffectInfo(ConfigDataCharacterEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ResPath_ = p1.ResPath_;
		CharacterSocketType_ = p1.CharacterSocketType_;
		IsFollow_ = p1.IsFollow_;
		IsLoop_ = p1.IsLoop_;
		IsLockRotation_ = p1.IsLockRotation_;
		IsBScale_ = p1.IsBScale_;
		IsPreload_ = p1.IsPreload_;
		HoldTime_ = p1.HoldTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEffectInfo Clone()
	{
		return new ConfigDataCharacterEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterEffectInfo p1)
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
		if (ResPath != p1.ResPath)
		{
			return false;
		}
		if (CharacterSocketType != p1.CharacterSocketType)
		{
			return false;
		}
		if (IsFollow != p1.IsFollow)
		{
			return false;
		}
		if (IsLoop != p1.IsLoop)
		{
			return false;
		}
		if (IsLockRotation != p1.IsLockRotation)
		{
			return false;
		}
		if (IsBScale != p1.IsBScale)
		{
			return false;
		}
		if (IsPreload != p1.IsPreload)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HoldTime, p1.HoldTime))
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
		if (ResPath.Length != 0)
		{
			num ^= ResPath.GetHashCode();
		}
		if (CharacterSocketType != CharacterSocketType.CharacterSocketType_None)
		{
			num ^= CharacterSocketType.GetHashCode();
		}
		if (IsFollow)
		{
			num ^= IsFollow.GetHashCode();
		}
		if (IsLoop)
		{
			num ^= IsLoop.GetHashCode();
		}
		if (IsLockRotation)
		{
			num ^= IsLockRotation.GetHashCode();
		}
		if (IsBScale)
		{
			num ^= IsBScale.GetHashCode();
		}
		if (IsPreload)
		{
			num ^= IsPreload.GetHashCode();
		}
		if (HoldTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HoldTime);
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
		if (ResPath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(ResPath);
		}
		if (CharacterSocketType != CharacterSocketType.CharacterSocketType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)CharacterSocketType);
		}
		if (IsFollow)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsFollow);
		}
		if (IsLoop)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsLoop);
		}
		if (IsLockRotation)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsLockRotation);
		}
		if (IsBScale)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsBScale);
		}
		if (IsPreload)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(IsPreload);
		}
		if (HoldTime != 0f)
		{
			p1.WriteRawTag(85);
			p1.WriteFloat(HoldTime);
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
		if (ResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResPath);
		}
		if (CharacterSocketType != CharacterSocketType.CharacterSocketType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CharacterSocketType);
		}
		if (IsFollow)
		{
			num += 2;
		}
		if (IsLoop)
		{
			num += 2;
		}
		if (IsLockRotation)
		{
			num += 2;
		}
		if (IsBScale)
		{
			num += 2;
		}
		if (IsPreload)
		{
			num += 2;
		}
		if (HoldTime != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterEffectInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ResPath.Length != 0)
			{
				ResPath = p1.ResPath;
			}
			if (p1.CharacterSocketType != CharacterSocketType.CharacterSocketType_None)
			{
				CharacterSocketType = p1.CharacterSocketType;
			}
			if (p1.IsFollow)
			{
				IsFollow = p1.IsFollow;
			}
			if (p1.IsLoop)
			{
				IsLoop = p1.IsLoop;
			}
			if (p1.IsLockRotation)
			{
				IsLockRotation = p1.IsLockRotation;
			}
			if (p1.IsBScale)
			{
				IsBScale = p1.IsBScale;
			}
			if (p1.IsPreload)
			{
				IsPreload = p1.IsPreload;
			}
			if (p1.HoldTime != 0f)
			{
				HoldTime = p1.HoldTime;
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
			case 26u:
				ResPath = string.Intern(p1.ReadString());
				break;
			case 32u:
				CharacterSocketType_ = (CharacterSocketType)p1.ReadEnum();
				break;
			case 40u:
				IsFollow = p1.ReadBool();
				break;
			case 48u:
				IsLoop = p1.ReadBool();
				break;
			case 56u:
				IsLockRotation = p1.ReadBool();
				break;
			case 64u:
				IsBScale = p1.ReadBool();
				break;
			case 72u:
				IsPreload = p1.ReadBool();
				break;
			case 85u:
				HoldTime = p1.ReadFloat();
				break;
			}
		}
	}
}
