using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectDefencePlayerSummaryInfo : IMessage<ProSBSectDefencePlayerSummaryInfo>, IMessage, IEquatable<ProSBSectDefencePlayerSummaryInfo>, IDeepCloneable<ProSBSectDefencePlayerSummaryInfo>
{
	private static readonly MessageParser<ProSBSectDefencePlayerSummaryInfo> _parser = new MessageParser<ProSBSectDefencePlayerSummaryInfo>(() => new ProSBSectDefencePlayerSummaryInfo());

	private UnknownFieldSet _unknownFields;

	public const int NameFieldNumber = 1;

	private string Name_ = "";

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int HeadIconFieldNumber = 3;

	private long HeadIcon_;

	public const int EquipTitleIdFieldNumber = 4;

	private int EquipTitleId_;

	public const int BattleShowIconFieldNumber = 5;

	private long BattleShowIcon_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectDefencePlayerSummaryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(338);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long HeadIcon
	{
		get
		{
			return HeadIcon_;
		}
		set
		{
			HeadIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EquipTitleId
	{
		get
		{
			return EquipTitleId_;
		}
		set
		{
			EquipTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BattleShowIcon
	{
		get
		{
			return BattleShowIcon_;
		}
		set
		{
			BattleShowIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectDefencePlayerSummaryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectDefencePlayerSummaryInfo(ProSBSectDefencePlayerSummaryInfo _1)
		: this()
	{
		Name_ = _1.Name_;
		Level_ = _1.Level_;
		HeadIcon_ = _1.HeadIcon_;
		EquipTitleId_ = _1.EquipTitleId_;
		BattleShowIcon_ = _1.BattleShowIcon_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectDefencePlayerSummaryInfo Clone()
	{
		return new ProSBSectDefencePlayerSummaryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectDefencePlayerSummaryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectDefencePlayerSummaryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (HeadIcon != _1.HeadIcon)
		{
			return false;
		}
		if (EquipTitleId != _1.EquipTitleId)
		{
			return false;
		}
		if (BattleShowIcon != _1.BattleShowIcon)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (HeadIcon != 0L)
		{
			num ^= HeadIcon.GetHashCode();
		}
		if (EquipTitleId != 0)
		{
			num ^= EquipTitleId.GetHashCode();
		}
		if (BattleShowIcon != 0L)
		{
			num ^= BattleShowIcon.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(Name);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (HeadIcon != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(HeadIcon);
		}
		if (EquipTitleId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EquipTitleId);
		}
		if (BattleShowIcon != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(BattleShowIcon);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (HeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HeadIcon);
		}
		if (EquipTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipTitleId);
		}
		if (BattleShowIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BattleShowIcon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectDefencePlayerSummaryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.HeadIcon != 0L)
			{
				HeadIcon = _1.HeadIcon;
			}
			if (_1.EquipTitleId != 0)
			{
				EquipTitleId = _1.EquipTitleId;
			}
			if (_1.BattleShowIcon != 0L)
			{
				BattleShowIcon = _1.BattleShowIcon;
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
			case 10u:
				Name = _1.ReadString();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				HeadIcon = _1.ReadInt64();
				break;
			case 32u:
				EquipTitleId = _1.ReadInt32();
				break;
			case 40u:
				BattleShowIcon = _1.ReadInt64();
				break;
			}
		}
	}
}
