using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuruCompanionDifficultyInfo : IMessage<ConfigDataJiuruCompanionDifficultyInfo>, IMessage, IEquatable<ConfigDataJiuruCompanionDifficultyInfo>, IDeepCloneable<ConfigDataJiuruCompanionDifficultyInfo>
{
	private static readonly MessageParser<ConfigDataJiuruCompanionDifficultyInfo> _parser = new MessageParser<ConfigDataJiuruCompanionDifficultyInfo>(() => new ConfigDataJiuruCompanionDifficultyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GradeIdFieldNumber = 3;

	private int GradeId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int DropIdFieldNumber = 5;

	private int DropId_;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuruCompanionDifficultyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuruCompanionDifficultyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GradeId
	{
		get
		{
			return GradeId_;
		}
		set
		{
			GradeId_ = value;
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
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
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
	public ConfigDataJiuruCompanionDifficultyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionDifficultyInfo(ConfigDataJiuruCompanionDifficultyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GradeId_ = p1.GradeId_;
		Level_ = p1.Level_;
		DropId_ = p1.DropId_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionDifficultyInfo Clone()
	{
		return new ConfigDataJiuruCompanionDifficultyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuruCompanionDifficultyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuruCompanionDifficultyInfo p1)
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
		if (GradeId != p1.GradeId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (GradeId != 0)
		{
			num ^= GradeId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (GradeId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GradeId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DropId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameStrKey);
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
		if (GradeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GradeId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuruCompanionDifficultyInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.GradeId != 0)
			{
				GradeId = p1.GradeId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.DropId != 0)
			{
				DropId = p1.DropId;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				GradeId = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
				DropId = p1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
