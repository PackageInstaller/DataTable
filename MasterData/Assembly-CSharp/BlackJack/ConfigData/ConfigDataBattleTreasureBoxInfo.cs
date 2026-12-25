using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleTreasureBoxInfo : IMessage<ConfigDataBattleTreasureBoxInfo>, IMessage, IEquatable<ConfigDataBattleTreasureBoxInfo>, IDeepCloneable<ConfigDataBattleTreasureBoxInfo>
{
	private static readonly MessageParser<ConfigDataBattleTreasureBoxInfo> _parser = new MessageParser<ConfigDataBattleTreasureBoxInfo>(() => new ConfigDataBattleTreasureBoxInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DescFieldNumber = 3;

	private string Desc_ = "";

	public const int PositionXFieldNumber = 4;

	private int PositionX_;

	public const int PositionYFieldNumber = 5;

	private int PositionY_;

	public const int DropIdFieldNumber = 6;

	private int DropId_;

	public const int ModelFieldNumber = 7;

	private string Model_ = "";

	public const int OpenTimeFieldNumber = 8;

	private int OpenTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleTreasureBoxInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleTreasureBoxInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int PositionX
	{
		get
		{
			return PositionX_;
		}
		set
		{
			PositionX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PositionY
	{
		get
		{
			return PositionY_;
		}
		set
		{
			PositionY_ = value;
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
	public string Model
	{
		get
		{
			return Model_;
		}
		set
		{
			Model_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int OpenTime
	{
		get
		{
			return OpenTime_;
		}
		set
		{
			OpenTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleTreasureBoxInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleTreasureBoxInfo(ConfigDataBattleTreasureBoxInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Desc_ = p1.Desc_;
		PositionX_ = p1.PositionX_;
		PositionY_ = p1.PositionY_;
		DropId_ = p1.DropId_;
		Model_ = p1.Model_;
		OpenTime_ = p1.OpenTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleTreasureBoxInfo Clone()
	{
		return new ConfigDataBattleTreasureBoxInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleTreasureBoxInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleTreasureBoxInfo p1)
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
		if (Desc != p1.Desc)
		{
			return false;
		}
		if (PositionX != p1.PositionX)
		{
			return false;
		}
		if (PositionY != p1.PositionY)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (Model != p1.Model)
		{
			return false;
		}
		if (OpenTime != p1.OpenTime)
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
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		if (PositionX != 0)
		{
			num ^= PositionX.GetHashCode();
		}
		if (PositionY != 0)
		{
			num ^= PositionY.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (Model.Length != 0)
		{
			num ^= Model.GetHashCode();
		}
		if (OpenTime != 0)
		{
			num ^= OpenTime.GetHashCode();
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
		if (Desc.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Desc);
		}
		if (PositionX != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PositionX);
		}
		if (PositionY != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PositionY);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DropId);
		}
		if (Model.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(Model);
		}
		if (OpenTime != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(OpenTime);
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
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		if (PositionX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PositionX);
		}
		if (PositionY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PositionY);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (Model.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Model);
		}
		if (OpenTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpenTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleTreasureBoxInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Desc.Length != 0)
			{
				Desc = p1.Desc;
			}
			if (p1.PositionX != 0)
			{
				PositionX = p1.PositionX;
			}
			if (p1.PositionY != 0)
			{
				PositionY = p1.PositionY;
			}
			if (p1.DropId != 0)
			{
				DropId = p1.DropId;
			}
			if (p1.Model.Length != 0)
			{
				Model = p1.Model;
			}
			if (p1.OpenTime != 0)
			{
				OpenTime = p1.OpenTime;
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
				Desc = string.Intern(p1.ReadString());
				break;
			case 32u:
				PositionX = p1.ReadInt32();
				break;
			case 40u:
				PositionY = p1.ReadInt32();
				break;
			case 48u:
				DropId = p1.ReadInt32();
				break;
			case 58u:
				Model = string.Intern(p1.ReadString());
				break;
			case 64u:
				OpenTime = p1.ReadInt32();
				break;
			}
		}
	}
}
