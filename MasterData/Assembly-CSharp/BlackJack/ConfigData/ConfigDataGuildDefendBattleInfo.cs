using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildDefendBattleInfo : IMessage<ConfigDataGuildDefendBattleInfo>, IMessage, IEquatable<ConfigDataGuildDefendBattleInfo>, IDeepCloneable<ConfigDataGuildDefendBattleInfo>
{
	private static readonly MessageParser<ConfigDataGuildDefendBattleInfo> _parser = new MessageParser<ConfigDataGuildDefendBattleInfo>(() => new ConfigDataGuildDefendBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DefendCameraXFieldNumber = 3;

	private int DefendCameraX_;

	public const int DefendCameraYFieldNumber = 4;

	private int DefendCameraY_;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	public const int DefendWinCondStrKeyFieldNumber = 7;

	private string DefendWinCondStrKey_ = "";

	public const int DefendLoseCondStrKeyFieldNumber = 8;

	private string DefendLoseCondStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildDefendBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildDefendBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int DefendCameraX
	{
		get
		{
			return DefendCameraX_;
		}
		set
		{
			DefendCameraX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendCameraY
	{
		get
		{
			return DefendCameraY_;
		}
		set
		{
			DefendCameraY_ = value;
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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public string DefendWinCondStrKey
	{
		get
		{
			return DefendWinCondStrKey_;
		}
		set
		{
			DefendWinCondStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DefendWinCond => ConfigDataUtils._0024Shb(DefendWinCondStrKey);

	[DebuggerNonUserCode]
	public string DefendLoseCondStrKey
	{
		get
		{
			return DefendLoseCondStrKey_;
		}
		set
		{
			DefendLoseCondStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DefendLoseCond => ConfigDataUtils._0024Shb(DefendLoseCondStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGuildDefendBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildDefendBattleInfo(ConfigDataGuildDefendBattleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DefendCameraX_ = p1.DefendCameraX_;
		DefendCameraY_ = p1.DefendCameraY_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		DefendWinCondStrKey_ = p1.DefendWinCondStrKey_;
		DefendLoseCondStrKey_ = p1.DefendLoseCondStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildDefendBattleInfo Clone()
	{
		return new ConfigDataGuildDefendBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildDefendBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildDefendBattleInfo p1)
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
		if (DefendCameraX != p1.DefendCameraX)
		{
			return false;
		}
		if (DefendCameraY != p1.DefendCameraY)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (DefendWinCondStrKey != p1.DefendWinCondStrKey)
		{
			return false;
		}
		if (DefendLoseCondStrKey != p1.DefendLoseCondStrKey)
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
		if (DefendCameraX != 0)
		{
			num ^= DefendCameraX.GetHashCode();
		}
		if (DefendCameraY != 0)
		{
			num ^= DefendCameraY.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (DefendWinCondStrKey.Length != 0)
		{
			num ^= DefendWinCondStrKey.GetHashCode();
		}
		if (DefendLoseCondStrKey.Length != 0)
		{
			num ^= DefendLoseCondStrKey.GetHashCode();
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
		if (DefendCameraX != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DefendCameraX);
		}
		if (DefendCameraY != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DefendCameraY);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DescStrKey);
		}
		if (DefendWinCondStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(DefendWinCondStrKey);
		}
		if (DefendLoseCondStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DefendLoseCondStrKey);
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
		if (DefendCameraX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendCameraX);
		}
		if (DefendCameraY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendCameraY);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (DefendWinCondStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefendWinCondStrKey);
		}
		if (DefendLoseCondStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefendLoseCondStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildDefendBattleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.DefendCameraX != 0)
			{
				DefendCameraX = p1.DefendCameraX;
			}
			if (p1.DefendCameraY != 0)
			{
				DefendCameraY = p1.DefendCameraY;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
			}
			if (p1.DefendWinCondStrKey.Length != 0)
			{
				DefendWinCondStrKey = p1.DefendWinCondStrKey;
			}
			if (p1.DefendLoseCondStrKey.Length != 0)
			{
				DefendLoseCondStrKey = p1.DefendLoseCondStrKey;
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
				DefendCameraX = p1.ReadInt32();
				break;
			case 32u:
				DefendCameraY = p1.ReadInt32();
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				DefendWinCondStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				DefendLoseCondStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
