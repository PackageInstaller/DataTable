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
	public ProSBSectDefencePlayerSummaryInfo(ProSBSectDefencePlayerSummaryInfo p1)
		: this()
	{
		Name_ = p1.Name_;
		Level_ = p1.Level_;
		HeadIcon_ = p1.HeadIcon_;
		EquipTitleId_ = p1.EquipTitleId_;
		BattleShowIcon_ = p1.BattleShowIcon_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectDefencePlayerSummaryInfo Clone()
	{
		return new ProSBSectDefencePlayerSummaryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectDefencePlayerSummaryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectDefencePlayerSummaryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (HeadIcon != p1.HeadIcon)
		{
			return false;
		}
		if (EquipTitleId != p1.EquipTitleId)
		{
			return false;
		}
		if (BattleShowIcon != p1.BattleShowIcon)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Name.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(Name);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (HeadIcon != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(HeadIcon);
		}
		if (EquipTitleId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EquipTitleId);
		}
		if (BattleShowIcon != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(BattleShowIcon);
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
	public void MergeFrom(ProSBSectDefencePlayerSummaryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.HeadIcon != 0L)
			{
				HeadIcon = p1.HeadIcon;
			}
			if (p1.EquipTitleId != 0)
			{
				EquipTitleId = p1.EquipTitleId;
			}
			if (p1.BattleShowIcon != 0L)
			{
				BattleShowIcon = p1.BattleShowIcon;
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
			case 10u:
				Name = p1.ReadString();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				HeadIcon = p1.ReadInt64();
				break;
			case 32u:
				EquipTitleId = p1.ReadInt32();
				break;
			case 40u:
				BattleShowIcon = p1.ReadInt64();
				break;
			}
		}
	}
}
