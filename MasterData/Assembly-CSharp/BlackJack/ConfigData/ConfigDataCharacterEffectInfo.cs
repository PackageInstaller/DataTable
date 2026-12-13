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
	public ConfigDataCharacterEffectInfo(ConfigDataCharacterEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ResPath_ = _1.ResPath_;
		CharacterSocketType_ = _1.CharacterSocketType_;
		IsFollow_ = _1.IsFollow_;
		IsLoop_ = _1.IsLoop_;
		IsLockRotation_ = _1.IsLockRotation_;
		IsBScale_ = _1.IsBScale_;
		IsPreload_ = _1.IsPreload_;
		HoldTime_ = _1.HoldTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEffectInfo Clone()
	{
		return new ConfigDataCharacterEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterEffectInfo _1)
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
		if (ResPath != _1.ResPath)
		{
			return false;
		}
		if (CharacterSocketType != _1.CharacterSocketType)
		{
			return false;
		}
		if (IsFollow != _1.IsFollow)
		{
			return false;
		}
		if (IsLoop != _1.IsLoop)
		{
			return false;
		}
		if (IsLockRotation != _1.IsLockRotation)
		{
			return false;
		}
		if (IsBScale != _1.IsBScale)
		{
			return false;
		}
		if (IsPreload != _1.IsPreload)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HoldTime, _1.HoldTime))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ResPath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ResPath);
		}
		if (CharacterSocketType != CharacterSocketType.CharacterSocketType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)CharacterSocketType);
		}
		if (IsFollow)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsFollow);
		}
		if (IsLoop)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsLoop);
		}
		if (IsLockRotation)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsLockRotation);
		}
		if (IsBScale)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsBScale);
		}
		if (IsPreload)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(IsPreload);
		}
		if (HoldTime != 0f)
		{
			_1.WriteRawTag(85);
			_1.WriteFloat(HoldTime);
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
	public void MergeFrom(ConfigDataCharacterEffectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ResPath.Length != 0)
			{
				ResPath = _1.ResPath;
			}
			if (_1.CharacterSocketType != CharacterSocketType.CharacterSocketType_None)
			{
				CharacterSocketType = _1.CharacterSocketType;
			}
			if (_1.IsFollow)
			{
				IsFollow = _1.IsFollow;
			}
			if (_1.IsLoop)
			{
				IsLoop = _1.IsLoop;
			}
			if (_1.IsLockRotation)
			{
				IsLockRotation = _1.IsLockRotation;
			}
			if (_1.IsBScale)
			{
				IsBScale = _1.IsBScale;
			}
			if (_1.IsPreload)
			{
				IsPreload = _1.IsPreload;
			}
			if (_1.HoldTime != 0f)
			{
				HoldTime = _1.HoldTime;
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
			case 26u:
				ResPath = string.Intern(_1.ReadString());
				break;
			case 32u:
				CharacterSocketType_ = (CharacterSocketType)_1.ReadEnum();
				break;
			case 40u:
				IsFollow = _1.ReadBool();
				break;
			case 48u:
				IsLoop = _1.ReadBool();
				break;
			case 56u:
				IsLockRotation = _1.ReadBool();
				break;
			case 64u:
				IsBScale = _1.ReadBool();
				break;
			case 72u:
				IsPreload = _1.ReadBool();
				break;
			case 85u:
				HoldTime = _1.ReadFloat();
				break;
			}
		}
	}
}
