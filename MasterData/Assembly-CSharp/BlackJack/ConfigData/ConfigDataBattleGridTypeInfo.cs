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
	public ConfigDataBattleGridTypeInfo(ConfigDataBattleGridTypeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GridType_ = p1.GridType_;
		Name_ = p1.Name_;
		FlyCost_ = p1.FlyCost_;
		WalkCost_ = p1.WalkCost_;
		QingKungCost_ = p1.QingKungCost_;
		JumpCost_ = p1.JumpCost_;
		FlyJumpCost_ = p1.FlyJumpCost_;
		GridStayFlags_ = p1.GridStayFlags_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleGridTypeInfo Clone()
	{
		return new ConfigDataBattleGridTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleGridTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleGridTypeInfo p1)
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
		if (GridType != p1.GridType)
		{
			return false;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (FlyCost != p1.FlyCost)
		{
			return false;
		}
		if (WalkCost != p1.WalkCost)
		{
			return false;
		}
		if (QingKungCost != p1.QingKungCost)
		{
			return false;
		}
		if (JumpCost != p1.JumpCost)
		{
			return false;
		}
		if (FlyJumpCost != p1.FlyJumpCost)
		{
			return false;
		}
		if (GridStayFlags != p1.GridStayFlags)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (GridType != GridType.GridType_Invalid)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)GridType);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Name);
		}
		if (FlyCost != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FlyCost);
		}
		if (WalkCost != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(WalkCost);
		}
		if (QingKungCost != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(QingKungCost);
		}
		if (JumpCost != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(JumpCost);
		}
		if (FlyJumpCost != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(FlyJumpCost);
		}
		if (GridStayFlags != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(GridStayFlags);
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
	public void MergeFrom(ConfigDataBattleGridTypeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.GridType != GridType.GridType_Invalid)
			{
				GridType = p1.GridType;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.FlyCost != 0)
			{
				FlyCost = p1.FlyCost;
			}
			if (p1.WalkCost != 0)
			{
				WalkCost = p1.WalkCost;
			}
			if (p1.QingKungCost != 0)
			{
				QingKungCost = p1.QingKungCost;
			}
			if (p1.JumpCost != 0)
			{
				JumpCost = p1.JumpCost;
			}
			if (p1.FlyJumpCost != 0)
			{
				FlyJumpCost = p1.FlyJumpCost;
			}
			if (p1.GridStayFlags != 0)
			{
				GridStayFlags = p1.GridStayFlags;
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
				GridType_ = (GridType)p1.ReadEnum();
				break;
			case 34u:
				Name = string.Intern(p1.ReadString());
				break;
			case 40u:
				FlyCost = p1.ReadInt32();
				break;
			case 48u:
				WalkCost = p1.ReadInt32();
				break;
			case 56u:
				QingKungCost = p1.ReadInt32();
				break;
			case 64u:
				JumpCost = p1.ReadInt32();
				break;
			case 72u:
				FlyJumpCost = p1.ReadInt32();
				break;
			case 80u:
				GridStayFlags = p1.ReadInt32();
				break;
			}
		}
	}
}
