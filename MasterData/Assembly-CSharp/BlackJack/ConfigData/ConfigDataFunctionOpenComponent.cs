using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFunctionOpenComponent : IMessage<ConfigDataFunctionOpenComponent>, IMessage, IEquatable<ConfigDataFunctionOpenComponent>, IDeepCloneable<ConfigDataFunctionOpenComponent>
{
	private static readonly MessageParser<ConfigDataFunctionOpenComponent> _parser = new MessageParser<ConfigDataFunctionOpenComponent>(() => new ConfigDataFunctionOpenComponent());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GameFunctionTypeFieldNumber = 3;

	private GameFunctionType GameFunctionType_;

	public const int GuideGroupIdFieldNumber = 4;

	private int GuideGroupId_;

	public const int IsUnlockFieldNumber = 5;

	private bool IsUnlock_;

	public const int LockTypeFieldNumber = 6;

	private FunctionLockType LockType_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFunctionOpenComponent> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFunctionOpenComponentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GameFunctionType GameFunctionType
	{
		get
		{
			return GameFunctionType_;
		}
		set
		{
			GameFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuideGroupId
	{
		get
		{
			return GuideGroupId_;
		}
		set
		{
			GuideGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsUnlock
	{
		get
		{
			return IsUnlock_;
		}
		set
		{
			IsUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FunctionLockType LockType
	{
		get
		{
			return LockType_;
		}
		set
		{
			LockType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFunctionOpenComponent()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFunctionOpenComponent(ConfigDataFunctionOpenComponent _1)
		: this()
	{
		ID_ = _1.ID_;
		GameFunctionType_ = _1.GameFunctionType_;
		GuideGroupId_ = _1.GuideGroupId_;
		IsUnlock_ = _1.IsUnlock_;
		LockType_ = _1.LockType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFunctionOpenComponent Clone()
	{
		return new ConfigDataFunctionOpenComponent(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFunctionOpenComponent);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFunctionOpenComponent _1)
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
		if (GameFunctionType != _1.GameFunctionType)
		{
			return false;
		}
		if (GuideGroupId != _1.GuideGroupId)
		{
			return false;
		}
		if (IsUnlock != _1.IsUnlock)
		{
			return false;
		}
		if (LockType != _1.LockType)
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
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		if (GuideGroupId != 0)
		{
			num ^= GuideGroupId.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (LockType != FunctionLockType.FunctionLockType_None)
		{
			num ^= LockType.GetHashCode();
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
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)GameFunctionType);
		}
		if (GuideGroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GuideGroupId);
		}
		if (IsUnlock)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsUnlock);
		}
		if (LockType != FunctionLockType.FunctionLockType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)LockType);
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
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GameFunctionType);
		}
		if (GuideGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuideGroupId);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		if (LockType != FunctionLockType.FunctionLockType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LockType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFunctionOpenComponent _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.GameFunctionType != GameFunctionType.GameFunctionType_None)
			{
				GameFunctionType = _1.GameFunctionType;
			}
			if (_1.GuideGroupId != 0)
			{
				GuideGroupId = _1.GuideGroupId;
			}
			if (_1.IsUnlock)
			{
				IsUnlock = _1.IsUnlock;
			}
			if (_1.LockType != FunctionLockType.FunctionLockType_None)
			{
				LockType = _1.LockType;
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
				GameFunctionType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 32u:
				GuideGroupId = _1.ReadInt32();
				break;
			case 40u:
				IsUnlock = _1.ReadBool();
				break;
			case 48u:
				LockType_ = (FunctionLockType)_1.ReadEnum();
				break;
			}
		}
	}
}
