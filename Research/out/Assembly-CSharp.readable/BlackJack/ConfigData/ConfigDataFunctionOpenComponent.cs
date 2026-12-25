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
	public ConfigDataFunctionOpenComponent(ConfigDataFunctionOpenComponent p1)
		: this()
	{
		ID_ = p1.ID_;
		GameFunctionType_ = p1.GameFunctionType_;
		GuideGroupId_ = p1.GuideGroupId_;
		IsUnlock_ = p1.IsUnlock_;
		LockType_ = p1.LockType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFunctionOpenComponent Clone()
	{
		return new ConfigDataFunctionOpenComponent(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFunctionOpenComponent);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFunctionOpenComponent p1)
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
		if (GameFunctionType != p1.GameFunctionType)
		{
			return false;
		}
		if (GuideGroupId != p1.GuideGroupId)
		{
			return false;
		}
		if (IsUnlock != p1.IsUnlock)
		{
			return false;
		}
		if (LockType != p1.LockType)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)GameFunctionType);
		}
		if (GuideGroupId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GuideGroupId);
		}
		if (IsUnlock)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsUnlock);
		}
		if (LockType != FunctionLockType.FunctionLockType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)LockType);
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
	public void MergeFrom(ConfigDataFunctionOpenComponent p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.GameFunctionType != GameFunctionType.GameFunctionType_None)
			{
				GameFunctionType = p1.GameFunctionType;
			}
			if (p1.GuideGroupId != 0)
			{
				GuideGroupId = p1.GuideGroupId;
			}
			if (p1.IsUnlock)
			{
				IsUnlock = p1.IsUnlock;
			}
			if (p1.LockType != FunctionLockType.FunctionLockType_None)
			{
				LockType = p1.LockType;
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
				GameFunctionType_ = (GameFunctionType)p1.ReadEnum();
				break;
			case 32u:
				GuideGroupId = p1.ReadInt32();
				break;
			case 40u:
				IsUnlock = p1.ReadBool();
				break;
			case 48u:
				LockType_ = (FunctionLockType)p1.ReadEnum();
				break;
			}
		}
	}
}
