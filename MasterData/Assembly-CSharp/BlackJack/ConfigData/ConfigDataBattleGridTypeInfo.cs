using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleGridTypeInfo : IMessage<ConfigDataBattleGridTypeInfo>, IMessage, IEquatable<ConfigDataBattleGridTypeInfo>, IDeepCloneable<ConfigDataBattleGridTypeInfo>
{
	private static readonly MessageParser<ConfigDataBattleGridTypeInfo> _parser = new MessageParser<ConfigDataBattleGridTypeInfo>(() => new ConfigDataBattleGridTypeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GridTypeFieldNumber = 3;

	private GridType GridType_;

	public const int NameFieldNumber = 4;

	private string Name_ = "";

	public const int FlyCostFieldNumber = 5;

	private int FlyCost_;

	public const int WalkCostFieldNumber = 6;

	private int WalkCost_;

	public const int QingKungCostFieldNumber = 7;

	private int QingKungCost_;

	public const int JumpCostFieldNumber = 8;

	private int JumpCost_;

	public const int FlyJumpCostFieldNumber = 9;

	private int FlyJumpCost_;

	public const int GridStayFlagsFieldNumber = 10;

	private int GridStayFlags_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleGridTypeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleGridTypeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GridType GridType
	{
		get
		{
			return GridType_;
		}
		set
		{
			GridType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int FlyCost
	{
		get
		{
			return FlyCost_;
		}
		set
		{
			FlyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WalkCost
	{
		get
		{
			return WalkCost_;
		}
		set
		{
			WalkCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int QingKungCost
	{
		get
		{
			return QingKungCost_;
		}
		set
		{
			QingKungCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int JumpCost
	{
		get
		{
			return JumpCost_;
		}
		set
		{
			JumpCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FlyJumpCost
	{
		get
		{
			return FlyJumpCost_;
		}
		set
		{
			FlyJumpCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridStayFlags
	{
		get
		{
			return GridStayFlags_;
		}
		set
		{
			GridStayFlags_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleGridTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleGridTypeInfo(ConfigDataBattleGridTypeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GridType_ = _1.GridType_;
		Name_ = _1.Name_;
		FlyCost_ = _1.FlyCost_;
		WalkCost_ = _1.WalkCost_;
		QingKungCost_ = _1.QingKungCost_;
		JumpCost_ = _1.JumpCost_;
		FlyJumpCost_ = _1.FlyJumpCost_;
		GridStayFlags_ = _1.GridStayFlags_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleGridTypeInfo Clone()
	{
		return new ConfigDataBattleGridTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleGridTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleGridTypeInfo _1)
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
		if (GridType != _1.GridType)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (FlyCost != _1.FlyCost)
		{
			return false;
		}
		if (WalkCost != _1.WalkCost)
		{
			return false;
		}
		if (QingKungCost != _1.QingKungCost)
		{
			return false;
		}
		if (JumpCost != _1.JumpCost)
		{
			return false;
		}
		if (FlyJumpCost != _1.FlyJumpCost)
		{
			return false;
		}
		if (GridStayFlags != _1.GridStayFlags)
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
		if (GridType != GridType.GridType_Invalid)
		{
			num ^= GridType.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (FlyCost != 0)
		{
			num ^= FlyCost.GetHashCode();
		}
		if (WalkCost != 0)
		{
			num ^= WalkCost.GetHashCode();
		}
		if (QingKungCost != 0)
		{
			num ^= QingKungCost.GetHashCode();
		}
		if (JumpCost != 0)
		{
			num ^= JumpCost.GetHashCode();
		}
		if (FlyJumpCost != 0)
		{
			num ^= FlyJumpCost.GetHashCode();
		}
		if (GridStayFlags != 0)
		{
			num ^= GridStayFlags.GetHashCode();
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
		if (GridType != GridType.GridType_Invalid)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)GridType);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Name);
		}
		if (FlyCost != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FlyCost);
		}
		if (WalkCost != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(WalkCost);
		}
		if (QingKungCost != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(QingKungCost);
		}
		if (JumpCost != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(JumpCost);
		}
		if (FlyJumpCost != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FlyJumpCost);
		}
		if (GridStayFlags != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(GridStayFlags);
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
		if (GridType != GridType.GridType_Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GridType);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (FlyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FlyCost);
		}
		if (WalkCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WalkCost);
		}
		if (QingKungCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QingKungCost);
		}
		if (JumpCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JumpCost);
		}
		if (FlyJumpCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FlyJumpCost);
		}
		if (GridStayFlags != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridStayFlags);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleGridTypeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.GridType != GridType.GridType_Invalid)
			{
				GridType = _1.GridType;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.FlyCost != 0)
			{
				FlyCost = _1.FlyCost;
			}
			if (_1.WalkCost != 0)
			{
				WalkCost = _1.WalkCost;
			}
			if (_1.QingKungCost != 0)
			{
				QingKungCost = _1.QingKungCost;
			}
			if (_1.JumpCost != 0)
			{
				JumpCost = _1.JumpCost;
			}
			if (_1.FlyJumpCost != 0)
			{
				FlyJumpCost = _1.FlyJumpCost;
			}
			if (_1.GridStayFlags != 0)
			{
				GridStayFlags = _1.GridStayFlags;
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
				GridType_ = (GridType)_1.ReadEnum();
				break;
			case 34u:
				Name = string.Intern(_1.ReadString());
				break;
			case 40u:
				FlyCost = _1.ReadInt32();
				break;
			case 48u:
				WalkCost = _1.ReadInt32();
				break;
			case 56u:
				QingKungCost = _1.ReadInt32();
				break;
			case 64u:
				JumpCost = _1.ReadInt32();
				break;
			case 72u:
				FlyJumpCost = _1.ReadInt32();
				break;
			case 80u:
				GridStayFlags = _1.ReadInt32();
				break;
			}
		}
	}
}
