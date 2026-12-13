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
	public ConfigDataBattleTreasureBoxInfo(ConfigDataBattleTreasureBoxInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Desc_ = _1.Desc_;
		PositionX_ = _1.PositionX_;
		PositionY_ = _1.PositionY_;
		DropId_ = _1.DropId_;
		Model_ = _1.Model_;
		OpenTime_ = _1.OpenTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleTreasureBoxInfo Clone()
	{
		return new ConfigDataBattleTreasureBoxInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleTreasureBoxInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleTreasureBoxInfo _1)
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
		if (Desc != _1.Desc)
		{
			return false;
		}
		if (PositionX != _1.PositionX)
		{
			return false;
		}
		if (PositionY != _1.PositionY)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (Model != _1.Model)
		{
			return false;
		}
		if (OpenTime != _1.OpenTime)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Desc);
		}
		if (PositionX != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PositionX);
		}
		if (PositionY != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PositionY);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DropId);
		}
		if (Model.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Model);
		}
		if (OpenTime != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(OpenTime);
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
	public void MergeFrom(ConfigDataBattleTreasureBoxInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Desc.Length != 0)
			{
				Desc = _1.Desc;
			}
			if (_1.PositionX != 0)
			{
				PositionX = _1.PositionX;
			}
			if (_1.PositionY != 0)
			{
				PositionY = _1.PositionY;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
			}
			if (_1.Model.Length != 0)
			{
				Model = _1.Model;
			}
			if (_1.OpenTime != 0)
			{
				OpenTime = _1.OpenTime;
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
				Desc = string.Intern(_1.ReadString());
				break;
			case 32u:
				PositionX = _1.ReadInt32();
				break;
			case 40u:
				PositionY = _1.ReadInt32();
				break;
			case 48u:
				DropId = _1.ReadInt32();
				break;
			case 58u:
				Model = string.Intern(_1.ReadString());
				break;
			case 64u:
				OpenTime = _1.ReadInt32();
				break;
			}
		}
	}
}
